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

        // Runtime state - intentionally NOT serialized, so it is never written into scene or prefab files.
        // To watch these values live, switch the Inspector to Debug mode during Play mode.
        private float currentHealth;
        private bool isDead;

        /// <summary>Maximum health after any runtime configuration.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>Current remaining health.</summary>
        public float CurrentHealth => currentHealth;

        /// <summary>True once health has reached zero.</summary>
        public bool IsDead => isDead;

        /// <summary>Raised after damage is applied. Arguments are (damage that was actually applied, remaining health).</summary>
        public event Action<float, float> OnDamaged;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action OnDied;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        /// <summary>
        /// Overrides maximum health and refills current health.
        /// Called by PlayerController to apply PlayerClassData stats.
        /// </summary>
        public void Configure(float newMaxHealth)
        {
            maxHealth = Mathf.Max(1f, newMaxHealth);
            currentHealth = maxHealth;
            isDead = false;
        }

        /// <summary>Applies damage. Ignored when already dead or when amount is not positive.</summary>
        public void TakeDamage(float amount)
        {
            if (isDead || amount <= 0f)
            {
                return;
            }

            float previousHealth = currentHealth;
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            float appliedDamage = previousHealth - currentHealth;
            OnDamaged?.Invoke(appliedDamage, currentHealth);

            if (currentHealth <= 0f)
            {
                isDead = true;
                OnDied?.Invoke();
            }
        }
    }
}
