using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Emberkeeper choice dialogue (owner decision 2026-07-03), replacing the old all-in-one
    /// E-key rest with three explicit choices: Rest &amp; Recover (full heal + potion refill),
    /// Reset the Dungeon (queues the one-shot DungeonResetRequest consumed on the next combat
    /// entry), and Leave (close without changing anything - cleared rooms stay cleared).
    /// Opened/closed by <see cref="TownHealer"/>; both action buttons also close the panel.
    /// All strings come from UiTextSource per the localization rule.
    /// Attach to: the HealerDialoguePanel object under HUD_Canvas in 01_Town
    /// (created by AshenVeil > Setup > Build Town Scene).
    /// </summary>
    public class HealerDialogueUI : MonoBehaviour
    {
        [Tooltip("Dim panel toggled by Open/Close. Starts hidden.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Dialogue title, filled from ui.healer.title.")]
        [SerializeField] private TMP_Text titleText;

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
        }

        /// <summary>Opens the dialogue for the given healer; its choices call back into it.</summary>
        public void Open(TownHealer caller)
        {
            healer = caller;
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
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

        private void ChooseHeal()
        {
            if (healer != null)
            {
                healer.RestoreVitals();
            }
            Close();
        }

        private void ChooseReset()
        {
            if (healer != null)
            {
                healer.RequestDungeonReset();
            }
            Close();
        }
    }
}
