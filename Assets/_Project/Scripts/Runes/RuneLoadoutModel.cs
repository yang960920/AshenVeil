using System;
using System.Collections.Generic;
using AshenVeil.Skills;

namespace AshenVeil.Runes
{
    /// <summary>Why an equip attempt was refused (Success = it was not).</summary>
    public enum RuneEquipResult
    {
        Success = 0,
        InvalidRune = 1,
        InvalidSlot = 2,
        SlotLocked = 3,
        FamilyMismatch = 4,
        SkillMismatch = 5,
        NotOwned = 6,
        AlreadyEquipped = 7
    }

    /// <summary>
    /// The 3x3 rune loadout: three skill rows (Q/E/R = indices 0/1/2) x three family slots
    /// (Transform / Operation / Amplify). Rules per the plan: family slots unlock at levels
    /// 1/18/35, a rune fits only its own skill AND family, the same rune id can never be
    /// equipped twice, and unequipping/level-locking leaves runes safely in the inventory
    /// (ownership counts are never consumed by equipping).
    /// Plain C# so EditMode tests and save restore cover it directly.
    /// </summary>
    public class RuneLoadoutModel
    {
        public const int SkillSlotCount = 3;
        public const int FamilyCount = 3;

        private static readonly int[] FamilyUnlockLevels = { 1, 18, 35 };

        private readonly SkillData[] skills = new SkillData[SkillSlotCount];
        private readonly SkillRuneData[,] equipped = new SkillRuneData[SkillSlotCount, FamilyCount];

        /// <summary>Raised after any equip/unequip change (not on Initialize/restore).</summary>
        public event Action OnChanged;

        /// <summary>One saved slot assignment (skill row x family -> rune id).</summary>
        [Serializable]
        public struct SlotAssignment
        {
            public int SkillIndex;
            public int Family;
            public string RuneId;
        }

        /// <summary>Level at which the family's slot activates: Transform 1, Operation 18, Amplify 35.</summary>
        public static int GetUnlockLevel(RuneSlotFamily family)
        {
            int index = (int)family;
            return index >= 0 && index < FamilyUnlockLevels.Length ? FamilyUnlockLevels[index] : int.MaxValue;
        }

        public static bool IsSlotUnlocked(RuneSlotFamily family, int level)
        {
            return level >= GetUnlockLevel(family);
        }

        /// <summary>
        /// Binds the skill rows (Q/E/R order; entries may be null while a class lacks a skill)
        /// and clears every equipped slot. Called by PlayerRunes on class application.
        /// </summary>
        public void Initialize(IReadOnlyList<SkillData> skillsInSlotOrder)
        {
            for (int i = 0; i < SkillSlotCount; i++)
            {
                skills[i] = skillsInSlotOrder != null && i < skillsInSlotOrder.Count ? skillsInSlotOrder[i] : null;
                for (int f = 0; f < FamilyCount; f++)
                {
                    equipped[i, f] = null;
                }
            }
        }

        /// <summary>The skill bound to the row, or null.</summary>
        public SkillData GetSkillAt(int skillIndex)
        {
            return skillIndex >= 0 && skillIndex < SkillSlotCount ? skills[skillIndex] : null;
        }

        /// <summary>The rune in the slot, or null.</summary>
        public SkillRuneData GetEquipped(int skillIndex, RuneSlotFamily family)
        {
            int f = (int)family;
            return skillIndex >= 0 && skillIndex < SkillSlotCount && f >= 0 && f < FamilyCount
                ? equipped[skillIndex, f]
                : null;
        }

