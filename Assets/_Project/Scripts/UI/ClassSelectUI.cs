using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Player;
using AshenVeil.Save;

namespace AshenVeil.UI
{
    /// <summary>
    /// Demo intro: pauses the game at scene start and lets the player pick one of the two demo
    /// classes (Docs/02 demo structure). Selecting a class re-applies class data through
    /// PlayerController.SetClass and unpauses. Also shows the controls reference.
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the ClassSelectPanel object under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Demo Flow UI).
    /// </summary>
    public class ClassSelectUI : MonoBehaviour
    {
        [Tooltip("Player whose class is being chosen. Wired by Build Demo Flow UI.")]
        [SerializeField] private PlayerController player;

        [Tooltip("Class applied by the left button. Assign Class_AshboundBerserker.")]
        [SerializeField] private PlayerClassData berserkerData;

        [Tooltip("Class applied by the right button. Assign Class_EmberArcanist.")]
        [SerializeField] private PlayerClassData arcanistData;

        [Tooltip("Dim panel shown while choosing. The game is paused while it is visible.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Title text, filled from ui.intro.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Controls reference text, filled from ui.intro.controls.")]
        [SerializeField] private TMP_Text controlsText;

        [Tooltip("Berserker pick button.")]
        [SerializeField] private Button berserkerButton;

        [Tooltip("Berserker button label, filled from the class name key.")]
        [SerializeField] private TMP_Text berserkerLabel;

        [Tooltip("Arcanist pick button.")]
        [SerializeField] private Button arcanistButton;

        [Tooltip("Arcanist button label, filled from the class name key.")]
        [SerializeField] private TMP_Text arcanistLabel;

        [Tooltip("Save system for the Continue flow. Wired by Build Save System; optional - without it the Continue button stays hidden.")]
        [SerializeField] private SaveSystem saveSystem;

        [Tooltip("Continue button, shown only when a save file exists. Wired by Build Save System.")]
        [SerializeField] private Button continueButton;

        [Tooltip("Continue button label, filled from ui.intro.continue.")]
        [SerializeField] private TMP_Text continueLabel;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (berserkerButton != null)
            {
                berserkerButton.onClick.AddListener(() => Select(berserkerData));
            }
            if (arcanistButton != null)
            {
                arcanistButton.onClick.AddListener(() => Select(arcanistData));
            }
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(ContinueSaved);
                continueButton.gameObject.SetActive(saveSystem != null && saveSystem.HasSave());
            }

            if (player == null || panelRoot == null)
            {
                Debug.LogError("ClassSelectUI is missing the player or panel reference; skipping the class select screen.", this);
                return;
            }

            panelRoot.SetActive(true);
            Time.timeScale = 0f;
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        /// <summary>
        /// (Re)applies all static labels. Called at Start and again whenever localization
        /// finishes initializing or the selected locale changes, so the screen never keeps
        /// first-frame English fallbacks.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.intro.title");
            }
            if (controlsText != null)
            {
                controlsText.text = UiTextSource.Get("ui.intro.controls");
            }
            if (berserkerLabel != null && berserkerData != null)
            {
                berserkerLabel.text = UiTextSource.Get(berserkerData.ClassNameKey);
            }
            if (arcanistLabel != null && arcanistData != null)
            {
                arcanistLabel.text = UiTextSource.Get(arcanistData.ClassNameKey);
            }
            if (continueLabel != null)
            {
                continueLabel.text = UiTextSource.Get("ui.intro.continue");
            }
        }

        private void Select(PlayerClassData classData)
        {
            if (player != null && classData != null)
            {
                player.SetClass(classData);
            }

            // A fresh class pick starts a new run, overwriting the previous save (Docs/12).
            if (saveSystem != null)
            {
                saveSystem.BeginNewRun();
            }

            Time.timeScale = 1f;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        /// <summary>Continue button: restores the save and unpauses. Stays on this screen when loading fails.</summary>
        private void ContinueSaved()
        {
            if (saveSystem == null || !saveSystem.ContinueRun())
            {
                return;
            }

            Time.timeScale = 1f;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }
    }
}
