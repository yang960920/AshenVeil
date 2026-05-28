using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Implements the initial damage formula from Docs/06_COMBAT_SYSTEM.md:
    ///   FinalDamage = Max(1, AttackPower * SkillMultiplier - Defense)
    ///
    /// Static helper so the formula can be unit-tested without instantiating GameObjects.
    /// PlayerAttack is intentionally NOT refactored to call this yet; the current combat
    /// prototype keeps its working "skill.Damage + attackPower" path until the loot/equipment
    /// loop is wired up and defense actually has a source.
    /// </summary>
    public static class DamageCalculator
    {
        /// <summary>Damage floor enforced by the formula so every hit reads as at least 1.</summary>
        public const float MinDamage = 1f;

        /// <summary>Returns Max(MinDamage, attackPower * skillMultiplier - defense).</summary>
        public static float Calculate(float attackPower, float skillMultiplier, float defense)
        {
            float raw = attackPower * skillMultiplier - defense;
            return Mathf.Max(MinDamage, raw);
        }

        /// <summary>Convenience overload that pulls AttackPower and Defense from a CombatStats container.</summary>
        public static float Calculate(CombatStats attacker, float skillMultiplier, CombatStats defender)
        {
            float ap = attacker != null ? attacker.Get(StatType.AttackPower) : 0f;
            float def = defender != null ? defender.Get(StatType.Defense) : 0f;
            return Calculate(ap, skillMultiplier, def);
        }
    }
}
