using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.Player;
using AshenVeil.Save;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Demo intro: pauses the game at scene start and lets the player pick the Berserker demo
    /// class. The inactive Arcanist references remain serialized only for old-save compatibility.
    /// Selecting a class re-applies class data through
    /// PlayerController.SetClass and unpauses. Also shows the controls reference.
    /// When the scene was entered through an in-game portal (SceneFlow.EnteredViaPortal, Docs/12
    /// 2026-06-21) it auto-restores the run from the save and skips the screen, so travelling between
    /// Town and Combat never re-prompts for a class or blocks progress. Portal arrivals already went
    /// through the dedicated 99_Loading scene, so the auto-restore path deliberately shows NO second
    /// loading overlay; only a pick/Continue on this screen plays the short unscaled-time overlay.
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

        [Tooltip("Loading overlay shown briefly after a class pick / Continue (unscaled time). Wired by AshenVeil > Setup > Build Loading Screen; optional - when missing the game starts immediately with a console warning.")]
        [SerializeField] private LoadingScreenView loadingOverlay;

        [Tooltip("Seconds (unscaled) the start-game overlay takes to fill its bar 0 -> 100%. Keep short; this is presentation, not real loading.")]
        [SerializeField] private float startOverlaySeconds = 0.65f;

        [Tooltip("Owner scope 2026-08-30: expose only Ashbound Berserker in the first public demo while retaining old class save identities.")]
        [SerializeField] private bool berserkerOnlyDemo = true;

        // Set when the scene was entered via a portal; the restore is deferred to the first Update
        // so it runs after every Start (notably PlayerController.Start, which rebuilds the skill tree).
        private bool pendingPortalRestore;

        // Latched by the first successful pick/continue; blocks every further button press so
        // SetClass/BeginNewRun/ContinueRun can never run twice for one start.
        private bool startInProgress;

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
                arcanistButton.gameObject.SetActive(!berserkerOnlyDemo);
                if (!berserkerOnlyDemo)
                {
                    arcanistButton.onClick.AddListener(() => Select(arcanistData));
                }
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

            // Arrived mid-run via a portal: restore from the save and skip the class-select screen.
            // Defer the actual restore to the first Update so it runs AFTER every Start - notably
            // PlayerController.Start, which re-applies class data and rebuilds the skill tree and would
            // otherwise wipe the just-restored purchases. Keep the panel hidden and the game frozen
            // until then so no live frame slips through.
            if (SceneFlow.EnteredViaPortal)
            {
                SceneFlow.EnteredViaPortal = false; // one-shot: consume it
                pendingPortalRestore = true;
                panelRoot.SetActive(false);
                Time.timeScale = 0f;
                return;
            }

            panelRoot.SetActive(true);
            Time.timeScale = 0f;
        }

        private void Update()
        {
            if (!pendingPortalRestore)
            {
                return;
            }
            pendingPortalRestore = false;

            // Every Start has now run, so restoring here can't be clobbered by a later Start.
            if (saveSystem != null && saveSystem.ContinueRun())
            {
                Time.timeScale = 1f; // panel is already hidden
                return;
            }

            // Restore failed (missing/invalid save): fall back to the normal class-select screen.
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
            if (!berserkerOnlyDemo && arcanistLabel != null && arcanistData != null)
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
            if (startInProgress)
            {
                return; // a start is already underway; ignore further clicks
            }
            startInProgress = true;
            SetChoiceButtonsInteractable(false);

            // Original order preserved: apply the class, then begin the new run - exactly once.
            if (player != null && classData != null)
            {
                player.SetClass(classData);
            }

            // A fresh class pick starts a new run, overwriting the previous save (Docs/12).
            if (saveSystem != null)
            {
                saveSystem.BeginNewRun();
            }

            FinishStart();
        }

        /// <summary>Continue button: restores the save and unpauses. Stays on this screen when loading fails.</summary>
        private void ContinueSaved()
        {
            if (startInProgress)
            {
                return;
            }

            // Restore FIRST: when it fails the screen stays fully interactive - never a
            // loading overlay stuck over a run that did not start.
            if (saveSystem == null || !saveSystem.ContinueRun())
            {
                return;
            }

            startInProgress = true;
            SetChoiceButtonsInteractable(false);
            FinishStart();
        }

        /// <summary>
        /// Plays the short start-game loading overlay, then closes the screen and unpauses.
        /// Falls back to an immediate start when no overlay is wired, so a missing reference
        /// can never soft-lock the game on the class-select screen.
        /// </summary>
        private void FinishStart()
        {
            if (loadingOverlay == null)
            {
                Debug.LogWarning("ClassSelectUI has no loading overlay wired; starting without the transition.", this);
                CloseAndUnpause();
                return;
            }
            StartCoroutine(StartGameOverlay());
        }

        // Runs on unscaled time: the game is still paused (timeScale 0) under this overlay.
        private IEnumerator StartGameOverlay()
        {
            loadingOverlay.Show();
            loadingOverlay.SetProgress(0f);

            float duration = Mathf.Max(0.1f, startOverlaySeconds);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                loadingOverlay.SetProgress(elapsed / duration);
                yield return null;
            }

            // The full bar must be visible for at least one rendered frame before anything closes.
            loadingOverlay.SetProgress(1f);
            yield return null;

            loadingOverlay.Hide();
            CloseAndUnpause();
        }

        private void CloseAndUnpause()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            Time.timeScale = 1f;
        }

        private void SetChoiceButtonsInteractable(bool interactable)
        {
            if (berserkerButton != null)
            {
                berserkerButton.interactable = interactable;
            }
            if (arcanistButton != null)
            {
                arcanistButton.interactable = interactable;
            }
            if (continueButton != null)
            {
                continueButton.interactable = interactable;
            }
        }
    }
}
