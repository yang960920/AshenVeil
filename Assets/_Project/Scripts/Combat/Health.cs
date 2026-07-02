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

        [Tooltip("Flat damage reduction read by attackers via DamageCalculator (FinalDamage = Max(1, attack - defense)). For the player this value is overwritten at runtime from effective equipment stats.")]
        [SerializeField] private float defense = 0f;

        // Runtime state - intentionally NOT serialized, so it is never written into scene or prefab files.
        // To watch these values live, switch the Inspector to Debug mode during Play mode.
        private float currentHealth;
        private bool isDead;

        /// <summary>Maximum health after any runtime configuration.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>Flat damage reduction. Applied on the ATTACKER's side via DamageCalculator, never inside TakeDamage.</summary>
        public float Defense => defense;

        /// <summary>Current remaining health.</summary>
        public float CurrentHealth => currentHealth;

        /// <summary>True once health has reached zero.</summary>
        public bool IsDead => isDead;

        /// <summary>Raised after damage is applied. Arguments are (damage that was actually applied, remaining health).</summary>
        public event Action<float, float> OnDamaged;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action OnDied;

        /// <summary>Raised when a dead combatant is brought back to life via Revive.</summary>
        public event Action OnRevived;

        /// <summary>Raised whenever current or max health changes (damage, heal, restore, configure).
        /// SaveSystem listens so HP changes mark the save dirty and persist on quit/continue.</summary>
        public event Action OnChanged;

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
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Overrides maximum health while PRESERVING current health (clamped to the new maximum).
        /// Called when effective stats change at runtime (e.g. equipping items); never refills or resurrects,
        /// so equipping a +MaxHP item is not a free heal. The initial full heal stays in Configure.
        /// </summary>
        public void SetMaxHealth(float newMaxHealth)
        {
            maxHealth = Mathf.Max(1f, newMaxHealth);
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnChanged?.Invoke();
        }

        /// <summary>Overrides defense. Called when effective stats change at runtime.</summary>
        public void SetDefense(float newDefense)
        {
            defense = Mathf.Max(0f, newDefense);
        }

        /// <summary>Restores current health to maximum (level-up reward). Ignored when dead - never resurrects.</summary>
        public void HealFull()
        {
            if (!isDead)
            {
                currentHealth = maxHealth;
                OnChanged?.Invoke();
            }
        }

        /// <summary>
        /// Sets current health to a specific value (save/load restore), clamped to [0, max], so HP
        /// persists across scene changes instead of free-healing. A continued run is alive, so this is
        /// only called with a positive value; it marks dead only if the value is non-positive.
        /// </summary>
        public void SetCurrentHealth(float value)
        {
            currentHealth = Mathf.Clamp(value, 0f, maxHealth);
            isDead = currentHealth <= 0f;
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Restores up to <paramref name="amount"/> health, clamped to the maximum. Ignored when
        /// dead or when amount is not positive. Used by the potion flask and other heal effects.
        /// </summary>
        public void Heal(float amount)
        {
            if (isDead || amount <= 0f)
            {
                return;
            }

            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Brings a dead combatant back to life at full health. Ignored when not dead.
        /// This is the ONLY path out of the dead state; used by the player respawn flow.
        /// </summary>
        public void Revive()
        {
            if (!isDead)
            {
                return;
            }

            isDead = false;
            currentHealth = maxHealth;
            OnRevived?.Invoke();
            OnChanged?.Invoke();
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
            OnChanged?.Invoke();

            if (currentHealth <= 0f)
            {
                isDead = true;
                OnDied?.Invoke();
            }
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            defense = Mathf.Max(0f, defense);
        }
    }
}
