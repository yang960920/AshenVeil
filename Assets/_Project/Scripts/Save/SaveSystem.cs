using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using AshenVeil.Boss;
using AshenVeil.Capture;
using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.World;

namespace AshenVeil.Save
{
    /// <summary>
    /// Progression save (Docs/12, 2026-06-12): chosen class, level/XP/points, purchased skill
    /// nodes, bag, and worn items as JSON in Application.persistentDataPath. Autosaves
    /// (debounced) on inventory/equipment/skill-tree/progression changes, on the boss kill,
    /// and on quit - but only after a run has started (class picked or save continued), so
    /// the class select screen never overwrites a save by itself.
    ///
    /// Multi-character foundation (owner request 2026-07-29): while ActiveCharacter holds a
    /// valid character id, every read/write targets that character's own file through
    /// CharacterRoster (and the character-index last-played metadata is kept fresh); while
    /// no character is active - the entire current QA flow - the legacy single
    /// ashenveil_save.json path behaves exactly as before. An active id that cannot be
    /// resolved FAILS SAFE: nothing is read or written, so a bad id can never overwrite the
    /// legacy save or another character's file. Writes are atomic with a .bak of the previous
    /// content (AtomicJsonFile) on every path.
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
        private PlayerPassiveTree passiveTree;
        private PlayerRunes playerRunes;
        private PlayerProgression progression;
        private Health health;
        private PotionFlask flask;
        private PlayerAshenImprints imprints;
        private string sessionCharacterId;
        public bool CanSaveCurrentSession => sessionActive
            && (sessionCharacterId ?? "") == (ActiveCharacter.CurrentId ?? "")
            && (imprints == null || imprints.Ready);

        // Autosaving stays off until a run starts, so sitting on the class select screen
        // (or the restore process itself) can never write or clobber a save file.
        private bool sessionActive;
        private bool dirty;
        private bool initialized;
        private float lastWriteTime = float.NegativeInfinity;

        // Lazily created so the legacy-only flow (no active character) never touches the
        // character store at all. Tests inject a temp-rooted roster via reflection.
        private CharacterRoster roster;

        private CharacterRoster Roster
        {
            get
            {
                if (roster == null)
                {
                    roster = CharacterRoster.CreateDefault(registry);
                }
                return roster;
            }
        }

        /// <summary>
        /// The file this session saves to / loads from: the active character's own file, or
        /// the legacy single save while no character is active. Null when an active id cannot
        /// be resolved - callers fail safe (no read, no write) instead of falling back onto
        /// the legacy file or any other character's file.
        /// </summary>
        private string ResolveSaveFilePath()
        {
            if (ActiveCharacter.HasActive)
            {
                string path = Roster.GetCharacterSavePath(ActiveCharacter.CurrentId);
                if (path == null)
                {
                    Debug.LogError($"Active character id '{ActiveCharacter.CurrentId}' cannot be resolved; saving and loading stay disabled to protect the other save files.", this);
                }
                return path;
            }
            return Path.Combine(AIReferenceCaptureSession.PersistentDataPath, FileName);
        }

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
            passiveTree = player.GetComponent<PlayerPassiveTree>();
            playerRunes = player.GetComponent<PlayerRunes>();
            progression = player.GetComponent<PlayerProgression>();
            health = player.GetComponent<Health>();
            flask = player.GetComponent<PotionFlask>();
            imprints = player.GetComponent<PlayerAshenImprints>();
            if (imprints == null) imprints = player.gameObject.AddComponent<PlayerAshenImprints>();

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
            if (passiveTree != null) passiveTree.OnChanged += MarkDirty;
            if (playerRunes != null) playerRunes.OnChanged += MarkDirty;
            if (progression != null) progression.OnChanged += MarkDirty;
            if (health != null) health.OnChanged += MarkDirty;
            if (flask != null) flask.OnChargesChanged += MarkDirty;
            imprints.OnChanged += MarkDirty;
            BossController.OnBossDefeated += MarkDirty;
            // First-clear room bonuses persist exactly like waypoint discoveries.
            FirstClearProgress.OnChanged += MarkDirty;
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
            if (passiveTree != null) passiveTree.OnChanged -= MarkDirty;
            if (playerRunes != null) playerRunes.OnChanged -= MarkDirty;
            if (progression != null) progression.OnChanged -= MarkDirty;
            if (health != null) health.OnChanged -= MarkDirty;
            if (flask != null) flask.OnChargesChanged -= MarkDirty;
            if (imprints != null) imprints.OnChanged -= MarkDirty;
            BossController.OnBossDefeated -= MarkDirty;
            DungeonProgress.OnChanged -= MarkDirty;
            WaypointProgress.OnChanged -= MarkDirty;
            FirstClearProgress.OnChanged -= MarkDirty;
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

