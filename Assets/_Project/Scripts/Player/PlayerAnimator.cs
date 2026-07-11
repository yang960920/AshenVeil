using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Player
{
    /// <summary>
    /// Drives the player's Animator from gameplay intent (not raw physics, so enemy shoves never
    /// trigger movement):
    /// - Speed from PlayerMovement's planned (input) velocity (Idle &lt;-&gt; Walk),
    /// - DirX/DirY: the normalized travel direction feeding the 8-direction Walk blend tree
    ///   (latched while moving so the heading survives input flicker),
    /// - "Attack" trigger when PlayerAttack swings (one-shot attack clip),
    /// - "Dead" bool from Health (one-shot death clip, returns to Idle on revive),
    /// - facing (flipX): only for the side-view states (Idle/Attack/Death) — the walk sprites
    ///   already face their travel direction, so mirroring them would swap east/west. Facing is
    ///   the travel direction while moving, but locked to the cursor (PlayerAim) for the
    ///   duration of an attack so the swing matches the hit direction.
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

        [Tooltip("Health whose IsDead drives the Dead bool. Defaults to the Health here.")]
        [SerializeField] private Health health;

        [Tooltip("Fallback velocity source if PlayerMovement is missing. Defaults to the Rigidbody2D here.")]
        [SerializeField] private Rigidbody2D body;

        [Tooltip("Planned speed below this counts as standing still (stays Idle, no facing flip). World units/sec.")]
        [SerializeField] private float moveThreshold = 0.1f;

        [Tooltip("How long after an attack starts the facing stays locked to the cursor. Match the attack clip length (~0.85s).")]
        [SerializeField] private float attackFaceDuration = 0.85f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");
        private static readonly int WalkStateHash = Animator.StringToHash("Walk");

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
        }

        private void OnDisable()
        {
            if (attack != null)
            {
                attack.OnAttacked -= HandleAttacked;
            }
        }

        private void ResolveReferences()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (movement == null) movement = GetComponent<PlayerMovement>();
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

            // 8-direction walk heading: written only while there is real input, so the last
            // direction persists into the Walk tree when input flickers between frames.
            if (planned.magnitude > moveThreshold)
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
                // The directional walk sprites already face where they travel; mirroring them
                // would swap east/west. flipX stays a side-view (Idle/Attack/Death) concern.
                // State info lags the script update by one animator evaluation — invisible at
                // gameplay frame rates since the walk transitions have zero duration.
                bool inDirectionalWalk =
                    animator.GetCurrentAnimatorStateInfo(0).shortNameHash == WalkStateHash;
                spriteRenderer.flipX = !inDirectionalWalk && facingLeft;
            }
        }

        private void HandleAttacked()
        {
            // Dead players do not swing; guard so a late event cannot interrupt the death pose.
            if (animator == null || (health != null && health.IsDead))
            {
                return;
            }

            animator.SetTrigger(AttackHash);

            // Commit the facing to where the cursor was at the click, held for the swing so it does
            // not flip mid-animation. Near-vertical aim keeps the current facing.
            if (aim != null && Mathf.Abs(aim.AimDirection.x) > 0.1f)
            {
                facingLeft = aim.AimDirection.x < 0f;
            }
            attackFaceTimer = attackFaceDuration;
        }
    }
}
