using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Core;
using AshenVeil.Progression;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Simple chaser enemy: moves toward the player and deals contact damage while touching it.
    /// Attach to: Enemy_HollowThrall.prefab (requires Rigidbody2D and Health on the same GameObject).
    /// Contact damage relies on non-trigger Collider2D components on both the enemy and the player.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Health))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Definition")]
        [Tooltip("Optional roster data applied in Start (or by the spawner via ApplyDefinition). When null, the serialized values below are used as-is.")]
        [SerializeField] private EnemyData definition;

        [Header("Movement")]
        [Tooltip("Chase speed in world units per second. Overwritten by the definition when one is applied.")]
        [SerializeField] private float moveSpeed = 2.5f;

        [Header("Contact Attack")]
        [Tooltip("Damage dealt to the player per contact hit. Overwritten by the definition when one is applied.")]
        [SerializeField] private float contactDamage = 8f;

        [Tooltip("Seconds between contact hits while touching the player. Overwritten by the definition when one is applied.")]
        [SerializeField] private float attackCooldown = 1f;

        private Rigidbody2D body;
        private Health ownHealth;
        private Transform target;
        private Health targetHealth;
        private float attackTimer;
        private float keepDistance;
        private float speedBoostUntil;
        private float speedBoostMultiplier = 1f;
        private bool definitionApplied;

        /// <summary>Current chase target (the player), or null before resolution.</summary>
        public Transform Target => target;

        /// <summary>The chase target's Health, used by the behavior components on this prefab.</summary>
        public Health TargetHealth => targetHealth;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            ownHealth = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (ownHealth != null)
            {
                ownHealth.OnDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (ownHealth != null)
            {
                ownHealth.OnDied -= HandleDeath;
            }
        }

        private void Start()
        {
            // Scene-placed variants: apply the inspector-assigned definition once.
            // Spawner-spawned instances already received ApplyDefinition right after Instantiate.
            if (definition != null && !definitionApplied)
            {
                ApplyDefinition(definition);
            }

            // Fallback: when no target has been injected by a spawner, search by the Player tag.
            // Future spawners should prefer SetTarget(...) instead of relying on this lookup.
            if (target != null)
            {
                return;
            }

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                target = playerObject.transform;
                targetHealth = playerObject.GetComponent<Health>();
                if (targetHealth == null)
                {
                    Debug.LogError("EnemyController found the player but it has no Health component; contact damage is disabled.", this);
                }
            }
            else
            {
                Debug.LogWarning("EnemyController could not find a GameObject tagged 'Player'.", this);
            }
        }

        /// <summary>
        /// Specializes this instance from roster data: stats into Health and this controller,
        /// XP into XpReward, tint/scale into the visuals, and behavior parameters into the
        /// dormant behavior components (ranged attack, death explosion, aura, pulse).
        /// Called by EnemySpawner right after Instantiate, or from Start for scene-placed enemies.
        /// </summary>
        public void ApplyDefinition(EnemyData data)
        {
            if (data == null)
            {
                return;
            }

            definition = data;
            definitionApplied = true;

            moveSpeed = data.MoveSpeed;
            contactDamage = data.ContactDamage;
            attackCooldown = data.AttackCooldown;
            keepDistance = data.KeepDistance;

            if (ownHealth == null)
            {
                ownHealth = GetComponent<Health>();
            }
            ownHealth.Configure(data.MaxHealth);
            ownHealth.SetDefense(data.Defense);

            XpReward xpReward = GetComponent<XpReward>();
            if (xpReward != null)
            {
                xpReward.Configure(data.XpReward);
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = data.Tint;
            }
            transform.localScale = new Vector3(data.Scale, data.Scale, 1f);

            EnemyRangedAttack ranged = GetComponent<EnemyRangedAttack>();
            if (ranged != null)
            {
                ranged.Configure(data);
            }

            EnemyDeathExplosion explosion = GetComponent<EnemyDeathExplosion>();
            if (explosion != null)
            {
                explosion.Configure(data);
            }

            EnemyAura aura = GetComponent<EnemyAura>();
            if (aura != null)
            {
                aura.Configure(data);
            }

            EnemyPulse pulse = GetComponent<EnemyPulse>();
            if (pulse != null)
            {
                pulse.Configure(data);
            }
        }

        /// <summary>Temporarily multiplies move speed (Cursed Captain aura). Refreshed by repeated calls.</summary>
        public void ApplySpeedBoost(float multiplier, float duration)
        {
            speedBoostMultiplier = Mathf.Max(1f, multiplier);
            speedBoostUntil = Time.time + Mathf.Max(0f, duration);
        }

        /// <summary>
        /// Injects the chase target from an external spawner. Call before or after Start();
        /// the Start() tag lookup is skipped when target is already assigned.
        /// </summary>
        public void SetTarget(Transform newTarget, Health newTargetHealth)
        {
            target = newTarget;
            targetHealth = newTargetHealth;
            if (newTarget != null && newTargetHealth == null)
            {
                Debug.LogError("EnemyController.SetTarget received a target with no Health; contact damage is disabled.", this);
            }
        }

        private void Update()
        {
            if (attackTimer > 0f)
            {
                attackTimer -= Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            // Stop moving once this enemy is dead or the player is gone / dead.
            if (target == null || ownHealth.IsDead || (targetHealth != null && targetHealth.IsDead))
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = (Vector2)target.position - (Vector2)transform.position;

            // Ranged variants hold position once inside their preferred distance.
            if (keepDistance > 0f && toTarget.magnitude <= keepDistance)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            float effectiveSpeed = Time.time < speedBoostUntil ? moveSpeed * speedBoostMultiplier : moveSpeed;

            // Move toward the player. The colliders themselves stop the enemy on contact.
            body.linearVelocity = toTarget.normalized * effectiveSpeed;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryContactDamage(collision.collider);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryContactDamage(collision.collider);
        }

        /// <summary>Damages the player, on a cooldown, while the enemy collider is touching the player.</summary>
        private void TryContactDamage(Collider2D other)
        {
            if (ownHealth.IsDead || targetHealth == null || targetHealth.IsDead || attackTimer > 0f)
            {
                return;
            }

            Health hitHealth = other.GetComponentInParent<Health>();
            if (hitHealth == targetHealth)
            {
                // Route through the shared damage formula so player Defense (from equipment) mitigates contact hits.
                float finalDamage = DamageCalculator.Calculate(contactDamage, 1f, targetHealth.Defense);
                targetHealth.TakeDamage(finalDamage);
                attackTimer = attackCooldown;
            }
        }

        private void HandleDeath()
        {
            AudioManager.Play(AudioCue.EnemyDeath);
            Destroy(gameObject);
        }
    }
}