        /// <summary>True when this session's save file exists on disk (character or legacy scope).</summary>
        public bool HasSave()
        {
            string path = ResolveSaveFilePath();
            return path != null && File.Exists(path);
        }

        /// <summary>
        /// Starts a fresh run: enables autosaving and immediately writes the current state,
        /// overwriting any previous save. Called by ClassSelectUI after a class is picked.
        /// </summary>
        public void BeginNewRun()
        {
            EnsureInitialized();
            sessionCharacterId = ActiveCharacter.CurrentId ?? "";
            sessionActive = true;
            if (dungeonProgress != null)
            {
                dungeonProgress.ResetAll();
            }
            WaypointProgress.ResetAll(); // a fresh run starts with only the default (town) waypoint
            FirstClearProgress.ResetAll(); // and with no first-clear room bonuses paid
            passiveTree?.ResetAllPassives(); // free full reset: all derived points return
            playerRunes?.ClearAll(); // no runes owned or equipped on a fresh run
            progression?.RestoreExperienceRemainder(0d);
            imprints?.Restore(null, Array.Empty<string>(), registry, this);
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

            sessionActive = false;
            sessionCharacterId = ActiveCharacter.CurrentId ?? "";
            Apply(data, classData);
            sessionActive = true;
            dirty = data.ashenImprints == null || data.ashenImprints.migrationVersion < 1;
            return true;
        }

