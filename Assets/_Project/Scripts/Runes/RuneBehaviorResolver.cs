using System;
using System.Collections.Generic;

namespace AshenVeil.Runes
{
    /// <summary>
    /// Aggregated behavioral rune payload consumed by SkillCaster. Percent timing values are
    /// multiplicative so resolving always starts from the authored skill timing and never
    /// accumulates across equip/unequip cycles.
    /// </summary>
    public readonly struct RuneBehaviorSummary
    {
        public readonly float CastTimeMultiplier;
        public readonly int ExtraCharges;
        public readonly float EliteDamageMultiplier;
        public readonly float MoveSpeedBuffPercent;
        public readonly float AttackSpeedBuffPercent;
        public readonly float DefenseBuffFlat;
        public readonly float SpinPeriodMultiplier;
        public readonly float SpinDurationMultiplier;
        public readonly bool AllowsMovementWhileSpinning;
        public readonly float SpinMovementMultiplier;

        public RuneBehaviorSummary(float castTimeMultiplier, int extraCharges,
            float eliteDamageMultiplier, float moveSpeedBuffPercent,
            float attackSpeedBuffPercent, float defenseBuffFlat,
            float spinPeriodMultiplier, float spinDurationMultiplier,
            bool allowsMovementWhileSpinning, float spinMovementMultiplier)
        {
            CastTimeMultiplier = castTimeMultiplier;
            ExtraCharges = extraCharges;
            EliteDamageMultiplier = eliteDamageMultiplier;
            MoveSpeedBuffPercent = moveSpeedBuffPercent;
            AttackSpeedBuffPercent = attackSpeedBuffPercent;
            DefenseBuffFlat = defenseBuffFlat;
            SpinPeriodMultiplier = spinPeriodMultiplier;
            SpinDurationMultiplier = spinDurationMultiplier;
            AllowsMovementWhileSpinning = allowsMovementWhileSpinning;
            SpinMovementMultiplier = spinMovementMultiplier;
        }

        public static RuneBehaviorSummary None => new RuneBehaviorSummary(
            1f, 0, 1f, 0f, 0f, 0f, 1f, 1f, false, 0f);
    }

    /// <summary>Pure aggregation for behavioral entries passed through RuneEffectResolver.</summary>
    public static class RuneBehaviorResolver
    {
        public static RuneBehaviorSummary Resolve(IReadOnlyList<RuneEffect> effects)
        {
            float castTime = 1f;
            int charges = 0;
            float eliteDamage = 1f;
            float moveSpeedBuff = 0f;
            float attackSpeedBuff = 0f;
            float defenseBuff = 0f;
            float spinPeriod = 1f;
            float spinDuration = 1f;
            bool allowsSpinMovement = false;
            float spinMovement = 0f;

            if (effects != null)
            {
                for (int i = 0; i < effects.Count; i++)
                {
                    RuneEffect effect = effects[i];
                    float factor = Math.Max(0.05f, 1f + effect.Value / 100f);
                    switch (effect.Kind)
                    {
                        case RuneEffectKind.CastTimePercent:
                            castTime *= factor;
                            break;
                        case RuneEffectKind.ChargeCount:
                            charges += Math.Max(0, (int)Math.Round(effect.Value));
                            break;
                        case RuneEffectKind.EliteDamagePercent:
                            eliteDamage *= factor;
                            break;
                        case RuneEffectKind.MoveSpeedBuffPercent:
                            moveSpeedBuff += effect.Value;
                            break;
                        case RuneEffectKind.AttackSpeedBuffPercent:
                            attackSpeedBuff += effect.Value;
                            break;
                        case RuneEffectKind.DefenseBuffFlat:
                            defenseBuff += effect.Value;
                            break;
                        case RuneEffectKind.SpinPeriodPercent:
                            spinPeriod *= factor;
                            break;
                        case RuneEffectKind.SpinDurationPercent:
                            spinDuration *= factor;
                            break;
                        case RuneEffectKind.MoveWhileSpinPercent:
                            allowsSpinMovement = true;
                            spinMovement = Math.Max(0f, 1f + effect.Value / 100f);
                            break;
                    }
                }
            }

            return new RuneBehaviorSummary(
                Math.Max(0.05f, castTime), charges, Math.Max(0f, eliteDamage),
                moveSpeedBuff, attackSpeedBuff, defenseBuff,
                Math.Max(0.05f, spinPeriod), Math.Max(0.05f, spinDuration),
                allowsSpinMovement, spinMovement);
        }
    }
}
