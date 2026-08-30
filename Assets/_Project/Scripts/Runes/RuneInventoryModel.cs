using System;
using System.Collections.Generic;

namespace AshenVeil.Runes
{
    /// <summary>
    /// Owned runes as runeId -> count. Runes never occupy the equipment bag (they live in their
    /// own panel per the plan); equipping does NOT consume a copy - the count is total ownership
    /// and RuneLoadoutModel only requires count >= 1 plus the no-duplicate-equip rule.
    /// Plain C# (no UnityEngine) so EditMode tests and save restore cover it directly.
    /// </summary>
    public class RuneInventoryModel
    {
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();

        /// <summary>Raised after Add/TryRemove changes (not on restore/clear).</summary>
        public event Action OnChanged;

        /// <summary>Owned copies of the rune (0 when unknown).</summary>
        public int GetCount(string runeId)
        {
            return !string.IsNullOrEmpty(runeId) && counts.TryGetValue(runeId, out int count) ? count : 0;
        }

        /// <summary>Total copies across every rune.</summary>
        public int TotalCount
        {
            get
            {
                int total = 0;
                foreach (KeyValuePair<string, int> kv in counts)
                {
                    total += kv.Value;
                }
                return total;
            }
        }

        /// <summary>Number of distinct rune ids owned.</summary>
        public int DistinctCount => counts.Count;

        /// <summary>Adds copies. Null/empty ids and non-positive counts are safe no-ops.</summary>
        public void Add(string runeId, int count = 1)
        {
            if (string.IsNullOrEmpty(runeId) || count <= 0)
            {
                return;
            }
            counts.TryGetValue(runeId, out int existing);
            counts[runeId] = existing + count;
            OnChanged?.Invoke();
        }

        /// <summary>Removes copies. Returns false (removing nothing) when not enough are owned.</summary>
        public bool TryRemove(string runeId, int count = 1)
        {
            if (string.IsNullOrEmpty(runeId) || count <= 0
                || !counts.TryGetValue(runeId, out int existing) || existing < count)
            {
                return false;
            }

            int remaining = existing - count;
            if (remaining <= 0)
            {
                counts.Remove(runeId);
            }
            else
            {
                counts[runeId] = remaining;
            }
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Owned entries sorted by rune id for stable save files.</summary>
        public List<(string runeId, int count)> SortedEntries()
        {
            var entries = new List<(string runeId, int count)>(counts.Count);
            foreach (KeyValuePair<string, int> kv in counts)
            {
                entries.Add((kv.Key, kv.Value));
            }
            entries.Sort((a, b) => string.CompareOrdinal(a.runeId, b.runeId));
            return entries;
        }

        /// <summary>
        /// Replaces the whole inventory from save data. Null lists, null/empty ids and
        /// non-positive counts are tolerated silently (skipped). Duplicated ids merge.
        /// Deliberately does NOT raise OnChanged: a restore is not a progress change.
        /// </summary>
        public void LoadEntries(IEnumerable<(string runeId, int count)> entries)
        {
            counts.Clear();
            if (entries == null)
            {
                return;
            }
            foreach ((string runeId, int count) in entries)
            {
                if (string.IsNullOrEmpty(runeId) || count <= 0)
                {
                    continue;
                }
                counts.TryGetValue(runeId, out int existing);
                counts[runeId] = existing + count;
            }
        }

        /// <summary>Back to empty (new-run reset). No OnChanged (callers rebuild explicitly).</summary>
        public void Clear()
        {
            counts.Clear();
        }
    }
}
