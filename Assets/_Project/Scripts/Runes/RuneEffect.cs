using System;
using UnityEngine;

namespace AshenVeil.Runes
{
    /// <summary>
    /// Everything a rune can change. Kinds 0-9 are NUMERIC: fully handled by RuneEffectResolver
    /// against ResolvedSkill values. Kinds 10+ are BEHAVIORAL: they carry data now (stage 1) and
    /// are wired into SkillCaster timing fields / Animator speeds / target filters in stage 4 -
    /// the resolver passes them through untouched so nothing silently pretends to work.
    /// Do not reorder existing entries (serialized on SkillRuneData assets); append only.
    /// </summary>
    public enum RuneEffectKind
    {
        // --- numeric (resolver-applied) ---
        DamagePercent = 0,
        RangePercent = 1,
        WidthPercent = 2,
        RadiusPercent = 3,
        DashDistancePercent = 4,
        CooldownPercent = 5,
        CooldownFlatSeconds = 6,
        BuffPowerPercent = 7,
        BuffDurationPercent = 8,

        /// <summary>Post-formula final damage multiplier axis (amplify runes): keeps the shown
        /// percent stable even as AttackPower grows toward level 50.</summary>
        FinalDamagePercent = 9,

        // --- behavioral (data now, SkillCaster/Animator wiring in stage 4) ---
        /// <summary>Scales committed wind-up/impact timing (Q leap preparation).</summary>
        CastTimePercent = 10,

        /// <summary>Extra consecutive uses (Q leap charges).</summary>
        ChargeCount = 11,

        /// <summary>Bonus damage percent against elite-classified targets only.</summary>
        EliteDamagePercent = 12,

        /// <summary>Adds a MoveSpeed buff payload to a self-buff cast (value = percent, durationSeconds).</summary>
        MoveSpeedBuffPercent = 13,

        /// <summary>Adds an AttackSpeed buff payload to a self-buff cast (value = percent points).</summary>
        AttackSpeedBuffPercent = 14,

        /// <summary>Adds a flat Defense buff payload to a self-buff cast.</summary>
        DefenseBuffFlat = 15,

        /// <summary>Scales the R spin's hit cycle (future multi-tick spin).</summary>
        SpinPeriodPercent = 16,

        /// <summary>Scales the R spin's total duration.</summary>
        SpinDurationPercent = 17,

        /// <summary>Movement allowance while spinning (negative = slower).</summary>
        MoveWhileSpinPercent = 18
    }

    /// <summary>Splits kinds into resolver-handled numeric vs stage-4 behavioral.</summary>
    public static class RuneEffectClassifier
    {
        public static bool IsNumeric(RuneEffectKind kind)
        {
            return (int)kind <= (int)RuneEffectKind.FinalDamagePercent;
        }
    }

    /// <summary>
    /// One effect entry on a rune: kind, value (percent points, flat seconds, flat amount, or
    /// count depending on kind) and an optional secondary duration for buff payload kinds.
    /// Serializable so it lives inside SkillRuneData assets.
    /// </summary>
    [Serializable]
    public struct RuneEffect
    {
        [Tooltip("What this entry changes. Kinds 0-9 apply immediately via the resolver; 10+ are behavioral (stage 4 wiring).")]
        [SerializeField] private RuneEffectKind kind;

        [Tooltip("Percent points (+30 / -20), flat seconds (CooldownFlatSeconds), flat amount (DefenseBuffFlat) or count (ChargeCount).")]
        [SerializeField] private float value;

        [Tooltip("Buff payload kinds only: how long the added buff lasts, in seconds.")]
        [SerializeField] private float durationSeconds;

        public RuneEffect(RuneEffectKind kind, float value, float durationSeconds = 0f)
        {
            this.kind = kind;
            this.value = value;
            this.durationSeconds = durationSeconds;
        }

        public RuneEffectKind Kind => kind;
        public float Value => value;
        public float DurationSeconds => durationSeconds;

        /// <summary>True when RuneEffectResolver applies this entry to skill numbers now.</summary>
        public bool IsNumeric => RuneEffectClassifier.IsNumeric(kind);
    }
}
