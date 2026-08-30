using UnityEngine;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Drives an enemy's Animator from its Rigidbody2D velocity: Speed switches Idle &lt;-&gt; Walk,
    /// DirX/DirY feed the 8-direction blend trees (written only while moving, so the last facing
    /// persists into Idle), and LocomotionPlayback scales the Walk cycle with the actual move
    /// speed so aura speed boosts also speed up the stride. Unlike PlayerAnimator there is no
    /// separate input intent to read - enemies move only through EnemyController's velocity
    /// writes, so velocity IS intent here.
    /// The controller asset comes from EnemyData.AnimatorController via Configure (called by
    /// EnemyController.ApplyDefinition); variants without one (placeholder tint art) keep a null
    /// controller and this component disables itself.
    /// Attach to: Enemy_Base.prefab (same GameObject as Rigidbody2D, SpriteRenderer, Animator
    /// and EnemyController).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class EnemyAnimator : MonoBehaviour
    {
        [Tooltip("Animator driven by this component. Defaults to the Animator on this GameObject.")]
        [SerializeField] private Animator animator;

        [Tooltip("Velocity source. Defaults to the Rigidbody2D on this GameObject.")]
        [SerializeField] private Rigidbody2D body;

        [Tooltip("Controller whose OnContactAttack event fires the attack swing. Defaults to the EnemyController on this GameObject.")]
        [SerializeField] private EnemyController controller;

        [Tooltip("Optional ranged attack whose OnProjectileFired event plays the same swing on every volley (Ash Caster). Defaults to the EnemyRangedAttack on this GameObject; melee-only variants simply have none.")]
        [SerializeField] private EnemyRangedAttack rangedAttack;

        [Tooltip("Velocity magnitude below this counts as standing still (stays Idle, keeps the last facing). World units/sec.")]
        [SerializeField] private float moveThreshold = 0.1f;

        [Tooltip("Walk playback multiplier lower clamp - a near-frozen walk cycle looks worse than a slow one.")]
        [SerializeField] private float minLocomotionPlayback = 0.5f;

        [Tooltip("Walk playback multiplier upper clamp so speed auras can never spin the legs absurdly fast.")]
        [SerializeField] private float maxLocomotionPlayback = 3f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");
        private static readonly int LocomotionPlaybackHash = Animator.StringToHash("LocomotionPlayback");
        private static readonly int AttackHash = Animator.StringToHash("Attack");

        // Definition move speed the Walk cycle's speed-ratio scales around.
        private float baseMoveSpeed = 2.5f;

        // Per-variant stride multiplier applied on top of the speed ratio (foot-slide fix,
        // owner report 2026-07-19: RotHound glided at 1x - half-scale legs need faster cycling).
        private float basePlayback = 1f;

        // Direct-rendered asymmetric sprite sets cannot visually interpolate across direction
        // boundaries. Selected variants quantize facing and retain the current sector until the
        // raw velocity clears a small angular margin, preventing steering jitter from swapping
        // entire sprite sheets every few physics steps.
        private bool useEightDirectionFacingHysteresis;
        private float directionHysteresisDegrees;
        private int facingSector;
        private bool facingSectorInitialized;

        private const int DirectionCount = 8;
        private const float DirectionSectorDegrees = 360f / DirectionCount;
        private const float DirectionHalfSectorDegrees = DirectionSectorDegrees * 0.5f;

        // Whether the assigned controller exposes the Attack trigger. Cached once in Configure:
        // firing SetTrigger on a missing parameter logs an editor warning PER HIT, and
        // locomotion-only variants (controller arrives before the attack set) simply skip the
        // swing until their Attack state lands.
        private bool hasAttackParameter;

        private void Awake()
        {
            ResolveReferences();
            // Variants without animation data (placeholder art) never animate: Configure is the
            // only path that turns this component on.
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                enabled = false;
            }
        }

        private void ResolveReferences()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (controller == null) controller = GetComponent<EnemyController>();
            if (rangedAttack == null) rangedAttack = GetComponent<EnemyRangedAttack>();
        }

        // Subscribed only while enabled, i.e. only for variants with a real controller asset -
        // placeholder-tint enemies never subscribe and never trigger swings. rangedAttack is
        // optional: melee-only variants have none and skip the volley hook entirely.
        private void OnEnable()
        {
            ResolveReferences();
            if (controller != null)
            {
                controller.OnContactAttack += HandleContactAttack;
            }
            if (rangedAttack != null)
            {
                rangedAttack.OnProjectileFired += HandleProjectileFired;
            }
        }

        private void OnDisable()
        {
            if (controller != null)
            {
                controller.OnContactAttack -= HandleContactAttack;
            }
            if (rangedAttack != null)
            {
                rangedAttack.OnProjectileFired -= HandleProjectileFired;
            }
        }

        /// <summary>Plays the one-shot attack swing aimed at the player: the landed contact hit
        /// supplies the direction, so the swing faces the player even while pressed against them
        /// (velocity is near zero in that case and the latched facing could be stale).</summary>
        private void HandleContactAttack(Vector2 direction)
        {
            PlayAttackSwing(direction);
        }

        /// <summary>Plays the same swing when a ranged volley actually leaves the caster
        /// (EnemyRangedAttack.OnProjectileFired) - presentation only, the projectile has
        /// already spawned on its own schedule.</summary>
        private void HandleProjectileFired(Vector2 direction)
        {
            PlayAttackSwing(direction);
        }

        // Shared contact/ranged path: faces the attack direction and fires the trigger. Skips
        // silently on controllers without an Attack parameter (locomotion-only variants).
        private void PlayAttackSwing(Vector2 direction)
        {
            if (animator == null || animator.runtimeAnimatorController == null || !hasAttackParameter)
            {
                return;
            }

            // Direct-rendered asymmetric sets must never blend two camera angles during a
            // swing. Movement already uses hysteresis, but a contact hit supplies its own raw
            // player direction; snap that direction immediately to the nearest authored sector
            // and latch it so the next velocity update continues from the attack facing.
            if (useEightDirectionFacingHysteresis && direction.sqrMagnitude > 0.0001f)
            {
                direction = QuantizeFacingToNearestDirection(direction);
            }

            animator.SetFloat(DirXHash, direction.x);
            animator.SetFloat(DirYHash, direction.y);
            animator.SetTrigger(AttackHash);
        }

        /// <summary>
        /// Applies roster data: assigns the variant's animator controller and captures its move
        /// speed as the Walk playback reference. Null data or a variant without a controller
        /// keeps the static placeholder sprite (component stays disabled).
        /// Called by EnemyController.ApplyDefinition (spawner or scene-placed Start).
        /// </summary>
        public void Configure(EnemyData data)
        {
            ResolveReferences();
            if (animator == null || data == null || data.AnimatorController == null)
            {
                if (animator != null)
                {
                    animator.runtimeAnimatorController = null;
                }
                enabled = false;
                return;
            }

            animator.runtimeAnimatorController = data.AnimatorController;
            baseMoveSpeed = Mathf.Max(0.1f, data.MoveSpeed);
            basePlayback = Mathf.Max(0.1f, data.LocomotionPlaybackMultiplier);
            useEightDirectionFacingHysteresis = data.UseEightDirectionFacingHysteresis;
            directionHysteresisDegrees = Mathf.Clamp(data.DirectionHysteresisDegrees, 0f, 22.4f);
            facingSectorInitialized = false;
            hasAttackParameter = false;
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == AttackHash
                    && parameter.type == AnimatorControllerParameterType.Trigger)
                {
                    hasAttackParameter = true;
                    break;
                }
            }
            enabled = true;
        }

        private void Update()
        {
            if (animator == null || body == null)
            {
                return;
            }

            Vector2 velocity = body.linearVelocity;
            float speed = velocity.magnitude;
            animator.SetFloat(SpeedHash, speed);

            if (speed > moveThreshold)
            {
                Vector2 direction = velocity / speed;
                if (useEightDirectionFacingHysteresis)
                {
                    direction = QuantizeFacingWithHysteresis(direction);
                }
                animator.SetFloat(DirXHash, direction.x);
                animator.SetFloat(DirYHash, direction.y);
                // Speed ratio (clamped) x per-variant stride multiplier: aura boosts still
                // speed the cycle, and small fast creatures cycle above the authored rate.
                animator.SetFloat(LocomotionPlaybackHash,
                    basePlayback * Mathf.Clamp(speed / baseMoveSpeed, minLocomotionPlayback, maxLocomotionPlayback));
            }
            else
            {
                // Parked at the variant's base rate while stationary so Walk never re-enters
                // at a stale ratio.
                animator.SetFloat(LocomotionPlaybackHash, basePlayback);
            }
        }

        private Vector2 QuantizeFacingWithHysteresis(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            int nearestSector = Mathf.RoundToInt(angle / DirectionSectorDegrees) % DirectionCount;
            if (!facingSectorInitialized)
            {
                facingSector = nearestSector;
                facingSectorInitialized = true;
            }
            else
            {
                float currentCenter = facingSector * DirectionSectorDegrees;
                float delta = Mathf.Abs(Mathf.DeltaAngle(currentCenter, angle));
                if (delta > DirectionHalfSectorDegrees + directionHysteresisDegrees)
                {
                    facingSector = nearestSector;
                }
            }

            float snappedRadians = facingSector * DirectionSectorDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(snappedRadians), Mathf.Sin(snappedRadians));
        }

        private Vector2 QuantizeFacingToNearestDirection(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            facingSector = Mathf.RoundToInt(angle / DirectionSectorDegrees) % DirectionCount;
            facingSectorInitialized = true;
            float snappedRadians = facingSector * DirectionSectorDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(snappedRadians), Mathf.Sin(snappedRadians));
        }
    }
}
