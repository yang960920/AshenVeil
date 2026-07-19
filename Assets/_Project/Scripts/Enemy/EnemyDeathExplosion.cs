using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.UI;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Ember Crawler behavior: detonates on death, damaging the player when inside the radius.
    /// Touching the player kills the crawler instantly, which triggers the same explosion -
    /// so its threat is the blast, not contact damage (keep ContactDamage 0 on its data).
    /// Dormant until EnemyController.ApplyDefinition configures a positive explosion damage.
    /// Attach to: Enemy_Base.prefab.
    /// </summary>
    [RequireComponent(typeof(EnemyController))]
    [RequireComponent(typeof(Health))]
    public class EnemyDeathExplosion : MonoBehaviour
    {
        private EnemyController controller;
        private Health ownHealth;
        private float damage;
        private float radius;
        private bool armed;

        private void Awake()
        {
            controller = GetComponent<EnemyController>();
            ownHealth = GetComponent<Health>();
        }

        private void OnEnable()
        {
            ownHealth.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            ownHealth.OnDied -= HandleDeath;
        }

        /// <summary>Arms the explosion from the enemy definition. Zero damage keeps it dormant.</summary>
        public void Configure(EnemyData data)
        {
            damage = data.ExplosionDamage;
            radius = data.ExplosionRadius;
            armed = damage > 0f && radius > 0f;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!armed || ownHealth.IsDead)
            {
                return;
            }

            // Touching the player triggers the suicide detonation via the normal death path.
            Health hit = collision.collider.GetComponentInParent<Health>();
            if (hit != null && hit == controller.TargetHealth)
            {
                ownHealth.TakeDamage(ownHealth.CurrentHealth);
            }
        }

        private void HandleDeath()
        {
            if (!armed)
            {
                return;
            }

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
