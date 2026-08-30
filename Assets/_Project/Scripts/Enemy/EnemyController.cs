using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Loot;
using AshenVeil.Core;
using AshenVeil.Progression;
using AshenVeil.UI;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Simple chaser enemy: moves toward the player and lands melee hits while the player is
    /// within Melee Range (proximity-based, NOT collision-callback-based - see TryMeleeAttack).
    /// The chase blends separation steering from nearby packmates with whisker-based flanking:
    /// a packmate on the direct lane (or a no-closing wedge) triggers a latched sideways detour
    /// toward the freer side, so crowds squeeze around blockers instead of queueing behind them.
    /// Detection needs line of sight; after losing aggro (player far, or leashed too far from
    /// its spawn point) the enemy walks back home, so rooms keep their packs and the safe entry
    /// area never accumulates dragged-out enemies.
    /// Attach to: Enemy_HollowThrall.prefab (requires Rigidbody2D and Health on the same GameObject).
    /// The non-trigger Collider2D still blocks movement physically, but no longer gates damage.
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

        [Tooltip("Distance from this enemy's pivot to the player within which melee hits land. Overwritten by the definition when one is applied.")]
        [SerializeField] private float meleeRange = 1.5f;

        [Header("Crowd Steering")]
        [Tooltip("Neighbor-scan radius for separation steering while chasing. Nearby enemies push this one sideways so packs fan out around blockers instead of queueing behind them (owner report 2026-07-19). 0 = legacy straight-line chase.")]
        [SerializeField] private float separationRadius = 0.9f;

        [Tooltip("How strongly neighbors push this enemy sideways while chasing (roughly 0..1.5). Higher = looser packs that flow around blockers more eagerly.")]
        [SerializeField] private float separationWeight = 0.7f;

        [Header("Detection")]
        [Tooltip("Distance at which an idle enemy notices the player and switches to combat. 0 = no gate: chase immediately (legacy / tight rooms). Overwritten by the definition when one is applied.")]
        [SerializeField] private float detectionRadius = 0f;

        [Tooltip("Distance beyond which an engaged enemy gives up and returns to idle after a short delay. 0 = never de-aggro (chase to death). Overwritten by the definition when one is applied.")]
        [SerializeField] private float deaggroRadius = 0f;

        [Tooltip("Normalized viewport inset on the left, right, and top. Idle enemies must be this far inside the gameplay camera before they can notice the player.")]
        [SerializeField, Range(0f, 0.25f)] private float viewEdgeInset = 0.02f;

        [Tooltip("Normalized viewport area hidden by the bottom HUD. Enemies behind this area stay dormant and cannot begin attacks.")]
        [SerializeField, Range(0f, 0.4f)] private float viewBottomInset = 0.18f;

        [Tooltip("Brief reaction time after first becoming visible before an enemy may start an attack. Chasing can begin immediately.")]
        [SerializeField] private float firstAttackDelay = 0.35f;

        private Rigidbody2D body;
        private Health ownHealth;
        private int obstacleMask;
        private Transform target;
        private Health targetHealth;
        private float attackTimer;
        private float keepDistance;
        private float speedBoostUntil;
        private float speedBoostMultiplier = 1f;
        private float rangedAttackMoveLockUntil;
        private bool definitionApplied;
        private Camera playerViewCamera;
        private float firstAttackReadyAt;
        private bool viewGateExempt;

        // Visibility is queried by melee, ranged, pulse, and aggro code during the same frame.
        // Cache the viewport projection so each enemy pays for it at most once per frame.
        private int visibilityCacheFrame = -1;
        private bool cachedPlayerViewVisibility;

        private enum AggroState { Idle, Combat, Returning }
        private AggroState aggroState = AggroState.Idle;
        private float deaggroTimer;

        // Spawn/scene position this enemy walks back to after losing aggro, so dragged-out packs
        // never squat in the entry area / safe rooms (owner report 2026-07-03).
        private Vector2 homePosition;
        private bool homeCaptured;

        // Boss adds (ForceCombat) have no meaningful home - never let the leash pull them out
        // of the boss fight.
        private bool leashExempt;

        // Straight-line return steering can wedge on walls/pillars (no pathfinding); track
        // progress so a stuck returner snaps home instead of grinding the wall forever.
        private Vector2 lastReturnPosition;
        private float returnStuckTimer;

        /// <summary>Seconds an engaged enemy must stay beyond Deaggro Radius before giving up.</summary>
        private const float DeaggroDelay = 3f;

        /// <summary>Distance to home at which a returning enemy is considered arrived.</summary>
        private const float HomeArriveDistance = 0.75f;

        /// <summary>Seconds of no return progress before the enemy snaps to home (wall wedge).</summary>
        private const float ReturnStuckTeleportDelay = 1.5f;

        /// <summary>Frames between line-of-sight raycasts. The linecast is the dominant per-frame
        /// physics cost with hundreds of live enemies on the 10x grid (every idle enemy in
        /// detection range casts); re-checking every few frames instead of every frame cuts that
        /// by the interval factor, and ~0.1s of extra detection latency is imperceptible.</summary>
        private const int LosCheckIntervalFrames = 6;

        private bool cachedLineOfSight;
        private int nextLosCheckFrame;

        /// <summary>Physics steps between neighbor scans for separation (staggered per instance,
        /// same discipline as the line-of-sight throttle): a ~60ms-stale push is invisible, and
        /// the overlap scan is the new dominant cost with hundreds of live enemies.</summary>
        private const int SeparationCheckIntervalSteps = 3;

        /// <summary>How far ahead (along the seek direction) the front whisker checks for a
        /// packmate body occupying the direct lane to the player.</summary>
        private const float FrontProbeDistance = 0.8f;

        /// <summary>Radius of the front whisker probe (roughly half a packmate body).</summary>
        private const float FrontProbeRadius = 0.35f;

        /// <summary>Minimum seconds a flank detour is held once started. Latching prevents the
        /// first design's flicker: the detour's own sideways motion must not cancel the detour.</summary>
        private const float FlankMinDuration = 0.6f;

        /// <summary>Lateral strength of the flank detour relative to the seek direction.</summary>
        private const float FlankWeight = 1.1f;

        /// <summary>Closing on the player by at least this much counts as real chase progress.</summary>
        private const float ProgressEpsilon = 0.05f;

        /// <summary>Seconds without closing on the player (while packmates are nearby) before a
        /// flank starts even when the whisker sees no direct blocker (diagonal wedges).</summary>
        private const float NoProgressFlankDelay = 0.3f;

        private readonly Collider2D[] separationBuffer = new Collider2D[8];
        private Vector2 cachedSeparation;
        private bool cachedFrontBlocked;
        private int cachedNeighborCount;
        private int separationStep;
        private int separationStagger;
        private float flankUntil;
        private float flankSide = 1f;
        private float bestDistanceToTarget = float.MaxValue;
        private float noProgressTimer;

        /// <summary>Current chase target (the player), or null before resolution.</summary>
        public Transform Target => target;

        /// <summary>The chase target's Health, used by the behavior components on this prefab.</summary>
        public Health TargetHealth => targetHealth;

        /// <summary>The currently applied roster definition, if any.</summary>
        public EnemyData Definition => definition;

        /// <summary>True only for enemies whose applied definition is explicitly elite.</summary>
        public bool IsElite => definition != null && definition.IsElite;

        /// <summary>True once this enemy has detected the player and entered combat. Behavior
        /// components (ranged, pulse) gate their attacks on this so idle enemies never harm the player.</summary>
        public bool IsInCombat => aggroState == AggroState.Combat;

        /// <summary>True when combat has started, the first-reaction delay has elapsed, and this
        /// enemy is inside the player's actual gameplay viewport. Forced-combat summons bypass
        /// the viewport gate because their encounter explicitly owns their activation.</summary>
        public bool CanStartAttack => aggroState == AggroState.Combat
            && Time.time >= firstAttackReadyAt
            && (viewGateExempt || IsInsidePlayerView());

        /// <summary>True while a ranged attack's authored motion owns movement. Exposed read-only
        /// for behavior verification; only BeginRangedAttackMovementLock can extend the lock.</summary>
        public bool IsRangedAttackMovementLocked => Time.time < rangedAttackMoveLockUntil;

        /// <summary>Raised when a contact hit actually lands on the player, with the normalized
        /// direction from this enemy to the player. EnemyAnimator plays the attack swing off
        /// this - presentation only; damage timing and cooldown are unchanged.</summary>
        public event System.Action<Vector2> OnContactAttack;

        /// <summary>Forces this enemy straight into combat (e.g. boss-summoned adds that should be
        /// hostile the instant they appear, regardless of detection radius). Also exempts it from
        /// the home leash - an add must never abandon the boss fight to walk back to its summon
        /// point when the player kites it around the boss room.</summary>
        public void ForceCombat()
        {
            aggroState = AggroState.Combat;
            deaggroTimer = 0f;
            leashExempt = true;
            viewGateExempt = true;
            firstAttackReadyAt = Time.time;
        }

        /// <summary>Returns this enemy to the pre-combat idle state. Public for reset/regeneration
        /// flows; currently unused (MapResetService destroys and respawns instead).</summary>
        public void ResetToIdle()
        {
            aggroState = AggroState.Idle;
            deaggroTimer = 0f;
            leashExempt = false;
            viewGateExempt = false;
            firstAttackReadyAt = 0f;
            flankUntil = 0f;
            noProgressTimer = 0f;
            bestDistanceToTarget = float.MaxValue;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            ownHealth = GetComponent<Health>();
            // 0 when the Obstacle layer does not exist; detection then falls back to distance-only.
            obstacleMask = LayerMask.GetMask("Obstacle");
            // Stagger the per-instance raycast cadence so a packed room does not fire all its
            // line-of-sight checks on the same frame (instance ids are effectively arbitrary).
            nextLosCheckFrame = Mathf.Abs(GetInstanceID()) % LosCheckIntervalFrames;
            separationStagger = Mathf.Abs(GetInstanceID()) % SeparationCheckIntervalSteps;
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
            // Home = where this enemy stood on its first frame: the spawner's ring point for
            // spawned instances (position is set at Instantiate), the authored spot for
            // scene-placed ones, the summon point for boss adds.
            homePosition = transform.position;
            homeCaptured = true;
            playerViewCamera = Camera.main;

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
        /// dormant behavior components (ranged attack, death explosion, aura, pulse, elite VFX).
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
            meleeRange = data.MeleeRange;
            keepDistance = data.KeepDistance;
            detectionRadius = data.DetectionRadius;
            deaggroRadius = data.DeaggroRadius;
            rangedAttackMoveLockUntil = 0f;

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

            LootDropper lootDropper = GetComponent<LootDropper>();
            if (lootDropper != null)
            {
                lootDropper.Configure(data.DropProfile);
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = data.Tint;
            }
            transform.localScale = new Vector3(data.Scale, data.Scale, 1f);

            EnemyAnimator enemyAnimator = GetComponent<EnemyAnimator>();
            if (enemyAnimator != null)
            {
                enemyAnimator.Configure(data);
            }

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

            EnemyDeathPresentation deathPresentation = GetComponent<EnemyDeathPresentation>();
            if (deathPresentation != null)
            {
                deathPresentation.Configure(data);
            }

            // Elite presentation is deliberately separate from the authored character sheets:
            // it persists across Idle/Walk/Attack, fades independently on death, and stays
            // completely absent from normal enemies. Add the component only to elite instances
            // so the common prefab pays no per-frame cost for ordinary roster entries.
            EliteAuraVfx eliteAuraVfx = GetComponent<EliteAuraVfx>();
            if (eliteAuraVfx != null || data.IsElite)
            {
                if (eliteAuraVfx == null)
                {
                    eliteAuraVfx = gameObject.AddComponent<EliteAuraVfx>();
                }
                eliteAuraVfx.Configure(data);
            }
        }

        /// <summary>Temporarily multiplies move speed (Cursed Captain aura). Refreshed by repeated calls.</summary>
        public void ApplySpeedBoost(float multiplier, float duration)
        {
            speedBoostMultiplier = Mathf.Max(1f, multiplier);
            speedBoostUntil = Time.time + Mathf.Max(0f, duration);
        }

        /// <summary>
        /// Stops this enemy immediately and holds it still for the ranged attack's authored
        /// motion. Repeated calls can only extend the current lock. Projectile timing, cooldown,
        /// damage and facing remain owned by EnemyRangedAttack/EnemyAnimator.
        /// </summary>
        public void BeginRangedAttackMovementLock(float duration)
        {
            if (duration <= 0f)
            {
                return;
            }

            rangedAttackMoveLockUntil = Mathf.Max(rangedAttackMoveLockUntil, Time.time + duration);
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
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

            UpdateAggroState();
            TryMeleeAttack();
        }

        /// <summary>
        /// Proximity melee: damages the player, on the attack cooldown, while the player is
        /// within Melee Range of this enemy's pivot. Replaces the OnCollisionEnter/Stay2D
        /// contact path (owner report 2026-07-19, BUG-011): after the feet-pivot art landed,
        /// the visual body no longer matches the 1x1 collider around the pivot, so enemies
        /// that LOOKED pressed against the player often had no collider contact - in a
        /// surrounding pack only the one enemy with real collider contact ever attacked.
        /// A distance check covers the whole visual touch ring and lets every front-ring enemy
        /// swing, while second-row enemies stay out of reach. Combat-gated: idle enemies stay
        /// harmless (they aggro via detection radius + line of sight long before melee range,
        /// and a wall-separated adjacent enemy never aggros, so it never hits through walls).
        /// </summary>
        private void TryMeleeAttack()
        {
            if (Time.timeScale == 0f || contactDamage <= 0f || attackTimer > 0f
                || ownHealth.IsDead || !CanStartAttack
                || target == null || targetHealth == null || targetHealth.IsDead)
            {
                return;
            }

            Vector2 toPlayer = (Vector2)target.position - (Vector2)transform.position;
            if (toPlayer.sqrMagnitude > meleeRange * meleeRange)
            {
                return;
            }

            // Route through the shared damage formula so player Defense (from equipment) mitigates melee hits.
            float finalDamage = DamageCalculator.Calculate(contactDamage, 1f, targetHealth.Defense);
            targetHealth.TakeDamage(finalDamage);
            // Player-received hits show numbers too (owner 2026-07-19: everything visible for
            // now; a Settings toggle separating dealt/received numbers is a planned feature).
            DamageTextPool.Spawn(target.position, finalDamage);
            attackTimer = attackCooldown;

            if (toPlayer.sqrMagnitude > 0.0001f)
            {
                OnContactAttack?.Invoke(toPlayer.normalized);
            }
        }

        /// <summary>
        /// Idle/Combat/Returning transitions. With detectionRadius == 0 the enemy is always in
        /// combat (legacy global chase, used only by explicit encounters). With a positive radius it
        /// idles until the player comes within detectionRadius, is inside the gameplay viewport,
        /// AND is in line of sight, then
        /// chases; if deaggroRadius is positive it gives up after staying beyond that radius from
        /// the player - OR beyond it from its own home (leash: a slowly-kited enemy must not be
        /// draggable across the map) - for DeaggroDelay seconds, then WALKS BACK to its home
        /// position instead of squatting where it stood (owner report 2026-07-03: dragged-out
        /// packs piled up in the entry area and left their room empty). A returning enemy
        /// re-engages when the player is close with line of sight. De-aggro itself stays
        /// distance-only: an enemy already in combat should not give up just because the player
        /// steps behind a pillar. Mirrors BossController.aggroRange.
        /// </summary>
        private void UpdateAggroState()
        {
            if (detectionRadius <= 0f)
            {
                if (aggroState != AggroState.Combat)
                {
                    EnterCombat(skipReactionDelay: true);
                }
                return;
            }

            if (target == null)
            {
                return;
            }

            float distance = Vector2.Distance(target.position, transform.position);
            // A corpse never acquires (or re-acquires) aggro; respawned players re-trigger it.
            bool targetAlive = targetHealth == null || !targetHealth.IsDead;

            if (aggroState == AggroState.Idle)
            {
                if (CanAcquireTarget(targetAlive, distance))
                {
                    EnterCombat(skipReactionDelay: false);
                }
                return;
            }

            if (aggroState == AggroState.Returning)
            {
                // The player caught up mid-return: fight again instead of walking home immune.
                if (CanAcquireTarget(targetAlive, distance))
                {
                    EnterCombat(skipReactionDelay: false);
                    return;
                }
                if (Vector2.Distance(homePosition, transform.position) <= HomeArriveDistance)
                {
                    aggroState = AggroState.Idle;
                }
                return;
            }

            // Combat: give up when the player stays far away - or when this enemy has strayed
            // too far from home (leash) - for long enough, then head back. The leash pauses
            // while the player is re-engageable (alive, in detection range, in sight): a
            // Returning flip would re-engage next frame anyway, and the 1-frame blip would
            // stutter movement and skip ranged/pulse attack ticks (review 2026-07-03).
            bool playerTooFar = deaggroRadius > 0f && distance > deaggroRadius;
            bool strayedTooFar = false;
            if (!playerTooFar && deaggroRadius > 0f && homeCaptured && !leashExempt
                && Vector2.Distance(homePosition, transform.position) > deaggroRadius)
            {
                strayedTooFar = !(targetAlive && distance <= detectionRadius && HasLineOfSight());
            }
            if (playerTooFar || strayedTooFar)
            {
                deaggroTimer += Time.deltaTime;
                if (deaggroTimer >= DeaggroDelay)
                {
                    aggroState = AggroState.Returning;
                    deaggroTimer = 0f;
                    returnStuckTimer = 0f;
                    lastReturnPosition = body != null ? body.position : (Vector2)transform.position;
                }
            }
            else
            {
                deaggroTimer = 0f;
            }
        }

        private bool CanAcquireTarget(bool targetAlive, float distance)
        {
            return targetAlive
                && distance <= detectionRadius
                && IsInsidePlayerView()
                && HasLineOfSight();
        }

        private void EnterCombat(bool skipReactionDelay)
        {
            aggroState = AggroState.Combat;
            deaggroTimer = 0f;
            firstAttackReadyAt = Time.time + (skipReactionDelay ? 0f : firstAttackDelay);
        }

        /// <summary>
        /// Uses the gameplay camera viewport rather than SpriteRenderer.isVisible, because the
        /// latter also counts the Scene view camera in the Editor. The larger bottom inset keeps
        /// enemies covered by the HUD from waking or beginning an attack before the player can
        /// actually see them. Line of sight remains a separate obstacle-layer test.
        /// </summary>
        private bool IsInsidePlayerView()
        {
            if (visibilityCacheFrame == Time.frameCount)
            {
                return cachedPlayerViewVisibility;
            }

            visibilityCacheFrame = Time.frameCount;
            if (playerViewCamera == null || !playerViewCamera.isActiveAndEnabled)
            {
                playerViewCamera = Camera.main;
            }

            if (playerViewCamera == null)
            {
                cachedPlayerViewVisibility = false;
                return false;
            }

            Vector3 viewport = playerViewCamera.WorldToViewportPoint(transform.position);
            float topEdge = 1f - viewEdgeInset;
            cachedPlayerViewVisibility = viewport.z > 0f
                && viewport.x >= viewEdgeInset && viewport.x <= topEdge
                && viewport.y >= viewBottomInset && viewport.y <= topEdge;
            return cachedPlayerViewVisibility;
        }

        /// <summary>
        /// True when no Obstacle-layer collider (walls, pillars, closed gates) blocks the straight
        /// line to the target. Detection is otherwise a pure distance check, so without this an
        /// idle enemy would aggro through room walls and get dragged into neighboring rooms
        /// (owner report 2026-07-03: mobs piling up in the dungeon entry room).
        /// </summary>
        private bool HasLineOfSight()
        {
            if (obstacleMask == 0)
            {
                return true;
            }

            // Throttled: the linecast runs at most once per LosCheckIntervalFrames per enemy
            // (and at most once per frame across this method's multiple call sites); between
            // checks the cached result is reused.
            if (Time.frameCount >= nextLosCheckFrame)
            {
                cachedLineOfSight = !Physics2D.Linecast(transform.position, target.position, obstacleMask);
                nextLosCheckFrame = Time.frameCount + LosCheckIntervalFrames;
            }
            return cachedLineOfSight;
        }

        private void FixedUpdate()
        {
            if (ownHealth.IsDead)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            // A projectile volley starts the authored attack motion in Update. Hold the body
            // still until that motion's data-driven duration ends, even if the target moves or
            // aggro flips to Returning in the meantime, so the sprite never attacks while sliding.
            if (IsRangedAttackMovementLocked)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            // Returning enemies walk home regardless of the player's state (even dead/gone).
            if (aggroState == AggroState.Returning)
            {
                Vector2 toHome = homePosition - body.position;
                if (toHome.sqrMagnitude <= HomeArriveDistance * HomeArriveDistance)
                {
                    body.linearVelocity = Vector2.zero;
                    // Arrival must flip to Idle here, not only in UpdateAggroState: that method
                    // early-outs when the target is gone, which would otherwise leave a returner
                    // with no player stuck in Returning forever.
                    aggroState = AggroState.Idle;
                    return;
                }

                // Straight-line steering wedges on walls/pillars (no pathfinding). When return
                // progress stalls, snap home instead of grinding the wall forever.
                float step = moveSpeed * Time.fixedDeltaTime;
                if (Vector2.Distance(body.position, lastReturnPosition) < step * 0.25f)
                {
                    returnStuckTimer += Time.fixedDeltaTime;
                    if (returnStuckTimer >= ReturnStuckTeleportDelay)
                    {
                        body.position = homePosition;
                        body.linearVelocity = Vector2.zero;
                        returnStuckTimer = 0f;
                        aggroState = AggroState.Idle;
                        return;
                    }
                }
                else
                {
                    returnStuckTimer = 0f;
                }
                lastReturnPosition = body.position;

                body.linearVelocity = toHome.normalized * moveSpeed;
                return;
            }

            // Stop moving while the player is gone / dead.
            if (target == null || (targetHealth != null && targetHealth.IsDead))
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
            float distanceToTarget = toTarget.magnitude;

            // Ranged variants hold position once inside their preferred distance.
            if (keepDistance > 0f && distanceToTarget <= keepDistance)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            float effectiveSpeed = Time.time < speedBoostUntil ? moveSpeed * speedBoostMultiplier : moveSpeed;
            Vector2 seek = toTarget / Mathf.Max(0.001f, distanceToTarget);
            UpdateSeparation(seek);

            // Within melee reach: stop driving into the player and hold the ring (separation
            // only, half speed) so attackers stand at reach and swing instead of shoving the
            // pile. 0.9 factor = hysteresis against oscillating on the reach boundary. The
            // exploder (contactDamage 0) is excluded - it must keep pressing in to detonate.
            if (contactDamage > 0f && keepDistance <= 0f && distanceToTarget <= meleeRange * 0.9f)
            {
                body.linearVelocity = cachedSeparation * (effectiveSpeed * 0.5f);
                bestDistanceToTarget = distanceToTarget;
                noProgressTimer = 0f;
                return;
            }

            UpdateFlank(seek, distanceToTarget);

            Vector2 steer = seek + cachedSeparation * separationWeight;
            if (Time.time < flankUntil)
            {
                Vector2 perpendicular = new Vector2(-seek.y, seek.x);
                steer += perpendicular * (flankSide * FlankWeight);
            }

            if (steer.sqrMagnitude < 0.0001f)
            {
                steer = seek;
            }
            body.linearVelocity = steer.normalized * effectiveSpeed;
        }

        /// <summary>
        /// Flank decision (owner pass 2026-07-19: the first stall-based slide reacted too slowly
        /// and flickered off the moment it moved). Progress is measured as CLOSING ON THE PLAYER
        /// - a queue creeping forward without closing counts as blocked. A packmate on the front
        /// whisker triggers a flank immediately; the no-progress timeout catches diagonal wedges
        /// the whisker misses, but only while packmates are nearby, so an open-field chase after
        /// a fleeing player never zigzags. Once started the detour is latched for
        /// FlankMinDuration so its own sideways motion cannot cancel it; on expiry it re-arms
        /// only if this enemy is still not closing.
        /// </summary>
        private void UpdateFlank(Vector2 seek, float distanceToTarget)
        {
            if (distanceToTarget < bestDistanceToTarget - ProgressEpsilon)
            {
                bestDistanceToTarget = distanceToTarget;
                noProgressTimer = 0f;
            }
            else
            {
                if (distanceToTarget > bestDistanceToTarget + 1.5f)
                {
                    // The player broke away (kiting, teleport): rebase so stale bests never
                    // brand a normal open-field chase as "not closing".
                    bestDistanceToTarget = distanceToTarget;
                }
                noProgressTimer += Time.fixedDeltaTime;
            }

            if (Time.time < flankUntil)
            {
                return;
            }

            bool wedged = cachedNeighborCount > 0 && noProgressTimer >= NoProgressFlankDelay;
            if (!cachedFrontBlocked && !wedged)
            {
                return;
            }

            flankSide = PickFreerSide(seek);
            flankUntil = Time.time + FlankMinDuration;
            noProgressTimer = 0f;
        }

        /// <summary>Samples packmate crowding on both sides of the seek direction and returns
        /// the freer side (+1 = left perpendicular, -1 = right; stable per-instance side on a
        /// tie). Runs only when a flank (re)starts, so the two extra scans stay rare.</summary>
        private float PickFreerSide(Vector2 seek)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(1 << gameObject.layer);
            filter.useTriggers = false;

            Vector2 perpendicular = new Vector2(-seek.y, seek.x);
            Vector2 basePoint = body.position + seek * (FrontProbeDistance * 0.7f);
            int left = CountOthers(basePoint + perpendicular * 0.7f, 0.45f, filter);
            int right = CountOthers(basePoint - perpendicular * 0.7f, 0.45f, filter);
            if (left == right)
            {
                return (Mathf.Abs(GetInstanceID()) & 1) == 0 ? 1f : -1f;
            }
            return left < right ? 1f : -1f;
        }

        /// <summary>Number of packmate colliders (excluding this enemy) overlapping the circle.
        /// Reuses the separation buffer; callers must consume results before the next scan.</summary>
        private int CountOthers(Vector2 point, float radius, ContactFilter2D filter)
        {
            int hits = Physics2D.OverlapCircle(point, radius, filter, separationBuffer);
            int others = 0;
            for (int i = 0; i < hits; i++)
            {
                if (separationBuffer[i] != null && separationBuffer[i].attachedRigidbody != body)
                {
                    others++;
                }
            }
            return others;
        }

        /// <summary>
        /// Neighbor push used by the combat chase: enemies within Separation Radius shove this
        /// one away/sideways with a linear falloff, so spread packs fan out. Also caches the
        /// neighbor count and the front-whisker result (a packmate body on the direct lane to
        /// the player) for the flank logic. Throttled and staggered like the line-of-sight
        /// raycast; cached results are reused between scans (worst-case staleness ~60ms).
        /// </summary>
        private void UpdateSeparation(Vector2 seek)
        {
            separationStep++;
            if ((separationStep + separationStagger) % SeparationCheckIntervalSteps != 0)
            {
                return;
            }

            cachedSeparation = Vector2.zero;
            cachedNeighborCount = 0;
            cachedFrontBlocked = false;
            if (separationRadius <= 0f)
            {
                return;
            }

            // Packmates share this enemy's own layer (same convention as EnemyAura).
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(1 << gameObject.layer);
            filter.useTriggers = false;

            int count = Physics2D.OverlapCircle(body.position, separationRadius, filter, separationBuffer);
            for (int i = 0; i < count; i++)
            {
                Collider2D other = separationBuffer[i];
                if (other == null || other.attachedRigidbody == body)
                {
                    continue;
                }

                cachedNeighborCount++;
                Vector2 away = body.position - (Vector2)other.transform.position;
                float distance = away.magnitude;
                if (distance < 0.01f)
                {
                    // Perfectly stacked (spawn overlap): pick a stable per-instance side.
                    away = (Mathf.Abs(GetInstanceID()) & 1) == 0 ? Vector2.right : Vector2.left;
                    distance = 0.01f;
                }
                cachedSeparation += (away / distance) * (1f - Mathf.Clamp01(distance / separationRadius));
            }
            cachedSeparation = Vector2.ClampMagnitude(cachedSeparation, 1.5f);

            // Front whisker (reuses the buffer - separation results are already consumed).
            cachedFrontBlocked = CountOthers(body.position + seek * FrontProbeDistance,
                FrontProbeRadius, filter) > 0;
        }

        private void HandleDeath()
        {
            AudioManager.Play(AudioCue.EnemyDeath);
            // The corpse flow (death anim + linger + fade) owns destruction when present;
            // prefabs without it (legacy Enemy_HollowThrall) keep the instant despawn.
            if (GetComponent<EnemyDeathPresentation>() == null)
            {
                Destroy(gameObject);
            }
        }

        private void OnValidate()
        {
            viewEdgeInset = Mathf.Clamp(viewEdgeInset, 0f, 0.25f);
            viewBottomInset = Mathf.Clamp(viewBottomInset, viewEdgeInset, 0.4f);
            firstAttackDelay = Mathf.Max(0f, firstAttackDelay);
        }
    }
}
