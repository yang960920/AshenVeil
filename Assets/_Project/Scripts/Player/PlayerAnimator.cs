using UnityEngine;

namespace AshenVeil.Player
{
    /// <summary>
    /// Drives the player's Animator from movement: feeds the current speed to the "Speed"
    /// float parameter (so the Idle &lt;-&gt; Walk transitions fire) and mirrors the sprite
    /// horizontally to face the travel direction.
    /// Attach to: Player.prefab (same GameObject as the Rigidbody2D, SpriteRenderer and
    /// Animator). Auto-wired by AshenVeil &gt; Sprites &gt; Apply Berserker Locomotion To Player.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        [Tooltip("Animator whose Speed parameter is driven. Defaults to the Animator on this GameObject.")]
        [SerializeField] private Animator animator;

        [Tooltip("Body whose velocity magnitude becomes the Speed parameter. Defaults to the Rigidbody2D on this GameObject.")]
        [SerializeField] private Rigidbody2D body;

        [Tooltip("Sprite flipped on the X axis to face left/right. Defaults to the SpriteRenderer on this GameObject.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Speed below this counts as standing still (stays Idle, no facing flip). World units per second.")]
        [SerializeField] private float moveThreshold = 0.1f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        // Editor convenience: resolve references when the component is first added.
        private void Reset()
        {
            ResolveReferences();
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void ResolveReferences()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (animator == null)
            {
                return;
            }

            Vector2 velocity = body != null ? body.linearVelocity : Vector2.zero;
            animator.SetFloat(SpeedHash, velocity.magnitude);

            // Only flip when there is meaningful horizontal travel, so the facing does not
            // jitter while idle or moving straight up/down.
            if (spriteRenderer != null && Mathf.Abs(velocity.x) > moveThreshold)
            {
                spriteRenderer.flipX = velocity.x < 0f;
            }
        }
    }
}
