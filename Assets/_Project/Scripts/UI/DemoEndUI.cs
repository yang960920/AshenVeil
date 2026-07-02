using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Boss;

namespace AshenVeil.UI
{
    /// <summary>
    /// Demo ending: listens for BossController.OnBossDefeatedId and reacts ONLY when the dead boss's
    /// bossId matches finalBossId, then pauses the game and shows the thank-you screen with the
    /// wishlist CTA (Docs/08 boss fight requirement). In the 2-3 map structure (Docs/12 2026-06-20)
    /// earlier bosses are progression bosses that open dungeon gates and must not end the demo, so
    /// the screen is gated on the final boss only. The wishlist button stays hidden until a store URL
    /// is configured, so the demo never shows a dead link. Continue unpauses for free-roam play.
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the DemoEndPanel object under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Demo Flow UI).
    /// </summary>
    public class DemoEndUI : MonoBehaviour
    {
        [Tooltip("Only the boss whose BossController.bossId equals this ends the demo. Keep it the FINAL boss id; progression/gate bosses must use a different id so they never trigger this screen.")]
        [SerializeField] private string finalBossId = "veilwarden";

        [Tooltip("Dim panel shown when the final boss dies. The game is paused while it is visible.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Title text, filled from ui.demoend.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Body text, filled from ui.demoend.body.")]
        [SerializeField] private TMP_Text bodyText;

        [Tooltip("Wishlist CTA button. Hidden while Wishlist Url is empty.")]
        [SerializeField] private Button wishlistButton;

        [Tooltip("Wishlist button label, filled from ui.demoend.wishlist.")]
        [SerializeField] private TMP_Text wishlistLabel;

        [Tooltip("Continue button (unpause and keep playing).")]
        [SerializeField] private Button continueButton;

        [Tooltip("Continue button label, filled from ui.demoend.continue.")]
        [SerializeField] private TMP_Text continueLabel;

        [Tooltip("Steam store page URL opened by the wishlist button. Leave empty until the store page exists; the button hides itself.")]
        [SerializeField] private string wishlistUrl = "";

        private void OnEnable()
        {
            BossController.OnBossDefeatedId += HandleBossDefeated;
        }

        private void OnDisable()
        {
            BossController.OnBossDefeatedId -= HandleBossDefeated;
        }

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (wishlistButton != null)
            {
                wishlistButton.onClick.AddListener(OpenWishlist);
                wishlistButton.gameObject.SetActive(!string.IsNullOrEmpty(wishlistUrl));
            }
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(Continue);
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        /// <summary>
        /// (Re)applies all static labels. Called at Start and again whenever localization
        /// finishes initializing or the selected locale changes.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.demoend.title");
            }
            if (bodyText != null)
            {
                bodyText.text = UiTextSource.Get("ui.demoend.body");
            }
            if (wishlistLabel != null)
            {
                wishlistLabel.text = UiTextSource.Get("ui.demoend.wishlist");
            }
            if (continueLabel != null)
            {
                continueLabel.text = UiTextSource.Get("ui.demoend.continue");
            }
        }

        private void HandleBossDefeated(string bossId)
        {
            // Only the final boss ends the demo; progression bosses that open dungeon gates must
            // never pause the game or show the wishlist screen (Docs/12 2026-06-20).
            if (bossId != finalBossId)
            {
                return;
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
            Time.timeScale = 0f;
        }

        private void OpenWishlist()
        {
            if (!string.IsNullOrEmpty(wishlistUrl))
            {
                Application.OpenURL(wishlistUrl);
            }
        }

        private void Continue()
        {
            Time.timeScale = 1f;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }
    }
}
