using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Simple chaser enemy: moves toward the player and deals contact damage on a cooldown.
    /// Attach to: Enemy_HollowThrall.prefab (requires Rigidbody2D and Health on the same GameObject).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Health))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Chase speed in world units per second.")]
        [SerializeField] private float moveSpeed = 2.5f;

        [Tooltip("Enemy stops moving when closer than this distance to the player.")]
        [SerializeField] private float stopDistance = 0.8f;

        [Header("Contact Attack")]
        [Tooltip("Damage dealt to the player per contact hit.")]
        [SerializeField] private float contactDamage = 8f;

        [Tooltip("Maximum distance to the player at which a contact hit can land.")]
        [SerializeField] private float attackRange = 1f;

        [Tooltip("Seconds between contact hits.")]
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
            ownHealth.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            ownHealth.OnDied -= HandleDeath;
        }

        private void Start()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                target = playerObject.transform;
                targetHealth = playerObject.GetComponent<Health>();
            }
            else
            {
                Debug.LogWarning("EnemyController could not find a GameObject tagged 'Player'.", this);
            }
        }

        private void Update()
        {
            if (attackTimer > 0f)
            {
                attackTimer -= Time.deltaTime;
            }

            if (target == null || ownHealth.IsDead || targetHealth == null || targetHealth.IsDead)
            {
                return;
            }

            float distance = Vector2.Distance(transform.position, target.position);
            if (distance <= attackRange && attackTimer <= 0f)
            {
                targetHealth.TakeDamage(contactDamage);
                attackTimer = attackCooldown;
            }
        }

        private void FixedUpdate()
        {
            if (target == null || ownHealth.IsDead)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            float distance = Vector2.Distance(transform.position, target.position);
            if (distance > stopDistance)
            {
                Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
                body.linearVelocity = direction * moveSpeed;
            }
            else
            {
                body.linearVelocity = Vector2.zero;
            }
        }

        private void HandleDeath()
        {
            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
