using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.UI;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Burning Warden elite behavior: a periodic fire pulse that damages the player while
    /// inside the radius. Dormant until configured with a positive damage.
    /// Attach to: Enemy_Base.prefab.
    /// </summary>
    [RequireComponent(typeof(EnemyController))]
    [RequireComponent(typeof(Health))]
    public class EnemyPulse : MonoBehaviour
    {
        private EnemyController controller;
        private Health ownHealth;
        private float damage;
        private float radius;
        private float interval;
        private float timer;

        /// <summary>Raised when the configured pulse fires. Presentation listeners only.</summary>
        public event System.Action OnPulse;

        private void Awake()
        {
            controller = GetComponent<EnemyController>();
            ownHealth = GetComponent<Health>();
            enabled = false;
        }

        /// <summary>Activates the pulse from the enemy definition. Zero damage keeps it dormant.</summary>
        public void Configure(EnemyData data)
        {
            damage = data.PulseDamage;
            radius = data.PulseRadius;
            interval = data.PulseInterval;
            timer = interval;
            enabled = damage > 0f && radius > 0f;
        }

        private void Update()
        {
            if (ownHealth.IsDead || !controller.CanStartAttack)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }
            timer = interval;
            OnPulse?.Invoke();

            Health target = controller.TargetHealth;
            if (target == null || target.IsDead)
            {
                return;
            }

            if (Vector2.Distance(target.transform.position, transform.position) <= radius)
            {
                float finalDamage = DamageCalculator.Calculate(damage, 1f, target.Defense);
                target.TakeDamage(finalDamage);
                // Player-received hits show numbers (owner 2026-07-19; Settings toggle later).
                DamageTextPool.Spawn(target.transform.position, finalDamage);
            }
        }
    }
}
