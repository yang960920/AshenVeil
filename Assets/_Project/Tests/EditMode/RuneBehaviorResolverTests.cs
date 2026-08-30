using NUnit.Framework;
using AshenVeil.Runes;

namespace AshenVeil.Tests.EditMode
{
    public class RuneBehaviorResolverTests
    {
        [Test]
        public void Resolve_NoEffects_ReturnsNeutralBehavior()
        {
            RuneBehaviorSummary result = RuneBehaviorResolver.Resolve(null);

            Assert.AreEqual(1f, result.CastTimeMultiplier);
            Assert.AreEqual(0, result.ExtraCharges);
            Assert.AreEqual(1f, result.EliteDamageMultiplier);
            Assert.IsFalse(result.AllowsMovementWhileSpinning);
        }

        [Test]
        public void Resolve_QBehavior_AppliesPreparationChargesAndEliteMultiplier()
        {
            RuneEffect[] effects =
            {
                new RuneEffect(RuneEffectKind.CastTimePercent, -20f),
                new RuneEffect(RuneEffectKind.ChargeCount, 1f),
                new RuneEffect(RuneEffectKind.EliteDamagePercent, 30f),
            };

            RuneBehaviorSummary result = RuneBehaviorResolver.Resolve(effects);

            Assert.AreEqual(0.8f, result.CastTimeMultiplier, 0.0001f);
            Assert.AreEqual(1, result.ExtraCharges);
            Assert.AreEqual(1.3f, result.EliteDamageMultiplier, 0.0001f);
        }

        [Test]
        public void Resolve_BloodRoarAndSpinBehavior_UsesCorrectPayloadTypes()
        {
            RuneEffect[] effects =
            {
                new RuneEffect(RuneEffectKind.MoveSpeedBuffPercent, 10f),
                new RuneEffect(RuneEffectKind.AttackSpeedBuffPercent, 12f),
                new RuneEffect(RuneEffectKind.DefenseBuffFlat, 10f),
                new RuneEffect(RuneEffectKind.SpinPeriodPercent, -20f),
                new RuneEffect(RuneEffectKind.SpinDurationPercent, 30f),
                new RuneEffect(RuneEffectKind.MoveWhileSpinPercent, -30f),
            };

            RuneBehaviorSummary result = RuneBehaviorResolver.Resolve(effects);

            Assert.AreEqual(10f, result.MoveSpeedBuffPercent);
            Assert.AreEqual(12f, result.AttackSpeedBuffPercent);
            Assert.AreEqual(10f, result.DefenseBuffFlat);
            Assert.AreEqual(0.8f, result.SpinPeriodMultiplier, 0.0001f);
            Assert.AreEqual(1.3f, result.SpinDurationMultiplier, 0.0001f);
            Assert.IsTrue(result.AllowsMovementWhileSpinning);
            Assert.AreEqual(0.7f, result.SpinMovementMultiplier, 0.0001f);
        }
    }
}
