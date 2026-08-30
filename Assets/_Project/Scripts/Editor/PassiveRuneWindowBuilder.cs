using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Stage-3 scene/UI application for the Berserker passive tree and rune window. Generated
    /// roots have stable names and are replaced in place; unrelated scene objects are untouched.
    /// </summary>
    public static class PassiveRuneWindowBuilder
    {
        private const string TownScene = "Assets/_Project/Scenes/01_Town.unity";
        private const string DungeonScene = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string ArtFolder = "Assets/_Project/Art/UI/PassiveRuneDrafts/";
        private const string PassiveIconFolder = "Assets/_Project/Art/UI/PassiveNodeIcons/";
        private const string RuneFolder = "Assets/_Project/ScriptableObjects/Runes";
        private const string PassiveCanvasName = "PassiveTree_Canvas";
        private const string RuneCanvasName = "Rune_Canvas";

        private static readonly Dictionary<string, string> RuneIconFiles = new Dictionary<string, string>
        {
            { "Rune_RuinLeap_WideImpact", "UI_Rune_Berserker_RuinLeap_WideImpact_64.png" },
            { "Rune_RuinLeap_FocusedWrath", "UI_Rune_Berserker_RuinLeap_FocusedWrath_64.png" },
            { "Rune_RuinLeap_SwiftLeap", "UI_Rune_Berserker_RuinLeap_SwiftLeap_64.png" },
            { "Rune_RuinLeap_Relentless", "UI_Rune_Berserker_RuinLeap_RelentlessLeap_64.png" },
            { "Rune_RuinLeap_CrushingVerdict", "UI_Rune_Berserker_RuinLeap_CrushingVerdict_64.png" },
            { "Rune_RuinLeap_EchoingRuin", "UI_Rune_Berserker_RuinLeap_EchoingRuin_64.png" },
            { "Rune_BloodRoar_SwiftHowl", "UI_Rune_Berserker_BloodRoar_SwiftHowl_64.png" },
            { "Rune_BloodRoar_FrenziedHowl", "UI_Rune_Berserker_BloodRoar_FrenziedHowl_64.png" },
            { "Rune_BloodRoar_EnduringRoar", "UI_Rune_Berserker_BloodRoar_EnduringRoar_64.png" },
            { "Rune_BloodRoar_RapidRoar", "UI_Rune_Berserker_BloodRoar_RapidRoar_64.png" },
            { "Rune_BloodRoar_Overwhelming", "UI_Rune_Berserker_BloodRoar_OverwhelmingRoar_64.png" },
            { "Rune_BloodRoar_WardingRoar", "UI_Rune_Berserker_BloodRoar_WardingRoar_64.png" },
            { "Rune_ExecutionSpin_WideArc", "UI_Rune_Berserker_ExecutionSpin_WideArc_64.png" },
            { "Rune_ExecutionSpin_TightArc", "UI_Rune_Berserker_ExecutionSpin_TightArc_64.png" },
            { "Rune_ExecutionSpin_RapidCycle", "UI_Rune_Berserker_ExecutionSpin_RapidCycle_64.png" },
            { "Rune_ExecutionSpin_EnduringCycle", "UI_Rune_Berserker_ExecutionSpin_EnduringCycle_64.png" },
            { "Rune_ExecutionSpin_ExecutionersEdge", "UI_Rune_Berserker_ExecutionSpin_ExecutionersEdge_64.png" },
            { "Rune_ExecutionSpin_EliteHunter", "UI_Rune_Berserker_ExecutionSpin_EliteHunter_64.png" },
        };

        private static readonly string[] PassiveIconFiles =
        {
            "UI_Passive_Berserker_Ember_Entry.png",
            "UI_Passive_Berserker_Ember_Power.png",
            "UI_Passive_Berserker_Ember_Speed.png",
            "UI_Passive_Berserker_Ember_Critical.png",
            "UI_Passive_Berserker_Iron_Entry.png",
            "UI_Passive_Berserker_Iron_Life.png",
            "UI_Passive_Berserker_Iron_Barrier.png",
            "UI_Passive_Berserker_Iron_Absorb.png",
            "UI_Passive_Berserker_Pursuit_Entry.png",
            "UI_Passive_Berserker_Pursuit_Mobility.png",
            "UI_Passive_Berserker_Pursuit_Cooldown.png",
            "UI_Passive_Berserker_Pursuit_Hunt.png",
        };

        [MenuItem("AshenVeil/Setup/Build Passive Tree And Rune Windows")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Passive Tree And Rune Windows must run in Edit Mode.");
                return;
            }

            SkillRuneData[] runes = ImportAndAssignRuneIcons();
            Sprite[] passiveIcons = ImportPassiveNodeIcons();
            Sprite background = ImportSprite(
                ArtFolder + "UI_PassiveTree_Berserker_Background_Shaded_1920x1080.png", 2048);
            Sprite nodeSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            BuildScene(TownScene, runes, background, nodeSprite, passiveIcons);
            BuildScene(DungeonScene, runes, background, nodeSprite, passiveIcons);
            LocalizationSetupBuilder.BuildLocalizationTables();
            AssetDatabase.SaveAssets();
            Debug.Log("Passive tree + rune windows applied to Town and Dungeon. K = passives, U = runes.");
        }

        [MenuItem("AshenVeil/Setup/Apply Passive Node Icons")]
        public static void ApplyPassiveNodeIconsOnly()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Apply Passive Node Icons must run in Edit Mode.");
                return;
            }

            Sprite[] passiveIcons = ImportPassiveNodeIcons();
            ApplyPassiveNodeIconsToScene(TownScene, passiveIcons);
            ApplyPassiveNodeIconsToScene(DungeonScene, passiveIcons);
            AssetDatabase.SaveAssets();
            Debug.Log("Passive node icons applied to Town and Dungeon.");
        }

        private static Sprite[] ImportPassiveNodeIcons()
        {
            var icons = new Sprite[PassiveIconFiles.Length];
            for (int i = 0; i < PassiveIconFiles.Length; i++)
            {
                icons[i] = ImportSprite(PassiveIconFolder + PassiveIconFiles[i], 128);
            }
            return icons;
        }

        private static void ApplyPassiveNodeIconsToScene(string scenePath, Sprite[] passiveIcons)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            PassiveTreeUI ui = Object.FindFirstObjectByType<PassiveTreeUI>(FindObjectsInactive.Include);
            if (ui == null)
            {
                Debug.LogError($"PassiveTreeUI missing in {scenePath}; scene was not changed.");
                return;
            }

            var serialized = new SerializedObject(ui);
            SetReferenceArray(serialized, "nodeIcons", passiveIcons);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(ui);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static SkillRuneData[] ImportAndAssignRuneIcons()
        {
            var runes = new List<SkillRuneData>();
            foreach (KeyValuePair<string, string> pair in RuneIconFiles)
            {
                string runePath = $"{RuneFolder}/{pair.Key}.asset";
                SkillRuneData rune = AssetDatabase.LoadAssetAtPath<SkillRuneData>(runePath);
                if (rune == null)
                {
                    Debug.LogError($"Rune asset missing: {runePath}");
                    continue;
                }
                Sprite icon = ImportSprite(ArtFolder + pair.Value, 64);
                var serialized = new SerializedObject(rune);
                serialized.FindProperty("icon").objectReferenceValue = icon;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rune);
                runes.Add(rune);
            }
            return runes.OrderBy(r => r.RuneId, System.StringComparer.Ordinal).ToArray();
        }

        private static Sprite ImportSprite(string path, int maxSize)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Texture missing or not imported: {path}");
                return null;
            }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            var textureSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(textureSettings);
            textureSettings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(textureSettings);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = maxSize;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void BuildScene(string scenePath, SkillRuneData[] runes, Sprite background,
            Sprite nodeSprite, Sprite[] passiveIcons)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError($"Player tag not found in {scenePath}; scene was not changed.");
                return;
            }

            RemoveGeneratedRoot(PassiveCanvasName);
            RemoveGeneratedRoot(RuneCanvasName);
            DisableLegacyActiveSkillTree();
            CreatePassiveCanvas(player, background, nodeSprite, passiveIcons);
            CreateRuneCanvas(player, runes);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void RemoveGeneratedRoot(string name)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        private static void DisableLegacyActiveSkillTree()
        {
            SkillTreeUI legacy = Object.FindFirstObjectByType<SkillTreeUI>(FindObjectsInactive.Include);
            if (legacy == null)
            {
                return;
            }
            var serialized = new SerializedObject(legacy);
            SerializedProperty rootProperty = serialized.FindProperty("windowRoot");
            if (rootProperty != null && rootProperty.objectReferenceValue is GameObject root)
            {
                root.SetActive(false);
            }
            legacy.enabled = false;
            EditorUtility.SetDirty(legacy);
        }

        private static void CreatePassiveCanvas(GameObject player, Sprite background, Sprite nodeSprite,
            Sprite[] passiveIcons)
        {
            Canvas canvas = CreateCanvas(PassiveCanvasName, 210);
            GameObject window = CreatePanel(canvas.transform, "WindowRoot",
                new Color32(0x06, 0x07, 0x09, 0xFC));
            Stretch((RectTransform)window.transform);

            Image character = CreateImage(window.transform, "BerserkerBackdrop");
            Stretch(character.rectTransform);
            character.sprite = background;
            character.preserveAspect = true;
            character.color = new Color(1f, 1f, 1f, 0.62f);
            character.raycastTarget = false;

            TMP_Text title = CreateText(window.transform, "Title", 31f,
                TextAlignmentOptions.TopLeft, new Color32(0xE6, 0xD5, 0xB1, 0xFF));
            SetTopLeft(title.rectTransform, 42f, -24f, 500f, 46f);
            TMP_Text points = CreateText(window.transform, "Points", 23f,
                TextAlignmentOptions.TopRight, new Color32(0xFF, 0xCE, 0x8F, 0xFF));
            SetTopRight(points.rectTransform, -42f, -24f, 360f, 42f);
            TMP_Text budget = CreateText(window.transform, "Budget", 14f,
                TextAlignmentOptions.TopRight, UiTheme.TextMuted);
            SetTopRight(budget.rectTransform, -42f, -64f, 420f, 28f);

            GameObject viewportGo = CreatePanel(window.transform, "GraphViewport",
                new Color(0f, 0f, 0f, 0.001f));
            RectTransform viewport = (RectTransform)viewportGo.transform;
            viewport.anchorMin = new Vector2(0f, 0f);
            viewport.anchorMax = new Vector2(1f, 1f);
            viewport.offsetMin = new Vector2(36f, 92f);
            viewport.offsetMax = new Vector2(-36f, -96f);
            viewportGo.AddComponent<RectMask2D>();

            var graphGo = new GameObject("GraphContent", typeof(RectTransform));
            graphGo.transform.SetParent(viewport, false);
            RectTransform graph = (RectTransform)graphGo.transform;
            graph.anchorMin = graph.anchorMax = new Vector2(0.5f, 0.5f);
            graph.pivot = new Vector2(0.5f, 0.5f);

            TMP_Text hints = CreateText(window.transform, "Hints", 14f,
                TextAlignmentOptions.BottomLeft, UiTheme.TextMuted);
            SetBottomLeft(hints.rectTransform, 42f, 24f, 900f, 36f);
            Button reset = CreateButton(window.transform, "ResetButton", new Vector2(160f, 42f), out TMP_Text resetLabel);
            SetBottomRight((RectTransform)reset.transform, -102f, 20f, 160f, 42f);
            Button close = CreateButton(window.transform, "CloseButton", new Vector2(46f, 42f), out TMP_Text closeLabel);
            SetTopRight((RectTransform)close.transform, -22f, -20f, 46f, 42f);
            closeLabel.text = "X";

            PassiveTreeUI ui = canvas.gameObject.AddComponent<PassiveTreeUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "playerPassiveTree", player.GetComponent<PlayerPassiveTree>());
            SetReference(so, "progression", player.GetComponent<PlayerProgression>());
            SetReference(so, "windowRoot", window);
            SetReference(so, "viewport", viewport);
            SetReference(so, "graphContent", graph);
            SetReference(so, "titleText", title);
            SetReference(so, "pointsText", points);
            SetReference(so, "budgetText", budget);
            SetReference(so, "hintsText", hints);
            SetReference(so, "resetLabel", resetLabel);
            SetReference(so, "closeButton", close);
            SetReference(so, "resetButton", reset);
            SetReference(so, "nodeSprite", nodeSprite);
            SetReferenceArray(so, "nodeIcons", passiveIcons);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateRuneCanvas(GameObject player, SkillRuneData[] runes)
        {
            Canvas canvas = CreateCanvas(RuneCanvasName, 220);
            GameObject dim = CreatePanel(canvas.transform, "WindowRoot",
                new Color32(0x04, 0x05, 0x07, 0xF5));
            Stretch((RectTransform)dim.transform);
            GameObject window = CreatePanel(dim.transform, "RuneWindow",
                new Color32(0x0B, 0x0C, 0x10, 0xFC));
            RectTransform wrt = (RectTransform)window.transform;
            wrt.anchorMin = wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.pivot = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1560f, 890f);
            var outline = window.AddComponent<Outline>();
            outline.effectColor = new Color32(0x72, 0x60, 0x42, 0xFF);
            outline.effectDistance = new Vector2(2f, -2f);

            TMP_Text title = CreateText(window.transform, "Title", 30f,
                TextAlignmentOptions.TopLeft, new Color32(0xE6, 0xD5, 0xB1, 0xFF));
            SetTopLeft(title.rectTransform, 28f, -20f, 420f, 48f);
            TMP_Text count = CreateText(window.transform, "Count", 16f,
                TextAlignmentOptions.TopRight, new Color32(0xFF, 0xCE, 0x8F, 0xFF));
            SetTopRight(count.rectTransform, -84f, -28f, 280f, 34f);
            Button close = CreateButton(window.transform, "CloseButton", new Vector2(46f, 42f), out TMP_Text closeLabel);
            SetTopRight((RectTransform)close.transform, -22f, -20f, 46f, 42f);
            closeLabel.text = "X";

            TMP_Text inventoryTitle = CreateText(window.transform, "InventoryTitle", 18f,
                TextAlignmentOptions.TopLeft, new Color32(0xB8, 0xA3, 0x77, 0xFF));
            SetTopLeft(inventoryTitle.rectTransform, 32f, -84f, 430f, 34f);
            GameObject inventoryPanel = CreatePanel(window.transform, "InventoryPanel",
                new Color32(0x0D, 0x0E, 0x12, 0xF5));
            RectTransform inventory = (RectTransform)inventoryPanel.transform;
            SetTopLeft(inventory, 32f, -122f, 452f, 650f);
            inventoryPanel.AddComponent<Outline>().effectColor = new Color32(0x36, 0x36, 0x3C, 0xFF);

            GameObject loadoutPanel = new GameObject("LoadoutPanel", typeof(RectTransform));
            loadoutPanel.transform.SetParent(window.transform, false);
            RectTransform loadout = (RectTransform)loadoutPanel.transform;
            SetTopLeft(loadout, 520f, -100f, 900f, 506f);

            TMP_Text detail = CreateText(window.transform, "Detail", 15f,
                TextAlignmentOptions.TopLeft, UiTheme.TextPrimary);
            detail.richText = true;
            SetTopLeft(detail.rectTransform, 520f, -640f, 900f, 172f);
            TMP_Text hints = CreateText(window.transform, "Hints", 13f,
                TextAlignmentOptions.BottomLeft, UiTheme.TextMuted);
            SetBottomLeft(hints.rectTransform, 32f, 18f, 1200f, 32f);

            RunePanelUI ui = canvas.gameObject.AddComponent<RunePanelUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "playerRunes", player.GetComponent<PlayerRunes>());
            SetReference(so, "progression", player.GetComponent<PlayerProgression>());
            SetReference(so, "playerSkillTree", player.GetComponent<PlayerSkillTree>());
            SetReference(so, "windowRoot", dim);
            SetReference(so, "inventoryRoot", inventory);
            SetReference(so, "loadoutRoot", loadout);
            SetReference(so, "titleText", title);
            SetReference(so, "inventoryTitleText", inventoryTitle);
            SetReference(so, "countText", count);
            SetReference(so, "hintsText", hints);
            SetReference(so, "detailText", detail);
            SetReference(so, "closeButton", close);
            SerializedProperty array = so.FindProperty("allRunes");
            array.arraySize = runes.Length;
            for (int i = 0; i < runes.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = runes[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = sortingOrder;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Image CreateImage(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            return go.GetComponent<Image>();
        }

        private static TMP_Text CreateText(Transform parent, string name, float size,
            TextAlignmentOptions alignment, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, Vector2 size,
            out TMP_Text label)
        {
            GameObject go = CreatePanel(parent, name, new Color32(0x28, 0x21, 0x18, 0xF5));
            ((RectTransform)go.transform).sizeDelta = size;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color32(0x8A, 0x6B, 0x3D, 0xFF);
            outline.effectDistance = new Vector2(1f, -1f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            button.colors = UiTheme.FrameButtonColors();
            label = CreateText(go.transform, "Label", 14f, TextAlignmentOptions.Center, UiTheme.TextPrimary);
            Stretch(label.rectTransform);
            return button;
        }

        private static void SetReference(SerializedObject so, string field, Object value)
        {
            SerializedProperty property = so.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"Missing serialized field {field} on {so.targetObject.GetType().Name}.");
                return;
            }
            property.objectReferenceValue = value;
        }

        private static void SetReferenceArray(SerializedObject so, string field, Object[] values)
        {
            SerializedProperty property = so.FindProperty(field);
            if (property == null || !property.isArray)
            {
                Debug.LogError($"Missing serialized array {field} on {so.targetObject.GetType().Name}.");
                return;
            }

            property.arraySize = values != null ? values.Length : 0;
            for (int i = 0; values != null && i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetTopRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetBottomLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetBottomRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }
    }
}
