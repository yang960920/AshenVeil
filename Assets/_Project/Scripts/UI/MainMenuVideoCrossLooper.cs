using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace AshenVeil.UI
{
    /// <summary>
    /// Seamless background-video loop for the main menu: two VideoPlayers alternate, and near
    /// the end of the visible one the standby starts from frame 0 while its RawImage alpha and
    /// audio crossfade in - hiding the loop seam even when the clip's last frame does not match
    /// its first (the visible "cut" the single-player isLooping path showed; owner report
    /// 2026-07-19). The standby is Prepare()d ahead of the fade so its first frame is never
    /// black. Degrades gracefully: if preparation runs late, the finished active player simply
    /// holds its last frame (both players are non-looping) until the fade can start - a brief
    /// freeze instead of a hard cut.
    /// Attach to: the VideoBackground GameObject in 00_MainMenu.unity. Wired automatically by
    /// AshenVeil &gt; Setup &gt; Build Main Menu Scene (MainMenuSceneBuilder).
    /// </summary>
    public class MainMenuVideoCrossLooper : MonoBehaviour
    {
        [Tooltip("First video player. Starts as the visible one. Must be non-looping; this component alternates the pair.")]
        [SerializeField] private VideoPlayer playerA;

        [Tooltip("Second video player. Starts as the hidden standby.")]
        [SerializeField] private VideoPlayer playerB;

        [Tooltip("RawImage displaying player A's RenderTexture.")]
        [SerializeField] private RawImage imageA;

        [Tooltip("RawImage displaying player B's RenderTexture. Starts fully transparent.")]
        [SerializeField] private RawImage imageB;

        [Tooltip("Audio source fed by player A; its volume fades together with image A.")]
        [SerializeField] private AudioSource audioA;

        [Tooltip("Audio source fed by player B.")]
        [SerializeField] private AudioSource audioB;

        [Tooltip("Crossfade length in seconds. Clamped to a quarter of the clip length so short clips still loop.")]
        [SerializeField] private float fadeDuration = 1f;

        [Tooltip("Seconds before the fade window at which the standby player is Prepare()d so its first frame is decoded in advance.")]
        [SerializeField] private float prepareLead = 2f;

        private int activeIndex; // 0 = A on screen, 1 = B on screen
        private bool prepareRequested;
        private bool fading;
        private float fadeElapsed;
        private float effectiveFade;

        private VideoPlayer Active => activeIndex == 0 ? playerA : playerB;
        private VideoPlayer Standby => activeIndex == 0 ? playerB : playerA;
        private RawImage ActiveImage => activeIndex == 0 ? imageA : imageB;
        private RawImage StandbyImage => activeIndex == 0 ? imageB : imageA;
        private AudioSource ActiveAudio => activeIndex == 0 ? audioA : audioB;
        private AudioSource StandbyAudio => activeIndex == 0 ? audioB : audioA;

        private void Start()
        {
            if (playerA == null || playerB == null || imageA == null || imageB == null)
            {
                Debug.LogError("MainMenuVideoCrossLooper is missing player/image references; the background video stays off.", this);
                enabled = false;
                return;
            }

            effectiveFade = fadeDuration;
            if (playerA.clip != null)
            {
                effectiveFade = Mathf.Min(fadeDuration, (float)playerA.clip.length * 0.25f);
            }
            effectiveFade = Mathf.Max(0.05f, effectiveFade);

            SetAlpha(imageA, 1f);
            SetAlpha(imageB, 0f);
            if (audioA != null)
            {
                audioA.volume = 1f;
            }
            if (audioB != null)
            {
                audioB.volume = 0f;
            }

            playerA.Play();
        }

        private void Update()
        {
            if (fading)
            {
                TickFade();
                return;
            }

            VideoPlayer active = Active;
            double length = active.clip != null ? active.clip.length : active.length;
            if (length <= 0d)
            {
                return;
            }

            double remaining = length - active.time;

            // Warm the standby decoder ahead of the fade window.
            if (!prepareRequested && remaining <= effectiveFade + prepareLead)
            {
                Standby.Prepare();
                prepareRequested = true;
            }

            // Start the crossfade near the end - or, when preparation ran late, as soon as the
            // standby is ready while the finished active player holds its last frame.
            bool activeEnded = !active.isPlaying && active.time > 0d;
            if ((remaining <= effectiveFade || activeEnded) && prepareRequested && Standby.isPrepared)
            {
                BeginFade();
            }
        }

        private void BeginFade()
        {
            // The incoming image must draw over the outgoing one for a clean dissolve.
            StandbyImage.transform.SetAsLastSibling();
            SetAlpha(StandbyImage, 0f);
            if (StandbyAudio != null)
            {
                StandbyAudio.volume = 0f;
            }
            Standby.Play();
            fading = true;
            fadeElapsed = 0f;
        }

        private void TickFade()
        {
            fadeElapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(fadeElapsed / effectiveFade);
            SetAlpha(StandbyImage, t);
            if (StandbyAudio != null)
            {
                StandbyAudio.volume = t;
            }
            if (ActiveAudio != null)
            {
                ActiveAudio.volume = 1f - t;
            }

            if (t < 1f)
            {
                return;
            }

            // Handoff: retire the old player, the incoming one becomes the visible player.
            VideoPlayer retired = Active;
            RawImage retiredImage = ActiveImage;
            retired.Stop();
            SetAlpha(retiredImage, 0f);
            activeIndex = 1 - activeIndex;
            prepareRequested = false;
            fading = false;
        }

        // Scene changes / disabling must never leave a decoder running in the background
        // (also required by the character roster scene, which reuses this component).
        private void OnDisable()
        {
            if (playerA != null)
            {
                playerA.Stop();
            }
            if (playerB != null)
            {
                playerB.Stop();
            }
        }

        private static void SetAlpha(RawImage image, float alpha)
        {
            if (image == null)
            {
                return;
            }
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}
