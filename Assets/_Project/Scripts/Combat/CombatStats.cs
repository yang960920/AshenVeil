using System.Collections.Generic;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Plain C# container for combat stat values keyed by StatType.
    /// Used as the data flow between PlayerClassData base values, equipped item modifiers,
    /// and any future consumer that needs effective stats (damage formula, HUD, save data).
    ///
    /// Intentionally NOT a MonoBehaviour or ScriptableObject so the aggregation logic stays
    /// trivially constructible from EditMode tests and from runtime code alike.
    /// </summary>
    public class CombatStats
    {
        private readonly Dictionary<StatType, float> values;

        public CombatStats()
        {
            values = new Dictionary<StatType, float>();
        }

        public CombatStats(IReadOnlyDictionary<StatType, float> initial)
        {
            int capacity = initial != null ? initial.Count : 0;
            values = new Dictionary<StatType, float>(capacity);
            if (initial == null)
            {
                return;
            }

            foreach (var kv in initial)
            {
                values[kv.Key] = kv.Value;
            }
        }

        /// <summary>Returns the stat value, or 0 when no value has ever been assigned.</summary>
        public float Get(StatType stat)
        {
            return values.TryGetValue(stat, out float v) ? v : 0f;
        }

        /// <summary>Overwrites the stat value.</summary>
        public void Set(StatType stat, float value)
        {
            values[stat] = value;
        }

        /// <summary>Adds <paramref name="delta"/> to the current stat value (delta may be negative).</summary>
        public void Add(StatType stat, float delta)
        {
            values[stat] = Get(stat) + delta;
        }

        /// <summary>Returns a deep copy so callers can mutate effective stats without touching the base.</summary>
        public CombatStats Clone()
        {
            return new CombatStats(values);
        }

        /// <summary>Applies a single additive modifier.</summary>
        public void ApplyModifier(StatModifier modifier)
        {
            Add(modifier.StatType, modifier.Value);
        }

        /// <summary>Applies every modifier in the sequence. Null input is treated as empty.</summary>
        public void ApplyModifiers(IEnumerable<StatModifier> modifiers)
        {
            if (modifiers == null)
            {
                return;
            }

            foreach (var m in modifiers)
            {
                ApplyModifier(m);
            }
        }

        /// <summary>
        /// Helper constructor that builds the base stats from the three numeric fields
        /// currently exposed by PlayerClassData (MaxHealth, MoveSpeed, AttackPower).
        /// Kept here rather than in PlayerClassData to avoid a Combat -> Player namespace dependency.
        /// </summary>
        public static CombatStats FromBase(float maxHealth, float moveSpeed, float attackPower)
        {
            var s = new CombatStats();
            s.Set(StatType.MaxHP, maxHealth);
            s.Set(StatType.MoveSpeed, moveSpeed);
            s.Set(StatType.AttackPower, attackPower);
            return s;
        }
    }
}
