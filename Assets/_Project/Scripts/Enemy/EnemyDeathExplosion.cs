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
        /// <summary>
        /// The Ember Crawler self-destruct sequence reaches its damage frame after 21 charge
        /// frames at 80 ms each. AnimationEvents on every directional clip call the public
        /// damage hook at this exact time; Update keeps the same delay as a safe fallback if an
        /// Animator is absent or an event is stripped.
        /// </summary>
        public const float DamageFrameDelaySeconds = 1.68f;

        private EnemyController controller;
        private Health ownHealth;
        private float damage;
        private float radius;
        private bool armed;
        private bool pendingDetonation;
        private bool detonated;
        private float detonationTimer;
        private float pendingDamage;
        private Health pendingTarget;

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
            pendingDetonation = false;
            detonated = false;
            detonationTimer = 0f;
            pendingDamage = 0f;
            pendingTarget = null;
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
            if (!armed || pendingDetonation || detonated)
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
                // Preserve the existing gameplay decision at the moment of death: the same
                // target, range check and calculated damage are snapshotted now. Only the visual
                // application time moves to self-destruct frame 22, so a player who was already
                // caught cannot invalidate the old hit by walking away during the charge frames.
                pendingTarget = target;
                pendingDamage = DamageCalculator.Calculate(damage, 1f, target.Defense);
                pendingDetonation = true;
                detonationTimer = DamageFrameDelaySeconds;
            }
        }

        private void Update()
        {
            if (!pendingDetonation || detonated)
            {
                return;
            }

            detonationTimer -= Time.deltaTime;
            if (detonationTimer <= 0f)
            {
                ApplyExplosionDamageAtAnimationFrame();
            }
        }

        /// <summary>
        /// AnimationEvent entry point for self-destruct frame 22. Directional BlendTrees can
        /// evaluate more than one child around sector boundaries, so this method is deliberately
        /// idempotent: every duplicate event after the first is ignored.
        /// </summary>
        public void ApplyExplosionDamageAtAnimationFrame()
        {
            if (!pendingDetonation || detonated)
            {
                return;
            }

            detonated = true;
            pendingDetonation = false;
            Health target = pendingTarget;
            float finalDamage = pendingDamage;
            pendingTarget = null;
            pendingDamage = 0f;

            if (target == null || target.IsDead || finalDamage <= 0f)
            {
                return;
            }

            target.TakeDamage(finalDamage);
            // Player-received hits show numbers (owner 2026-07-19; Settings toggle later).
            DamageTextPool.Spawn(target.transform.position, finalDamage);
        }
    }
}
