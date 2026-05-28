using System;
using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Flat additive modifier applied to a single StatType when an item is equipped.
    /// Serializable so it can live inside ItemData ScriptableObjects and be edited in the Inspector.
    /// Foundation phase intentionally supports additive modifiers only; multiplicative or
    /// percent-based affixes can be added later without breaking existing assets.
    /// </summary>
    [Serializable]
    public struct StatModifier
    {
        [Tooltip("Stat affected by this modifier.")]
        [SerializeField] private StatType statType;

        [Tooltip("Flat additive value applied to the base stat. Negative values are allowed (debuff items).")]
        [SerializeField] private float value;

        public StatModifier(StatType statType, float value)
        {
            this.statType = statType;
            this.value = value;
        }

        /// <summary>Stat affected by this modifier.</summary>
        public StatType StatType => statType;

        /// <summary>Flat additive value applied to the base stat.</summary>
        public float Value => value;
    }
}
