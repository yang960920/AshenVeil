using UnityEngine;

namespace AshenVeil.Player
{
    /// <summary>
    /// Frame-synced footstep one-shots: while the Animator is in the Walk state, polls the
    /// cycle's normalized phase and plays a random clip from the pool whenever it crosses a
    /// ground-contact phase. Polling instead of AnimationEvents because the 8-direction
    /// SimpleDirectional2D tree weights several clips at once (events would double-fire on
    /// diagonals) and because the builder regenerates the clips (events would need re-baking).
    /// The phase advances at the LocomotionPlayback rate, so steps speed up with move speed
    /// automatically, and idle/attack/skill/death states are silent for free.
    /// Attach to: Player.prefab (same GameObject as the Animator).
    /// </summary>
    public class PlayerFootsteps : MonoBehaviour
    {
        [Tooltip("Animator whose Walk state drives the step timing. Defaults to the Animator on this GameObject.")]
        [SerializeField] private Animator animator;

        [Tooltip("Footstep one-shot pool; one random clip plays per ground contact. Sliced from the owner's footstep recording (license record in Docs/16). Remove any slice that sounds bad.")]
        [SerializeField] private AudioClip[] footstepClips;

        [Tooltip("Walk-cycle phases (0..1) where a foot strikes the ground. Default 0.05/0.55 = just after frames 0/16 of the 32-frame cycle (the wide-stride poses on the sheet); tune by ear in Play Mode.")]
        [SerializeField] private float[] contactPhases = { 0.05f, 0.55f };

        [Tooltip("Footstep loudness (PlayOneShot volume scale). Owner-tuned 2026-07-14: 0.8 was too loud, halved to 0.4.")]
        [Range(0f, 1f)]
        [SerializeField] private float volume = 0.4f;

        [Tooltip("Random pitch spread around 1. Breaks the machine-gun feel of a small pool.")]
        [Range(0f, 0.3f)]
        [SerializeField] private float pitchJitter = 0.06f;

        private static readonly int WalkStateHash = Animator.StringToHash("Walk");

        private AudioSource source;
        private float previousPhase = -1f; // -1 = was not in Walk last frame
        private int lastClipIndex = -1;

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            // Own flat-2D source, not AudioManager's: the per-step pitch jitter must never bend
            // a cue or the ambience bed that happens to share a source.
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        private void Update()
        {
            if (animator == null || footstepClips == null || footstepClips.Length == 0)
            {
                return;
            }

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            if (state.shortNameHash != WalkStateHash)
            {
                previousPhase = -1f;
                return;
            }

            float phase = state.normalizedTime - Mathf.Floor(state.normalizedTime);
            if (previousPhase >= 0f)
            {
                foreach (float contact in contactPhases)
                {
                    if (Crossed(previousPhase, phase, contact))
                    {
                        PlayStep();
                        break; // one step per frame; contacts are half a cycle apart
                    }
                }
            }
            previousPhase = phase;
        }

        /// <summary>Whether the phase moved across the contact mark this frame, including the loop wrap.</summary>
        private static bool Crossed(float from, float to, float contact)
        {
            return to >= from
                ? contact > from && contact <= to
                : contact > from || contact <= to; // wrapped past 1.0
        }

        private void PlayStep()
        {
            int index = Random.Range(0, footstepClips.Length);
            if (footstepClips.Length > 1 && index == lastClipIndex)
            {
                index = (index + 1) % footstepClips.Length; // no immediate repeats
            }
            lastClipIndex = index;

            AudioClip clip = footstepClips[index];
            if (clip == null)
            {
                return;
            }
            source.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            source.PlayOneShot(clip, volume);
        }
    }
}
