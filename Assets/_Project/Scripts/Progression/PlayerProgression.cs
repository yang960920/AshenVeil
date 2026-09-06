using System;
using UnityEngine;

namespace AshenVeil.Progression
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="ProgressionModel"/>: the player's level, XP, and
    /// unspent skill points. Runtime state lives in plain C# so it stays out of prefab serialization.
    /// Attach to: Player.prefab.
    /// </summary>
    public class PlayerProgression : MonoBehaviour
    {
        [Tooltip("XP curve and per-level rewards. Assign Progression_Default.")]
        [SerializeField] private ProgressionData progressionData;

        private ProgressionModel model;
        private AshenVeil.Inventory.Equipment equipment;
        private double experienceBonusRemainder;
        public double ExperienceBonusRemainder => experienceBonusRemainder;
        private void Awake() { equipment = GetComponent<AshenVeil.Inventory.Equipment>(); }
        public void RestoreExperienceRemainder(double value)
        {
            experienceBonusRemainder = !double.IsNaN(value) && value >= 0d && value < 1d ? value : 0d;
        }

        /// <summary>Underlying model. Created lazily; falls back to default tuning when no data is assigned.</summary>
        public ProgressionModel Model
        {
            get
            {
                if (model == null)
                {
                    if (progressionData == null)
                    {
                        Debug.LogError("PlayerProgression has no ProgressionData assigned; using fallback tuning (8 / 20 / 10 / 1).", this);
                        model = new ProgressionModel(8, 20, 10, 1);
                    }
                    else
                    {
                        model = progressionData.CreateModel();
                    }
                }
                return model;
            }
        }

        public int Level => Model.Level;
        public int SkillPoints => Model.SkillPoints;

        /// <summary>Flat AttackPower earned from levels above 1. Consumed by PlayerController's base stats.</summary>
        public float AttackPowerBonus => progressionData != null ? (Model.Level - 1) * progressionData.AttackPowerPerLevel : 0f;

        /// <summary>Flat MaxHP earned from levels above 1. Consumed by PlayerController's base stats.</summary>
        public float MaxHealthBonus => progressionData != null ? (Model.Level - 1) * progressionData.MaxHealthPerLevel : 0f;

        /// <summary>Raised after any XP/level/point change. Forwarded to the lazily-created model.</summary>
        public event Action OnChanged
        {
            add { Model.OnChanged += value; }
            remove { Model.OnChanged -= value; }
        }

        /// <summary>Raised once per level gained, with the new level value.</summary>
        public event Action<int> OnLevelUp
        {
            add { Model.OnLevelUp += value; }
            remove { Model.OnLevelUp -= value; }
        }

        /// <summary>Adds XP (e.g. from XpReward on enemy death).</summary>
        public void AddXp(int amount)
        {
            if (amount <= 0 || Model.IsMaxLevel) return;
            Model.AddXp(ExperienceBonus.Apply(amount, equipment != null ? equipment.Set.ExperienceBonusPercent : 0f,
                ref experienceBonusRemainder));
        }
    }
}
