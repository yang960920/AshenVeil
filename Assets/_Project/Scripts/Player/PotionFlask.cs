using System;
using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;

namespace AshenVeil.Player
{
    /// <summary>
    /// Diablo/PoE-style health flask. Holds a fixed number of charges; each charge drunk with the
    /// "1" key restores a percentage of the player's MAX health. Charges regenerate over time while
    /// below the maximum. Rapid drinking is allowed - charges are the only gate (no use cooldown).
    /// The town healer (TownHealer.Rest) tops every charge off at once via <see cref="RefillAll"/>.
    /// Attach to: Player.prefab (same GameObject as Health).
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class PotionFlask : MonoBehaviour
    {
        [Tooltip("Maximum number of charges the flask can hold.")]
        [SerializeField] private int maxCharges = 5;

        [Tooltip("Fraction of MAX health restored per drink (0.40 = 40%).")]
        [Range(0f, 1f)]
        [SerializeField] private float healFraction = 0.40f;

        [Tooltip("Seconds to regenerate one charge while below maximum. 0 disables regeneration.")]
        [SerializeField] private float secondsPerCharge = 15f;

        // Runtime state - intentionally not serialized, matching Health's runtime fields.
        private Health health;
        private int charges;
        private float rechargeTimer;

        /// <summary>Remaining charges.</summary>
        public int Charges => charges;

        /// <summary>Maximum charges the flask can hold.</summary>
        public int MaxCharges => Mathf.Max(0, maxCharges);

        /// <summary>Raised whenever the charge count changes (drink, recharge, refill, restore).
        /// SaveSystem listens so charge changes mark the save dirty and persist on quit/continue.</summary>
        public event Action OnChargesChanged;

        /// <summary>Progress (0..1) toward the next charge. Returns 1 when the flask is already full.</summary>
        public float RechargeProgress =>
            charges >= MaxCharges || secondsPerCharge <= 0f
                ? 1f
                : Mathf.Clamp01(rechargeTimer / secondsPerCharge);

        /// <summary>
        /// Total flask fill across every charge, normalized to 0..1 for HUD use.
        /// Each available charge contributes one MaxCharges-sized step, while the active recharge
        /// smoothly fills the next step. A disabled recharge never displays a phantom partial charge.
        /// </summary>
        public float TotalFillNormalized
        {
            get
            {
                int maximum = MaxCharges;
                if (maximum <= 0)
                {
                    return 0f;
                }

                int available = Mathf.Clamp(charges, 0, maximum);
                float partialCharge = available < maximum && secondsPerCharge > 0f
                    ? Mathf.Clamp01(rechargeTimer / secondsPerCharge)
                    : 0f;
                return Mathf.Clamp01((available + partialCharge) / maximum);
            }
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            charges = MaxCharges; // start full
        }

        private void Update()
        {
            // Paused (class select / demo end screens): ignore input AND freeze recharge.
            if (Time.timeScale == 0f)
            {
                return;
            }

            Recharge();

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.digit1Key.wasPressedThisFrame)
            {
                TryDrink();
            }
        }

        private void Recharge()
        {
            if (charges >= MaxCharges || secondsPerCharge <= 0f)
            {
                rechargeTimer = 0f;
                return;
            }

            rechargeTimer += Time.deltaTime;
            // A long frame could fill more than one charge; grant them all.
            int before = charges;
            while (rechargeTimer >= secondsPerCharge && charges < MaxCharges)
            {
                rechargeTimer -= secondsPerCharge;
                charges++;
            }
            if (charges >= MaxCharges)
            {
                rechargeTimer = 0f;
            }
            if (charges != before)
            {
                OnChargesChanged?.Invoke();
            }
        }

        /// <summary>
        /// Drinks one charge: restores healFraction of MAX health. Does nothing when out of charges,
        /// dead, or already at full HP (so a charge is never wasted). Rapid drinking is allowed.
        /// Returns true when a charge was actually consumed.
        /// </summary>
        public bool TryDrink()
        {
            if (charges <= 0 || health == null || health.IsDead)
            {
                return false;
            }
            if (health.CurrentHealth >= health.MaxHealth)
            {
                return false; // already full - do not waste a charge
            }

            health.Heal(health.MaxHealth * healFraction);
            charges--;
            OnChargesChanged?.Invoke();
            return true;
        }

        /// <summary>Refills every charge at once. Called by the town healer NPC.</summary>
        public void RefillAll()
        {
            charges = MaxCharges;
            rechargeTimer = 0f;
            OnChargesChanged?.Invoke();
        }

        /// <summary>
        /// Restores the charge count (save/load), clamped to [0, MaxCharges], so charges persist across
        /// scene changes instead of refilling on every transition. Resets the recharge timer.
        /// </summary>
        public void SetCharges(int value)
        {
            charges = Mathf.Clamp(value, 0, MaxCharges);
            rechargeTimer = 0f;
            OnChargesChanged?.Invoke();
        }

        private void OnValidate()
        {
            if (maxCharges < 0) maxCharges = 0;
            if (secondsPerCharge < 0f) secondsPerCharge = 0f;
            healFraction = Mathf.Clamp01(healFraction);
        }
    }
}
