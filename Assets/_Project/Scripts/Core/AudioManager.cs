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
    /// Where the player currently is, for the looping ambience bed. Append only; the scene
    /// serializes these as ints (AudioManager.startingZone, AmbienceZoneTrigger fields).
    /// </summary>
    public enum AmbienceZone
    {
        /// <summary>Silence - both ambience sources fade out.</summary>
        None = 0,
        Town = 1,
        /// <summary>The safe arrival space right after the dungeon portal (owner 2026-07-14:
        /// the only safe zone; waypoint rooms deliberately do NOT count for the ambience).</summary>
        DungeonSafe = 2,
        Dungeon = 3
    }

    /// <summary>
    /// First-pass audio hook point: gameplay code calls the static Play with a cue and this
    /// scene singleton plays the matching clip as a one-shot. Every clip slot may stay empty -
    /// Play is a silent no-op until licensed audio assets land (license records per Docs/16),
    /// so the hooks ship before the sounds do.
    /// Also owns the looping ambience bed (Caves and Dungeons pack, Docs/16 2026-07-14): two
    /// extra AudioSources crossfade between zone clips when SetAmbienceZone is called (scene
    /// start plays startingZone; AmbienceZoneTrigger switches zones as the player moves).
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

        [Tooltip("Looping town ambience (01_Town). May stay empty.")]
        [SerializeField] private AudioClip townAmbienceClip;

        [Tooltip("Looping ambience for the safe arrival space right after the dungeon portal.")]
        [SerializeField] private AudioClip dungeonSafeAmbienceClip;

        [Tooltip("Looping ambience for the dungeon proper (past the entry corridor).")]
        [SerializeField] private AudioClip dungeonAmbienceClip;

        [Tooltip("Zone whose ambience starts playing on scene load. Town scene keeps Town; the combat scene overrides this to DungeonSafe because the player arrives in the safe space.")]
        [SerializeField] private AmbienceZone startingZone = AmbienceZone.Town;

        [Tooltip("Steady-state ambience loudness. One-shot cues are unaffected.")]
        [Range(0f, 1f)]
        [SerializeField] private float ambienceVolume = 0.5f;

        [Tooltip("Seconds the crossfade takes when the ambience zone changes.")]
        [Min(0.01f)]
        [SerializeField] private float ambienceCrossfadeSeconds = 1.5f;

        private static AudioManager instance;

        private AudioSource source;
        private AudioSource ambienceActive;  // fades toward ambienceVolume
        private AudioSource ambienceFading;  // fades toward 0, then stops
        private AmbienceZone currentZone = AmbienceZone.None;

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

            ambienceActive = CreateAmbienceSource();
            ambienceFading = CreateAmbienceSource();
        }

        private void Start()
        {
            // In Start, not Awake: a scene-load zone switch must not race the Awake singleton setup.
            ApplyZone(startingZone);
        }

        private void Update()
        {
            // Constant-rate crossfade; MoveTowards (not a timer) so a zone change mid-fade
            // continues smoothly from the current volumes instead of popping.
            float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, ambienceCrossfadeSeconds);
            if (ambienceActive != null)
            {
                float target = ambienceActive.clip != null ? ambienceVolume : 0f;
                ambienceActive.volume = Mathf.MoveTowards(ambienceActive.volume, target, step);
            }
            if (ambienceFading != null)
            {
                ambienceFading.volume = Mathf.MoveTowards(ambienceFading.volume, 0f, step);
                if (ambienceFading.isPlaying && ambienceFading.volume <= 0f)
                {
                    ambienceFading.Stop();
                }
            }
        }

        private AudioSource CreateAmbienceSource()
        {
            AudioSource ambience = gameObject.AddComponent<AudioSource>();
            ambience.playOnAwake = false;
            ambience.loop = true;
            ambience.volume = 0f;
            ambience.spatialBlend = 0f; // flat 2D bed; the manager sits at an arbitrary position
            return ambience;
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

        /// <summary>Crossfades the looping ambience to the zone's clip. No-ops without a manager,
        /// when the zone is unchanged, or when both zones share one clip (keeps playing seamlessly).</summary>
        public static void SetAmbienceZone(AmbienceZone zone)
        {
            if (instance != null)
            {
                instance.ApplyZone(zone);
            }
        }

        private void ApplyZone(AmbienceZone zone)
        {
            if (zone == currentZone)
            {
                return;
            }
            currentZone = zone;

            AudioClip clip = AmbienceClipFor(zone);
            if (ambienceActive == null || ambienceFading == null || ambienceActive.clip == clip)
            {
                return;
            }

            (ambienceActive, ambienceFading) = (ambienceFading, ambienceActive);
            ambienceActive.clip = clip; // assigning a clip stops the source, so (re)start below
            if (clip != null)
            {
                ambienceActive.Play();
            }
        }

        private AudioClip AmbienceClipFor(AmbienceZone zone)
        {
            switch (zone)
            {
                case AmbienceZone.Town: return townAmbienceClip;
                case AmbienceZone.DungeonSafe: return dungeonSafeAmbienceClip;
                case AmbienceZone.Dungeon: return dungeonAmbienceClip;
                default: return null;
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
