using TMPro;
using UnityEngine;

namespace AshenVeil.UI
{
    /// <summary>
    /// Full-screen "You Died" overlay with a respawn countdown line. Show/Hide/SetCountdown are
    /// driven by PlayerRespawner; this component holds no timing logic of its own.
    /// Attach to: the DeathOverlay GameObject under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Death UI).
    /// All player-facing strings come from UiTextSource per the localization isolation rule.
    /// </summary>
    public class DeathOverlayUI : MonoBehaviour
    {
        [Tooltip("Dim panel toggled on death/respawn. Stays inactive while the player is alive.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Large title text. Filled from localization key ui.death.title in Awake.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Countdown line under the title, e.g. 'Rising from the ash in 3'.")]
        [SerializeField] private TMP_Text countdownText;

        private void Awake()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            Hide();
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        /// <summary>
        /// (Re)applies the static title. Called at Awake and again whenever localization
        /// finishes initializing or the selected locale changes. The countdown line is
        /// rebuilt every tick by SetCountdown, so it needs no re-apply.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.death.title");
            }
        }

        /// <summary>Shows the overlay. Called by PlayerRespawner when the player dies.</summary>
        public void Show()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        /// <summary>Updates the countdown line. Seconds are displayed rounded up (3, 2, 1).</summary>
        public void SetCountdown(float secondsRemaining)
        {
            if (countdownText != null)
            {
                int display = Mathf.CeilToInt(Mathf.Max(0f, secondsRemaining));
                countdownText.text = UiTextSource.Get("ui.death.respawn_prefix") + display;
            }
        }

        /// <summary>Hides the overlay. Called by PlayerRespawner right before the respawn.</summary>
        public void Hide()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }
    }
}
