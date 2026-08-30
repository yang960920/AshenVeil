using System;

namespace AshenVeil.Passives
{
    /// <summary>
    /// Runtime activation state for conditional passive effects: current HP ratio plus the
    /// timestamps of the last damage taken and last kill. The clock is injected (PlayerPassiveTree
    /// passes Time.time) so EditMode tests can drive windows deterministically.
    /// Plain C# (no UnityEngine).
    /// </summary>
    public sealed class PassiveConditionState
    {
        /// <summary>Current HP as a 0..1 ratio. Starts at full.</summary>
        public float HealthRatio { get; private set; } = 1f;

        /// <summary>Clock time of the last damage taken; -infinity when never damaged.</summary>
        public double LastDamagedTime { get; private set; } = double.NegativeInfinity;

        /// <summary>Clock time of the last enemy kill; -infinity when never killed.</summary>
        public double LastKillTime { get; private set; } = double.NegativeInfinity;

        public void SetHealthRatio(float ratio)
        {
            HealthRatio = ratio < 0f ? 0f : (ratio > 1f ? 1f : ratio);
        }

        public void NotifyDamaged(double now)
        {
            LastDamagedTime = now;
        }

        public void NotifyKill(double now)
        {
            LastKillTime = now;
        }

        /// <summary>True when the effect's condition is satisfied at <paramref name="now"/>.</summary>
        public bool IsActive(in PassiveStatModifier effect, double now)
        {
            switch (effect.Condition)
            {
                case PassiveConditionKind.Always:
                    return true;
                case PassiveConditionKind.LowHealth:
                    return HealthRatio * 100f <= effect.ConditionThresholdPercent;
                case PassiveConditionKind.OnDamagedTimed:
                    return now - LastDamagedTime <= effect.ConditionDurationSeconds;
                case PassiveConditionKind.OnKillTimed:
                    return now - LastKillTime <= effect.ConditionDurationSeconds;
                default:
                    return false;
            }
        }

        /// <summary>Back to the fresh-run defaults (full HP, no trigger history).</summary>
        public void Reset()
        {
            HealthRatio = 1f;
            LastDamagedTime = double.NegativeInfinity;
            LastKillTime = double.NegativeInfinity;
        }
    }
}
