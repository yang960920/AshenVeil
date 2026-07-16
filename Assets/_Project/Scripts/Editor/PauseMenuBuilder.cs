using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Combat;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click ESC pause menu for the OPEN gameplay scene (owner request 2026-07-17).
    /// Menu: AshenVeil > Setup > Build Pause Menu. Run it once in 01_Town and once in
    /// 02_Dungeon01_RuinedOutskirts (any scene containing HUD_Canvas), then save the scene.
    ///
    /// Builds, in the healer-dialogue window style (TownSceneBuilder frame helpers):
    /// PauseMenuPanel under HUD_Canvas with a dim + framed window + title + four stacked
    /// buttons (Main Menu / Character Select / Settings / Quit Game), plus the SAME settings
    /// overlay the main menu uses (MainMenuSceneBuilder.BuildSettingsPanel), and wires
    /// PauseMenuUI. Character Select is built non-interactable — scaffold only.
    /// Idempotent guard: aborts when PauseMenuPanel already exists in the scene.
    /// </summary>
    public static class PauseMenuBuilder
    {
        private const string FontPath = "Assets/_Project/Art/Fonts/NotoSansKR-Regular SDF.asset";
        private const string PanelName = "PauseMenuPanel";

        [MenuItem("AshenVeil/Setup/Build Pause Menu")]
        public static void BuildPauseMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Pause Menu must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find("HUD_Canvas");
            if (canvasGo == null)
            {
                Debug.LogError("No HUD_Canvas in the open scene. Open 01_Town or 02_Dungeon01_RuinedOutskirts and retry.");
                return;
            }
            if (canvasGo.transform.Find(PanelName) != null)
            {
                Debug.LogError($"'{PanelName}' already exists in this scene. Delete it (and the SettingsPanel sibling) first to rebuild.");
                return;
            }
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
            {
                Debug.LogError($"Font asset not found: {FontPath}.");
                return;
            }

            // Root stays permanently active so PauseMenuUI can catch ESC; the Panel child
            // (dim + window) is what toggles, mirroring the healer dialogue structure.
            var root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvasGo.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)root.transform);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

            Image windowFill = TownSceneBuilder.CreateFramedBox(panel.transform, "Window",
                Vector2.zero, new Vector2(440f, 440f), TownSceneBuilder.WindowFillColor, borderWidth: 3f);
            Transform window = windowFill.transform.parent;

            TextMeshProUGUI title = UiSetupBuilder.CreateText(window, "TitleText", 32f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)title.transform, new Vector2(0f, 170f), new Vector2(380f, 44f));

            Button mainMenuButton = TownSceneBuilder.CreateFramedButton(window, "MainMenuButton",
                new Vector2(0f, 95f), new Vector2(320f, 56f),
                new Color(0.27f, 0.2f, 0.11f, 1f), out TextMeshProUGUI mainMenuLabel);
            Button characterSelectButton = TownSceneBuilder.CreateFramedButton(window, "CharacterSelectButton",
                new Vector2(0f, 25f), new Vector2(320f, 56f),
                new Color(0.17f, 0.16f, 0.15f, 1f), out TextMeshProUGUI characterSelectLabel);
            Button settingsButton = TownSceneBuilder.CreateFramedButton(window, "SettingsButton",
                new Vector2(0f, -45f), new Vector2(320f, 56f),
                new Color(0.17f, 0.16f, 0.15f, 1f), out TextMeshProUGUI settingsLabel);
            Button quitButton = TownSceneBuilder.CreateFramedButton(window, "QuitButton",
                new Vector2(0f, -115f), new Vector2(320f, 56f),
                new Color(0.32f, 0.13f, 0.11f, 1f), out TextMeshProUGUI quitLabel);

            // Scaffold: no character-select flow yet (owner 2026-07-17, "구성만").
            characterSelectButton.interactable = false;

            // The identical settings overlay the main menu uses; sibling added after the pause
            // root so it renders on top of the pause window.
            GameObject settingsPanel = MainMenuSceneBuilder.BuildSettingsPanel(canvasGo.transform, font);

            var ui = root.AddComponent<PauseMenuUI>();
            var so = new SerializedObject(ui);
            so.FindProperty("mainMenuSceneName").stringValue = "00_MainMenu";
            UiSetupBuilder.SetReference(so, "panelRoot", panel);
            UiSetupBuilder.SetReference(so, "titleText", title);
            UiSetupBuilder.SetReference(so, "mainMenuButton", mainMenuButton);
            UiSetupBuilder.SetReference(so, "mainMenuLabel", mainMenuLabel);
            UiSetupBuilder.SetReference(so, "characterSelectButton", characterSelectButton);
            UiSetupBuilder.SetReference(so, "characterSelectLabel", characterSelectLabel);
            UiSetupBuilder.SetReference(so, "settingsButton", settingsButton);
            UiSetupBuilder.SetReference(so, "settingsLabel", settingsLabel);
            UiSetupBuilder.SetReference(so, "quitButton", quitButton);
            UiSetupBuilder.SetReference(so, "quitLabel", quitLabel);
            UiSetupBuilder.SetReference(so, "settingsPanel", settingsPanel);
            UiSetupBuilder.SetReference(so, "saveSystem", Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include));
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            UiSetupBuilder.SetReference(so, "playerHealth", player != null ? player.GetComponent<Health>() : null);
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);
            settingsPanel.SetActive(false);

            // Keep the death overlay above everything, matching the HUD builder's ordering rule.
            Transform deathOverlay = canvasGo.transform.Find("DeathOverlay");
            if (deathOverlay != null)
            {
                deathOverlay.SetAsLastSibling();
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Pause menu built under HUD_Canvas (ESC: Main Menu / Character Select [scaffold] / " +
                      "Settings / Quit Game). Save the scene, then repeat in the other gameplay scene.");
        }
    }
}
