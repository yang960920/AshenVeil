using System;
using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Passives
{
    /// <summary>How a passive effect combines with the stat pipeline. Append only; serialized.</summary>
    public enum PassiveModifierOperation
    {
        /// <summary>Added in the flat layer (equipment + passive flat additions).</summary>
        Flat = 0,

        /// <summary>Summed with every other percent effect on the same stat, then applied once
        /// on top of (base + level growth + equipment flat + passive flat).</summary>
        PercentAdd = 1
    }

    /// <summary>When a passive effect is live. Append only; serialized.</summary>
    public enum PassiveConditionKind
    {
        Always = 0,

        /// <summary>Active while current HP ratio is at or below ConditionThresholdPercent.</summary>
        LowHealth = 1,

        /// <summary>Active for ConditionDurationSeconds after the player takes damage.</summary>
        OnDamagedTimed = 2,

        /// <summary>Active for ConditionDurationSeconds after the player kills an enemy.</summary>
        OnKillTimed = 3
    }

    /// <summary>
    /// One stat effect granted by a passive node: stat, operation, value, and an optional
    /// activation condition. Serializable so it can live inside PassiveNodeData on the
    /// PassiveTreeData asset. Fixed stat-order contract (Docs/Planning passive plan):
    /// class base + level growth -> equipment/passive flat -> passive percent sum -> timed buffs.
    /// </summary>
    [Serializable]
    public struct PassiveStatModifier
    {
        [Tooltip("Stat affected by this effect.")]
        [SerializeField] private StatType statType;

        [Tooltip("Flat addition or additive-percent contribution (see stat order contract).")]
        [SerializeField] private PassiveModifierOperation operation;

        [Tooltip("Flat amount, or percent points for PercentAdd (25 = +25%). Negative = keystone downside.")]
        [SerializeField] private float value;

        [Tooltip("When this effect is live. Always = permanent while the node is owned.")]
        [SerializeField] private PassiveConditionKind condition;

        [Tooltip("LowHealth only: HP percent at or below which the effect activates (e.g. 35).")]
        [SerializeField] private float conditionThresholdPercent;

        [Tooltip("OnDamagedTimed/OnKillTimed only: seconds the effect stays active after the trigger.")]
        [SerializeField] private float conditionDurationSeconds;

        public PassiveStatModifier(StatType statType, PassiveModifierOperation operation, float value)
            : this(statType, operation, value, PassiveConditionKind.Always, 0f, 0f)
        {
        }

        public PassiveStatModifier(StatType statType, PassiveModifierOperation operation, float value,
            PassiveConditionKind condition, float conditionThresholdPercent, float conditionDurationSeconds)
        {
            this.statType = statType;
            this.operation = operation;
            this.value = value;
            this.condition = condition;
            this.conditionThresholdPercent = conditionThresholdPercent;
            this.conditionDurationSeconds = conditionDurationSeconds;
        }

        public StatType StatType => statType;
        public PassiveModifierOperation Operation => operation;
        public float Value => value;
        public PassiveConditionKind Condition => condition;
        public float ConditionThresholdPercent => conditionThresholdPercent;
        public float ConditionDurationSeconds => conditionDurationSeconds;

        /// <summary>True when this effect needs runtime condition tracking.</summary>
        public bool IsConditional => condition != PassiveConditionKind.Always;
    }
}
