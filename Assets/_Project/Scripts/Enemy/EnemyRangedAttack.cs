using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Fires a projectile at the chase target on a cooldown while it is inside fire range.
    /// Dormant until EnemyController.ApplyDefinition configures it with a positive damage
    /// (Bone Archer, Ash Caster). Uses the shared ProjectilePool; the projectile's target mask
    /// is the chase target's layer, so enemy shots ignore other enemies.
    /// Attach to: Enemy_Base.prefab.
    /// </summary>
    [RequireComponent(typeof(EnemyController))]
    [RequireComponent(typeof(Health))]
    public class EnemyRangedAttack : MonoBehaviour
    {
        private EnemyController controller;
        private Health ownHealth;
        private float damage;
        private float speed;
        private float cooldown;
        private float fireRange;
        private float cooldownTimer;
        private float moveLockDuration;

        // Optional variant-exclusive projectile art (EnemyData.ProjectileSprite); null keeps the
        // shared pool visual, so only variants with their own art (Ash Caster) look different.
        private Sprite projectileSprite;

        /// <summary>
        /// Raised once per volley, right after the projectile spawn call, with the normalized
        /// fire direction. Presentation-only hook (EnemyAnimator plays the Attack swing from
        /// it); it never fires while out of range, cooling down, targetless or dead, and
        /// subscribing changes no gameplay timing.
        /// </summary>
        public event System.Action<Vector2> OnProjectileFired;

        private void Awake()
        {
            controller = GetComponent<EnemyController>();
            ownHealth = GetComponent<Health>();
            enabled = false;
        }

        /// <summary>Activates the ranged attack from the enemy definition. Zero damage keeps it dormant.</summary>
        public void Configure(EnemyData data)
        {
            damage = data.ProjectileDamage;
            speed = data.ProjectileSpeed;
            cooldown = data.ProjectileCooldown;
            fireRange = data.FireRange;
            moveLockDuration = data.RangedAttackMoveLockDuration;
            projectileSprite = data.ProjectileSprite;
            enabled = damage > 0f && fireRange > 0f;
        }

        private void Update()
        {
            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
            }

            if (ownHealth.IsDead || !controller.CanStartAttack || controller.Target == null
                || controller.TargetHealth == null || controller.TargetHealth.IsDead)
            {
                return;
            }

            Vector2 toTarget = controller.Target.position - transform.position;
            if (toTarget.magnitude > fireRange || cooldownTimer > 0f)
            {
                return;
            }

            int targetMask = 1 << controller.Target.gameObject.layer;
            ProjectilePool.SpawnSpread(transform.position, toTarget, 1, 0f,
                damage, 1f, speed, fireRange + 2f, targetMask, projectileSprite);
            cooldownTimer = cooldown;
            controller.BeginRangedAttackMovementLock(moveLockDuration);
            OnProjectileFired?.Invoke(toTarget.normalized);
        }
    }
}
