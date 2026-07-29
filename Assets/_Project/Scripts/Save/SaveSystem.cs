using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using AshenVeil.Boss;
using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.World;

namespace AshenVeil.Save
{
    /// <summary>
    /// Single-slot progression save (Docs/12, 2026-06-12): chosen class, level/XP/points,
    /// purchased skill nodes, bag, and worn items as JSON in Application.persistentDataPath.
    /// Autosaves (debounced) on inventory/equipment/skill-tree/progression changes, on the
    /// boss kill, and on quit - but only after a run has started (class picked or save
    /// continued), so the class select screen never overwrites a save by itself.
    /// Attach to: the SaveManager GameObject (created by AshenVeil > Setup > Build Save System).
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private const string FileName = "ashenveil_save.json";

        [Tooltip("Id-to-asset map used to resolve saved item/class ids. Assign SaveRegistry.asset.")]
        [SerializeField] private SaveRegistry registry;

        [Tooltip("Player to capture/restore. Falls back to the Player tag when empty.")]
        [SerializeField] private PlayerController player;

        [Tooltip("Tracks permanent boss-clear progression. Falls back to a scene search when empty.")]
        [SerializeField] private DungeonProgress dungeonProgress;

        [Tooltip("Minimum seconds between autosave writes; changes inside the window coalesce into one write.")]
        [SerializeField] private float writeCooldown = 1f;

        private Inventory.Inventory inventory;
        private Equipment equipment;
        private PlayerSkillTree skillTree;
        private PlayerProgression progression;
        private Health health;
        private PotionFlask flask;

