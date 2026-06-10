using System;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Inventory;

namespace AshenVeil.Player
{
    /// <summary>
    /// Single live source of the player's effective combat stats: base stats injected from
    /// PlayerClassData (by PlayerController) plus every equipped item's StatModifiers
    /// (via the Equipment component on the same GameObject).
    /// Attach to: Player.prefab (alongside PlayerController and Equipment).
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        private CombatStats baseStats;
        private CombatStats effectiveStats;
        private Equipment equipment;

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
        /// Called by PlayerController.ApplyClassData during Start.
        /// </summary>
        public void Initialize(CombatStats newBaseStats)
        {
            baseStats = newBaseStats;
            Rebuild();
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
            OnStatsChanged?.Invoke(effectiveStats);
        }
    }
}
