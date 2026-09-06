using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Combat;
using AshenVeil.Save;

namespace AshenVeil.UI
{
    /// <summary>
    /// ESC pause menu for the gameplay scenes (owner request 2026-07-17): Main Menu /
    /// Character Select / Settings / Quit Game, in the healer-dialogue window style.
    /// Opening freezes the game (Time.timeScale 0 — the same pause the class-select screen
    /// uses, so movement/skills/enemies all halt); closing restores it. ESC is close-first:
    /// it clears the settings sub-panel, then any open gameplay window (healer dialogue,
    /// inventory, skill tree), and only a press with nothing open brings up the pause menu.
    /// The menu never opens while the game is already frozen by another screen (class select,
    /// death pause) or the player is dead.
    ///
    /// Main Menu SAVES the run and loads the menu scene with a plain LoadScene — deliberately
    /// NOT SceneFlow.GoToScene: that would raise EnteredViaPortal, which the next Start Game's
    /// ClassSelectUI would consume and silently skip the character-select screen.
    /// Character Select is a scaffold: the button is built non-interactable until the
    /// dedicated character-select flow exists (owner 2026-07-17: "일단은 구성만").
    /// All strings come from UiTextSource per the localization isolation rule.
    /// Attach to: the PauseMenuPanel object under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Pause Menu).
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        [Tooltip("Scene loaded by the Main Menu button (must be in Build Settings).")]
        [SerializeField] private string mainMenuSceneName = "00_MainMenu";

        [Tooltip("Dim + window root toggled by ESC. The game is frozen while it is visible.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Window title, filled from ui.pause.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Main Menu button (saves the run, then leaves for the menu scene).")]
        [SerializeField] private Button mainMenuButton;

        [Tooltip("Main Menu label, filled from ui.pause.main_menu.")]
        [SerializeField] private TMP_Text mainMenuLabel;

        [Tooltip("Character Select button. Built non-interactable: scaffold until the flow exists.")]
        [SerializeField] private Button characterSelectButton;

        [Tooltip("Character Select label, filled from ui.pause.character_select.")]
        [SerializeField] private TMP_Text characterSelectLabel;

        [Tooltip("Settings button; opens the shared settings overlay.")]
        [SerializeField] private Button settingsButton;

        [Tooltip("Settings label, filled from ui.mainmenu.settings.")]
        [SerializeField] private TMP_Text settingsLabel;

        [Tooltip("Quit Game button (saves the run, then exits the application).")]
        [SerializeField] private Button quitButton;

        [Tooltip("Quit Game label, filled from ui.mainmenu.quit.")]
        [SerializeField] private TMP_Text quitLabel;

        [Tooltip("Shared settings overlay (SettingsPanelUI), same panel as the main menu's.")]
        [SerializeField] private GameObject settingsPanel;

        [Tooltip("Save system used before leaving/quitting. Optional - resolved from the scene when empty.")]
        [SerializeField] private SaveSystem saveSystem;

        [Tooltip("Player health for the dead-player guard. Optional - resolved from the Player tag when empty.")]
        [SerializeField] private Health playerHealth;

        // Windows ESC closes before the pause menu may open (owner 2026-07-17: ESC first clears
        // whatever is open; the menu only appears on a press with nothing open). Resolved from
        // the scene in Start - the healer dialogue only exists in Town, so null entries are normal.
        private HealerDialogueUI healerDialogue;
        private InventoryPanelUI inventoryPanel;
        private SkillTreeUI skillTree;
        private PassiveTreeUI passiveTree;
        private RunePanelUI runePanel;
        private AshenImprintPanelUI imprintPanel;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (saveSystem == null)
            {
                saveSystem = FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            }
            if (playerHealth == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                playerHealth = player != null ? player.GetComponent<Health>() : null;
            }
            healerDialogue = FindFirstObjectByType<HealerDialogueUI>(FindObjectsInactive.Include);
            inventoryPanel = FindFirstObjectByType<InventoryPanelUI>(FindObjectsInactive.Include);
            skillTree = FindFirstObjectByType<SkillTreeUI>(FindObjectsInactive.Include);
            passiveTree = FindFirstObjectByType<PassiveTreeUI>(FindObjectsInactive.Include);
            runePanel = FindFirstObjectByType<RunePanelUI>(FindObjectsInactive.Include);

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(GoToMainMenu);
            }
            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OpenSettings);
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
            // characterSelectButton gets no handler yet - non-interactable scaffold. Dim its
            // label the same way the settings panel dims unselectable languages.
            if (characterSelectButton != null && !characterSelectButton.interactable && characterSelectLabel != null)
            {
                Color dimmed = characterSelectLabel.color;
                dimmed.a = 0.4f;
                characterSelectLabel.color = dimmed;
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                settingsPanel.SetActive(false);
                return;
            }
            if (panelRoot == null)
            {
                return;
            }
            if (panelRoot.activeSelf)
            {
                Close();
                return;
            }

            // Close-first pass: an ESC press that finds other windows open only clears them;
            // the pause menu itself appears on the next press, with a clean screen behind it.
            if (CloseOpenWindows())
            {
                return;
            }

            // Opening guards: never stack on another freeze (class select, death pause) and
            // never open over a corpse - the respawn overlay owns that moment.
            if (Time.timeScale == 0f || (playerHealth != null && playerHealth.IsDead))
            {
                return;
            }
            panelRoot.SetActive(true);
            Time.timeScale = 0f;
        }

        /// <summary>Closes every open gameplay window; true when this press closed something.</summary>
        private bool CloseOpenWindows()
        {
            bool closed = false;
            if (imprintPanel == null) imprintPanel = FindFirstObjectByType<AshenImprintPanelUI>(FindObjectsInactive.Include);
            if (imprintPanel != null && imprintPanel.IsOpen)
            {
                imprintPanel.Close();
                closed = true;
            }
            if (healerDialogue != null && healerDialogue.IsOpen)
            {
                healerDialogue.Close();
                closed = true;
            }
            if (inventoryPanel != null && inventoryPanel.IsOpen)
            {
                inventoryPanel.Close();
                closed = true;
            }
            if (skillTree != null && skillTree.IsOpen)
            {
                skillTree.Close();
                closed = true;
            }
            if (passiveTree != null && passiveTree.IsOpen)
            {
                passiveTree.Close();
                closed = true;
            }
            if (runePanel != null && runePanel.IsOpen)
            {
                runePanel.Close();
                closed = true;
            }
            return closed;
        }

        private void Close()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
            panelRoot.SetActive(false);
            Time.timeScale = 1f;
        }

        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.pause.title");
            }
            if (mainMenuLabel != null)
            {
                mainMenuLabel.text = UiTextSource.Get("ui.pause.main_menu");
            }
            if (characterSelectLabel != null)
            {
                characterSelectLabel.text = UiTextSource.Get("ui.pause.character_select");
            }
            if (settingsLabel != null)
            {
                settingsLabel.text = UiTextSource.Get("ui.mainmenu.settings");
            }
            if (quitLabel != null)
            {
                quitLabel.text = UiTextSource.Get("ui.mainmenu.quit");
            }
        }

        private void OpenSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        private void GoToMainMenu()
        {
            if (saveSystem != null)
            {
                saveSystem.SaveNow(); // no-op until a run is active
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void QuitGame()
        {
            if (saveSystem != null)
            {
                saveSystem.SaveNow();
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
