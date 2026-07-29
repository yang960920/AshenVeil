using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Main menu (00_MainMenu, Build Index 0): Start Game / Settings / Community / Quit Game.
    /// Start travels to the character roster (00_CharacterRoster, slice 3 2026-07-29) through
    /// the loading screen (LoadingTransition / 99_Loading) WITHOUT raising
    /// SceneFlow.EnteredViaPortal - the roster's own Play confirmation is what activates a
    /// character and rides SceneFlow into Town later. Settings toggles the
    /// SettingsPanelUI overlay; Community opens the studio site in the default browser; Quit
    /// exits the application (stops Play Mode in the editor).
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the MainMenu_Canvas object in 00_MainMenu
    /// (created by AshenVeil > Setup > Build Main Menu Scene).
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Tooltip("Scene loaded by Start Game (must be in Build Settings). The character roster screen since slice 3.")]
        [SerializeField] private string startSceneName = "00_CharacterRoster";

        [Tooltip("URL opened by the Community button. Leave empty to show the button disabled (grayed out).")]
        [SerializeField] private string communityUrl = "";

        [Tooltip("Start Game button.")]
        [SerializeField] private Button startButton;

        [Tooltip("Start Game label, filled from ui.mainmenu.start.")]
        [SerializeField] private TMP_Text startLabel;

        [Tooltip("Settings button.")]
        [SerializeField] private Button settingsButton;

        [Tooltip("Settings label, filled from ui.mainmenu.settings.")]
        [SerializeField] private TMP_Text settingsLabel;

        [Tooltip("Community button.")]
        [SerializeField] private Button communityButton;

        [Tooltip("Community label, filled from ui.mainmenu.community.")]
        [SerializeField] private TMP_Text communityLabel;

        [Tooltip("Quit Game button.")]
        [SerializeField] private Button quitButton;

        [Tooltip("Quit Game label, filled from ui.mainmenu.quit.")]
        [SerializeField] private TMP_Text quitLabel;

        [Tooltip("Settings overlay panel root, hidden until the Settings button is pressed.")]
        [SerializeField] private GameObject settingsPanel;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (startButton != null)
            {
                startButton.onClick.AddListener(StartGame);
            }
            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OpenSettings);
            }
            if (communityButton != null)
            {
                communityButton.onClick.AddListener(OpenCommunity);
                communityButton.interactable = !string.IsNullOrWhiteSpace(communityUrl);
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        private void ApplyTexts()
        {
            if (startLabel != null)
            {
                startLabel.text = UiTextSource.Get("ui.mainmenu.start");
            }
            if (settingsLabel != null)
            {
                settingsLabel.text = UiTextSource.Get("ui.mainmenu.settings");
            }
            if (communityLabel != null)
            {
                communityLabel.text = UiTextSource.Get("ui.mainmenu.community");
            }
            if (quitLabel != null)
            {
                quitLabel.text = UiTextSource.Get("ui.mainmenu.quit");
            }
        }

        private void StartGame()
        {
            if (string.IsNullOrWhiteSpace(startSceneName))
            {
                Debug.LogError("MainMenuUI has no start scene name; cannot start the game.", this);
                return;
            }
            if (LoadingTransition.IsTransitioning)
            {
                return; // double click while the loading screen is already on its way
            }
            // Defensive: the menu never pauses, but a stray 0 timescale must not carry into Town.
            Time.timeScale = 1f;
            // Deliberately NOT SceneFlow.GoToScene: a menu start is not portal travel, so
            // EnteredViaPortal stays false and the class-select screen shows on arrival.
            LoadingTransition.BeginTransition(startSceneName);
        }

        private void OpenSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        private void OpenCommunity()
        {
            if (!string.IsNullOrWhiteSpace(communityUrl))
            {
                Application.OpenURL(communityUrl);
            }
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
