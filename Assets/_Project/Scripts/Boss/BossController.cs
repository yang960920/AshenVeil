using System;
using System.Collections;
using System.Collections.Generic;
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
    /// (the demo ending listens) and OnBossDefeatedId (world progression / gates listen),
    /// drops loot via LootDropper, and grants XP via XpReward. It deactivates rather than
    /// destroys itself so ResetEncounter can re-arm it for the town field-regenerate loop.
    /// Attach to: Boss_Veilwarden.prefab (requires Health and Rigidbody2D).
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class BossController : MonoBehaviour
    {
        /// <summary>Raised once when the boss dies. The demo ending UI subscribes to this.</summary>
        public static event Action OnBossDefeated;

        /// <summary>Raised once when this boss dies, carrying its <see cref="BossId"/>. World/dungeon
        /// progression (DungeonProgress) listens to record the permanent clear that opens gates.</summary>
        public static event Action<string> OnBossDefeatedId;

        [Header("Identity")]
        [Tooltip("Localization key for the boss display name shown on the boss bar.")]
        [SerializeField] private string bossNameKey = "boss.veilwarden.name";

        [Tooltip("Stable id for this boss. Save data records it as a cleared-boss flag and DungeonGate.requiredBossId matches against it. Keep unique and unchanged once shipped.")]
        [SerializeField] private string bossId = DefaultBossId;

        /// <summary>Fallback id used when bossId is left blank, so a gate unlock / clear save never silently fails.</summary>
        private const string DefaultBossId = "veilwarden";

        [Header("Aggro / Movement")]
        [Tooltip("Distance at which the fight starts and the boss bar appears.")]
        [SerializeField] private float aggroRange = 8f;

        [Tooltip("Chase speed between patterns, in world units per second.")]
        [SerializeField] private float moveSpeed = 1.6f;

        [Header("Encounter Boundary")]
        [SerializeField] private bool restrictToArena;
        [SerializeField] private Rect arenaBounds;
        private Vector2 encounterOrigin;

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
        private SpriteRenderer spriteRenderer;
        private BossAnimator bossAnimator;
        private HitFlash hitFlash;
        private Color originalColor = Color.white;
        private Transform target;
        private Health targetHealth;
        private bool fighting;
        private bool phase2;
        private bool casting;
        private float patternTimer;
        private int patternIndex;
        private bool deathPhysicsSuspended;
        private bool bodyWasSimulated;
        private Collider2D[] deathColliders;
        private bool[] deathColliderEnabled;

        public bool IsDeathPresentationPlaying { get; private set; }
        public bool IsDefeated => ownHealth != null && ownHealth.IsDead;

        // Live Call the Hollow adds. They are ForceCombat/leash-exempt, so without explicit
        // cleanup they would chase the player forever after the boss is dead (BUG-008).
        private readonly List<EnemyController> summonedAdds = new List<EnemyController>();

        /// <summary>Stable identifier used by save data and DungeonGate to track this boss's clear.</summary>
        public string BossId => bossId;

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
            body = GetComponent<Rigidbody2D>();
            encounterOrigin = body.position;
            spriteRenderer = GetComponent<SpriteRenderer>();
            bossAnimator = GetComponent<BossAnimator>();
            hitFlash = GetComponent<HitFlash>();
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }

            // Runtime guard: a blank id would make the gate unlock and clear-save silently no-op.
            if (string.IsNullOrWhiteSpace(bossId))
            {
                Debug.LogWarning($"BossController on '{name}' has a blank bossId; falling back to '{DefaultBossId}'. Set a unique bossId in the inspector.", this);
                bossId = DefaultBossId;
            }
            else
            {
                bossId = bossId.Trim();
            }
        }

        private void OnEnable()
        {
            ownHealth.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            ownHealth.OnDied -= HandleDeath;
            IsDeathPresentationPlaying = false;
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
                if (targetHealth.IsDead) return;
                if ((!restrictToArena || arenaBounds.Contains(target.position))
                    && Vector2.Distance(target.position, transform.position) <= aggroRange)
                {
                    StartFight();
                }
                return;
            }

            if (restrictToArena && (targetHealth.IsDead || !arenaBounds.Contains(target.position)))
            {
                ResetEncounter();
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
                || (bossAnimator != null && bossAnimator.IsAttackPresentationPlaying)
                || (targetHealth != null && targetHealth.IsDead))
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            float speed = phase2 ? moveSpeed * phase2SpeedMultiplier : moveSpeed;
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            Vector2 velocity = direction * speed;
            if (restrictToArena)
            {
                Vector2 next = body.position + velocity * Time.fixedDeltaTime;
                next.x = Mathf.Clamp(next.x, arenaBounds.xMin, arenaBounds.xMax);
                next.y = Mathf.Clamp(next.y, arenaBounds.yMin, arenaBounds.yMax);
                velocity = (next - body.position) / Time.fixedDeltaTime;
            }
            body.linearVelocity = velocity;
        }

        private void StartFight()
        {
            fighting = true;
            BossHealthBarUI.Show(ownHealth, UiTextSource.Get(bossNameKey));
        }

        private void EnterPhase2()
        {
            phase2 = true;

            SetEncounterColor(new Color(0.85f, 0.15f, 0.3f, 1f));
        }

        private void SetEncounterColor(Color color, bool cancelFlash = false)
        {
            if (hitFlash != null) hitFlash.SetBaseColor(color, cancelFlash);
            else if (spriteRenderer != null) spriteRenderer.color = color;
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

            // Sprite presentation only: keep the existing telegraph and damage schedule.
            if (bossAnimator != null) bossAnimator.PlayCleave(direction, cleaveTelegraph);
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
                summonedAdds.Add(add);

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
            // Player-received hits show numbers (owner 2026-07-19; Settings toggle later).
            DamageTextPool.Spawn(targetHealth.transform.position, finalDamage);
        }

        private void HandleDeath()
        {
            StopAllCoroutines();
            casting = false;
            fighting = false;
            body.linearVelocity = Vector2.zero;

            // The Hollow die with their summoner. Destroy skips Health.OnDied, so the cleanup
            // grants no XP and drops no loot (BUG-008).
            DestroySummonedAdds();

            BossHealthBarUI.HideBar();
            IsDeathPresentationPlaying = bossAnimator != null && bossAnimator.TryPlayDeath();
            if (IsDeathPresentationPlaying)
            {
                SuspendDeathPhysics();
                StartCoroutine(FinishDeathPresentation());
            }
            // Progression, saves, XP and loot are not delayed by the visual death sequence.
            OnBossDefeated?.Invoke();
            OnBossDefeatedId?.Invoke(bossId);

            // Deactivate instead of Destroy so the encounter can be re-armed later via
            // ResetEncounter for the town-NPC field-regenerate loop (Docs/12 2026-06-20). The other
            // Health.OnDied handlers on this prefab (XpReward, LootDropper) run in this same event
            // invocation and act on the player / spawn standalone objects, so deactivating here is safe.
            if (!IsDeathPresentationPlaying && ownHealth.IsDead) gameObject.SetActive(false);
        }

        private IEnumerator FinishDeathPresentation()
        {
            yield return new WaitForSeconds(BossAnimator.DeathDurationSeconds);
            // Give the terminal pose a short on-screen hold before hiding the reusable boss.
            yield return new WaitForSeconds(0.25f);
            IsDeathPresentationPlaying = false;
            if (ownHealth.IsDead) gameObject.SetActive(false);
        }

        private void SuspendDeathPhysics()
        {
            if (deathPhysicsSuspended) return;
            bodyWasSimulated = body.simulated;
            deathColliders = GetComponentsInChildren<Collider2D>(true);
            deathColliderEnabled = new bool[deathColliders.Length];
            for (int i = 0; i < deathColliders.Length; i++)
            {
                deathColliderEnabled[i] = deathColliders[i].enabled;
                deathColliders[i].enabled = false;
            }
            body.simulated = false;
            deathPhysicsSuspended = true;
        }

        private void RestoreDeathPhysics()
        {
            if (!deathPhysicsSuspended) return;
            body.simulated = bodyWasSimulated;
            for (int i = 0; i < deathColliders.Length; i++)
                if (deathColliders[i] != null) deathColliders[i].enabled = deathColliderEnabled[i];
            deathColliders = null;
            deathColliderEnabled = null;
            deathPhysicsSuspended = false;
        }

        /// <summary>
        /// Re-arms a defeated boss for a re-fight (town-NPC field-regenerate flow). Reactivates the
        /// object, revives Health to full, clears phase/fight state, and restores the sprite tint so
        /// the next encounter starts clean. The boss idles until the player re-enters aggro range,
        /// just like a fresh scene load. Called by MapResetService.RegenerateField, which clears live
        /// enemies and re-bursts spawners around this call - this method resets boss state only.
        /// </summary>
        public void ResetEncounter()
        {
            StopAllCoroutines();
            IsDeathPresentationPlaying = false;
            RestoreDeathPhysics();
            if (fighting) BossHealthBarUI.HideBar();
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            if (bossAnimator != null) bossAnimator.ResetPresentation();

            // MapResetService.RegenerateField already destroys every live enemy scene-wide, but
            // ResetEncounter must also stand alone: stragglers from the last fight are cleaned up
            // here (already-destroyed entries are skipped by the null check).
            DestroySummonedAdds();

            ownHealth.Revive();
            ownHealth.Heal(ownHealth.MaxHealth);
            fighting = false;
            phase2 = false;
            casting = false;
            patternIndex = 0;
            patternTimer = patternInterval;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.position = encounterOrigin;
                transform.position = new Vector3(encounterOrigin.x, encounterOrigin.y, transform.position.z);
            }
            SetEncounterColor(originalColor, cancelFlash: true);
        }

        private void DestroySummonedAdds()
        {
            for (int i = 0; i < summonedAdds.Count; i++)
            {
                if (summonedAdds[i] != null)
                {
                    Destroy(summonedAdds[i].gameObject);
                }
            }
            summonedAdds.Clear();
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            // Trim stray whitespace and recover a blank id so the gate/save link never breaks silently.
            bossId = string.IsNullOrWhiteSpace(bossId) ? DefaultBossId : bossId.Trim();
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
