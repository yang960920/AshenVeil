using System;
using System.Collections.Generic;
using AshenVeil.Skills;

namespace AshenVeil.Runes
{
    /// <summary>
    /// A skill's numbers after equipped runes are applied on top of the tree-resolved values,
    /// plus the amplify axis and the behavioral entries stage 4 will wire into SkillCaster.
    /// </summary>
    public readonly struct RuneResolvedSkill
    {
        /// <summary>Numeric-modified skill values (damage, cooldown, area, buff numbers).</summary>
        public readonly ResolvedSkill Skill;

        /// <summary>Post-formula final damage multiplier (amplify runes; 1 = unchanged).
        /// Applied AFTER DamageCalculator so the shown percent stays stable as AttackPower grows.</summary>
        public readonly float FinalDamageMultiplier;

        /// <summary>Behavioral effects passed through untouched for the stage-4 wiring.</summary>
        public readonly IReadOnlyList<RuneEffect> BehavioralEffects;

        public RuneResolvedSkill(ResolvedSkill skill, float finalDamageMultiplier,
            IReadOnlyList<RuneEffect> behavioralEffects)
        {
            Skill = skill;
            FinalDamageMultiplier = finalDamageMultiplier;
            BehavioralEffects = behavioralEffects;
        }
    }

    /// <summary>
    /// Stateless numeric rune math. Always starts from the tree-resolved base values and
    /// recomputes everything (never mutates state), so equip/unequip cycles can never
    /// accumulate error. Behavioral kinds are collected, not interpreted - the plan forbids
    /// pretending they work through numbers alone.
    /// </summary>
    public static class RuneEffectResolver
    {
        /// <summary>Cooldown floor shared with SkillTreeModel's resolve path.</summary>
        public const float MinCooldown = 0.05f;

        private static readonly RuneEffect[] NoBehavioral = Array.Empty<RuneEffect>();

        /// <summary>
        /// Applies every numeric effect of the equipped runes to the base values. Percent kinds
        /// multiply (order-independent), CooldownFlatSeconds adds, FinalDamagePercent stacks
        /// multiplicatively into the separate final-damage axis.
        /// </summary>
        public static RuneResolvedSkill Resolve(ResolvedSkill baseSkill, IReadOnlyList<SkillRuneData> equippedRunes)
        {
            float damage = baseSkill.Damage;
            float cooldown = baseSkill.Cooldown;
            float range = baseSkill.Range;
            float width = baseSkill.Width;
            float radius = baseSkill.Radius;
            float dashDistance = baseSkill.DashDistance;
            float buffPower = baseSkill.BuffAttackPower;
            float buffDuration = baseSkill.BuffDuration;
            float finalDamageMultiplier = 1f;
            List<RuneEffect> behavioral = null;

            if (equippedRunes != null)
            {
                for (int r = 0; r < equippedRunes.Count; r++)
                {
                    SkillRuneData rune = equippedRunes[r];
                    if (rune == null)
                    {
                        continue;
                    }
                    IReadOnlyList<RuneEffect> effects = rune.Effects;
                    for (int i = 0; i < effects.Count; i++)
                    {
                        RuneEffect effect = effects[i];
                        float factor = 1f + effect.Value / 100f;
                        switch (effect.Kind)
                        {
                            case RuneEffectKind.DamagePercent: damage *= factor; break;
                            case RuneEffectKind.RangePercent: range *= factor; break;
                            case RuneEffectKind.WidthPercent: width *= factor; break;
                            case RuneEffectKind.RadiusPercent: radius *= factor; break;
                            case RuneEffectKind.DashDistancePercent: dashDistance *= factor; break;
                            case RuneEffectKind.CooldownPercent: cooldown *= factor; break;
                            case RuneEffectKind.CooldownFlatSeconds: cooldown += effect.Value; break;
                            case RuneEffectKind.BuffPowerPercent: buffPower *= factor; break;
                            case RuneEffectKind.BuffDurationPercent: buffDuration *= factor; break;
                            case RuneEffectKind.FinalDamagePercent: finalDamageMultiplier *= factor; break;
                            default:
                                (behavioral ??= new List<RuneEffect>()).Add(effect);
                                break;
                        }
                    }
                }
            }

            // Floors: negative percents may not push values into broken territory.
            damage = Math.Max(0f, damage);
            cooldown = Math.Max(MinCooldown, cooldown);
            range = Math.Max(0.1f, range);
            width = Math.Max(0.1f, width);
            radius = Math.Max(0.1f, radius);
            dashDistance = Math.Max(0f, dashDistance);
            buffPower = Math.Max(0f, buffPower);
            buffDuration = Math.Max(0f, buffDuration);
            finalDamageMultiplier = Math.Max(0f, finalDamageMultiplier);

            var resolved = new ResolvedSkill(baseSkill.Source, damage, baseSkill.DamageMultiplier,
                cooldown, range, width, radius, dashDistance, buffPower, buffDuration);
            return new RuneResolvedSkill(resolved, finalDamageMultiplier,
                behavioral != null ? (IReadOnlyList<RuneEffect>)behavioral : NoBehavioral);
        }
    }
}
