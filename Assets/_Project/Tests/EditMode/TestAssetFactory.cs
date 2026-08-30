using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Runes;
using AshenVeil.Skills;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Builds throwaway ScriptableObject instances for EditMode tests by writing their private
    /// serialized fields via reflection (the runtime API is intentionally read-only).
    /// Every created object is added to the caller's list so TearDown can DestroyImmediate them.
    /// </summary>
    internal static class TestAssetFactory
    {
        public static ItemData CreateItem(List<UnityEngine.Object> created, EquipmentSlot slot, params StatModifier[] modifiers)
        {
            var item = ScriptableObject.CreateInstance<ItemData>();
            SetPrivateField(item, "equipmentSlot", slot);
            SetPrivateField(item, "statModifiers", new List<StatModifier>(modifiers));
            created.Add(item);
            return item;
        }

        public static LootTableData CreateLootTable(List<UnityEngine.Object> created, params LootTableData.Entry[] entries)
        {
            var table = ScriptableObject.CreateInstance<LootTableData>();
            SetPrivateField(table, "entries", new List<LootTableData.Entry>(entries));
            created.Add(table);
            return table;
        }

        public static SkillData CreateSkillData(List<UnityEngine.Object> created, float damage = 10f, float cooldown = 4f)
        {
            var skill = ScriptableObject.CreateInstance<SkillData>();
            SetPrivateField(skill, "damage", damage);
            SetPrivateField(skill, "cooldown", cooldown);
            created.Add(skill);
            return skill;
        }

        public static SkillTreeData.Enhancement CreateEnhancement(string nodeId, SkillEnhancementEffect effect, float percentValue, int cost = 1)
        {
            var enhancement = new SkillTreeData.Enhancement();
            SetPrivateField(enhancement, "nodeId", nodeId);
            SetPrivateField(enhancement, "nameKey", nodeId);
            SetPrivateField(enhancement, "effect", effect);
            SetPrivateField(enhancement, "percentValue", percentValue);
            SetPrivateField(enhancement, "cost", cost);
            return enhancement;
        }

        public static SkillTreeData.SkillNode CreateSkillNode(string nodeId, SkillData skill, int unlockCost,
            bool unlockedByDefault, params SkillTreeData.Enhancement[] enhancements)
        {
            var node = new SkillTreeData.SkillNode();
            SetPrivateField(node, "nodeId", nodeId);
            SetPrivateField(node, "skill", skill);
            SetPrivateField(node, "unlockCost", unlockCost);
            SetPrivateField(node, "unlockedByDefault", unlockedByDefault);
            SetPrivateField(node, "enhancements", new List<SkillTreeData.Enhancement>(enhancements));
            return node;
        }

        public static SkillTreeData CreateSkillTree(List<UnityEngine.Object> created, params SkillTreeData.SkillNode[] nodes)
        {
            var tree = ScriptableObject.CreateInstance<SkillTreeData>();
            SetPrivateField(tree, "nodes", new List<SkillTreeData.SkillNode>(nodes));
            created.Add(tree);
            return tree;
        }

        public static ItemData CreateItemWithRarity(List<UnityEngine.Object> created, EquipmentSlot slot, ItemRarity rarity)
        {
            ItemData item = CreateItem(created, slot);
            SetPrivateField(item, "rarity", rarity);
            return item;
        }

        public static SkillRuneData CreateRune(List<UnityEngine.Object> created, string runeId,
            SkillData compatibleSkill, RuneSlotFamily family, params RuneEffect[] effects)
        {
            var rune = ScriptableObject.CreateInstance<SkillRuneData>();
            rune.Configure(runeId, "rune." + runeId + ".name", "rune." + runeId + ".desc",
                compatibleSkill, family, ItemRarity.Rare, new List<RuneEffect>(effects));
            created.Add(rune);
            return rune;
        }

        public static DropProfileData CreateDropProfile(List<UnityEngine.Object> created,
            float equipmentGate, int common, int magic, int rare, int relic, float runeGate)
        {
            var profile = ScriptableObject.CreateInstance<DropProfileData>();
            profile.Configure(equipmentGate, common, magic, rare, relic, runeGate);
            created.Add(profile);
            return profile;
        }

        public static void DestroyAll(List<UnityEngine.Object> created)
        {
            foreach (UnityEngine.Object obj in created)
            {
                if (obj != null)
                {
                    UnityEngine.Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null)
            {
                throw new InvalidOperationException(
                    $"Field '{fieldName}' not found on {target.GetType().Name}; update TestAssetFactory after renaming serialized fields.");
            }
            field.SetValue(target, value);
        }
    }
}
