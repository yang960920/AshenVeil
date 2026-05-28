using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Weighted loot table referenced by LootDropper. Each Entry pairs an ItemData with an
    /// integer weight; LootRoller picks one entry by weighted random.
    ///
    /// Create instances via:
    ///   Create > AshenVeil > Loot Table
    /// and save them under Assets/_Project/ScriptableObjects/LootTables/.
    /// </summary>
    [CreateAssetMenu(fileName = "LootTable_", menuName = "AshenVeil/Loot Table", order = 2)]
    public class LootTableData : ScriptableObject
    {
        /// <summary>One row in the loot table.</summary>
        [Serializable]
        public struct Entry
        {
            [Tooltip("Item this entry can drop. Null items are skipped at roll time.")]
            [SerializeField] private ItemData item;

            [Tooltip("Relative weight. Larger weight = more likely. Negative values are clamped to 0 by OnValidate.")]
            [SerializeField] private int weight;

            public Entry(ItemData item, int weight)
            {
                this.item = item;
                this.weight = weight;
            }

            public ItemData Item => item;
            public int Weight => weight;
        }

        [Tooltip("Weighted entries. An empty list means no roll will yield anything (LootRoller returns null).")]
        [SerializeField] private List<Entry> entries = new List<Entry>();

        /// <summary>Read-only view of the entries. LootRoller consumes this.</summary>
        public IReadOnlyList<Entry> Entries => entries;

        // Clamps inspector input so invalid weights never reach Play mode.
        private void OnValidate()
        {
            if (entries == null)
            {
                entries = new List<Entry>();
                return;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Weight < 0)
                {
                    entries[i] = new Entry(entries[i].Item, 0);
                }
            }
        }
    }
}
