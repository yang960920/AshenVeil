using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.Skills;

namespace AshenVeil.Player
{
    /// <summary>
    /// The player's rune ownership and 3x3 loadout (RuneInventoryModel + RuneLoadoutModel),
    /// with level-gated equip rules driven by PlayerProgression. Runes live outside the item
    /// bag; SaveSystem captures/restores both models through the additive save fields.
    /// Attach to: Player.prefab (alongside PlayerController, PlayerProgression).
    /// Initialized by PlayerController.ApplyClassData with the Q/E/R skills in slot order.
    /// </summary>
    public class PlayerRunes : MonoBehaviour
    {
        private readonly RuneInventoryModel inventory = new RuneInventoryModel();
        private readonly RuneLoadoutModel loadout = new RuneLoadoutModel();
        private readonly List<SkillRuneData> resolveBuffer = new List<SkillRuneData>();
        private PlayerProgression progression;

        /// <summary>Raised after any ownership or loadout change. SaveSystem autosaves off this.</summary>
        public event Action OnChanged;
        public event Action<SkillRuneData> OnRuneAcquired;

        public RuneInventoryModel Inventory => inventory;
        public RuneLoadoutModel Loadout => loadout;

        private void Awake()
        {
            progression = GetComponent<PlayerProgression>();
            inventory.OnChanged += RaiseChanged;
            loadout.OnChanged += RaiseChanged;
        }

        private void OnDestroy()
        {
            inventory.OnChanged -= RaiseChanged;
            loadout.OnChanged -= RaiseChanged;
        }

        private void RaiseChanged()
        {
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Binds the Q/E/R skills (slot order) and clears the loadout. Called by
        /// PlayerController.ApplyClassData; the inventory is kept (a continue restores over it,
        /// a new run clears it via ClearAll from SaveSystem.BeginNewRun).
        /// </summary>
        public void Initialize(IReadOnlyList<SkillData> skillsInSlotOrder)
        {
            loadout.Initialize(skillsInSlotOrder);
            OnChanged?.Invoke();
        }

        /// <summary>Adds owned copies of a rune (drop pickup path, stage 4).</summary>
        public void AddRune(SkillRuneData rune, int count = 1)
        {
            if (rune != null && !string.IsNullOrWhiteSpace(rune.RuneId) && count > 0)
            {
                inventory.Add(rune.RuneId, count);
                OnRuneAcquired?.Invoke(rune);
            }
        }

        /// <summary>Equips through the full rules at the CURRENT level.</summary>
        public RuneEquipResult TryEquip(int skillIndex, RuneSlotFamily family, SkillRuneData rune)
        {
            int level = progression != null ? progression.Level : 1;
            return loadout.TryEquip(skillIndex, family, rune, level, inventory);
        }

        /// <summary>Empties the slot; the rune stays owned in the inventory.</summary>
        public bool TryUnequip(int skillIndex, RuneSlotFamily family)
        {
            return loadout.TryUnequip(skillIndex, family);
        }

        /// <summary>Applies the row's equipped runes on top of the tree-resolved skill values.</summary>
        public RuneResolvedSkill ResolveForSlot(int skillIndex, ResolvedSkill treeResolved)
        {
            loadout.CollectForSkillIndex(skillIndex, resolveBuffer);
            return RuneEffectResolver.Resolve(treeResolved, resolveBuffer);
        }

        /// <summary>Owned entries (sorted) for save capture.</summary>
        public List<(string runeId, int count)> OwnedForSave => inventory.SortedEntries();

        /// <summary>Occupied loadout slots for save capture.</summary>
        public List<RuneLoadoutModel.SlotAssignment> EquippedForSave => loadout.EntriesForSave;

        /// <summary>
        /// Restores both models from save data. Unknown rune ids and slots locked at the
        /// restored level are skipped with a warning - the rune stays in the inventory, and
        /// nothing throws (plan contract for removed/renamed runes and level downgrades).
        /// </summary>
        public void LoadFrom(IEnumerable<(string runeId, int count)> ownedEntries,
            List<RuneLoadoutModel.SlotAssignment> equippedEntries, int level,
            Func<string, SkillRuneData> resolveRune)
        {
            inventory.LoadEntries(ownedEntries);
            int requested = equippedEntries != null ? equippedEntries.Count : 0;
            int applied = loadout.LoadEquipped(equippedEntries, level, resolveRune, inventory);
            if (applied < requested)
            {
                Debug.LogWarning(
                    $"PlayerRunes restored {applied}/{requested} equipped runes; the rest were unknown, " +
                    "locked at this level, or incompatible and stay in the rune inventory.", this);
            }
            OnChanged?.Invoke();
        }

        /// <summary>Back to empty (new-run reset). Called by SaveSystem.BeginNewRun.</summary>
        public void ClearAll()
        {
            inventory.Clear();
            loadout.ClearAll();
            OnChanged?.Invoke();
        }
    }
}