        /// <summary>True when the rune id sits in any of the nine slots.</summary>
        public bool IsRuneEquippedAnywhere(string runeId)
        {
            if (string.IsNullOrEmpty(runeId))
            {
                return false;
            }
            for (int i = 0; i < SkillSlotCount; i++)
            {
                for (int f = 0; f < FamilyCount; f++)
                {
                    if (equipped[i, f] != null && equipped[i, f].RuneId == runeId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Number of occupied slots (max 9).</summary>
        public int EquippedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < SkillSlotCount; i++)
                {
                    for (int f = 0; f < FamilyCount; f++)
                    {
                        if (equipped[i, f] != null)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }

        /// <summary>
        /// Full rules check + equip. Replacing an occupied slot is allowed (the old rune simply
        /// stays in the inventory - ownership was never consumed).
        /// </summary>
        public RuneEquipResult TryEquip(int skillIndex, RuneSlotFamily family, SkillRuneData rune,
            int level, RuneInventoryModel inventory)
        {
            if (rune == null || string.IsNullOrEmpty(rune.RuneId))
            {
                return RuneEquipResult.InvalidRune;
            }
            int f = (int)family;
            if (skillIndex < 0 || skillIndex >= SkillSlotCount || f < 0 || f >= FamilyCount)
            {
                return RuneEquipResult.InvalidSlot;
            }
            if (!IsSlotUnlocked(family, level))
            {
                return RuneEquipResult.SlotLocked;
            }
            if (rune.Family != family)
            {
                return RuneEquipResult.FamilyMismatch;
            }
            if (skills[skillIndex] == null || rune.CompatibleSkill != skills[skillIndex])
            {
                return RuneEquipResult.SkillMismatch;
            }
            if (inventory == null || inventory.GetCount(rune.RuneId) < 1)
            {
                return RuneEquipResult.NotOwned;
            }
            if (IsRuneEquippedAnywhere(rune.RuneId))
            {
                return RuneEquipResult.AlreadyEquipped;
            }

            equipped[skillIndex, f] = rune;
            OnChanged?.Invoke();
            return RuneEquipResult.Success;
        }

        /// <summary>Empties the slot. Returns false when it was already empty or invalid.</summary>
        public bool TryUnequip(int skillIndex, RuneSlotFamily family)
        {
            int f = (int)family;
            if (skillIndex < 0 || skillIndex >= SkillSlotCount || f < 0 || f >= FamilyCount
                || equipped[skillIndex, f] == null)
            {
                return false;
            }

            equipped[skillIndex, f] = null;
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Appends the row's equipped runes into the buffer (cleared first). For the resolver.</summary>
        public void CollectForSkillIndex(int skillIndex, List<SkillRuneData> buffer)
        {
            if (buffer == null)
            {
                return;
            }
            buffer.Clear();
            if (skillIndex < 0 || skillIndex >= SkillSlotCount)
            {
                return;
            }
            for (int f = 0; f < FamilyCount; f++)
            {
                if (equipped[skillIndex, f] != null)
                {
                    buffer.Add(equipped[skillIndex, f]);
                }
            }
        }

        /// <summary>Occupied slots in stable (skill, family) order for save capture.</summary>
        public List<SlotAssignment> EntriesForSave
        {
            get
            {
                var entries = new List<SlotAssignment>();
                for (int i = 0; i < SkillSlotCount; i++)
                {
                    for (int f = 0; f < FamilyCount; f++)
                    {
                        if (equipped[i, f] != null)
                        {
                            entries.Add(new SlotAssignment { SkillIndex = i, Family = f, RuneId = equipped[i, f].RuneId });
                        }
                    }
                }
                return entries;
            }
        }

        /// <summary>
        /// Restores equipped slots from save data through the SAME rules as a live equip, so a
        /// changed unlock level, deleted rune id, duplicate, or mismatch entry is skipped
        /// silently instead of throwing - the rune stays available in the inventory.
        /// Returns how many were re-equipped (caller compares to the entry count to warn).
        /// </summary>
        public int LoadEquipped(IEnumerable<SlotAssignment> entries, int level,
            Func<string, SkillRuneData> resolveRune, RuneInventoryModel inventory)
        {
            if (entries == null || resolveRune == null)
            {
                return 0;
            }

            int equippedCount = 0;
            foreach (SlotAssignment entry in entries)
            {
                if (entry.Family < 0 || entry.Family >= FamilyCount)
                {
                    continue;
                }
                SkillRuneData rune = resolveRune(entry.RuneId);
                if (rune == null)
                {
                    continue;
                }
                if (TryEquip(entry.SkillIndex, (RuneSlotFamily)entry.Family, rune, level, inventory)
                    == RuneEquipResult.Success)
                {
                    equippedCount++;
                }
            }
            return equippedCount;
        }

        /// <summary>Empties every slot (new-run reset). No OnChanged (callers rebuild explicitly).</summary>
        public void ClearAll()
        {
            for (int i = 0; i < SkillSlotCount; i++)
            {
                for (int f = 0; f < FamilyCount; f++)
                {
                    equipped[i, f] = null;
                }
            }
        }
    }
}
