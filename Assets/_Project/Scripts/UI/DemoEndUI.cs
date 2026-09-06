using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Boss;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Demo ending: reacts ONLY when the final boss (finalBossId) is cleared for the FIRST time
    /// this save - via DungeonProgress.OnBossFirstCleared - then pauses the game and shows the
    /// thank-you screen with the wishlist CTA (Docs/08 boss fight requirement). Re-killing a
    /// regenerated boss through the town farming loop never re-shows the screen (BUG-005); a new
    /// run resets progression, so its first kill triggers it again. In scenes without a
    /// DungeonProgress (tests / legacy), the raw BossController.OnBossDefeatedId kill event is the
    /// fallback trigger. In the 2-3 map structure (Docs/12 2026-06-20) earlier bosses are
    /// progression bosses that open dungeon gates and must not end the demo, so the screen is
    /// gated on the final boss only. The wishlist button stays hidden until a store URL is
    /// configured, so the demo never shows a dead link. Continue unpauses for free-roam play.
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
        private Coroutine pendingDeathPresentation;

        private void OnEnable()
        {
            DungeonProgress.OnBossFirstCleared += HandleBossDefeated;
            BossController.OnBossDefeatedId += HandleBossDefeatedEveryKill;
        }

        private void OnDisable()
        {
            DungeonProgress.OnBossFirstCleared -= HandleBossDefeated;
            BossController.OnBossDefeatedId -= HandleBossDefeatedEveryKill;
            if (pendingDeathPresentation != null) StopCoroutine(pendingDeathPresentation);
            pendingDeathPresentation = null;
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

        /// <summary>Fallback for scenes without a DungeonProgress (tests / legacy setups): keep the
        /// legacy every-kill trigger. With one present, OnBossFirstCleared drives the screen instead,
        /// so a regenerated boss re-kill (town farming loop) never re-shows the ending (BUG-005).</summary>
        private void HandleBossDefeatedEveryKill(string bossId)
        {
            if (DungeonProgress.HasInstance)
            {
                return;
            }
            HandleBossDefeated(bossId);
        }

        private void HandleBossDefeated(string bossId)
        {
            // Only the final boss ends the demo; progression bosses that open dungeon gates must
            // never pause the game or show the wishlist screen (Docs/12 2026-06-20).
            if (bossId != finalBossId)
            {
                return;
            }

            if (pendingDeathPresentation != null) return;
            foreach (BossController boss in FindObjectsByType<BossController>(FindObjectsSortMode.None))
            {
                if (boss.BossId == bossId && boss.IsDeathPresentationPlaying)
                {
                    pendingDeathPresentation = StartCoroutine(ShowAfterDeathPresentation(boss));
                    return;
                }
            }
            ShowEnding();
        }

        private IEnumerator ShowAfterDeathPresentation(BossController boss)
        {
            while (boss != null && boss.IsDeathPresentationPlaying) yield return null;
            pendingDeathPresentation = null;
            // ResetEncounter cancels the old visual sequence rather than pausing a new fight.
            if (boss == null || boss.IsDefeated) ShowEnding();
        }

        private void ShowEnding()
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
