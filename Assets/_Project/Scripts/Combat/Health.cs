using System;
using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Tracks health for any combatant and raises events on damage and death.
    /// Attach to: Player.prefab and Enemy_HollowThrall.prefab (any GameObject that can take damage).
    /// </summary>
    public class Health : MonoBehaviour
    {
        [Tooltip("Maximum health. For the player this value is overwritten at runtime by PlayerClassData via PlayerController.")]
        [SerializeField] private float maxHealth = 100f;

        /// <summary>Maximum health after any runtime configuration.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>Current remaining health.</summary>
        public float CurrentHealth { get; private set; }

        /// <summary>True once health has reached zero.</summary>
        public bool IsDead { get; private set; }

        /// <summary>Raised after damage is applied. The argument is the remaining health.</summary>
        public event Action<float> OnDamaged;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        /// <summary>
        /// Overrides maximum health and refills current health.
        /// Called by PlayerController to apply PlayerClassData stats.
        /// </summary>
        public void Configure(float newMaxHealth)
        {
            maxHealth = Mathf.Max(1f, newMaxHealth);
            CurrentHealth = maxHealth;
            IsDead = false;
        }

        /// <summary>Applies damage. Ignored when already dead or when amount is not positive.</summary>
        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnDamaged?.Invoke(CurrentHealth);

            if (CurrentHealth <= 0f)
            {
                IsDead = true;
                OnDied?.Invoke();
            }
        }
    }
}
