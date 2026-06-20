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

        [Header("Detection")]
        [Tooltip("Distance at which an idle enemy notices the player and switches to combat. 0 = no gate: chase immediately (legacy / tight rooms). Overwritten by the definition when one is applied.")]
        [SerializeField] private float detectionRadius = 0f;

        [Tooltip("Distance beyond which an engaged enemy gives up and returns to idle after a short delay. 0 = never de-aggro (chase to death). Overwritten by the definition when one is applied.")]
        [SerializeField] private float deaggroRadius = 0f;

        private Rigidbody2D body;
        private Health ownHealth;
        private Transform target;
        private Health targetHealth;
        private float attackTimer;
        private float keepDistance;
        private float speedBoostUntil;
        private float speedBoostMultiplier = 1f;
        private bool definitionApplied;

        private enum AggroState { Idle, Combat }
        private AggroState aggroState = AggroState.Idle;
        private float deaggroTimer;

        /// <summary>Seconds an engaged enemy must stay beyond Deaggro Radius before returning to idle.</summary>
        private const float DeaggroDelay = 3f;

        /// <summary>Current chase target (the player), or null before resolution.</summary>
        public Transform Target => target;

        /// <summary>The chase target's Health, used by the behavior components on this prefab.</summary>
        public Health TargetHealth => targetHealth;

        /// <summary>True once this enemy has detected the player and entered combat. Behavior
        /// components (ranged, pulse) gate their attacks on this so idle enemies never harm the player.</summary>
        public bool IsInCombat => aggroState == AggroState.Combat;

        /// <summary>Forces this enemy straight into combat (e.g. boss-summoned adds that should be
        /// hostile the instant they appear, regardless of detection radius).</summary>
        public void ForceCombat()
        {
            aggroState = AggroState.Combat;
            deaggroTimer = 0f;
        }

        /// <summary>Returns this enemy to the pre-combat idle state. Exposed for the map-reset
        /// (town respawn) flow so regenerated enemies start dormant again.</summary>
        public void ResetToIdle()
        {
            aggroState = AggroState.Idle;
            deaggroTimer = 0f;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }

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
            detectionRadius = data.DetectionRadius;
            deaggroRadius = data.DeaggroRadius;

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

            UpdateAggroState();
        }

        /// <summary>
        /// Idle/Combat transition. With detectionRadius == 0 the enemy is always in combat
        /// (legacy global chase, used for tight tutorial rooms). With a positive radius it idles
        /// until the player comes within detectionRadius, then chases; if deaggroRadius is positive
        /// it returns to idle after staying beyond that radius for DeaggroDelay seconds (the wider
        /// deaggro radius gives hysteresis that prevents flicker). Mirrors BossController.aggroRange.
        /// </summary>
        private void UpdateAggroState()
        {
            if (detectionRadius <= 0f)
            {
                aggroState = AggroState.Combat;
                return;
            }

            if (target == null)
            {
                return;
            }

            float distance = Vector2.Distance(target.position, transform.position);
            if (aggroState == AggroState.Idle)
            {
                if (distance <= detectionRadius)
                {
                    aggroState = AggroState.Combat;
                    deaggroTimer = 0f;
                }
                return;
            }

            // Combat: optionally give up when the player gets far enough away for long enough.
            if (deaggroRadius > 0f && distance > deaggroRadius)
            {
                deaggroTimer += Time.deltaTime;
                if (deaggroTimer >= DeaggroDelay)
                {
                    aggroState = AggroState.Idle;
                    deaggroTimer = 0f;
                }
            }
            else
            {
                deaggroTimer = 0f;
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

            // Idle enemies hold position until they detect the player (camera/detection-radius aggro).
            if (aggroState == AggroState.Idle)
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
