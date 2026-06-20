using System;
using System.Collections;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Progression;
using AshenVeil.UI;

namespace AshenVeil.Boss
{
    /// <summary>
    /// The Veilwarden demo boss (Docs/08). Idles until the player enters aggro range, then
    /// shows the screen-top boss bar and cycles three telegraphed patterns:
    /// Cleaving Arc (wide frontal box), Ashfall Circle (ground circles that explode), and
    /// Call the Hollow (summons adds via the roster system). At 50% HP it enters phase 2:
    /// faster patterns, faster movement, and extra circles. Death raises OnBossDefeated
    /// (the demo ending listens), drops loot via LootDropper, and grants XP via XpReward.
    /// Attach to: Boss_Veilwarden.prefab (requires Health and Rigidbody2D).
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class BossController : MonoBehaviour
    {
        /// <summary>Raised once when the boss dies. The demo ending UI subscribes to this.</summary>
        public static event Action OnBossDefeated;

        [Header("Identity")]
        [Tooltip("Localization key for the boss display name shown on the boss bar.")]
        [SerializeField] private string bossNameKey = "boss.veilwarden.name";

        [Header("Aggro / Movement")]
        [Tooltip("Distance at which the fight starts and the boss bar appears.")]
        [SerializeField] private float aggroRange = 8f;

        [Tooltip("Chase speed between patterns, in world units per second.")]
        [SerializeField] private float moveSpeed = 1.6f;

        [Header("Pattern Timing")]
        [Tooltip("Seconds between pattern casts (phase 1).")]
        [SerializeField] private float patternInterval = 3.5f;

        [Tooltip("Ground marker prefab shown before each hit lands.")]
        [SerializeField] private AreaTelegraph telegraphPrefab;

        [Header("Pattern 1 - Cleaving Arc")]
        [Tooltip("Cleave damage before the player's defense.")]
        [SerializeField] private float cleaveDamage = 20f;

        [Tooltip("Cleave reach in front of the boss.")]
        [SerializeField] private float cleaveLength = 3.5f;

        [Tooltip("Cleave width perpendicular to the facing direction.")]
        [SerializeField] private float cleaveWidth = 4f;

        [Tooltip("Telegraph duration before the cleave lands.")]
        [SerializeField] private float cleaveTelegraph = 0.9f;

        [Header("Pattern 2 - Ashfall Circle")]
        [Tooltip("Number of circles in phase 1.")]
        [SerializeField] private int circleCount = 3;

        [Tooltip("Damage per circle before the player's defense. A player inside several circles is hit once per volley.")]
        [SerializeField] private float circleDamage = 16f;

        [Tooltip("Radius of each circle.")]
        [SerializeField] private float circleRadius = 1.6f;

        [Tooltip("Telegraph duration before the circles explode.")]
        [SerializeField] private float circleTelegraph = 1f;

        [Tooltip("Max random scatter of extra circles around the player.")]
        [SerializeField] private float circleScatter = 2.5f;

        [Header("Pattern 3 - Call the Hollow")]
        [Tooltip("Enemy prefab summoned by the boss. Assign Enemy_Base.prefab.")]
        [SerializeField] private EnemyController addPrefab;

        [Tooltip("Roster definition applied to summoned adds. Assign EnemyData_HollowThrall.")]
        [SerializeField] private EnemyData addData;

        [Tooltip("Adds per summon cast.")]
        [SerializeField] private int addCount = 3;

        [Header("Phase 2 (at 50% HP)")]
        [Tooltip("Health fraction at which phase 2 starts.")]
        [SerializeField] private float phase2HealthFraction = 0.5f;

        [Tooltip("Pattern interval multiplier in phase 2 (lower = faster).")]
        [SerializeField] private float phase2IntervalMultiplier = 0.65f;

        [Tooltip("Extra Ashfall circles in phase 2.")]
        [SerializeField] private int phase2ExtraCircles = 2;

        [Tooltip("Move speed multiplier in phase 2.")]
        [SerializeField] private float phase2SpeedMultiplier = 1.35f;

        private Health ownHealth;
        private Rigidbody2D body;
        private Transform target;
        private Health targetHealth;
        private bool fighting;
        private bool phase2;
        private bool casting;
        private float patternTimer;
        private int patternIndex;

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
            body = GetComponent<Rigidbody2D>();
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
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                targetHealth = player.GetComponent<Health>();
            }
            else
            {
                Debug.LogWarning("BossController found no GameObject tagged 'Player'; the fight will never start.", this);
            }

