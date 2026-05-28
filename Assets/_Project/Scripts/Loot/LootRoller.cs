using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Stateless helper that rolls a single ItemData out of a <see cref="LootTableData"/>.
    /// Null/empty/zero-weight safe: returns null instead of throwing.
    /// Random source is UnityEngine.Random so tests can seed it via Random.InitState.
    /// </summary>
    public static class LootRoller
    {
        /// <summary>
        /// Returns one ItemData chosen by weighted random, or null when the table is null/empty,
        /// every entry has a null item, or every entry has a non-positive weight.
        /// </summary>
        public static ItemData RollOne(LootTableData table)
        {
            if (table == null)
            {
                return null;
            }

            var entries = table.Entries;
            if (entries == null || entries.Count == 0)
            {
                return null;
            }

            int totalWeight = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Item == null || entries[i].Weight <= 0)
                {
                    continue;
                }
                totalWeight += entries[i].Weight;
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            // Random.Range(int, int) is upper-exclusive, so [0, totalWeight) is the correct uniform pick.
            int pick = Random.Range(0, totalWeight);
            int running = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Item == null || entries[i].Weight <= 0)
                {
                    continue;
                }
                running += entries[i].Weight;
                if (pick < running)
                {
                    return entries[i].Item;
                }
            }

            return null; // Unreachable in normal flow; defensive.
        }
    }
}
