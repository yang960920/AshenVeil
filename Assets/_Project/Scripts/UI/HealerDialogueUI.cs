using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Emberkeeper conversation dialogue (owner decisions 2026-07-03 / 2026-07-14): a portrait,
    /// a spoken line, and three choices. Opening shows one of the greeting lines (the player is
    /// addressed as "wanderer"); Rest and Reset perform their action AND keep the panel open with
    /// the Emberkeeper's tailored response, so the choice reads as conversation; Leave closes.
    /// Rest = full heal + potion refill, Reset = queue the one-shot DungeonResetRequest consumed
    /// on the next combat entry, Leave = nothing changes (cleared rooms stay cleared).
    /// All strings come from UiTextSource per the localization rule.
    /// Attach to: the HealerDialoguePanel object under HUD_Canvas in 01_Town
    /// (created by AshenVeil > Setup > Build Town Scene).
    /// </summary>
    public class HealerDialogueUI : MonoBehaviour
    {
        // ui.healer.greeting.1 .. ui.healer.greeting.N - one is rolled per Open().
        private const int GreetingCount = 3;

        [Tooltip("Dim panel toggled by Open/Close. Starts hidden.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Dialogue title (the speaker's name), filled from ui.healer.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Emberkeeper portrait shown beside the dialogue text. May stay empty until the art lands.")]
        [SerializeField] private Image portraitImage;

        [Tooltip("The Emberkeeper's spoken line: a greeting on open, then the chosen action's response.")]
        [SerializeField] private TMP_Text bodyText;

        [Tooltip("Rest choice: full heal + potion refill via TownHealer.RestoreVitals.")]
        [SerializeField] private Button healButton;

        [Tooltip("Rest button label, filled from ui.healer.heal.")]
        [SerializeField] private TMP_Text healLabel;

        [Tooltip("Reset choice: queue the dungeon regenerate via TownHealer.RequestDungeonReset.")]
        [SerializeField] private Button resetButton;

        [Tooltip("Reset button label, filled from ui.healer.reset.")]
        [SerializeField] private TMP_Text resetLabel;

        [Tooltip("Leave choice: close the dialogue without doing anything.")]
        [SerializeField] private Button closeButton;

        [Tooltip("Leave button label, filled from ui.healer.close.")]
        [SerializeField] private TMP_Text closeLabel;

        // The healer that opened the dialogue; the action buttons call back into it.
        private TownHealer healer;

        // The localization key of the line currently on screen (greeting or response). Kept so a
        // mid-conversation locale change re-translates the spoken line too, not just the static
        // labels - otherwise the body would stay stuck in the locale it was first shown in.
        private string currentBodyKey;

        /// <summary>True while the dialogue is on screen.</summary>
        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (healButton != null)
            {
                healButton.onClick.AddListener(ChooseHeal);
            }
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(ChooseReset);
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            // No portrait art assigned (pre-delivery scenes): hide the empty frame instead of
            // showing a blank box in a build.
            if (portraitImage != null && portraitImage.sprite == null)
            {
                portraitImage.gameObject.SetActive(false);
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
                titleText.text = UiTextSource.Get("ui.healer.title");
            }
            if (healLabel != null)
            {
                healLabel.text = UiTextSource.Get("ui.healer.heal");
            }
            if (resetLabel != null)
            {
                resetLabel.text = UiTextSource.Get("ui.healer.reset");
            }
            if (closeLabel != null)
            {
                closeLabel.text = UiTextSource.Get("ui.healer.close");
            }
            // Re-translate the spoken line on a locale change so the Emberkeeper's words follow the
            // language like the labels do (the body is otherwise only set imperatively in Say()).
            if (bodyText != null && !string.IsNullOrEmpty(currentBodyKey))
            {
                bodyText.text = UiTextSource.Get(currentBodyKey);
            }
        }

        /// <summary>Opens the dialogue for the given healer with a random greeting line.</summary>
        public void Open(TownHealer caller)
        {
            healer = caller;
            Say($"ui.healer.greeting.{Random.Range(1, GreetingCount + 1)}");
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        private void Say(string key)
        {
            currentBodyKey = key; // remembered so ApplyTexts() can re-translate it on a locale change
            if (bodyText != null)
            {
                bodyText.text = UiTextSource.Get(key);
            }
        }

        /// <summary>Closes the dialogue without any action - the "leave it as it is" choice.</summary>
        public void Close()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            healer = null;
        }

        // Rest/Reset stay open with the Emberkeeper's response (owner 2026-07-14) so the choice
        // reads as conversation; only Leave (or walking away) closes the panel.
        private void ChooseHeal()
        {
            if (healer != null)
            {
                healer.RestoreVitals();
            }
            Say("ui.healer.response.heal");
        }

        private void ChooseReset()
        {
            if (healer != null)
            {
                healer.RequestDungeonReset();
            }
            Say("ui.healer.response.reset");
        }
    }
}
