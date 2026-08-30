using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Player
{
    /// <summary>
    /// Drives the player's Animator from gameplay intent (not raw physics, so enemy shoves never
    /// trigger movement):
    /// - Speed from PlayerMovement's planned (input) velocity (Idle &lt;-&gt; Walk),
    /// - LocomotionPlayback: the Walk state's speed multiplier, scaled from the planned speed
    ///   (playbackAtReference * speed / referenceSpeed, clamped) so the stride tracks the world
    ///   speed and future move-speed gear; parked at 1 while stationary,
    /// - DirX/DirY: the normalized travel direction feeding the 8-direction Walk blend tree
    ///   (latched while moving so the heading survives input flicker),
    /// - "Attack" trigger when PlayerAttack swings (one-shot 8-direction attack tree, aimed at
    ///   the cursor via DirX/DirY so the sprite matches the locked hit-box direction),
    /// - "Dead" bool from Health (one-shot 8-direction death tree that falls toward the last
    ///   facing and holds the final frame; returns to Idle on revive),
    /// - QSkill/BuffSkill/RSkill triggers from SkillCaster's committed-action events; R keeps the
    ///   last facing while its delivered frames perform the full visual 360-degree rotation,
    /// - facing (flipX): inert while all four states are directional — kept only so a future
    ///   side-view state (or the legacy fallback clips) would mirror east/west again.
    /// Attach to: Player.prefab (same GameObject as Rigidbody2D, SpriteRenderer, Animator,
    /// PlayerMovement, PlayerAim, PlayerAttack and Health). Auto-wired by
    /// AshenVeil &gt; Sprites &gt; Apply Berserker Animator To Player.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        [Tooltip("Animator driven by this component. Defaults to the Animator on this GameObject.")]
        [SerializeField] private Animator animator;

        [Tooltip("Movement whose planned (input) velocity drives Speed and walk facing. Defaults to the PlayerMovement here.")]
        [SerializeField] private PlayerMovement movement;

        [Tooltip("Aim used to face the cursor while attacking. Defaults to the PlayerAim here.")]
        [SerializeField] private PlayerAim aim;

        [Tooltip("Sprite flipped on X to face left/right. Defaults to the SpriteRenderer here.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Attack source; its OnAttacked event fires the Attack trigger. Defaults to the PlayerAttack here.")]
        [SerializeField] private PlayerAttack attack;

        [Tooltip("Skill caster; its committed-skill events fire QSkill, BuffSkill and RSkill triggers. Defaults to the SkillCaster here.")]
        [SerializeField] private SkillCaster caster;

        [Tooltip("Health whose IsDead drives the Dead bool. Defaults to the Health here.")]
        [SerializeField] private Health health;

        [Tooltip("Fallback velocity source if PlayerMovement is missing. Defaults to the Rigidbody2D here.")]
        [SerializeField] private Rigidbody2D body;

        [Tooltip("Planned speed below this counts as standing still (stays Idle, no facing flip). World units/sec.")]
        [SerializeField] private float moveThreshold = 0.1f;

        [Tooltip("How long after an attack starts the facing stays locked to the cursor. Match the attack clip length (~0.85s).")]
        [SerializeField] private float attackFaceDuration = 0.85f;

        [Tooltip("Anchor speed (world units/sec) at which Walk plays at exactly the reference playback below. The owner-approved stride ratio was measured at 5 with playback 2 - do NOT retune this when the class moveSpeed changes, or the matched ratio breaks.")]
        [Min(0.01f)]
        [SerializeField] private float locomotionReferenceMoveSpeed = 5f;

        [Tooltip("Walk playback multiplier applied at the reference move speed (1 = authored 24fps cycle). Foot-slide mitigation; 2.0 is an experimental starting value, tune in Play Mode.")]
        [Min(0.1f)]
        [SerializeField] private float locomotionPlaybackAtReferenceSpeed = 2f;

        [Tooltip("Upper clamp for the Walk playback multiplier so move-speed gear can never spin the legs absurdly fast.")]
        [Min(0.1f)]
        [SerializeField] private float maxLocomotionPlayback = 4f;

        // Never let the Walk playback multiplier reach 0: a paused walk cycle would freeze the
        // sprite mid-stride while the body keeps moving (worse than the slide it mitigates).
        private const float MinLocomotionPlayback = 0.1f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int LocomotionPlaybackHash = Animator.StringToHash("LocomotionPlayback");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");
        private static readonly int AttackSpeedHash = Animator.StringToHash("AttackSpeed");
        private static readonly int QSkillHash = Animator.StringToHash("QSkill");
        private static readonly int QSkillSpeedHash = Animator.StringToHash("QSkillSpeed");
        private static readonly int QSkillStateHash = Animator.StringToHash("QSkill");
        private static readonly int BuffSkillHash = Animator.StringToHash("BuffSkill");
        private static readonly int BuffSkillStateHash = Animator.StringToHash("BuffSkill");
        private static readonly int RSkillHash = Animator.StringToHash("RSkill");
        private static readonly int RSkillSpeedHash = Animator.StringToHash("RSkillSpeed");
        private static readonly int RSkillStateHash = Animator.StringToHash("RSkill");
        private static readonly int WalkStateHash = Animator.StringToHash("Walk");
        private static readonly int IdleStateHash = Animator.StringToHash("Idle");
        private static readonly int AttackStateHash = Animator.StringToHash("Attack");
        private static readonly int DeathStateHash = Animator.StringToHash("Death");

        private bool facingLeft;
        private float attackFaceTimer;

        private void Reset()
        {
            ResolveReferences();
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnEnable()
        {
            ResolveReferences();
            if (attack != null)
            {
                attack.OnAttacked += HandleAttacked;
            }
            if (caster != null)
            {
                caster.OnLeapStarted += HandleLeapStarted;
                caster.OnBuffCastStarted += HandleBuffCastStarted;
                caster.OnRadialCastStarted += HandleRadialCastStarted;
            }
        }

        private void OnDisable()
        {
            if (attack != null)
            {
                attack.OnAttacked -= HandleAttacked;
            }
            if (caster != null)
            {
                caster.OnLeapStarted -= HandleLeapStarted;
                caster.OnBuffCastStarted -= HandleBuffCastStarted;
                caster.OnRadialCastStarted -= HandleRadialCastStarted;
            }
        }

        private void ResolveReferences()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (movement == null) movement = GetComponent<PlayerMovement>();
            if (caster == null) caster = GetComponent<SkillCaster>();
            if (aim == null) aim = GetComponent<PlayerAim>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (attack == null) attack = GetComponent<PlayerAttack>();
            if (health == null) health = GetComponent<Health>();
            if (body == null) body = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (animator == null)
            {
                return;
            }

            // Intent, not physics: an enemy ramming the player must not read as "walking".
            Vector2 planned = movement != null ? movement.PlannedVelocity
                : (body != null ? body.linearVelocity : Vector2.zero);

            animator.SetFloat(SpeedHash, planned.magnitude);

            // Foot-slide mitigation: only the Walk state binds LocomotionPlayback as its speed
            // multiplier, so the stride tracks the planned world speed (and any move-speed gear)
            // instead of always playing the authored 24fps cycle. Parked at 1 while stationary so
            // Walk never re-enters at a stale rate. Animator.speed (global) is never touched.
            float locomotionPlayback = 1f;
            if (planned.magnitude > moveThreshold)
            {
                locomotionPlayback = locomotionPlaybackAtReferenceSpeed * planned.magnitude
                    / Mathf.Max(0.01f, locomotionReferenceMoveSpeed);
            }
            animator.SetFloat(LocomotionPlaybackHash,
                Mathf.Clamp(locomotionPlayback, MinLocomotionPlayback, maxLocomotionPlayback));

            // Attack-speed items scale the swing: the Attack state's speed multiplier reads this
            // parameter, so the animation always matches PlayerAttack's scaled timers.
            animator.SetFloat(AttackSpeedHash, attack != null ? attack.AttackSpeed : 1f);
            animator.SetFloat(QSkillSpeedHash, caster != null ? caster.LeapAnimationSpeed : 1f);
            animator.SetFloat(RSkillSpeedHash, caster != null ? caster.RadialAnimationSpeed : 1f);

            // 8-direction heading: written only while there is real input, so the last direction
            // persists into the Walk/Idle trees. Frozen during the committed melee swing and the
            // Q leap — both aimed at the cursor, and script order must not overwrite that.
            if (planned.magnitude > moveThreshold && (attack == null || !attack.IsAttacking)
                && (caster == null || !caster.IsBusy))
            {
                Vector2 direction = planned.normalized;
                animator.SetFloat(DirXHash, direction.x);
                animator.SetFloat(DirYHash, direction.y);
            }

            if (health != null)
            {
                animator.SetBool(DeadHash, health.IsDead); // Any State -> Death, and back on revive.
            }

            // Facing: locked to the attack's cursor direction during its window, otherwise the
            // travel direction (only flips on a clear horizontal component, so vertical does not jitter).
            if (attackFaceTimer > 0f)
            {
                attackFaceTimer -= Time.deltaTime;
            }
            else if (Mathf.Abs(planned.x) > moveThreshold)
            {
                facingLeft = planned.x < 0f;
            }

            if (spriteRenderer != null)
            {
                // All four states (walk/idle/attack/death) are directional now; mirroring any of
                // them would swap east/west, so flipX is effectively always off. The hash check
                // stays so a future side-view state (or the legacy fallback clips) would flip again.
                int stateHash = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
                bool inDirectionalState = stateHash == WalkStateHash || stateHash == IdleStateHash
                    || stateHash == AttackStateHash || stateHash == DeathStateHash
                    || stateHash == QSkillStateHash || stateHash == BuffSkillStateHash
                    || stateHash == RSkillStateHash;
                spriteRenderer.flipX = !inDirectionalState && facingLeft;
            }
        }

        private void HandleLeapStarted(Vector2 direction)
        {
            // Dead players do not leap; guard like the attack path.
            if (animator == null || (health != null && health.IsDead))
            {
                return;
            }

            animator.SetTrigger(QSkillHash);

            // Aim the directional run-jump-attack clip at the locked cast direction so the
            // sprite matches the flight path and the landing AoE.
            if (direction.sqrMagnitude > 0.0001f)
            {
                direction.Normalize();
                animator.SetFloat(DirXHash, direction.x);
                animator.SetFloat(DirYHash, direction.y);
            }
        }

        private void HandleBuffCastStarted()
        {
            // Dead players do not shout; guard like the attack path. Unlike attack/leap the
            // battlecry keeps the LAST facing - DirX/DirY stay latched, no aim redirect.
            if (animator == null || (health != null && health.IsDead))
            {
                return;
            }

            animator.SetTrigger(BuffSkillHash);
        }

        private void HandleRadialCastStarted()
        {
            if (animator == null || (health != null && health.IsDead))
            {
                return;
            }

            // Execution Spin's delivered clip contains the full 360-degree turn. Keep the
            // last locomotion heading latched; never rotate the GameObject or rewrite DirX/DirY.
            animator.SetTrigger(RSkillHash);
        }

        private void HandleAttacked()
        {
            // Dead players do not swing; guard so a late event cannot interrupt the death pose.
            if (animator == null || (health != null && health.IsDead))
            {
                return;
            }

            animator.SetTrigger(AttackHash);

            // Aim the directional attack at the cursor: the Attack8 blend tree reads DirX/DirY
            // and the melee hit box locks the same aim direction, so sprite and damage align.
            if (aim != null && aim.AimDirection.sqrMagnitude > 0.0001f)
            {
                Vector2 aimDirection = aim.AimDirection.normalized;
                animator.SetFloat(DirXHash, aimDirection.x);
                animator.SetFloat(DirYHash, aimDirection.y);
            }

            // Legacy side-view facing (only the Death state still flips): commit to where the
            // cursor was at the click. Near-vertical aim keeps the current facing.
            if (aim != null && Mathf.Abs(aim.AimDirection.x) > 0.1f)
            {
                facingLeft = aim.AimDirection.x < 0f;
            }
            attackFaceTimer = attackFaceDuration;
        }
    }
}
