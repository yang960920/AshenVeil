using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Inventory;

namespace AshenVeil.Player
{
    /// <summary>
    /// Single live source of the player's effective combat stats: base stats injected from
    /// PlayerClassData (by PlayerController) plus every equipped item's StatModifiers
    /// (via the Equipment component on the same GameObject) plus any active timed modifiers
    /// (skill buffs such as Blood Roar).
    /// Attach to: Player.prefab (alongside PlayerController and Equipment).
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        private struct TimedModifier
        {
            public StatModifier Modifier;
            public float ExpireAt;
        }

        private CombatStats baseStats;
        private CombatStats effectiveStats;
        private Equipment equipment;
        private readonly List<TimedModifier> timedModifiers = new List<TimedModifier>();

        /// <summary>Raised whenever the effective stats are rebuilt (initialization, equip, unequip).</summary>
        public event Action<CombatStats> OnStatsChanged;

        /// <summary>Effective stats (base + equipment). Null until Initialize has run.</summary>
        public CombatStats EffectiveStats => effectiveStats;

        private void Awake()
        {
            // Equipment is optional: without it, effective stats are simply a clone of the base stats.
            equipment = GetComponent<Equipment>();
        }

        private void OnEnable()
        {
            if (equipment != null)
            {
                equipment.OnChanged += Rebuild;
            }
        }

        private void OnDisable()
        {
            if (equipment != null)
            {
                equipment.OnChanged -= Rebuild;
            }
        }

        /// <summary>
        /// Injects the base stats (built from PlayerClassData) and performs the first rebuild.
        /// Called by PlayerController.ApplyClassData during Start and again on each level-up.
        /// </summary>
        public void Initialize(CombatStats newBaseStats)
        {
            baseStats = newBaseStats;
            Rebuild();
        }

        /// <summary>Adds a temporary modifier (skill buff) that expires after the duration. Non-positive durations are ignored.</summary>
        public void AddTimedModifier(StatModifier modifier, float duration)
        {
            if (duration <= 0f)
            {
                return;
            }

            timedModifiers.Add(new TimedModifier { Modifier = modifier, ExpireAt = Time.time + duration });
            Rebuild();
        }

        private void Update()
        {
            bool expiredAny = false;
            for (int i = timedModifiers.Count - 1; i >= 0; i--)
            {
                if (Time.time >= timedModifiers[i].ExpireAt)
                {
                    timedModifiers.RemoveAt(i);
                    expiredAny = true;
                }
            }

            if (expiredAny)
            {
                Rebuild();
            }
        }

        private void Rebuild()
        {
            if (baseStats == null)
            {
                // Equipment changed before PlayerController injected base stats;
                // Initialize will rebuild with the already-equipped items included.
                return;
            }

            effectiveStats = equipment != null
                ? equipment.BuildEffectiveStats(baseStats)
                : baseStats.Clone();

            // Timed buffs layer on top of base + equipment.
            for (int i = 0; i < timedModifiers.Count; i++)
            {
                effectiveStats.ApplyModifier(timedModifiers[i].Modifier);
            }

            OnStatsChanged?.Invoke(effectiveStats);
        }
    }
}
