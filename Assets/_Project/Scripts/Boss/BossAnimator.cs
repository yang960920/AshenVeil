using System.Collections;
using UnityEngine;

namespace AshenVeil.Boss
{
    /// <summary>
    /// Drives the Veilwarden's directional sprite controller from Rigidbody2D velocity.
    /// The last non-zero facing is retained while the boss is idle or casting, so the
    /// locomotion states stay aimed in the direction of the previous chase step. Cleave
    /// presentation locks to the telegraph direction without changing damage timing.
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
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int DeathStateHash = Animator.StringToHash("Base Layer.Death");
        private static readonly int IdleStateHash = Animator.StringToHash("Base Layer.Idle");
        public const float AttackDurationSeconds = 38f / 30f;
        public const float AttackImpactSeconds = 21f / 30f;
        public const float WalkDurationSeconds = 42f / 30f;
        public const float DeathDurationSeconds = 118f / 30f;
        private Coroutine attackRoutine;
        private bool facingLocked;
        private bool supportsAttack;
        private bool supportsWalk;
        private bool supportsDeath;
        private bool deathLocked;

        // Includes the wind-up and recovery; the controller still owns damage timing.
        public bool IsAttackPresentationPlaying => isActiveAndEnabled && (attackRoutine != null
            || (animator != null && animator.isActiveAndEnabled
                && animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Attack")));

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
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == AttackHash && parameter.type == AnimatorControllerParameterType.Trigger)
                    supportsAttack = true;
                if (parameter.nameHash == IsMovingHash && parameter.type == AnimatorControllerParameterType.Bool)
                    supportsWalk = true;
                if (parameter.nameHash == DeadHash && parameter.type == AnimatorControllerParameterType.Bool)
                    supportsDeath = animator.HasState(0, DeathStateHash);
            }
            if (supportsWalk) animator.SetBool(IsMovingHash, false);
            if (supportsDeath) animator.SetBool(DeadHash, false);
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
            if (supportsWalk) animator.SetBool(IsMovingHash, !facingLocked && speed > moveThreshold);
            if (facingLocked || speed <= moveThreshold)
            {
                return;
            }

            Vector2 facing = QuantizeFacingWithHysteresis(velocity / speed);
            animator.SetFloat(DirXHash, facing.x);
            animator.SetFloat(DirYHash, facing.y);
        }

        /// <summary>Presentation only. The existing boss coroutine remains the damage authority.</summary>
        public void PlayCleave(Vector2 direction, float impactDelay)
        {
            if (!isActiveAndEnabled || !supportsAttack || animator == null || deathLocked) return;
            CancelAttack(false);
            if (direction.sqrMagnitude < 0.0001f) direction = Vector2.right;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            facingSector = (Mathf.RoundToInt(angle / SectorDegrees) + DirectionCount) % DirectionCount;
            float radians = facingSector * SectorDegrees * Mathf.Deg2Rad;
            animator.SetFloat(DirXHash, Mathf.Cos(radians));
            animator.SetFloat(DirYHash, Mathf.Sin(radians));
            facingLocked = true;
            if (supportsWalk) animator.SetBool(IsMovingHash, false);
            attackRoutine = StartCoroutine(ShowCleave(Mathf.Max(0f, impactDelay - AttackImpactSeconds)));
        }

        private IEnumerator ShowCleave(float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            animator.SetTrigger(AttackHash);
            yield return new WaitForSeconds(AttackDurationSeconds);
            facingLocked = false;
            attackRoutine = null;
        }

        public void CancelAttack() => CancelAttack(true);

        private void CancelAttack(bool returnToIdle)
        {
            if (attackRoutine != null) StopCoroutine(attackRoutine);
            attackRoutine = null;
            facingLocked = deathLocked;
            if (supportsWalk && animator != null && animator.isActiveAndEnabled)
                animator.SetBool(IsMovingHash, false);
            if (supportsAttack && animator != null && animator.isActiveAndEnabled)
            {
                animator.ResetTrigger(AttackHash);
                if (returnToIdle && !deathLocked && animator.HasState(0, IdleStateHash))
                    animator.Play(IdleStateHash, 0, 0f);
            }
        }

        /// <summary>Locks the last facing and interrupts any attack, without changing combat rewards.</summary>
        public bool TryPlayDeath()
        {
            if (!isActiveAndEnabled || !supportsDeath || animator == null || !animator.isActiveAndEnabled)
                return false;
            if (deathLocked) return true;
            CancelAttack();
            deathLocked = true;
            facingLocked = true;
            animator.SetBool(DeadHash, true);
            // Immediate playback also handles death during an attack transition or telegraph.
            animator.Play(DeathStateHash, 0, 0f);
            return true;
        }

        public void ResetPresentation()
        {
            deathLocked = false;
            if (supportsDeath && animator != null && animator.isActiveAndEnabled)
                animator.SetBool(DeadHash, false);
            CancelAttack();
        }

        private void OnDisable() => CancelAttack();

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
