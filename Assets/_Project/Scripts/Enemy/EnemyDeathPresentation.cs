using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Diablo-style death flow (owner decision 2026-07-19): the moment Health dies the enemy
    /// leaves combat entirely (colliders, physics body, AI and behavior components off - loot,
    /// XP and the kill ledger already fired off the same OnDied event), plays its Death
    /// animation when its controller has one (the Death state has no exit transitions, so the
    /// clip's last frame holds as the corpse), lingers as a corpse, then alpha-fades out and
    /// destroys the GameObject. Variants without animation art fall back to an ash-gray tint
    /// plus a fall-over rotation so placeholder enemies read as dead too. A global cap bounds
    /// mass kills: beyond MaxCorpses the oldest corpse starts its fade early. Disabled corpse
    /// colliders also mean living packmates' separation/whisker scans flow straight through
    /// bodies on the ground.
    /// Attach to: Enemy_Base.prefab (same GameObject as Health, SpriteRenderer, Animator,
    /// Rigidbody2D and EnemyController). EnemyController skips its legacy instant Destroy
    /// while this component is present.
    /// </summary>
    public class EnemyDeathPresentation : MonoBehaviour
    {
        [Tooltip("Health whose OnDied starts the death flow. Defaults to the Health on this GameObject.")]
        [SerializeField] private Health health;

        [Tooltip("Sprite tinted/faded through the corpse flow. Defaults to the SpriteRenderer here.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Animator that plays the Death state (needs a 'Dead' bool when a controller is assigned). Defaults to the Animator here.")]
        [SerializeField] private Animator animator;

        [Tooltip("Physics body switched off at death so the corpse never collides or moves. Defaults to the Rigidbody2D here.")]
        [SerializeField] private Rigidbody2D body;

        [Tooltip("AI controller disabled at death (also supplies the player direction the body falls toward). Defaults to the EnemyController here.")]
        [SerializeField] private EnemyController controller;

        [Tooltip("Seconds the Death clip takes before the corpse phase starts. Match the Death clip length (32 frames @ 24fps = 1.33s). Ignored by the no-art fallback.")]
        [SerializeField] private float deathAnimSeconds = 1.34f;

        [Tooltip("Seconds the corpse lies on the ground after the death animation, before fading (owner range 3-5s).")]
        [SerializeField] private float lingerSeconds = 4f;

        [Tooltip("Seconds of the final alpha fade before the corpse is destroyed.")]
        [SerializeField] private float fadeSeconds = 0.8f;

        [Tooltip("Corpse tint for variants WITHOUT death animation art (ash-gray placeholder fallback).")]
        [SerializeField] private Color fallbackTint = new Color(0.45f, 0.45f, 0.45f, 1f);

        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");

        /// <summary>Corpses currently lingering, oldest first. Process-wide by design (the cap
        /// spans every spawner); reset at Play start like the other world-state statics.</summary>
        private static readonly List<EnemyDeathPresentation> Corpses = new List<EnemyDeathPresentation>();

        /// <summary>Simultaneous corpse cap: beyond this the oldest corpse starts fading early,
        /// so a mass kill on the 10x grid can never accumulate unbounded corpse sprites.</summary>
        private const int MaxCorpses = 50;

        private bool dying;
        private bool fading;
        private float corpseDelay;
        private float lingerTimer;
        private float fadeTimer;

        // Domain-reload-off safety, same convention as DungeonFieldState/SceneFlow.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Corpses.Clear();
        }

        /// <summary>
        /// Applies the variant's optional death-presentation override. A positive
        /// EnemyData.deathPresentationSeconds replaces the shared 1.34s default so a longer
        /// authored Death clip (AshCaster: 3.533s) finishes before the corpse linger starts;
        /// 0 keeps the serialized default, so every other variant's timing is untouched.
        /// Called from EnemyController.ApplyDefinition alongside the other Configure calls.
        /// </summary>
        public void Configure(EnemyData data)
        {
            if (data != null && data.DeathPresentationSeconds > 0f)
            {
                deathAnimSeconds = data.DeathPresentationSeconds;
            }
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void ResolveReferences()
        {
            if (health == null) health = GetComponent<Health>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (animator == null) animator = GetComponent<Animator>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (controller == null) controller = GetComponent<EnemyController>();
        }

        private void OnEnable()
        {
            ResolveReferences();
            if (health != null)
            {
                health.OnDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDied -= HandleDeath;
            }
        }

        private void OnDestroy()
        {
            Corpses.Remove(this);
        }

        private void HandleDeath()
        {
            if (dying)
            {
                return;
            }
            dying = true;

            // Leave combat entirely: a corpse never collides, moves, thinks or attacks. The
            // exploder's own OnDied detonation still runs - event invocation lists are
            // snapshotted at raise time, so disabling components here cannot skip it.
            foreach (Collider2D ownCollider in GetComponents<Collider2D>())
            {
                ownCollider.enabled = false;
            }
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.simulated = false;
            }
            if (controller != null)
            {
                controller.enabled = false;
            }
            EnemyRangedAttack ranged = GetComponent<EnemyRangedAttack>();
            if (ranged != null) ranged.enabled = false;
            EnemyPulse pulse = GetComponent<EnemyPulse>();
            if (pulse != null) pulse.enabled = false;
            EnemyAura aura = GetComponent<EnemyAura>();
            if (aura != null) aura.enabled = false;

            bool hasDeathAnim = animator != null && animator.runtimeAnimatorController != null
                && HasDeadParameter();
            if (hasDeathAnim)
            {
                // Fall facing the player: the latched walk direction can be sideways drift from
                // the ring-hold. Keep the latched facing when there is no target to face.
                if (controller != null && controller.Target != null)
                {
                    Vector2 toPlayer = (Vector2)controller.Target.position - (Vector2)transform.position;
                    if (toPlayer.sqrMagnitude > 0.0001f)
                    {
                        toPlayer.Normalize();
                        animator.SetFloat(DirXHash, toPlayer.x);
                        animator.SetFloat(DirYHash, toPlayer.y);
                    }
                }
                animator.SetBool(DeadHash, true);
                corpseDelay = Mathf.Max(0f, deathAnimSeconds);
            }
            else
            {
                // Placeholder fallback: ash-gray and fallen over to a stable per-instance side.
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = fallbackTint;
                }
                float side = (Mathf.Abs(GetInstanceID()) & 1) == 0 ? 1f : -1f;
                transform.rotation = Quaternion.Euler(0f, 0f, 85f * side);
                if (animator != null)
                {
                    animator.enabled = false;
                }
                corpseDelay = 0f;
            }

            EnemyAnimator enemyAnimator = GetComponent<EnemyAnimator>();
            if (enemyAnimator != null)
            {
                enemyAnimator.enabled = false;
            }

            Corpses.Add(this);
            if (Corpses.Count > MaxCorpses)
            {
                Corpses[0].BeginFade();
            }
        }

        private void Update()
        {
            if (!dying)
            {
                return;
            }

            if (!fading)
            {
                lingerTimer += Time.deltaTime;
                if (lingerTimer >= corpseDelay + lingerSeconds)
                {
                    BeginFade();
                }
                return;
            }

            fadeTimer += Time.deltaTime;
            float t = fadeSeconds <= 0f ? 1f : Mathf.Clamp01(fadeTimer / fadeSeconds);
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = 1f - t;
                spriteRenderer.color = color;
            }
            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>True when the assigned controller actually exposes the 'Dead' bool. Variants
        /// whose art has locomotion but no death set yet (e.g. RotHound Run-only) must take the
        /// fall-over fallback instead of freezing upright on a locomotion frame - and setting a
        /// missing parameter would spam console warnings besides. Allocates once, at death.</summary>
        private bool HasDeadParameter()
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == DeadHash)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Starts the final alpha fade (normal linger expiry, or forced early when the
        /// corpse cap overflows). Fading corpses leave the cap list immediately.</summary>
        private void BeginFade()
        {
            if (fading || !dying)
            {
                return;
            }
            fading = true;
            Corpses.Remove(this);
        }
    }
}
