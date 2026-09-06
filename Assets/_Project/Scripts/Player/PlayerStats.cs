using System;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Passives;

namespace AshenVeil.Player
{
    /// <summary>
    /// Single live source of the player's effective combat stats, rebuilt from scratch in the
    /// fixed order contract every time anything changes (never incrementally, so no cycle of
    /// equips/buffs/passive resets can accumulate error):
    ///   class base + level growth (injected by PlayerController)
    ///   -> equipment flat modifiers (Equipment component)
    ///   -> imprint/passive flat additions, then their combined percent sums
    ///   -> source-keyed timed buffs (Blood Roar etc.; same source refreshes, never stacks).
    /// Attach to: Player.prefab (alongside PlayerController and Equipment).
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        private CombatStats baseStats;
        private CombatStats effectiveStats;
        private Equipment equipment;
        private readonly TimedModifierSet timedBuffs = new TimedModifierSet();
        private PassiveEffectSet passiveEffects;
        private PassiveConditionState passiveConditions;
        private System.Collections.Generic.IReadOnlyList<PassiveStatModifier> imprintModifiers;

        public void SetImprintSource(System.Collections.Generic.IReadOnlyList<PassiveStatModifier> modifiers)
        {
            imprintModifiers = modifiers;
            Rebuild();
        }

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

        /// <summary>
        /// Adds or REFRESHES the timed buff for the source (same source never stacks - a Blood
        /// Roar recast extends the buff instead of doubling it). Non-positive durations and
        /// null/empty sources are ignored.
        /// </summary>
        public void AddTimedBuff(string sourceId, StatModifier modifier, float duration)
        {
            timedBuffs.SetBuff(sourceId, modifier, duration, Time.time);
            Rebuild();
        }

        public void ReplaceShoutBuff(string source, float power, float moveSpeedPercent,
            float attackSpeed, float defense, float remaining)
        {
            timedBuffs.Remove(source);
            timedBuffs.Remove(source + ":movespeed");
            timedBuffs.Remove(source + ":attackspeed");
            timedBuffs.Remove(source + ":defense");
            if (remaining > 0f)
            {
                timedBuffs.SetBuff(source, new StatModifier(StatType.AttackPower, power), remaining, Time.time);
                if (moveSpeedPercent != 0f) timedBuffs.SetPercentBuff(source + ":movespeed", StatType.MoveSpeed, moveSpeedPercent, remaining, Time.time);
                if (attackSpeed != 0f) timedBuffs.SetBuff(source + ":attackspeed", new StatModifier(StatType.AttackSpeed, attackSpeed), remaining, Time.time);
                if (defense != 0f) timedBuffs.SetBuff(source + ":defense", new StatModifier(StatType.Defense, defense), remaining, Time.time);
            }
            Rebuild();
        }

        /// <summary>Adds or refreshes a source-keyed percentage buff.</summary>
        public void AddTimedPercentBuff(string sourceId, StatType statType, float percentPoints,
            float duration)
        {
            timedBuffs.SetPercentBuff(sourceId, statType, percentPoints, duration, Time.time);
            Rebuild();
        }

        /// <summary>
        /// Injects the passive effect source (owned node effects + live condition state).
        /// Called by PlayerPassiveTree whenever ownership changes; pair with RequestRebuild.
        /// </summary>
        public void SetPassiveSource(PassiveEffectSet effects, PassiveConditionState conditions)
        {
            passiveEffects = effects;
            passiveConditions = conditions;
        }

        /// <summary>Recomputes effective stats from scratch (passive purchases, condition flips).</summary>
        public void RequestRebuild()
        {
            Rebuild();
        }

        private void Update()
        {
            if (timedBuffs.RemoveExpired(Time.time))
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

            // Order contract: base + level growth -> equipment flat -> passive flat ->
            // passive percent sums -> timed buffs. Always from the pristine base.
            effectiveStats = equipment != null
                ? equipment.BuildEffectiveStats(baseStats)
                : baseStats.Clone();

            // Imprints share the existing flat/percent stages. Percent bonuses sum rather
            // than multiply, and never depend on a previous rebuild's effective values.
            (passiveEffects ?? PassiveEffectSet.Empty).ApplyTo(effectiveStats, passiveConditions, Time.time, imprintModifiers);
            timedBuffs.ApplyTo(effectiveStats, Time.time);

            OnStatsChanged?.Invoke(effectiveStats);
        }
    }
}
