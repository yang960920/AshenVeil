using UnityEngine;

namespace AshenVeil.Boss
{
    /// <summary>
    /// Drives the Veilwarden's directional sprite controller from Rigidbody2D velocity.
    /// The last non-zero facing is retained while the boss is idle or casting, so the
    /// single Idle8 state stays aimed in the direction of the previous chase step.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class BossAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Rigidbody2D body;

        [Tooltip("Velocity magnitude below this keeps the last facing direction.")]
        [SerializeField] private float moveThreshold = 0.05f;

        [Tooltip("Extra angle beyond a sector boundary required before changing direction.")]
        [SerializeField] private float directionHysteresisDegrees = 7.5f;

        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");

        private const int DirectionCount = 8;
        private const float SectorDegrees = 360f / DirectionCount;
        private const float HalfSectorDegrees = SectorDegrees * 0.5f;

        private int facingSector = 6; // South: atan2(-1, 0) = 270 degrees = sector 6.
        private bool facingInitialized = true;

        private void Awake()
        {
            ResolveReferences();
            if (animator == null || body == null || animator.runtimeAnimatorController == null)
            {
                enabled = false;
                return;
            }

            animator.SetFloat(DirXHash, 0f);
            animator.SetFloat(DirYHash, -1f);
        }

        private void ResolveReferences()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (body == null) body = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (animator == null || body == null)
            {
                return;
            }

            Vector2 velocity = body.linearVelocity;
            float speed = velocity.magnitude;
            if (speed <= moveThreshold)
            {
                return;
            }

            Vector2 facing = QuantizeFacingWithHysteresis(velocity / speed);
            animator.SetFloat(DirXHash, facing.x);
            animator.SetFloat(DirYHash, facing.y);
        }

        private Vector2 QuantizeFacingWithHysteresis(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            int nearestSector = Mathf.RoundToInt(angle / SectorDegrees) % DirectionCount;
            if (!facingInitialized)
            {
                facingSector = nearestSector;
                facingInitialized = true;
            }
            else
            {
                float currentCenter = facingSector * SectorDegrees;
                float delta = Mathf.Abs(Mathf.DeltaAngle(currentCenter, angle));
                if (delta > HalfSectorDegrees + directionHysteresisDegrees)
                {
                    facingSector = nearestSector;
                }
            }

            float radians = facingSector * SectorDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private void OnValidate()
        {
            if (moveThreshold < 0f) moveThreshold = 0f;
            directionHysteresisDegrees = Mathf.Clamp(directionHysteresisDegrees, 0f, 22.4f);
        }
    }
}
