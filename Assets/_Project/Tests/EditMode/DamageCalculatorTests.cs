using NUnit.Framework;
using AshenVeil.Combat;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the Docs/06 damage formula: FinalDamage = Max(1, AttackPower * SkillMultiplier - Defense).</summary>
    public class DamageCalculatorTests
    {
        [Test]
        public void Calculate_NoDefense_ReturnsAttackTimesMultiplier()
        {
            Assert.AreEqual(10f, DamageCalculator.Calculate(10f, 1f, 0f));
            Assert.AreEqual(30f, DamageCalculator.Calculate(10f, 3f, 0f));
        }

        [Test]
        public void Calculate_DefenseSubtractsAfterMultiplier()
        {
            Assert.AreEqual(15f, DamageCalculator.Calculate(10f, 2f, 5f));
        }

        [Test]
        public void Calculate_FloorsAtMinDamage()
        {
            Assert.AreEqual(DamageCalculator.MinDamage, DamageCalculator.Calculate(5f, 1f, 50f));
            Assert.AreEqual(DamageCalculator.MinDamage, DamageCalculator.Calculate(0f, 0f, 0f));
        }

        [Test]
        public void Calculate_StatsOverload_ReadsAttackPowerAndDefense()
        {
            var attacker = new CombatStats();
            attacker.Set(StatType.AttackPower, 12f);
            var defender = new CombatStats();
            defender.Set(StatType.Defense, 2f);

            Assert.AreEqual(10f, DamageCalculator.Calculate(attacker, 1f, defender));
        }

        [Test]
        public void Calculate_StatsOverload_NullContainersAreSafe()
        {
            // Null attacker -> 0 attack power; null defender -> 0 defense; floor keeps the result at 1.
            Assert.AreEqual(DamageCalculator.MinDamage, DamageCalculator.Calculate(null, 1f, null));
        }
    }
}