        /// <summary>Deletes this session's save file (e.g. for QA). No-op when none exists or the path cannot be resolved.</summary>
        public void DeleteSave()
        {
            string path = ResolveSaveFilePath();
            if (path != null && File.Exists(path))
            {
                File.Delete(path);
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
            TrySaveNow();
        }

        public bool TrySaveNow()
        {
            EnsureInitialized();
            if (!CanSaveCurrentSession || player == null)
            {
                return false;
            }

            string path = ResolveSaveFilePath();
            if (path == null)
            {
                return false; // unresolved active character: fail safe, never touch another file
            }

            SaveData data = Capture();
            string activeCharacterId = null;
            if (ActiveCharacter.HasActive)
            {
                // Stamp ownership for index recovery and keep the list metadata fresh.
                activeCharacterId = ActiveCharacter.CurrentId;
                data.characterId = activeCharacterId;
                if (Roster.TryGetEntry(activeCharacterId, out CharacterIndexEntry entry))
                {
                    data.characterName = entry.displayName;
                }
            }

            if (AtomicJsonFile.Write(path, JsonUtility.ToJson(data, prettyPrint: true)))
            {
                // The index must never claim newer progress than the character file actually
                // contains. Update its display metadata only after the authoritative save
                // write succeeds.
                if (activeCharacterId != null)
                {
                    CharacterRosterResult metadataResult = Roster.UpdateLastPlayed(
                        activeCharacterId,
                        data.level,
                        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                    if (metadataResult != CharacterRosterResult.Success)
                    {
                        Debug.LogWarning(
                            $"Character save succeeded, but roster metadata update failed ({metadataResult}). " +
                            "The character file remains authoritative; a later successful save will retry the metadata update.",
                            this);
                    }
                }
                dirty = false;
                lastWriteTime = Time.unscaledTime;
                return true;
            }
            else
            {
                // A failed write must never break gameplay (and the atomic path guarantees the
                // previous good file survives it); report and retry on the next change.
                Debug.LogError($"SaveSystem failed to write {path}.", this);
                return false;
            }
        }

        private SaveData ReadFile()
        {
            string path = ResolveSaveFilePath();
            if (path == null)
            {
                return null; // unresolved active character: fail safe
            }

            // Content-validated fallback: a main file that opens but fails parsing or the
            // version check falls back to the .bak (the previous good write) before giving up.
            string json = AtomicJsonFile.ReadValidatedWithBackupFallback(
                path, candidate => ParseCurrentVersion(candidate) != null, out bool fromBackup);
            if (json == null)
            {
                if (File.Exists(path))
                {
                    Debug.LogWarning($"Save file at {path} is unreadable or has an unsupported version (backup included); ignoring it.", this);
                }
                return null;
            }
            if (fromBackup)
            {
                Debug.LogWarning($"Save file at {path} was unreadable or invalid; continued from its .bak backup copy.", this);
            }
            return ParseCurrentVersion(json);
        }

        private static SaveData ParseCurrentVersion(string json)
        {
            try
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                return data != null && data.version == SaveData.CurrentVersion ? data : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private SaveData Capture()
        {
            var data = new SaveData
            {
                classKey = player.CurrentClass != null ? player.CurrentClass.ClassNameKey : "",
            };
            data.ashenImprints = imprints != null && imprints.Ready ? imprints.Model.Snapshot() : null;
            data.experienceBonusRemainder = progression != null ? progression.ExperienceBonusRemainder : 0d;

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

            if (passiveTree != null)
            {
                data.purchasedPassiveIds.AddRange(passiveTree.PurchasedForSave);
            }

            if (playerRunes != null)
            {
                foreach ((string runeId, int count) in playerRunes.OwnedForSave)
                {
                    data.ownedRunes.Add(new RuneOwnedEntry { runeId = runeId, count = count });
                }
                foreach (RuneLoadoutModel.SlotAssignment slot in playerRunes.EquippedForSave)
                {
                    data.equippedRunes.Add(new RuneSlotEntry
                    {
                        skillSlot = slot.SkillIndex,
                        family = slot.Family,
                        runeId = slot.RuneId
                    });
                }
            }

            data.firstClearRoomIds.AddRange(FirstClearProgress.ClearedIds);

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
            imprints?.Suspend();
            player.SetClass(classData);

            if (progression != null)
            {
                progression.RestoreExperienceRemainder(data.experienceBonusRemainder);
                progression.Model.LoadState(data.level, data.xpIntoLevel, data.skillPoints);
            }

            // Passives and runes restore BEFORE the stat refresh so effective MaxHP (and every
            // other stat) already includes them when currentHealth is clamped further below -
            // the contract order: class -> level -> passives/runes -> stats -> ... -> HP.
            // Unspent passive points are derived as (level - 1) - purchased cost sum, so old
            // saves (no passive fields) and legacy active-node purchases restore safely.
            if (passiveTree != null && data.purchasedPassiveIds != null)
            {
                int restored = passiveTree.LoadPurchased(data.purchasedPassiveIds);
                if (restored < data.purchasedPassiveIds.Count)
                {
                    Debug.LogWarning(
                        $"Save file referenced {data.purchasedPassiveIds.Count - restored} unknown/unreachable passive nodes; " +
                        "they were skipped and their points remain unspent.", this);
                }
            }

            if (playerRunes != null)
            {
                var ownedRunes = new List<(string runeId, int count)>();
                if (data.ownedRunes != null)
                {
                    foreach (RuneOwnedEntry entry in data.ownedRunes)
                    {
                        ownedRunes.Add((entry.runeId, entry.count));
                    }
                }
                var equippedRunes = new List<RuneLoadoutModel.SlotAssignment>();
                if (data.equippedRunes != null)
                {
                    foreach (RuneSlotEntry entry in data.equippedRunes)
                    {
                        equippedRunes.Add(new RuneLoadoutModel.SlotAssignment
                        {
                            SkillIndex = entry.skillSlot,
                            Family = entry.family,
                            RuneId = entry.runeId
                        });
                    }
                }
                playerRunes.LoadFrom(ownedRunes, equippedRunes, data.level, registry.FindRune);
            }

            player.RefreshBaseStats();

            if (skillTree != null && data.purchasedNodes != null)
            {
                skillTree.LoadPurchased(data.purchasedNodes);
            }

            // Clear the previous session before migration reads owned/worn items. Missing
            // optional fields in another character's old save must never inherit this gear.
            inventory?.Model.Clear();
            if (equipment != null)
                foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot))) equipment.Unequip(slot);
            if (inventory != null && data.bagItemIds != null)
            {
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

            // Same tolerance for the first-clear room ledger (absent on old files -> none paid).
            FirstClearProgress.LoadCleared(data.firstClearRoomIds);
            imprints?.Restore(data.ashenImprints, data.clearedBossIds, registry, this);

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
