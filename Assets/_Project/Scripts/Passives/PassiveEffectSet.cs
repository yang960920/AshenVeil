using System;
using System.Collections.Generic;
using AshenVeil.Combat;

namespace AshenVeil.Passives
{
    /// <summary>
    /// The aggregated effects of every owned passive node, applied to CombatStats in the fixed
    /// order contract: flat additions first (only condition-active ones), then every percent
    /// effect summed per stat and applied once. Timed buffs (Blood Roar) layer AFTER this in
    /// PlayerStats. Rebuilt from PassiveTreeModel whenever ownership changes.
    /// Plain C# for EditMode tests.
    /// </summary>
    public sealed class PassiveEffectSet
    {
        private readonly List<PassiveStatModifier> effects;

        /// <summary>True when any effect needs runtime condition tracking.</summary>
        public bool HasConditional { get; }

        public IReadOnlyList<PassiveStatModifier> Effects => effects;

        private PassiveEffectSet(List<PassiveStatModifier> effects)
        {
            this.effects = effects;
            foreach (PassiveStatModifier effect in effects)
            {
                if (effect.IsConditional)
                {
                    HasConditional = true;
                    break;
                }
            }
        }

        /// <summary>Builds a set from raw modifiers (typically PassiveTreeModel.CollectEffects output).</summary>
        public static PassiveEffectSet FromModifiers(IEnumerable<PassiveStatModifier> modifiers)
        {
            var list = new List<PassiveStatModifier>();
            if (modifiers != null)
            {
                list.AddRange(modifiers);
            }
            return new PassiveEffectSet(list);
        }

        /// <summary>An empty set (no owned effects).</summary>
        public static PassiveEffectSet Empty { get; } = new PassiveEffectSet(new List<PassiveStatModifier>());

        /// <summary>
        /// Applies the set to already-built (base + level + equipment flat) stats:
        /// active flat effects first, then the per-stat percent sums.
        /// </summary>
        public void ApplyTo(CombatStats stats, PassiveConditionState state, double now,
            IReadOnlyList<PassiveStatModifier> additional = null)
        {
            int count = effects.Count + (additional?.Count ?? 0);
            if (stats == null || count == 0)
            {
                return;
            }
            state ??= InactiveConditionsFallback;

            Dictionary<StatType, float> percentTotals = null;
            for (int i = 0; i < count; i++)
            {
                PassiveStatModifier effect = i < effects.Count ? effects[i] : additional[i - effects.Count];
                if (!state.IsActive(effect, now))
                {
                    continue;
                }

                if (effect.Operation == PassiveModifierOperation.Flat)
                {
                    stats.Add(effect.StatType, effect.Value);
                }
                else
                {
                    percentTotals ??= new Dictionary<StatType, float>();
                    percentTotals.TryGetValue(effect.StatType, out float total);
                    percentTotals[effect.StatType] = total + effect.Value;
                }
            }

            if (percentTotals == null)
            {
                return;
            }
            foreach (KeyValuePair<StatType, float> kv in percentTotals)
            {
                stats.Set(kv.Key, stats.Get(kv.Key) * (1f + kv.Value / 100f));
            }
        }

        /// <summary>
        /// Bitmask-style signature of which conditional effects are active right now. The owner
        /// (PlayerPassiveTree) rebuilds stats only when this changes, so per-frame checks stay cheap.
        /// </summary>
        public int ComputeConditionSignature(PassiveConditionState state, double now)
        {
            if (state == null || !HasConditional)
            {
                return 0;
            }

            int signature = 0;
            int bit = 0;
            foreach (PassiveStatModifier effect in effects)
            {
                if (!effect.IsConditional)
                {
                    continue;
                }
                if (state.IsActive(effect, now))
                {
                    signature |= 1 << (bit & 31);
                }
                bit++;
            }
            return signature;
        }

        /// <summary>
        /// Earliest future moment an active timed window (OnDamaged/OnKill) will lapse, or
        /// double.PositiveInfinity when none is open. Used to schedule the next recheck.
        /// </summary>
        public double NextConditionExpiry(PassiveConditionState state, double now)
        {
            if (state == null || !HasConditional)
            {
                return double.PositiveInfinity;
            }

            double next = double.PositiveInfinity;
            foreach (PassiveStatModifier effect in effects)
            {
                double expireAt;
                switch (effect.Condition)
                {
                    case PassiveConditionKind.OnDamagedTimed:
                        expireAt = state.LastDamagedTime + effect.ConditionDurationSeconds;
                        break;
                    case PassiveConditionKind.OnKillTimed:
                        expireAt = state.LastKillTime + effect.ConditionDurationSeconds;
                        break;
                    default:
                        continue;
                }
                if (expireAt > now)
                {
                    next = Math.Min(next, expireAt);
                }
            }
            return next;
        }

        // Used when a caller passes no state: conditional effects simply stay inactive.
        private static readonly PassiveConditionState InactiveConditionsFallback = CreateInactiveFallback();

        private static PassiveConditionState CreateInactiveFallback()
        {
            var state = new PassiveConditionState();
            state.SetHealthRatio(1f); // full HP: LowHealth inactive; timers at -infinity: windows closed
            return state;
        }
    }
}
