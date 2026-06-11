using UnityEngine;

namespace AshenVeil.Core
{
    /// <summary>Game events that can play a one-shot sound. Append only; used by AudioManager slots.</summary>
    public enum AudioCue
    {
        PlayerAttack = 0,
        SkillCast = 1,
        ItemPickup = 2,
        LevelUp = 3,
        PlayerDeath = 4,
        EnemyDeath = 5
    }

    /// <summary>
    /// First-pass audio hook point: gameplay code calls the static Play with a cue and this
    /// scene singleton plays the matching clip as a one-shot. Every clip slot may stay empty -
    /// Play is a silent no-op until licensed audio assets land (license records per Docs/16),
    /// so the hooks ship before the sounds do.
    /// Attach to: AudioManager.prefab (placed once per gameplay scene).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Tooltip("Basic attack swing. May stay empty until licensed audio lands.")]
        [SerializeField] private AudioClip playerAttackClip;

        [Tooltip("Q/E/R skill cast.")]
        [SerializeField] private AudioClip skillCastClip;

        [Tooltip("Item pickup.")]
        [SerializeField] private AudioClip itemPickupClip;

        [Tooltip("Level up.")]
        [SerializeField] private AudioClip levelUpClip;

        [Tooltip("Player death.")]
        [SerializeField] private AudioClip playerDeathClip;

        [Tooltip("Enemy death.")]
        [SerializeField] private AudioClip enemyDeathClip;

        private static AudioManager instance;

        private AudioSource source;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate AudioManager detected; disabling extra instance.", this);
                enabled = false;
                return;
            }
            instance = this;

            source = GetComponent<AudioSource>();
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
            }
            source.playOnAwake = false;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>Plays the cue's clip as a one-shot. No-ops when no manager or no clip exists.</summary>
        public static void Play(AudioCue cue)
        {
            if (instance == null || instance.source == null)
            {
                return;
            }

            AudioClip clip = instance.ClipFor(cue);
            if (clip != null)
            {
                instance.source.PlayOneShot(clip);
            }
        }

        private AudioClip ClipFor(AudioCue cue)
        {
            switch (cue)
            {
                case AudioCue.PlayerAttack: return playerAttackClip;
                case AudioCue.SkillCast: return skillCastClip;
                case AudioCue.ItemPickup: return itemPickupClip;
                case AudioCue.LevelUp: return levelUpClip;
                case AudioCue.PlayerDeath: return playerDeathClip;
                case AudioCue.EnemyDeath: return enemyDeathClip;
                default: return null;
            }
        }
    }
}
