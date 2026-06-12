using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Boss;

namespace AshenVeil.UI
{
    /// <summary>
    /// Demo ending: listens for BossController.OnBossDefeated, then pauses the game and shows
    /// the thank-you screen with the wishlist CTA (Docs/08 boss fight requirement). The
    /// wishlist button stays hidden until a store URL is configured, so the demo never shows
    /// a dead link. Continue unpauses for free-roam play.
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the DemoEndPanel object under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Demo Flow UI).
    /// </summary>
    public class DemoEndUI : MonoBehaviour
    {
        [Tooltip("Dim panel shown when the boss dies. The game is paused while it is visible.")]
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
            BossController.OnBossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            BossController.OnBossDefeated -= HandleBossDefeated;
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

        private void HandleBossDefeated()
        {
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
