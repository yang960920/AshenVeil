using UnityEngine;
using AshenVeil.Combat;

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
        [Header("Movement")]
        [Tooltip("Chase speed in world units per second.")]
        [SerializeField] private float moveSpeed = 2.5f;

        [Header("Contact Attack")]
        [Tooltip("Damage dealt to the player per contact hit.")]
        [SerializeField] private float contactDamage = 8f;

        [Tooltip("Seconds between contact hits while touching the player.")]
        [SerializeField] private float attackCooldown = 1f;

        private Rigidbody2D body;
        private Health ownHealth;
        private Transform target;
        private Health targetHealth;
        private float attackTimer;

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

            // Move toward the player. The colliders themselves stop the enemy on contact.
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            body.linearVelocity = direction * moveSpeed;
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
            Destroy(gameObject);
        }
    }
}
