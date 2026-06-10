using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.Loot;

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
