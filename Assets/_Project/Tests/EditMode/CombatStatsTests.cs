using NUnit.Framework;
using AshenVeil.Combat;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the plain C# stat container used by the effective-stats pipeline.</summary>
    public class CombatStatsTests
    {
        [Test]
        public void Get_UnsetStat_ReturnsZero()
        {
            var stats = new CombatStats();
            Assert.AreEqual(0f, stats.Get(StatType.AttackPower));
        }

        [Test]
        public void SetThenGet_ReturnsValue()
        {
            var stats = new CombatStats();
            stats.Set(StatType.Defense, 7f);
            Assert.AreEqual(7f, stats.Get(StatType.Defense));
        }

        [Test]
        public void Add_AccumulatesAndAllowsNegative()
        {
            var stats = new CombatStats();
            stats.Add(StatType.MoveSpeed, 5f);
            stats.Add(StatType.MoveSpeed, -2f);
            Assert.AreEqual(3f, stats.Get(StatType.MoveSpeed));
        }

        [Test]
        public void Clone_IsIndependentOfOriginal()
        {
            var original = new CombatStats();
            original.Set(StatType.AttackPower, 10f);

            CombatStats clone = original.Clone();
            clone.Set(StatType.AttackPower, 99f);

            Assert.AreEqual(10f, original.Get(StatType.AttackPower));
            Assert.AreEqual(99f, clone.Get(StatType.AttackPower));
        }

        [Test]
        public void ApplyModifier_AddsOnTopOfBase()
        {
            var stats = new CombatStats();
            stats.Set(StatType.AttackPower, 12f);
            stats.ApplyModifier(new StatModifier(StatType.AttackPower, 5f));
            Assert.AreEqual(17f, stats.Get(StatType.AttackPower));
        }

        [Test]
        public void ApplyModifiers_NullSequence_IsNoOp()
        {
            var stats = new CombatStats();
            Assert.DoesNotThrow(() => stats.ApplyModifiers(null));
        }

        [Test]
        public void FromBase_SetsTheThreeClassStats()
        {
            CombatStats stats = CombatStats.FromBase(140f, 5f, 12f);
            Assert.AreEqual(140f, stats.Get(StatType.MaxHP));
            Assert.AreEqual(5f, stats.Get(StatType.MoveSpeed));
            Assert.AreEqual(12f, stats.Get(StatType.AttackPower));
        }
    }
}