            patternTimer = patternInterval;
        }

        private void Update()
        {
            if (ownHealth.IsDead || target == null || targetHealth == null)
            {
                return;
            }

            if (!fighting)
            {
                if (Vector2.Distance(target.position, transform.position) <= aggroRange)
                {
                    StartFight();
                }
                return;
            }

            if (!phase2 && ownHealth.CurrentHealth <= ownHealth.MaxHealth * phase2HealthFraction)
            {
                EnterPhase2();
            }

            if (targetHealth.IsDead || casting)
            {
                return;
            }

            patternTimer -= Time.deltaTime;
            if (patternTimer <= 0f)
            {
                StartCoroutine(RunPattern(patternIndex));
                patternIndex = (patternIndex + 1) % 3;
                patternTimer = phase2 ? patternInterval * phase2IntervalMultiplier : patternInterval;
            }
        }

        private void FixedUpdate()
        {
            if (!fighting || ownHealth.IsDead || casting || target == null
                || (targetHealth != null && targetHealth.IsDead))
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            float speed = phase2 ? moveSpeed * phase2SpeedMultiplier : moveSpeed;
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            body.linearVelocity = direction * speed;
        }

        private void StartFight()
        {
            fighting = true;
            BossHealthBarUI.Show(ownHealth, UiTextSource.Get(bossNameKey));
        }

        private void EnterPhase2()
        {
            phase2 = true;

            // Visual cue: shift the placeholder sprite toward red.
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.85f, 0.15f, 0.3f, 1f);
            }
        }

        private IEnumerator RunPattern(int index)
        {
            casting = true;
            switch (index)
            {
                case 0:
                    yield return CleavingArc();
                    break;
                case 1:
                    yield return AshfallCircles();
                    break;
                case 2:
                    yield return CallTheHollow();
                    break;
            }
            casting = false;
        }

        private IEnumerator CleavingArc()
        {
            // Capture the facing at telegraph time so the player can dodge sideways.
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            if (direction == Vector2.zero)
            {
                direction = Vector2.right;
            }
            Vector2 center = (Vector2)transform.position + direction * (cleaveLength * 0.5f + 1f);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            SpawnTelegraph(center, new Vector2(cleaveLength, cleaveWidth), angle, cleaveTelegraph);
            yield return new WaitForSeconds(cleaveTelegraph);

            if (IsPlayerInBox(center, cleaveLength, cleaveWidth, angle))
            {
                DamagePlayer(cleaveDamage);
            }
        }

        private IEnumerator AshfallCircles()
        {
            int count = circleCount + (phase2 ? phase2ExtraCircles : 0);
            var centers = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                // First circle on the player, the rest scattered around them.
                Vector2 offset = i == 0 ? Vector2.zero : UnityEngine.Random.insideUnitCircle * circleScatter;
                centers[i] = (Vector2)target.position + offset;
                SpawnTelegraph(centers[i], Vector2.one * (circleRadius * 2f), 0f, circleTelegraph);
            }

            yield return new WaitForSeconds(circleTelegraph);

            for (int i = 0; i < count; i++)
            {
                if (Vector2.Distance(target.position, centers[i]) <= circleRadius + 0.4f)
                {
                    DamagePlayer(circleDamage);
                    break; // One hit per volley even when circles overlap.
                }
            }
        }

        private IEnumerator CallTheHollow()
        {
            if (addPrefab == null)
            {
                yield break;
            }

            PlayerProgression progression = target.GetComponent<PlayerProgression>();
            for (int i = 0; i < addCount; i++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle.normalized * 2f;
                EnemyController add = Instantiate(addPrefab, (Vector2)transform.position + offset, Quaternion.identity);
                if (addData != null)
                {
                    add.ApplyDefinition(addData);
                }
                add.SetTarget(target, targetHealth);
                add.ForceCombat(); // summoned adds are hostile the instant they appear, regardless of detection radius

                XpReward xpReward = add.GetComponent<XpReward>();
                if (xpReward != null && progression != null)
                {
                    xpReward.SetTarget(progression);
                }

                yield return new WaitForSeconds(0.25f);
            }
        }

        private void SpawnTelegraph(Vector2 center, Vector2 size, float angle, float duration)
        {
            if (telegraphPrefab == null)
            {
                return;
            }

            AreaTelegraph telegraph = Instantiate(telegraphPrefab);
            telegraph.Show(center, size, angle, duration);
        }

        private bool IsPlayerInBox(Vector2 center, float length, float width, float angleDegrees)
        {
            Vector2 local = Quaternion.Euler(0f, 0f, -angleDegrees) * ((Vector2)target.position - center);
            return Mathf.Abs(local.x) <= length * 0.5f + 0.4f && Mathf.Abs(local.y) <= width * 0.5f + 0.4f;
        }

        private void DamagePlayer(float amount)
        {
            if (targetHealth == null || targetHealth.IsDead)
            {
                return;
            }

            float finalDamage = DamageCalculator.Calculate(amount, 1f, targetHealth.Defense);
            targetHealth.TakeDamage(finalDamage);
        }

        private void HandleDeath()
        {
            StopAllCoroutines();
            casting = false;
            fighting = false;
            body.linearVelocity = Vector2.zero;

            BossHealthBarUI.HideBar();
            OnBossDefeated?.Invoke();
            Destroy(gameObject);
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (aggroRange < 1f) aggroRange = 1f;
            if (moveSpeed < 0f) moveSpeed = 0f;
            if (patternInterval < 0.5f) patternInterval = 0.5f;
            if (cleaveDamage < 0f) cleaveDamage = 0f;
            if (cleaveLength < 0.5f) cleaveLength = 0.5f;
            if (cleaveWidth < 0.5f) cleaveWidth = 0.5f;
            if (cleaveTelegraph < 0.2f) cleaveTelegraph = 0.2f;
            if (circleCount < 1) circleCount = 1;
            if (circleDamage < 0f) circleDamage = 0f;
            if (circleRadius < 0.3f) circleRadius = 0.3f;
            if (circleTelegraph < 0.2f) circleTelegraph = 0.2f;
            if (circleScatter < 0f) circleScatter = 0f;
            if (addCount < 0) addCount = 0;
            phase2HealthFraction = Mathf.Clamp(phase2HealthFraction, 0.05f, 0.95f);
            if (phase2IntervalMultiplier < 0.2f) phase2IntervalMultiplier = 0.2f;
            if (phase2ExtraCircles < 0) phase2ExtraCircles = 0;
            if (phase2SpeedMultiplier < 1f) phase2SpeedMultiplier = 1f;
        }
    }
}
