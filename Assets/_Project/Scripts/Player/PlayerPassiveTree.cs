using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Passives;
using AshenVeil.Progression;

namespace AshenVeil.Player
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="PassiveTreeModel"/>: the player's purchased
    /// passive nodes, derived point budget, and the runtime condition tracking for
    /// low-health / on-damaged / on-kill effects. Whenever ownership or a condition state
    /// changes it pushes ONE stat rebuild through PlayerStats (never incremental stacking,
    /// so equip/reset/load cycles can never accumulate error).
    /// Attach to: Player.prefab (alongside PlayerController, PlayerStats, Health,
    /// PlayerProgression). Initialized by PlayerController.ApplyClassData with the class tree.
    /// </summary>
    public class PlayerPassiveTree : MonoBehaviour
    {
        private PassiveTreeModel model;
        private PlayerProgression progression;
        private PlayerStats stats;
        private Health health;

        private readonly PassiveConditionState conditionState = new PassiveConditionState();
        private readonly List<PassiveStatModifier> effectBuffer = new List<PassiveStatModifier>();
        private PassiveEffectSet effectSet = PassiveEffectSet.Empty;
        private int lastConditionSignature;
        private double nextConditionCheckAt = double.PositiveInfinity;

        /// <summary>Raised after initialization and after every ownership change.</summary>
        public event Action OnChanged;

        /// <summary>Underlying model. Null until Initialize has run (or when the class has no tree).</summary>
        public PassiveTreeModel Model => model;

        /// <summary>Total point cost of every purchased node.</summary>
        public int SpentPoints => model?.SpentPoints ?? 0;

        /// <summary>Unspent points, derived from the current level: (level - 1) - spent.</summary>
        public int AvailablePoints =>
            model != null && progression != null ? model.GetAvailablePoints(progression.Level) : 0;

        private void Awake()
        {
            progression = GetComponent<PlayerProgression>();
            stats = GetComponent<PlayerStats>();
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDamaged += HandleDamaged;
                health.OnChanged += HandleHealthChanged;
            }
            KillEvents.OnEnemyKilled += HandleEnemyKilled;
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDamaged -= HandleDamaged;
                health.OnChanged -= HandleHealthChanged;
            }
            KillEvents.OnEnemyKilled -= HandleEnemyKilled;
        }

        /// <summary>
        /// Injects the class tree and the level source. Called by PlayerController.ApplyClassData,
        /// including again on a class switch - the previous model is discarded (purchases reset,
        /// correct at game start, not meant for mid-run swaps).
        /// </summary>
        public void Initialize(PassiveTreeData tree, PlayerProgression pointSource)
        {
            if (model != null)
            {
                model.OnChanged -= HandleModelChanged;
            }

            if (pointSource != null)
            {
                progression = pointSource;
            }
            model = tree != null ? new PassiveTreeModel(tree) : null;
            if (model != null)
            {
                model.OnChanged += HandleModelChanged;
            }

            conditionState.Reset();
            RebuildEffectSet();
        }

        /// <summary>Purchases the node when connected and affordable at the current level.</summary>
        public bool TryPurchase(string nodeId)
        {
            return model != null && progression != null && model.TryPurchase(nodeId, progression.Level);
        }

        /// <summary>Free full reset (demo feedback tool): all points returned, effects recomputed.</summary>
        public void ResetAllPassives()
        {
            model?.ResetAll();
        }

        /// <summary>Purchased node ids for save capture (start nodes excluded). Empty without a tree.</summary>
        public IReadOnlyCollection<string> PurchasedForSave =>
            model != null ? (IReadOnlyCollection<string>)model.PurchasedForSave : Array.Empty<string>();

        /// <summary>Restores purchased nodes from save data (points re-derived). No-op without a tree.</summary>
        public int LoadPurchased(IEnumerable<string> nodeIds)
        {
            return model?.LoadPurchased(nodeIds) ?? 0;
        }

        private void HandleModelChanged()
        {
            RebuildEffectSet();
        }

        private void RebuildEffectSet()
        {
            if (model != null)
            {
                model.CollectEffects(effectBuffer);
                effectSet = PassiveEffectSet.FromModifiers(effectBuffer);
            }
            else
            {
                effectSet = PassiveEffectSet.Empty;
            }

            lastConditionSignature = effectSet.ComputeConditionSignature(conditionState, Time.time);
            if (stats != null)
            {
                stats.SetPassiveSource(effectSet, conditionState);
                stats.RequestRebuild();
            }
            ScheduleNextConditionCheck();
            OnChanged?.Invoke();
        }

        private void HandleDamaged(float damage, float remaining)
        {
            conditionState.NotifyDamaged(Time.time);
            RefreshConditions();
        }

        private void HandleEnemyKilled(int xpAmount)
        {
            conditionState.NotifyKill(Time.time);
            RefreshConditions();
        }

        private void HandleHealthChanged()
        {
            if (health != null && health.MaxHealth > 0f)
            {
                conditionState.SetHealthRatio(health.CurrentHealth / health.MaxHealth);
            }
            RefreshConditions();
        }

        /// <summary>Rebuilds stats only when a conditional effect actually flipped on/off.</summary>
        private void RefreshConditions()
        {
            if (!effectSet.HasConditional)
            {
                return;
            }

            int signature = effectSet.ComputeConditionSignature(conditionState, Time.time);
            if (signature != lastConditionSignature)
            {
                lastConditionSignature = signature;
                stats?.RequestRebuild();
            }
            ScheduleNextConditionCheck();
        }

        private void ScheduleNextConditionCheck()
        {
            nextConditionCheckAt = effectSet.NextConditionExpiry(conditionState, Time.time);
        }

        // Timed condition windows (on-damaged/on-kill) lapse without any event firing, so the
        // only per-frame work is one double comparison until a window is actually open.
        private void Update()
        {
            if (Time.time >= nextConditionCheckAt)
            {
                RefreshConditions();
            }
        }

        private void OnDestroy()
        {
            if (model != null)
            {
                model.OnChanged -= HandleModelChanged;
            }
        }
    }
}
