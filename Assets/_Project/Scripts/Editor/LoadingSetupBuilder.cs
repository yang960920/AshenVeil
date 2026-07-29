using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click loading screen setup (owner request 2026-07-29). Menu: AshenVeil > Setup >
    /// Build Loading Screen creates/refreshes, in order:
    ///   1. UI import settings for Art/UI/Loading/Loading_Background.png (Sprite Single,
    ///      Full Rect, no mips, Clamp, Bilinear, max 2048, Uncompressed like the menu art).
    ///   2. Prefabs/UI/LoadingScreen.prefab - fullscreen background behind an ember progress
    ///      bar. The background keeps its source aspect via an AspectRatioFitter in Envelope
    ///      Parent mode (center crop, never stretched); the bar is a handle-less left-to-right
    ///      filled Image, bottom-center with a safe margin; a CanvasGroup blocks all clicks.
    ///   3. Scenes/99_Loading.unity (Build Index 3) - camera + overlay canvas (Scale With
    ///      Screen Size 1920x1080) + prefab instance + LoadingSceneController.
    ///   4. Build Settings: [0] 00_MainMenu, [1] 01_Town, [2] 02_Dungeon01_RuinedOutskirts,
    ///      [3] 99_Loading (via ApplyBuildSettings, shared with the other scene builders).
    ///   5. Wires an inactive LoadingOverlay prefab instance + ClassSelectUI.loadingOverlay
    ///      reference into the Town and Dungeon scenes (the short start-game overlay).
    ///
    /// Editor-safety: never switches the active scene and shows no dialogs. The prefab is
    /// authored in a preview scene; 99_Loading is created additively and closed after saving;
    /// scene wiring opens scenes additively (or edits in place when already open) - so the
    /// user's open scene and unsaved work are never replaced. 99_Loading and the prefab are
    /// 100% generated with no hand edits expected, so rebuilding them silently is safe.
    /// Idempotent: re-running refreshes the generated assets and re-checks the wiring.
    /// </summary>
    public static class LoadingSetupBuilder
    {
        private const string BackgroundPath = "Assets/_Project/Art/UI/Loading/Loading_Background.png";
        private const string PrefabPath = "Assets/_Project/Prefabs/UI/LoadingScreen.prefab";
        internal const string LoadingScenePath = "Assets/_Project/Scenes/99_Loading.unity";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/00_MainMenu.unity";
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatScenePath = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";

        // Overlay instance name under HUD_Canvas in the gameplay scenes.
        private const string OverlayObjectName = "LoadingOverlay";

        // Ember palette: near-black warm frame, ash-dark track, ember-orange fill.
        private static readonly Color FrameColor = new Color(0.06f, 0.05f, 0.04f, 0.95f);
        private static readonly Color TrackColor = new Color(0.14f, 0.12f, 0.10f, 1f);
        private static readonly Color FillColor = new Color(0.87f, 0.45f, 0.12f, 1f);

        // Progress bar geometry at the 1920x1080 reference resolution: bottom-center with a
        // safe margin so 16:10 / 21:9 letterboxing never clips it.
        private static readonly Vector2 BarSize = new Vector2(720f, 22f);
        private const float BarBottomMargin = 96f;
        private const float BarInset = 3f;

        [MenuItem("AshenVeil/Setup/Build Loading Screen")]
        public static void BuildLoadingScreen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Loading Screen must run in Edit Mode, not Play Mode.");
                return;
            }

            Sprite background = EnsureBackgroundImport();
            if (background == null)
            {
                return; // error already logged
            }

            GameObject prefab = BuildLoadingScreenPrefab(background);
            if (prefab == null)
            {
                return;
            }

            if (!BuildLoadingScene(prefab))
            {
                return;
            }

            ApplyBuildSettings();
            Debug.Log("AshenVeil loading screen built: Loading_Background import verified, " +
                      "Prefabs/UI/LoadingScreen.prefab and Scenes/99_Loading.unity written, Build Settings updated. " +
                      "Run the two Wire Loading Overlay menu items (or re-run this after scene rebuilds) to wire the gameplay scenes.");
        }

        [MenuItem("AshenVeil/Setup/Wire Loading Overlay Into Town Scene")]
        public static void WireLoadingOverlayIntoTown()
        {
            WireLoadingOverlayIntoScenePath(TownScenePath);
        }

        [MenuItem("AshenVeil/Setup/Wire Loading Overlay Into Dungeon Scene")]
        public static void WireLoadingOverlayIntoDungeon()
        {
            WireLoadingOverlayIntoScenePath(CombatScenePath);
        }

        /// <summary>
        /// Convenience for future scenes: wires the ACTIVE scene and leaves it dirty for a
        /// manual save, mirroring the other in-place setup menus.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Wire Loading Overlay Into Open Scene")]
        public static void WireLoadingOverlayIntoOpenScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Wire Loading Overlay must run in Edit Mode, not Play Mode.");
                return;
            }
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"LoadingScreen prefab not found: {PrefabPath}. Run AshenVeil > Setup > Build Loading Screen first.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (WireScene(scene, prefab))
            {
                EditorSceneManager.MarkSceneDirty(scene);
                Debug.Log($"Loading overlay wired into the open scene '{scene.name}'. Save the scene (Ctrl+S) to keep it.");
            }
        }

        /// <summary>
        /// Canonical Build Settings list, shared by every scene builder so re-running any of
        /// them can never drop a scene or reorder the fixed indices:
        /// [0] 00_MainMenu, [1] 01_Town, [2] 02_Dungeon01_RuinedOutskirts, [3] 99_Loading,
        /// [4] 00_CharacterRoster, [5] 00_CharacterCreate (each new scene appended LAST -
        /// 2026-07-29 - so the existing indices never shift).
        /// Scenes whose asset does not exist yet are skipped (never a zero-GUID entry).
        /// </summary>
        internal static void ApplyBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            AddSceneIfPresent(scenes, MainMenuScenePath);
            AddSceneIfPresent(scenes, TownScenePath);
            AddSceneIfPresent(scenes, CombatScenePath);
            AddSceneIfPresent(scenes, LoadingScenePath);
            AddSceneIfPresent(scenes, CharacterRosterSceneBuilder.ScenePath);
            AddSceneIfPresent(scenes, CharacterCreateSceneBuilder.ScenePath);
            EditorBuildSettings.scenes = scenes.ToArray();

            var names = new List<string>();
            for (int i = 0; i < scenes.Count; i++)
            {
                names.Add($"[{i}] {System.IO.Path.GetFileNameWithoutExtension(scenes[i].path)}");
            }
            Debug.Log("Build Settings set: " + string.Join(", ", names) + ".");
        }

        private static void AddSceneIfPresent(List<EditorBuildSettingsScene> scenes, string path)
        {
            // GUID-based entries: the path constructor silently stores a zero GUID for any
            // unresolved path (2026-07-19 audit finding), so resolve and skip missing scenes.
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid))
            {
                Debug.LogWarning($"Scene asset not found, left out of Build Settings: {path}");
                return;
            }
            scenes.Add(new EditorBuildSettingsScene(new GUID(guid), true));
        }

        /// <summary>
        /// Forces the loading background to the UI import contract. Returns the sprite, or
        /// null (with an error) when the file has not been copied/imported yet.
        /// </summary>
        private static Sprite EnsureBackgroundImport()
        {
            var importer = AssetImporter.GetAtPath(BackgroundPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Loading background not found or not imported yet: {BackgroundPath}. " +
                               "Copy the PNG there, let Unity import it, then re-run.");
                return null;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool dirty =
                settings.textureType != TextureImporterType.Sprite ||
                settings.spriteMode != (int)SpriteImportMode.Single ||
                settings.spriteMeshType != SpriteMeshType.FullRect ||
                settings.mipmapEnabled ||
                settings.wrapMode != TextureWrapMode.Clamp ||
                settings.filterMode != FilterMode.Bilinear ||
                !settings.alphaIsTransparency ||
                settings.npotScale != TextureImporterNPOTScale.None;
            if (dirty)
            {
                settings.textureType = TextureImporterType.Sprite;
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.mipmapEnabled = false;
                settings.wrapMode = TextureWrapMode.Clamp;
                settings.filterMode = FilterMode.Bilinear;
                settings.alphaIsTransparency = true;
                settings.npotScale = TextureImporterNPOTScale.None;
                importer.SetTextureSettings(settings);
            }
            if (importer.maxTextureSize < 2048)
            {
                importer.maxTextureSize = 2048;
                dirty = true;
            }
            // Uncompressed like the other fullscreen menu art: block compression bands the
            // painted gradients, and one 1672x941 RGBA stays a trivial memory cost.
            if (importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                dirty = true;
            }
            if (dirty)
            {
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
        }

        /// <summary>
        /// (Re)writes Prefabs/UI/LoadingScreen.prefab. Authored in a preview scene so the
        /// user's open scenes are never touched or dirtied.
        /// </summary>
        private static GameObject BuildLoadingScreenPrefab(Sprite background)
        {
            Sprite square = LoadSquareSprite();
            if (square == null)
            {
                Debug.LogError("Plain square sprite (MapSetupBuilder.SquareSpriteGuid) not found; " +
                               "the progress bar fill needs a sprite for fillAmount to work.");
                return null;
            }

            Scene preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = new GameObject("LoadingScreen", typeof(RectTransform), typeof(CanvasGroup), typeof(RectMask2D));
                SceneManager.MoveGameObjectToScene(root, preview);
                var rootRect = (RectTransform)root.transform;
                StretchFull(rootRect);
                var group = root.GetComponent<CanvasGroup>();
                group.blocksRaycasts = true; // swallow every click while the screen is up
                group.interactable = false;

                // Fullscreen background: centered, aspect kept by Envelope Parent (center crop,
                // no stretching); RectMask2D on the root clips the enveloped overflow.
                var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
                bgGo.transform.SetParent(root.transform, false);
                var bgRect = (RectTransform)bgGo.transform;
                bgRect.anchorMin = bgRect.anchorMax = new Vector2(0.5f, 0.5f);
                bgRect.pivot = new Vector2(0.5f, 0.5f);
                bgRect.anchoredPosition = Vector2.zero;
                var bgImage = bgGo.GetComponent<Image>();
                bgImage.sprite = background;
                bgImage.raycastTarget = true; // physical click shield under the CanvasGroup
                var fitter = bgGo.GetComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = background.rect.height > 0f
                    ? background.rect.width / background.rect.height
                    : 16f / 9f;

                // Progress bar: frame > inset track > inset left-to-right fill. A handle-less
                // filled Image instead of a Slider - non-interactive by construction.
                var barGo = new GameObject("ProgressBar", typeof(RectTransform), typeof(Image));
                barGo.transform.SetParent(root.transform, false);
                var barRect = (RectTransform)barGo.transform;
                barRect.anchorMin = barRect.anchorMax = new Vector2(0.5f, 0f);
                barRect.pivot = new Vector2(0.5f, 0f);
                barRect.anchoredPosition = new Vector2(0f, BarBottomMargin);
                barRect.sizeDelta = BarSize;
                var frameImage = barGo.GetComponent<Image>();
                frameImage.sprite = square;
                frameImage.color = FrameColor;
                frameImage.raycastTarget = false;

                CreateInsetImage(barGo.transform, "Track", square, TrackColor);

                Image fillImage = CreateInsetImage(barGo.transform, "Fill", square, FillColor);
                fillImage.type = Image.Type.Filled;
                fillImage.fillMethod = Image.FillMethod.Horizontal;
                fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                fillImage.fillAmount = 0f;

                var view = root.AddComponent<LoadingScreenView>();
                var so = new SerializedObject(view);
                so.FindProperty("fillImage").objectReferenceValue = fillImage;
                so.ApplyModifiedPropertiesWithoutUndo();

                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool success);
                if (!success || prefab == null)
                {
                    Debug.LogError($"Failed to save the LoadingScreen prefab at {PrefabPath}.");
                    return null;
                }
                return prefab;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        private static Image CreateInsetImage(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(BarInset, BarInset);
            rect.offsetMax = new Vector2(-BarInset, -BarInset);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>
        /// (Re)writes Scenes/99_Loading.unity additively - the user's open scenes stay
        /// untouched. The scene is fully generated (no hand edits expected), so an existing
        /// file is overwritten without prompting; its GUID is preserved by the .meta.
        /// </summary>
        private static bool BuildLoadingScene(GameObject prefab)
        {
            Scene alreadyOpen = SceneManager.GetSceneByPath(LoadingScenePath);
            if (alreadyOpen.IsValid() && alreadyOpen.isLoaded)
            {
                Debug.LogError("99_Loading is currently open in the editor; close it and re-run Build Loading Screen.");
                return false;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                // Camera: draws nothing but the black clear under the overlay UI (URP attaches
                // its Universal camera data on demand, same as the main menu scene).
                var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                SceneManager.MoveGameObjectToScene(camGo, scene);
                camGo.tag = "MainCamera";
                var cam = camGo.GetComponent<Camera>();
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.cullingMask = 0;

                var canvasGo = new GameObject("Loading_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                SceneManager.MoveGameObjectToScene(canvasGo, scene);
                var canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                instance.transform.SetParent(canvasGo.transform, false);
                instance.SetActive(true);

                var flowGo = new GameObject("LoadingFlow");
                SceneManager.MoveGameObjectToScene(flowGo, scene);
                var controller = flowGo.AddComponent<LoadingSceneController>();
                var so = new SerializedObject(controller);
                so.FindProperty("view").objectReferenceValue = instance.GetComponent<LoadingScreenView>();
                so.ApplyModifiedPropertiesWithoutUndo();

                var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                SceneManager.MoveGameObjectToScene(esGo, scene);

                if (!EditorSceneManager.SaveScene(scene, LoadingScenePath))
                {
                    Debug.LogError($"Failed to save {LoadingScenePath}.");
                    return false;
                }
                return true;
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        /// <summary>
        /// Wires the overlay into the scene at <paramref name="scenePath"/> without changing
        /// the active scene: edits in place when the scene is already open (then saves it),
        /// otherwise opens it additively, saves and closes it again.
        /// </summary>
        private static void WireLoadingOverlayIntoScenePath(string scenePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Wire Loading Overlay must run in Edit Mode, not Play Mode.");
                return;
            }
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"LoadingScreen prefab not found: {PrefabPath}. Run AshenVeil > Setup > Build Loading Screen first.");
                return;
            }

            Scene scene = SceneManager.GetSceneByPath(scenePath);
            bool openedHere = false;
            if (!scene.IsValid() || !scene.isLoaded)
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                openedHere = true;
            }
            try
            {
                if (WireScene(scene, prefab))
                {
                    // Saving keeps every existing (possibly uncommitted) scene change; only the
                    // overlay instance and one ClassSelectUI reference are added on top.
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"Loading overlay wired and saved: {scenePath}");
                }
            }
            finally
            {
                if (openedHere)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        /// <summary>
        /// Ensures the scene has an inactive LoadingOverlay prefab instance as the LAST child
        /// of the canvas that hosts ClassSelectUI, and that ClassSelectUI.loadingOverlay points
        /// at it. Returns true when the scene changed.
        /// </summary>
        private static bool WireScene(Scene scene, GameObject prefab)
        {
            ClassSelectUI classSelect = FindInScene<ClassSelectUI>(scene);
            if (classSelect == null)
            {
                Debug.LogError($"No ClassSelectUI found in scene '{scene.name}'; nothing to wire.");
                return false;
            }

            Transform canvasParent = classSelect.transform.parent; // HUD_Canvas
            if (canvasParent == null)
            {
                Debug.LogError($"ClassSelectUI in '{scene.name}' has no parent canvas; cannot place the overlay.");
                return false;
            }

            bool changed = false;

            // Reuse an existing overlay instance when present (idempotent re-run).
            Transform overlayTransform = canvasParent.Find(OverlayObjectName);
            LoadingScreenView view = overlayTransform != null
                ? overlayTransform.GetComponent<LoadingScreenView>()
                : null;
            if (view == null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                instance.name = OverlayObjectName;
                instance.transform.SetParent(canvasParent, false);
                instance.SetActive(false); // hidden until ClassSelectUI shows it
                view = instance.GetComponent<LoadingScreenView>();
                changed = true;
            }

            // Keep the overlay above every other panel (death overlay included); Show()
            // re-asserts this at runtime as well.
            if (view.transform.GetSiblingIndex() != canvasParent.childCount - 1)
            {
                view.transform.SetAsLastSibling();
                changed = true;
            }

            var so = new SerializedObject(classSelect);
            SerializedProperty overlayProp = so.FindProperty("loadingOverlay");
            if (overlayProp.objectReferenceValue != view)
            {
                overlayProp.objectReferenceValue = view;
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }

            return changed;
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T found = root.GetComponentInChildren<T>(true);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static Sprite LoadSquareSprite()
        {
            string path = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
