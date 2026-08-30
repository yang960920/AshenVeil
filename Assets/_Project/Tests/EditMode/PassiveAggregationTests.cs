using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.Combat;
using AshenVeil.Passives;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// The stat order contract and its plumbing, all with injected clocks so EditMode stays
    /// deterministic: passive flats before summed percents, conditional activation
    /// (low-health / on-damaged / on-kill windows), recompute-from-base with zero accumulation,
    /// and the source-keyed timed buff set (same source refreshes - Blood Roar never stacks).
    /// </summary>
    public class PassiveAggregationTests
    {
        private static PassiveStatModifier Flat(StatType stat, float value)
        {
            return new PassiveStatModifier(stat, PassiveModifierOperation.Flat, value);
        }

        private static PassiveStatModifier Percent(StatType stat, float value)
        {
            return new PassiveStatModifier(stat, PassiveModifierOperation.PercentAdd, value);
        }

        private static CombatStats BaseAttack100()
        {
            var stats = new CombatStats();
            stats.Set(StatType.AttackPower, 100f);
            return stats;
        }

        [Test]
        public void ApplyTo_AddsFlats_BeforePercent()
        {
            var set = PassiveEffectSet.FromModifiers(new[]
            {
                Flat(StatType.AttackPower, 20f),
                Percent(StatType.AttackPower, 10f),
            });
            CombatStats stats = BaseAttack100();

            set.ApplyTo(stats, new PassiveConditionState(), now: 0.0);

            Assert.AreEqual((100f + 20f) * 1.1f, stats.Get(StatType.AttackPower), 0.001f,
                "Order contract: flat first, then percent on top of (base + flat).");
        }

        [Test]
        public void ApplyTo_SumsPercents_InsteadOfCompounding()
        {
            var set = PassiveEffectSet.FromModifiers(new[]
            {
                Percent(StatType.AttackPower, 10f),
                Percent(StatType.AttackPower, 20f),
            });
            CombatStats stats = BaseAttack100();

            set.ApplyTo(stats, new PassiveConditionState(), now: 0.0);

            Assert.AreEqual(130f, stats.Get(StatType.AttackPower), 0.001f,
                "+10% and +20% must read as +30%, not x1.1 x1.2.");
        }

        [Test]
        public void ApplyTo_NegativePercent_IsAKeystoneDownside()
        {
            var set = PassiveEffectSet.FromModifiers(new[] { Percent(StatType.MaxHP, -10f) });
            var stats = new CombatStats();
            stats.Set(StatType.MaxHP, 200f);

            set.ApplyTo(stats, new PassiveConditionState(), now: 0.0);

            Assert.AreEqual(180f, stats.Get(StatType.MaxHP), 0.001f);
        }

        [Test]
        public void ApplyTo_RepeatedFromFreshBase_NeverAccumulates()
        {
            var set = PassiveEffectSet.FromModifiers(new[]
            {
                Flat(StatType.Defense, 4f),
                Percent(StatType.AttackPower, 15f),
            });

            float first = 0f;
            for (int i = 0; i < 100; i++)
            {
                CombatStats stats = BaseAttack100();
                set.ApplyTo(stats, new PassiveConditionState(), now: i);
                if (i == 0)
                {
                    first = stats.Get(StatType.AttackPower);
                }
                Assert.AreEqual(first, stats.Get(StatType.AttackPower), 0.0001f,
                    "Rebuild-from-base is what forbids accumulation across 100 cycles.");
                Assert.AreEqual(4f, stats.Get(StatType.Defense), 0.0001f);
            }
        }

        [Test]
        public void LowHealthCondition_TogglesWithRatio()
        {
            var effect = new PassiveStatModifier(StatType.AttackPower, PassiveModifierOperation.PercentAdd, 20f,
                PassiveConditionKind.LowHealth, conditionThresholdPercent: 35f, conditionDurationSeconds: 0f);
            var set = PassiveEffectSet.FromModifiers(new[] { effect });
            var state = new PassiveConditionState();

            state.SetHealthRatio(0.5f);
            CombatStats healthy = BaseAttack100();
            set.ApplyTo(healthy, state, 0.0);
            Assert.AreEqual(100f, healthy.Get(StatType.AttackPower), 0.001f, "Above 35% HP: inactive.");

            state.SetHealthRatio(0.3f);
            CombatStats wounded = BaseAttack100();
            set.ApplyTo(wounded, state, 0.0);
            Assert.AreEqual(120f, wounded.Get(StatType.AttackPower), 0.001f, "At/below 35% HP: active.");
        }

        [Test]
        public void OnDamagedWindow_OpensAndLapses()
        {
            var effect = new PassiveStatModifier(StatType.Defense, PassiveModifierOperation.Flat, 8f,
                PassiveConditionKind.OnDamagedTimed, 0f, conditionDurationSeconds: 3f);
            var set = PassiveEffectSet.FromModifiers(new[] { effect });
            var state = new PassiveConditionState();

            state.NotifyDamaged(now: 10.0);

            CombatStats inside = new CombatStats();
            set.ApplyTo(inside, state, now: 12.0);
            Assert.AreEqual(8f, inside.Get(StatType.Defense), 0.001f, "2s after the hit: active.");

            CombatStats outside = new CombatStats();
            set.ApplyTo(outside, state, now: 13.5);
            Assert.AreEqual(0f, outside.Get(StatType.Defense), 0.001f, "3.5s after the hit: lapsed.");
        }

        [Test]
        public void OnKillWindow_OpensAndLapses()
        {
            var effect = new PassiveStatModifier(StatType.MoveSpeed, PassiveModifierOperation.PercentAdd, 10f,
                PassiveConditionKind.OnKillTimed, 0f, conditionDurationSeconds: 2f);
            var set = PassiveEffectSet.FromModifiers(new[] { effect });
            var state = new PassiveConditionState();
            state.NotifyKill(now: 100.0);

            var inside = new CombatStats();
            inside.Set(StatType.MoveSpeed, 5f);
            set.ApplyTo(inside, state, now: 101.0);
            Assert.AreEqual(5.5f, inside.Get(StatType.MoveSpeed), 0.001f);

            var outside = new CombatStats();
            outside.Set(StatType.MoveSpeed, 5f);
            set.ApplyTo(outside, state, now: 102.5);
            Assert.AreEqual(5f, outside.Get(StatType.MoveSpeed), 0.001f);
        }

        [Test]
        public void ConditionSignature_ChangesOnlyWhenActivationFlips()
        {
            var effect = new PassiveStatModifier(StatType.Defense, PassiveModifierOperation.Flat, 8f,
                PassiveConditionKind.OnDamagedTimed, 0f, 3f);
            var set = PassiveEffectSet.FromModifiers(new[] { effect });
            var state = new PassiveConditionState();

            int idle = set.ComputeConditionSignature(state, 0.0);
            state.NotifyDamaged(1.0);
            int active = set.ComputeConditionSignature(state, 2.0);
            int lapsed = set.ComputeConditionSignature(state, 5.0);

            Assert.AreNotEqual(idle, active);
            Assert.AreEqual(idle, lapsed);
        }

        [Test]
        public void NextConditionExpiry_ReportsEarliestOpenWindow()
        {
            var damaged = new PassiveStatModifier(StatType.Defense, PassiveModifierOperation.Flat, 8f,
                PassiveConditionKind.OnDamagedTimed, 0f, 3f);
            var kill = new PassiveStatModifier(StatType.MoveSpeed, PassiveModifierOperation.PercentAdd, 10f,
                PassiveConditionKind.OnKillTimed, 0f, 2f);
            var set = PassiveEffectSet.FromModifiers(new[] { damaged, kill });
            var state = new PassiveConditionState();

            Assert.AreEqual(double.PositiveInfinity, set.NextConditionExpiry(state, 0.0),
                "No open window before any trigger.");

            state.NotifyDamaged(10.0);
            state.NotifyKill(12.0);
            Assert.AreEqual(13.0, set.NextConditionExpiry(state, 12.5), 0.0001,
                "Earliest of damaged(13.0) and kill(14.0) windows.");
        }

        [Test]
        public void TimedModifierSet_SameSource_RefreshesInsteadOfStacking()
        {
            var buffs = new TimedModifierSet();
            var roar = new StatModifier(StatType.AttackPower, 15f);

            buffs.SetBuff("selfbuff:BloodRoar", roar, duration: 5f, now: 0.0);
            buffs.SetBuff("selfbuff:BloodRoar", roar, duration: 5f, now: 3.0);

            var stats = new CombatStats();
            buffs.ApplyTo(stats, now: 4.0);
            Assert.AreEqual(15f, stats.Get(StatType.AttackPower), 0.001f,
                "Recasting must never double the bonus.");
            Assert.AreEqual(8.0, buffs.NextExpiry, 0.0001, "The recast extends the timer to 3 + 5.");
            Assert.AreEqual(1, buffs.Count);
        }

        [Test]
        public void TimedModifierSet_ExpiryRemoves_AndDifferentSourcesCoexist()
        {
            var buffs = new TimedModifierSet();
            buffs.SetBuff("a", new StatModifier(StatType.AttackPower, 10f), 2f, now: 0.0);
            buffs.SetBuff("b", new StatModifier(StatType.AttackPower, 5f), 6f, now: 0.0);

            var both = new CombatStats();
            buffs.ApplyTo(both, now: 1.0);
            Assert.AreEqual(15f, both.Get(StatType.AttackPower), 0.001f);

            Assert.IsTrue(buffs.RemoveExpired(now: 3.0), "Source 'a' lapsed at t=2.");
            Assert.IsFalse(buffs.RemoveExpired(now: 3.0), "Nothing further to remove.");

            var one = new CombatStats();
            buffs.ApplyTo(one, now: 3.0);
            Assert.AreEqual(5f, one.Get(StatType.AttackPower), 0.001f);
        }

        [Test]
        public void TimedModifierSet_IgnoresInvalidInput()
        {
            var buffs = new TimedModifierSet();
            buffs.SetBuff(null, new StatModifier(StatType.AttackPower, 10f), 5f, 0.0);
            buffs.SetBuff("x", new StatModifier(StatType.AttackPower, 10f), 0f, 0.0);
            Assert.AreEqual(0, buffs.Count);
        }

        [Test]
        public void TimedModifierSet_PercentBuff_UsesStablePreTimedValue()
        {
            var buffs = new TimedModifierSet();
            buffs.SetPercentBuff("roar:movespeed", StatType.MoveSpeed, 10f, 5f, now: 0.0);
            buffs.SetBuff("other:flat", new StatModifier(StatType.MoveSpeed, 1f), 5f, now: 0.0);

            var first = new CombatStats();
            first.Set(StatType.MoveSpeed, 5f);
            buffs.ApplyTo(first, now: 1.0);
            Assert.AreEqual(6.5f, first.Get(StatType.MoveSpeed), 0.0001f,
                "10% is based on the pre-timed value (0.5), then the independent flat +1 applies.");

            var rebuilt = new CombatStats();
            rebuilt.Set(StatType.MoveSpeed, 5f);
            buffs.ApplyTo(rebuilt, now: 2.0);
            Assert.AreEqual(6.5f, rebuilt.Get(StatType.MoveSpeed), 0.0001f,
                "Rebuilding cannot compound from the previous result.");
        }
    }
}
