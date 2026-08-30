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

        /// <summary>Critical hits deal 150% before the CriticalDamage stat adds more (+30 = 180%).</summary>
        public const float BaseCriticalMultiplier = 1.5f;

        /// <summary>
        /// True when the 0..1 roll lands inside the CriticalChance percent (clamped 0..100).
        /// The roll is injected so EditMode tests stay deterministic; runtime passes Random.value.
        /// </summary>
        public static bool RollCritical(float critChancePercent, float roll01)
        {
            return roll01 < Mathf.Clamp(critChancePercent, 0f, 100f) / 100f;
        }

        /// <summary>Applies the critical multiplier: damage * (1.5 + CriticalDamage% / 100).</summary>
        public static float ApplyCritical(float damage, float criticalDamageBonusPercent)
        {
            return damage * (BaseCriticalMultiplier + Mathf.Max(0f, criticalDamageBonusPercent) / 100f);
        }

        /// <summary>Heal returned by the LifeSteal stat for the damage actually dealt (percent, clamped 0..100).</summary>
        public static float LifeStealHeal(float damageDealt, float lifeStealPercent)
        {
            return Mathf.Max(0f, damageDealt) * Mathf.Clamp(lifeStealPercent, 0f, 100f) / 100f;
        }
    }
}
