using UnityEngine;
using UnityEngine.InputSystem;

namespace AshenVeil.Player
{
    /// <summary>
    /// Top-down player movement driven by the new Input System (WASD / arrow keys).
    /// Movement into bodyBlockLayers (the Enemy layer: monsters and the boss) is clamped with a
    /// collide-and-slide sweep, so the player's 1000-mass body can never plow enemies around -
    /// both sides body-block instead of pushing (owner request 2026-07-06; the reverse direction
    /// was already blocked by the mass). Contact damage is unaffected: enemies still drive into
    /// the player themselves to land their ram attack.
    /// Attach to: Player.prefab (requires a Rigidbody2D on the same GameObject).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        // Stop this far short of a blocking body so the solver never has to separate an overlap
        // (any overlap correction against mass 1 would read as a shove). Same skin idea as the dash.
        private const float BlockSkin = 0.05f;

        // A second pass lets a slide off the first contact still respect another one
        // (e.g. the corner between two packed enemies).
        private const int SlideIterations = 2;

        [Tooltip("Movement speed in world units per second. Overwritten at runtime by PlayerController from PlayerClassData.")]
        [SerializeField] private float moveSpeed = 5f;

        [Tooltip("Layers the player's body must not push (the Enemy layer). Movement into them stops at contact and slides along them; empty = legacy solver pushing.")]
        [SerializeField] private LayerMask bodyBlockLayers;

        [Tooltip("Attack whose committed melee swing locks movement (owner decision 2026-07-11). Defaults to the PlayerAttack on this GameObject; empty = no lock.")]
        [SerializeField] private PlayerAttack attack;

        [Tooltip("Skill caster whose committed Q leap locks movement input (the leap itself moves the body). Defaults to the SkillCaster on this GameObject; empty = no lock.")]
        [SerializeField] private SkillCaster caster;

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private Vector2 moveInput;
        private readonly RaycastHit2D[] castBuffer = new RaycastHit2D[8];

        /// <summary>Intended velocity from input (direction * speed), independent of physics collisions.
        /// PlayerAnimator reads this so an enemy shoving the player never triggers the walk animation.</summary>
        public Vector2 PlannedVelocity => moveInput * moveSpeed * SkillMovementMultiplier;

        private float SkillMovementMultiplier => caster != null
            ? caster.CurrentMovementMultiplier : 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (attack == null)
            {
                attack = GetComponent<PlayerAttack>();
            }
            if (caster == null)
            {
                caster = GetComponent<SkillCaster>();
            }

            // Sweep only the physics (non-trigger) collider; the pickup trigger is larger than
            // the body and would block movement a full radius early (same rule as the dash sweep).
            foreach (Collider2D candidate in GetComponents<Collider2D>())
            {
                if (!candidate.isTrigger)
                {
                    bodyCollider = candidate;
                    break;
                }
            }
        }

        /// <summary>Sets the movement speed. Called by PlayerController to apply class data.</summary>
        public void Configure(float newMoveSpeed)
        {
            moveSpeed = Mathf.Max(0f, newMoveSpeed);
        }

        private void Update()
        {
            // Committed attacks/skills drop the INPUT (not
            // just the velocity) so PlannedVelocity reads zero and the animator never leaves the
            // committed facing. During the leap, SkillCaster moves the body itself; other casts
            // stay in place.
            bool committed = (attack != null && attack.IsAttacking)
                || (caster != null && caster.IsBusy && SkillMovementMultiplier <= 0f);
            moveInput = committed ? Vector2.zero : ReadMoveInput();
        }

        private void FixedUpdate()
        {
            body.linearVelocity = ClampAgainstBlockers(moveInput * moveSpeed * SkillMovementMultiplier);
        }

        /// <summary>
        /// Collide-and-slide against bodyBlockLayers: the velocity component that would drive the
        /// body into a blocker within this physics step is cancelled (approach is still allowed
        /// until BlockSkin short of contact), while the tangential component survives so the
        /// player slides around enemies instead of pushing them.
        /// </summary>
        private Vector2 ClampAgainstBlockers(Vector2 velocity)
        {
            if (bodyBlockLayers.value == 0 || bodyCollider == null)
            {
                return velocity;
            }

            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(bodyBlockLayers);
            filter.useTriggers = false;

            for (int iteration = 0; iteration < SlideIterations; iteration++)
            {
                if (velocity.sqrMagnitude < 0.0001f)
                {
                    return Vector2.zero;
                }

                float step = velocity.magnitude * Time.fixedDeltaTime;
                int hitCount = bodyCollider.Cast(velocity.normalized, filter, castBuffer, step + BlockSkin);
                bool corrected = false;
                for (int i = 0; i < hitCount; i++)
                {
                    RaycastHit2D hit = castBuffer[i];
                    float into = Vector2.Dot(velocity, hit.normal); // negative while approaching
                    if (into >= 0f)
                    {
                        continue;
                    }

                    // The approach may close the remaining gap this step, but never the skin.
                    float allowed = Mathf.Max(0f, hit.distance - BlockSkin) / Time.fixedDeltaTime;
                    float excess = -into - allowed;
                    if (excess > 0f)
                    {
                        velocity += hit.normal * excess;
                        corrected = true;
                    }
                }

                if (!corrected)
                {
                    break;
                }
            }

            return velocity;
        }

        /// <summary>Reads WASD / arrow key input from the keyboard as a direction of magnitude at most 1.</summary>
        private static Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;

            Vector2 input = new Vector2(x, y);
            return input.sqrMagnitude > 1f ? input.normalized : input;
        }
    }
}