        // Autosaving stays off until a run starts, so sitting on the class select screen
        // (or the restore process itself) can never write or clobber a save file.
        private bool sessionActive;
        private bool dirty;
        private bool initialized;
        private float lastWriteTime = float.NegativeInfinity;

        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, FileName);

        private void Start()
        {
            EnsureInitialized();
        }

        /// <summary>
        /// Resolves the player and its components, finds DungeonProgress, and subscribes the autosave
        /// triggers - exactly once. Safe to call from Start or from the public entry points before
        /// Start has run: ClassSelectUI restores during its OWN Start on portal entry, so without this
        /// the restore could race SaveSystem.Start and silently drop level/inventory/equipment/skills.
        /// Runs after all Awakes (its callers are Start/runtime), so the player's components are ready.
        /// </summary>
        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            if (player == null)
            {
                GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
                if (playerGo != null)
                {
                    player = playerGo.GetComponent<PlayerController>();
                }
            }

            if (player == null)
            {
                Debug.LogError("SaveSystem could not find the player; saving is disabled.", this);
                return;
            }

            inventory = player.GetComponent<Inventory.Inventory>();
            equipment = player.GetComponent<Equipment>();
            skillTree = player.GetComponent<PlayerSkillTree>();
            progression = player.GetComponent<PlayerProgression>();
            health = player.GetComponent<Health>();
            flask = player.GetComponent<PotionFlask>();

            if (dungeonProgress == null)
            {
                dungeonProgress = FindFirstObjectByType<DungeonProgress>(FindObjectsInactive.Include);
            }
            if (dungeonProgress == null)
            {
                Debug.LogWarning("SaveSystem found no DungeonProgress; boss-clear/gate progress will not be saved. Add a DungeonProgress object to the scene.", this);
            }

            if (inventory != null) inventory.OnChanged += MarkDirty;
            if (equipment != null) equipment.OnChanged += MarkDirty;
            if (skillTree != null) skillTree.OnChanged += MarkDirty;
            if (progression != null) progression.OnChanged += MarkDirty;
            if (health != null) health.OnChanged += MarkDirty;
            if (flask != null) flask.OnChargesChanged += MarkDirty;
            BossController.OnBossDefeated += MarkDirty;
            // Also catch progression changes from non-boss-death paths (future debug unlocks, QA
            // tools, NPC/event triggers). MarkDirty still no-ops until a run is active.
            DungeonProgress.OnChanged += MarkDirty;
            // Waypoint discoveries autosave the same way (static progress store, owner 2026-07-29).
            WaypointProgress.OnChanged += MarkDirty;

            initialized = true;
        }

        private void OnDestroy()
        {
            if (inventory != null) inventory.OnChanged -= MarkDirty;
            if (equipment != null) equipment.OnChanged -= MarkDirty;
            if (skillTree != null) skillTree.OnChanged -= MarkDirty;
            if (progression != null) progression.OnChanged -= MarkDirty;
            if (health != null) health.OnChanged -= MarkDirty;
            if (flask != null) flask.OnChargesChanged -= MarkDirty;
            BossController.OnBossDefeated -= MarkDirty;
            DungeonProgress.OnChanged -= MarkDirty;
            WaypointProgress.OnChanged -= MarkDirty;
        }

        private void Update()
        {
            // Never autosave during the death/respawn window: the 0-HP state is transient (the
            // respawn revives to full) and must not land on disk. dirty stays set, so the write
            // happens right after the revive (BUG-009).
            if (health != null && health.IsDead)
            {
                return;
            }

            if (dirty && Time.unscaledTime - lastWriteTime >= writeCooldown)
            {
                SaveNow();
            }
        }

        private void OnApplicationQuit()
        {
            if (sessionActive && dirty)
            {
                SaveNow();
            }
        }

        /// <summary>True when a save file exists on disk.</summary>
        public bool HasSave()
        {
            return File.Exists(SaveFilePath);
        }

        /// <summary>
        /// Starts a fresh run: enables autosaving and immediately writes the current state,
        /// overwriting any previous save. Called by ClassSelectUI after a class is picked.
        /// </summary>
        public void BeginNewRun()
        {
            EnsureInitialized();
            sessionActive = true;
            if (dungeonProgress != null)
            {
                dungeonProgress.ResetAll();
            }
            WaypointProgress.ResetAll(); // a fresh run starts with only the default (town) waypoint
            SaveNow();
        }

        /// <summary>
        /// Loads the save file and restores it into the player, then enables autosaving.
        /// Returns false (leaving the current state untouched) when the file is missing,
        /// unreadable, from a different version, or its class cannot be resolved.
        /// Called by ClassSelectUI's Continue button.
        /// </summary>
        public bool ContinueRun()
        {
            EnsureInitialized(); // restore may be driven from ClassSelectUI.Start, before our own Start

            SaveData data = ReadFile();
            if (data == null || player == null || registry == null)
            {
                return false;
            }

            PlayerClassData classData = registry.FindClass(data.classKey);
            if (classData == null)
            {
                Debug.LogWarning($"Save file references unknown class '{data.classKey}'; cannot continue.", this);
                return false;
            }

            Apply(data, classData);
            sessionActive = true;
            dirty = false;
            return true;
        }

        /// <summary>Deletes the save file (e.g. for QA). No-op when none exists.</summary>
        public void DeleteSave()
        {
            if (HasSave())
            {
                File.Delete(SaveFilePath);
            }
        }

        private void MarkDirty()
        {
            if (sessionActive)
            {
                dirty = true;
            }
        }

        /// <summary>Captures and writes the current state immediately (respects nothing but sessionActive).</summary>
        public void SaveNow()
        {
            EnsureInitialized();
            if (!sessionActive || player == null)
            {
                return;
            }

            try
            {
                File.WriteAllText(SaveFilePath, JsonUtility.ToJson(Capture(), prettyPrint: true));
                dirty = false;
                lastWriteTime = Time.unscaledTime;
            }
            catch (Exception exception)
            {
                // A failed write must never break gameplay; report and retry on the next change.
                Debug.LogError($"SaveSystem failed to write {SaveFilePath}: {exception.Message}", this);
            }
        }

        private SaveData ReadFile()
        {
            if (!HasSave())
            {
                return null;
            }

            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SaveFilePath));
                if (data == null || data.version != SaveData.CurrentVersion)
                {
                    Debug.LogWarning($"Save file at {SaveFilePath} has an unsupported version; ignoring it.", this);
                    return null;
                }
                return data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"SaveSystem failed to read {SaveFilePath}: {exception.Message}", this);
                return null;
            }
        }

        private SaveData Capture()
        {
            var data = new SaveData
            {
                classKey = player.CurrentClass != null ? player.CurrentClass.ClassNameKey : "",
            };

            if (progression != null)
            {
                data.level = progression.Model.Level;
                data.xpIntoLevel = progression.Model.XpIntoLevel;
                data.skillPoints = progression.Model.SkillPoints;
            }

            if (skillTree != null)
            {
                data.purchasedNodes.AddRange(skillTree.PurchasedNodeIds);
            }

            if (inventory != null)
            {
                foreach (ItemData item in inventory.Items)
                {
                    if (item != null && !string.IsNullOrEmpty(item.ItemId))
                    {
                        data.bagItemIds.Add(item.ItemId);
                    }
                }
            }

            if (equipment != null)
            {
                foreach (EquipmentSlot slot in (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot)))
                {
                    ItemData worn = equipment.Get(slot);
                    if (worn != null && !string.IsNullOrEmpty(worn.ItemId))
                    {
                        data.equipped.Add(new EquippedEntry { slot = (int)slot, itemId = worn.ItemId });
                    }
                }
            }

            if (dungeonProgress != null)
            {
                data.clearedBossIds.AddRange(dungeonProgress.ClearedBossIds);
            }

            data.unlockedWaypointIds.AddRange(WaypointProgress.DiscoveredIds);

            // Persist live HP and potion charges so scene changes don't free-heal the player.
            // A dead player writes the -1 "restore full" sentinel instead of the transient 0:
            // quitting mid-death-countdown then continues at full HP, exactly like the respawn
            // it interrupted (no death penalty in the demo; BUG-009).
            if (health != null)
            {
                data.currentHealth = health.IsDead ? -1f : health.CurrentHealth;
            }
            if (flask != null)
            {
                data.potionCharges = flask.Charges;
            }

            return data;
        }

        // Restore order matters: SetClass resets the skill tree and stats, progression must
        // land before the stat refresh (level bonuses), purchased nodes before any UI reads,
        // and equipment last so its modifiers stack onto the refreshed base stats.
        private void Apply(SaveData data, PlayerClassData classData)
        {
            player.SetClass(classData);

            if (progression != null)
            {
                progression.Model.LoadState(data.level, data.xpIntoLevel, data.skillPoints);
            }
            player.RefreshBaseStats();

            if (skillTree != null && data.purchasedNodes != null)
            {
                skillTree.LoadPurchased(data.purchasedNodes);
            }

            if (inventory != null && data.bagItemIds != null)
            {
                inventory.Model.Clear();
                foreach (string itemId in data.bagItemIds)
                {
                    ItemData item = registry.FindItem(itemId);
                    if (item != null)
                    {
                        inventory.TryAdd(item);
                    }
                    else
                    {
                        Debug.LogWarning($"Save file references unknown item '{itemId}'; dropped from the bag.", this);
                    }
                }
            }

            if (equipment != null && data.equipped != null)
            {
                foreach (EquippedEntry entry in data.equipped)
                {
                    ItemData item = registry.FindItem(entry.itemId);
                    if (item != null)
                    {
                        equipment.Equip(item);
                    }
                    else
                    {
                        Debug.LogWarning($"Save file references unknown equipped item '{entry.itemId}'; slot left empty.", this);
                    }
                }
            }

            if (dungeonProgress != null)
            {
                dungeonProgress.LoadClearedBosses(data.clearedBossIds);
            }

            // Null-tolerant: pre-feature saves restore to the defaults-only waypoint state.
            WaypointProgress.LoadDiscovered(data.unlockedWaypointIds);

            // Restore live HP and potion charges so travelling between scenes preserves them (the town
            // healer is the intended way to recover). Sentinel < 0 means an old/pre-feature save with no
            // stored value: fall back to full, matching the previous continue-at-full behaviour.
            if (health != null)
            {
                if (data.currentHealth > 0f)
                {
                    health.SetCurrentHealth(data.currentHealth);
                }
                else
                {
                    health.HealFull();
                }
            }
            if (flask != null)
            {
                flask.SetCharges(data.potionCharges >= 0 ? data.potionCharges : flask.MaxCharges);
            }
        }
    }
}
