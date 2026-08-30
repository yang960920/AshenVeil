using System;
using System.Collections.Generic;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Source-keyed timed stat buffs (the "timed buffs by source" layer of the stat order
    /// contract): re-applying a buff from the same source REFRESHES its remaining time instead
    /// of stacking a second copy - Blood Roar recast must never double its bonus. Clock is
    /// injected so EditMode tests can drive expiry deterministically; PlayerStats passes
    /// Time.time. Plain C# (no UnityEngine) - PlayerStats owns the instance.
    /// </summary>
    public class TimedModifierSet
    {
        private struct Entry
        {
            public StatModifier Modifier;
            public double ExpireAt;
            public bool IsPercent;
        }

        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();

        /// <summary>Number of live buffs (expired ones count until RemoveExpired runs).</summary>
        public int Count => entries.Count;

        /// <summary>
        /// Adds or refreshes the buff for <paramref name="sourceId"/>. Same source overwrites the
        /// previous modifier and expiry (refresh, never stack). Non-positive durations and
        /// null/empty sources are ignored.
        /// </summary>
        public void SetBuff(string sourceId, StatModifier modifier, float duration, double now)
        {
            if (string.IsNullOrEmpty(sourceId) || duration <= 0f)
            {
                return;
            }

            entries[sourceId] = new Entry
            {
                Modifier = modifier,
                ExpireAt = now + duration,
                IsPercent = false
            };
        }

        /// <summary>
        /// Adds or refreshes a percent modifier. Value is percent points (+10 = +10% of the
        /// pre-timed-buff stat). Kept separate from SetBuff because MoveSpeed is stored as world
        /// units while the Blood Roar rune describes a percentage.
        /// </summary>
        public void SetPercentBuff(string sourceId, StatType statType, float percentPoints,
            float duration, double now)
        {
            if (string.IsNullOrEmpty(sourceId) || duration <= 0f)
            {
                return;
            }

            entries[sourceId] = new Entry
            {
                Modifier = new StatModifier(statType, percentPoints),
                ExpireAt = now + duration,
                IsPercent = true
            };
        }

        /// <summary>Removes the buff for the source, if present. Returns true when removed.</summary>
        public bool Remove(string sourceId)
        {
            return !string.IsNullOrEmpty(sourceId) && entries.Remove(sourceId);
        }

        /// <summary>True while the source's buff exists and has not expired at <paramref name="now"/>.</summary>
        public bool IsActive(string sourceId, double now)
        {
            return !string.IsNullOrEmpty(sourceId)
                && entries.TryGetValue(sourceId, out Entry entry)
                && now < entry.ExpireAt;
        }

        /// <summary>Drops every expired buff. Returns true when anything was removed (caller rebuilds).</summary>
        public bool RemoveExpired(double now)
        {
            List<string> expired = null;
            foreach (KeyValuePair<string, Entry> kv in entries)
            {
                if (now >= kv.Value.ExpireAt)
                {
                    (expired ??= new List<string>()).Add(kv.Key);
                }
            }

            if (expired == null)
            {
                return false;
            }

            foreach (string key in expired)
            {
                entries.Remove(key);
            }
            return true;
        }

        /// <summary>Applies every non-expired buff to the stats (flat additive layer).</summary>
        public void ApplyTo(CombatStats stats, double now)
        {
            if (stats == null)
            {
                return;
            }

            // Capture each stat before the timed layer. Percent buffs are based on this stable
            // value, so refreshing a buff can never compound from its previous application.
            var percentSums = new Dictionary<StatType, float>();
            var percentBases = new Dictionary<StatType, float>();
            foreach (KeyValuePair<string, Entry> kv in entries)
            {
                if (now < kv.Value.ExpireAt && kv.Value.IsPercent)
                {
                    StatType stat = kv.Value.Modifier.StatType;
                    percentSums.TryGetValue(stat, out float sum);
                    percentSums[stat] = sum + kv.Value.Modifier.Value;
                    if (!percentBases.ContainsKey(stat))
                    {
                        percentBases[stat] = stats.Get(stat);
                    }
                }
            }

            foreach (KeyValuePair<string, Entry> kv in entries)
            {
                if (now < kv.Value.ExpireAt && !kv.Value.IsPercent)
                {
                    stats.ApplyModifier(kv.Value.Modifier);
                }
            }

            foreach (KeyValuePair<StatType, float> kv in percentSums)
            {
                stats.Add(kv.Key, percentBases[kv.Key] * kv.Value / 100f);
            }
        }

        /// <summary>Earliest expiry among live buffs, or double.PositiveInfinity when empty.</summary>
        public double NextExpiry
        {
            get
            {
                double next = double.PositiveInfinity;
                foreach (KeyValuePair<string, Entry> kv in entries)
                {
                    next = Math.Min(next, kv.Value.ExpireAt);
                }
                return next;
            }
        }

        /// <summary>Removes every buff (death/reset paths).</summary>
        public void Clear()
        {
            entries.Clear();
        }
    }
}
