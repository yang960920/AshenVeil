using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using AshenVeil.Player;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click character creation scene (owner request 2026-07-29, slice 3). Menu:
    /// AshenVeil > Setup > Build Character Create Scene creates/refreshes
    /// Scenes/00_CharacterCreate.unity: camera + directional light + EventSystem
    /// (InputSystemUIInputModule), the crossfade video background
    /// (CharacterCreate_Background.mp4 through TWO non-looping VideoPlayers /
    /// RenderTextures / RawImages driven by the proven MainMenuVideoCrossLooper), the reused
    /// vignette + AshenVeil logo top-left, the center class-preview area (world-side
    /// CharacterPreviewRig + PreviewCamera rendering into a transparent RenderTexture shown
    /// by a RawImage - sprites are never parented under the overlay canvas), left/right
    /// class arrows, the name input, class name/description lines, Create/Back buttons, a
    /// localized status line, and a fully wired CharacterCreateUI.
    ///
    /// The class list itself is DATA: the builder also creates/refreshes
    /// CharacterCreateCatalog.asset with exactly the two approved demo classes - Ashbound
    /// Berserker (Berserker_Locomotion preview, BuffSkill select flourish) and Ember
    /// Arcanist (no preview art yet, so no animator - the screen shows the localized
    /// placeholder instead of borrowing another class's art).
    ///
    /// Build Settings gain the scene as the LAST entry ([5]) through the shared canonical
    /// list - the existing five indices never shift. Editor-safety mirrors the other
    /// builders: additive scene work only (the user's open scenes are never switched), no
    /// dialogs, and the scene is 100% generated - re-running regenerates it wholesale, so
    /// nothing can ever duplicate.
    /// </summary>
    public static class CharacterCreateSceneBuilder
    {
        internal const string ScenePath = "Assets/_Project/Scenes/00_CharacterCreate.unity";

        private const string VideoPath = "Assets/_Project/Art/UI/Video/CharacterCreate_Background.mp4";
        private const string RenderTexturePathA = "Assets/_Project/Art/UI/Video/CharacterCreate_VideoRT.renderTexture";
        private const string RenderTexturePathB = "Assets/_Project/Art/UI/Video/CharacterCreate_VideoRT_B.renderTexture";
        private const string PreviewTexturePath = "Assets/_Project/Art/UI/Video/CharacterCreate_PreviewRT.renderTexture";
        private const string LogoPath = "Assets/_Project/Art/MainMenu/MainMenu_Logo.png";
        private const string VignettePath = "Assets/_Project/Art/MainMenu/MainMenu_Vignette.png";
        private const string LogoScrimPath = "Assets/_Project/Art/MainMenu/MainMenu_LogoScrim.png";
        private const string RegistryPath = "Assets/_Project/ScriptableObjects/SaveRegistry.asset";
        internal const string CatalogPath = "Assets/_Project/ScriptableObjects/Characters/CharacterCreateCatalog.asset";
        private const string BerserkerClassPath = "Assets/_Project/ScriptableObjects/Characters/Class_AshboundBerserker.asset";
        private const string ArcanistClassPath = "Assets/_Project/ScriptableObjects/Characters/Class_EmberArcanist.asset";
        private const string BerserkerAnimatorPath = "Assets/_Project/Animation/Berserker/Berserker_Locomotion.controller";

        // Preview framing: the RawImage is 940x560 at the 1920x1080 reference resolution, and
        // the RenderTexture matches that aspect exactly so nothing is stretched.
        private static readonly Vector2 PreviewImageSize = new Vector2(940f, 560f);
        private static readonly Vector2Int PreviewTextureSize = new Vector2Int(1410, 840);

        private static readonly Color PanelFill = new Color(0.09f, 0.08f, 0.07f, 0.92f);
        private static readonly Color ButtonFill = new Color(0.17f, 0.16f, 0.15f, 1f);

        [MenuItem("AshenVeil/Setup/Build Character Create Scene")]
        public static void BuildCharacterCreateScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Character Create Scene must run in Edit Mode, not Play Mode.");
                return;
            }

            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(VideoPath);
            if (clip == null)
            {
                Debug.LogError($"Creation background video not found or not imported yet: {VideoPath}. Let Unity finish importing, then re-run.");
                return;
            }

            Scene alreadyOpen = SceneManager.GetSceneByPath(ScenePath);
            if (alreadyOpen.IsValid() && alreadyOpen.isLoaded)
            {
                Debug.LogError("00_CharacterCreate is currently open in the editor; close it and re-run the builder.");
                return;
            }

            CharacterCreateClassCatalog catalog = EnsureCatalog();
            if (catalog == null)
            {
                return; // error already logged
            }

            RenderTexture rtA = EnsureRenderTexture(RenderTexturePathA, "CharacterCreate_VideoRT", (int)clip.width, (int)clip.height, depth: 0);
            RenderTexture rtB = EnsureRenderTexture(RenderTexturePathB, "CharacterCreate_VideoRT_B", (int)clip.width, (int)clip.height, depth: 0);
            // A camera OUTPUT texture must carry a depth buffer - URP's render graph refuses
            // depthless targets ("the Depth Stencil Format property must not be None").
            // The video RTs stay depthless: VideoPlayer writes them directly, no camera.
            RenderTexture previewRt = EnsureRenderTexture(PreviewTexturePath, "CharacterCreate_PreviewRT",
                PreviewTextureSize.x, PreviewTextureSize.y, depth: 24);

            // Fully generated scene: rebuild additively from scratch every run - regeneration
            // is what makes the builder idempotent (no duplicates possible).
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                BuildCameraAndLight(scene);
                (VideoPlayer playerA, VideoPlayer playerB, GameObject videoRoot) = BuildVideoPlayers(scene, clip, rtA, rtB);
                CharacterCreatePreview preview = BuildPreviewRig(scene, previewRt);
                BuildUi(scene, videoRoot, playerA, playerB, rtA, rtB, previewRt, preview, catalog);
                BuildEventSystem(scene);

                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                {
                    Debug.LogError($"Failed to save {ScenePath}.");
                    return;
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }

            LoadingSetupBuilder.ApplyBuildSettings();
            Debug.Log("AshenVeil character create scene built (00_CharacterCreate): crossfade video background, " +
                      "top-left logo, PreviewCamera + RenderTexture class preview row, class arrows, name input, " +
                      "Create/Back, and the two-class CharacterCreateCatalog. Build Settings keep [0]-[4] fixed " +
                      "with 00_CharacterCreate appended last ([5]).");
        }

        // ---- catalog (data-driven class list) ----

        /// <summary>
        /// Creates/refreshes CharacterCreateCatalog.asset with exactly the two approved demo
        /// classes. Berserker gets its real locomotion controller as the preview (idle loop +
        /// one-shot BuffSkill battlecry as the select flourish); Ember Arcanist has NO preview
        /// art yet, so its animator stays empty on purpose - the screen shows the localized
        /// placeholder, never another class's art.
        /// </summary>
        internal static CharacterCreateClassCatalog EnsureCatalog()
        {
            var berserker = AssetDatabase.LoadAssetAtPath<PlayerClassData>(BerserkerClassPath);
            var arcanist = AssetDatabase.LoadAssetAtPath<PlayerClassData>(ArcanistClassPath);
            if (berserker == null || arcanist == null)
            {
                Debug.LogError($"Class assets not found ({BerserkerClassPath}, {ArcanistClassPath}); cannot build the class catalog.");
                return null;
            }

            var berserkerAnimator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(BerserkerAnimatorPath);
            if (berserkerAnimator == null)
            {
                Debug.LogWarning($"Berserker animator not found at {BerserkerAnimatorPath}; the Berserker preview will show the placeholder.");
            }

            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCreateClassCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CharacterCreateClassCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var so = new SerializedObject(catalog);
            SerializedProperty entries = so.FindProperty("entries");
            entries.arraySize = 2;

            SerializedProperty berserkerEntry = entries.GetArrayElementAtIndex(0);
            berserkerEntry.FindPropertyRelative("classData").objectReferenceValue = berserker;
            berserkerEntry.FindPropertyRelative("previewAnimator").objectReferenceValue = berserkerAnimator;
            berserkerEntry.FindPropertyRelative("idleStateName").stringValue = "Idle";
            berserkerEntry.FindPropertyRelative("selectTriggerName").stringValue = "BuffSkill";
            berserkerEntry.FindPropertyRelative("previewScale").floatValue = 1f;
            berserkerEntry.FindPropertyRelative("previewFeetOffset").vector2Value = Vector2.zero;

            SerializedProperty arcanistEntry = entries.GetArrayElementAtIndex(1);
            arcanistEntry.FindPropertyRelative("classData").objectReferenceValue = arcanist;
            arcanistEntry.FindPropertyRelative("previewAnimator").objectReferenceValue = null; // no art yet - placeholder by design
            arcanistEntry.FindPropertyRelative("idleStateName").stringValue = "Idle";
            arcanistEntry.FindPropertyRelative("selectTriggerName").stringValue = "";
            arcanistEntry.FindPropertyRelative("previewScale").floatValue = 1f;
            arcanistEntry.FindPropertyRelative("previewFeetOffset").vector2Value = Vector2.zero;

            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(catalog);
            return catalog;
        }

        // ---- world objects ----

        private static void BuildCameraAndLight(Scene scene)
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            SceneManager.MoveGameObjectToScene(camGo, scene);
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0; // the screen is video + overlay UI; the preview has its own camera

            var lightGo = new GameObject("Directional Light", typeof(Light));
            SceneManager.MoveGameObjectToScene(lightGo, scene);
            var light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static (VideoPlayer, VideoPlayer, GameObject) BuildVideoPlayers(Scene scene, VideoClip clip,
            RenderTexture rtA, RenderTexture rtB)
        {
            var videoRoot = new GameObject("VideoBackground");
            SceneManager.MoveGameObjectToScene(videoRoot, scene);
            VideoPlayer playerA = CreateVideoPlayer(videoRoot.transform, "VideoPlayer_A", clip, rtA);
            VideoPlayer playerB = CreateVideoPlayer(videoRoot.transform, "VideoPlayer_B", clip, rtB);
            return (playerA, playerB, videoRoot);
        }

        private static VideoPlayer CreateVideoPlayer(Transform parent, string name, VideoClip clip, RenderTexture target)
        {
            var go = new GameObject(name, typeof(VideoPlayer));
            go.transform.SetParent(parent, false);
            VideoPlayer player = go.GetComponent<VideoPlayer>();
            player.clip = clip;
            // The crossfade looper starts, alternates and retires the pair; self-looping or
            // auto-playing players would fight the handoff (same recipe as the main menu).
            player.playOnAwake = false;
            player.isLooping = false;
            player.waitForFirstFrame = true; // no black first frame
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = target;
            player.audioOutputMode = VideoAudioOutputMode.None; // audio stripped at transcode by spec
            return player;
        }

        /// <summary>
        /// World-side preview rig, far from the origin so it can never collide with UI or
        /// future world content: CharacterPreviewRig (CharacterCreatePreview spawns the cached
        /// class instances under it at runtime) + the orthographic PreviewCamera rendering
        /// into the transparent preview RenderTexture.
        /// </summary>
        private static CharacterCreatePreview BuildPreviewRig(Scene scene, RenderTexture previewRt)
        {
            var rigGo = new GameObject("CharacterPreviewRig");
            SceneManager.MoveGameObjectToScene(rigGo, scene);
            rigGo.transform.position = new Vector3(1000f, 0f, 0f);
            var preview = rigGo.AddComponent<CharacterCreatePreview>();

            var camGo = new GameObject("PreviewCamera", typeof(Camera));
            camGo.transform.SetParent(rigGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 1.5f; // 3.0 world units tall; sprites are 2 units at PPU 256
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // transparent - the video shows through
            cam.targetTexture = previewRt;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 100f;

            var previewSo = new SerializedObject(preview);
            UiSetupBuilder.SetReference(previewSo, "previewCamera", cam);
            previewSo.ApplyModifiedPropertiesWithoutUndo();
            return preview;
        }

        private static void BuildEventSystem(Scene scene)
        {
            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(esGo, scene);
        }

        // ---- UI ----

        /// <summary>Everything the CharacterCreateUI wiring needs, collected while building.</summary>
        private class CreateWidgets
        {
            public TMP_Text Title, SelectClass, ClassName, ClassDesc, PreviewUnavailable, Status, NamePlaceholder;
            public TMP_InputField NameInput;
            public Button Previous, Next, Create, Back;
            public TextMeshProUGUI PreviousLabel, NextLabel, CreateLabel, BackLabel;
        }

        private static void BuildUi(Scene scene, GameObject videoRoot, VideoPlayer playerA, VideoPlayer playerB,
            RenderTexture rtA, RenderTexture rtB, RenderTexture previewRt, CharacterCreatePreview preview,
            CharacterCreateClassCatalog catalog)
        {
            var canvasGo = new GameObject("CharacterCreate_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(canvasGo, scene);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;

            // Bottom layer: the two crossfading video images (EnvelopeParent keeps the clip
            // aspect on 16:10/21:9 - center crop, never stretched).
            (RawImage imageA, RawImage imageB) = BuildVideoImages(root, rtA, rtB);

            // The proven crossfade looper drives the pair; audio fields stay null (silent clip).
            var looper = videoRoot.AddComponent<MainMenuVideoCrossLooper>();
            var looperSo = new SerializedObject(looper);
            UiSetupBuilder.SetReference(looperSo, "playerA", playerA);
            UiSetupBuilder.SetReference(looperSo, "playerB", playerB);
            UiSetupBuilder.SetReference(looperSo, "imageA", imageA);
            UiSetupBuilder.SetReference(looperSo, "imageB", imageB);
            looperSo.ApplyModifiedPropertiesWithoutUndo();

            BuildStretchedSprite(root, "Vignette", VignettePath);
            BuildLogoBlock(root);

            var widgets = new CreateWidgets();

            // Title, top-center.
            widgets.Title = UiSetupBuilder.CreateText(root, "TitleText", 34f, TextAlignmentOptions.Center);
            widgets.Title.fontStyle = FontStyles.Bold;
            widgets.Title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            var titleRect = (RectTransform)widgets.Title.transform;
            titleRect.anchorMin = titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -52f);
            titleRect.sizeDelta = new Vector2(600f, 50f);

            // Center preview: the transparent PreviewCamera output. Fixed size matching the
            // RenderTexture aspect exactly, so the sprites are never stretched.
            var previewImageGo = new GameObject("PreviewImage", typeof(RawImage));
            previewImageGo.transform.SetParent(root, false);
            UiSetupBuilder.PlaceCentered((RectTransform)previewImageGo.transform, new Vector2(0f, 110f), PreviewImageSize);
            var previewImage = previewImageGo.GetComponent<RawImage>();
            previewImage.texture = previewRt;
            previewImage.raycastTarget = false;

            // Localized placeholder over the preview area while the selected class has no art.
            widgets.PreviewUnavailable = UiSetupBuilder.CreateText(root, "PreviewUnavailableText", 24f, TextAlignmentOptions.Center);
            widgets.PreviewUnavailable.color = new Color(0.78f, 0.74f, 0.68f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.PreviewUnavailable.transform, new Vector2(0f, 150f), new Vector2(600f, 40f));

            // Class carousel arrows, flanking the preview.
            widgets.Previous = TownSceneBuilder.CreateFramedButton(root, "PreviousButton",
                new Vector2(-560f, 110f), new Vector2(80f, 80f), ButtonFill, out widgets.PreviousLabel);
            widgets.PreviousLabel.fontSize = 36f;
            widgets.Next = TownSceneBuilder.CreateFramedButton(root, "NextButton",
                new Vector2(560f, 110f), new Vector2(80f, 80f), ButtonFill, out widgets.NextLabel);
            widgets.NextLabel.fontSize = 36f;

            // Class heading / name / description under the preview.
            widgets.SelectClass = UiSetupBuilder.CreateText(root, "SelectClassText", 20f, TextAlignmentOptions.Center);
            widgets.SelectClass.color = new Color(0.75f, 0.65f, 0.5f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.SelectClass.transform, new Vector2(0f, -205f), new Vector2(500f, 30f));

            widgets.ClassName = UiSetupBuilder.CreateText(root, "ClassNameText", 30f, TextAlignmentOptions.Center);
            widgets.ClassName.fontStyle = FontStyles.Bold;
            widgets.ClassName.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.ClassName.transform, new Vector2(0f, -245f), new Vector2(700f, 42f));

            widgets.ClassDesc = UiSetupBuilder.CreateText(root, "ClassDescText", 20f, TextAlignmentOptions.Center);
            widgets.ClassDesc.color = new Color(0.85f, 0.82f, 0.76f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.ClassDesc.transform, new Vector2(0f, -287f), new Vector2(900f, 34f));

            // Name input, framed like the roster's import prompt.
            (widgets.NameInput, widgets.NamePlaceholder) = BuildNameInput(root, new Vector2(0f, -350f));

            // Status/error line.
            widgets.Status = UiSetupBuilder.CreateText(root, "StatusText", 18f, TextAlignmentOptions.Center);
            widgets.Status.color = new Color(0.9f, 0.45f, 0.35f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.Status.transform, new Vector2(0f, -400f), new Vector2(800f, 36f));

            // Bottom action row: Create (ember accent) + Back.
            var rowGo = new GameObject("ActionButtons", typeof(RectTransform));
            rowGo.transform.SetParent(root, false);
            var rowRect = (RectTransform)rowGo.transform;
            rowRect.anchorMin = rowRect.anchorMax = new Vector2(0.5f, 0f);
            rowRect.pivot = new Vector2(0.5f, 0f);
            rowRect.anchoredPosition = new Vector2(0f, 50f);
            rowRect.sizeDelta = new Vector2(700f, 70f);
            widgets.Create = TownSceneBuilder.CreateFramedButton(rowGo.transform, "CreateButton",
                new Vector2(-170f, 0f), new Vector2(300f, 60f), new Color(0.27f, 0.2f, 0.11f, 1f), out widgets.CreateLabel);
            widgets.Back = TownSceneBuilder.CreateFramedButton(rowGo.transform, "BackButton",
                new Vector2(170f, 0f), new Vector2(300f, 60f), ButtonFill, out widgets.BackLabel);

            WireCreateUi(canvasGo, widgets, preview, catalog);
        }

        private static (RawImage, RawImage) BuildVideoImages(Transform canvas, RenderTexture rtA, RenderTexture rtB)
        {
            var layerGo = new GameObject("VideoLayer", typeof(RectTransform));
            layerGo.transform.SetParent(canvas, false);
            UiSetupBuilder.StretchFull((RectTransform)layerGo.transform);
            RawImage imageA = CreateVideoImage(layerGo.transform, rtA, "Video_A", 1f);
            RawImage imageB = CreateVideoImage(layerGo.transform, rtB, "Video_B", 0f);
            return (imageA, imageB);
        }

        private static RawImage CreateVideoImage(Transform parent, RenderTexture videoRt, string name, float alpha)
        {
            var go = new GameObject(name, typeof(RawImage), typeof(AspectRatioFitter));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;

            var raw = go.GetComponent<RawImage>();
            raw.texture = videoRt;
            raw.raycastTarget = false;
            raw.color = new Color(1f, 1f, 1f, alpha);

            var fitter = go.GetComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = videoRt.height > 0 ? (float)videoRt.width / videoRt.height : 16f / 9f;
            return raw;
        }

        private static void BuildStretchedSprite(Transform canvas, string name, string spritePath)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                Debug.LogWarning($"Sprite not found: {spritePath}; '{name}' skipped.");
                return;
            }
            var go = new GameObject(name, typeof(Image));
            go.transform.SetParent(canvas, false);
            UiSetupBuilder.StretchFull((RectTransform)go.transform);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
        }

        /// <summary>Top-LEFT logo (~430x190, margins 45/40) over a soft 620x300 scrim - same block as the roster scene.</summary>
        private static void BuildLogoBlock(Transform canvas)
        {
            var scrim = AssetDatabase.LoadAssetAtPath<Sprite>(LogoScrimPath);
            if (scrim != null)
            {
                var scrimGo = new GameObject("LogoScrim", typeof(Image));
                scrimGo.transform.SetParent(canvas, false);
                var scrimRect = (RectTransform)scrimGo.transform;
                scrimRect.anchorMin = scrimRect.anchorMax = new Vector2(0f, 1f);
                scrimRect.pivot = new Vector2(0.5f, 0.5f);
                scrimRect.anchoredPosition = new Vector2(260f, -135f);
                scrimRect.sizeDelta = new Vector2(620f, 300f);
                var scrimImage = scrimGo.GetComponent<Image>();
                scrimImage.sprite = scrim;
                scrimImage.raycastTarget = false;
            }

            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            if (logo == null)
            {
                Debug.LogWarning($"Logo sprite not found: {LogoPath}; the create scene shows no logo.");
                return;
            }
            var logoGo = new GameObject("Logo", typeof(Image));
            logoGo.transform.SetParent(canvas, false);
            var logoRect = (RectTransform)logoGo.transform;
            logoRect.anchorMin = logoRect.anchorMax = new Vector2(0f, 1f);
            logoRect.pivot = new Vector2(0f, 1f);
            logoRect.anchoredPosition = new Vector2(45f, -40f);
            logoRect.sizeDelta = new Vector2(430f, 190f);
            var logoImage = logoGo.GetComponent<Image>();
            logoImage.sprite = logo;
            logoImage.preserveAspect = true;
            logoImage.raycastTarget = false;
        }

        /// <summary>Framed single-line TMP input field with a localized placeholder for the character name.</summary>
        private static (TMP_InputField, TMP_Text) BuildNameInput(Transform parent, Vector2 center)
        {
            var inputGo = new GameObject("NameInput", typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            inputGo.transform.SetParent(parent, false);
            UiSetupBuilder.PlaceCentered((RectTransform)inputGo.transform, center, new Vector2(460f, 56f));
            var backdrop = inputGo.GetComponent<Image>();
            backdrop.color = new Color(0.06f, 0.055f, 0.05f, 0.96f);

            var areaGo = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            areaGo.transform.SetParent(inputGo.transform, false);
            var areaRect = (RectTransform)areaGo.transform;
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(12f, 6f);
            areaRect.offsetMax = new Vector2(-12f, -6f);

            TMP_Text placeholder = UiSetupBuilder.CreateText(areaGo.transform, "Placeholder", 22f, TextAlignmentOptions.Left);
            placeholder.color = new Color(0.55f, 0.52f, 0.47f, 1f);
            placeholder.fontStyle = FontStyles.Italic;
            UiSetupBuilder.StretchFull((RectTransform)placeholder.transform);

            TMP_Text text = UiSetupBuilder.CreateText(areaGo.transform, "Text", 22f, TextAlignmentOptions.Left);
            UiSetupBuilder.StretchFull((RectTransform)text.transform);

            var input = inputGo.GetComponent<TMP_InputField>();
            input.textViewport = areaRect;
            input.textComponent = (TextMeshProUGUI)text;
            input.placeholder = placeholder;
            input.characterLimit = 24; // same cap as the roster's import name prompt
            input.lineType = TMP_InputField.LineType.SingleLine;
            return (input, placeholder);
        }

        private static void WireCreateUi(GameObject canvasGo, CreateWidgets widgets, CharacterCreatePreview preview,
            CharacterCreateClassCatalog catalog)
        {
            var ui = canvasGo.AddComponent<CharacterCreateUI>();
            var so = new SerializedObject(ui);

            var registry = AssetDatabase.LoadAssetAtPath<AshenVeil.Save.SaveRegistry>(RegistryPath);
            if (registry != null)
            {
                UiSetupBuilder.SetReference(so, "registry", registry);
            }
            else
            {
                Debug.LogWarning($"SaveRegistry not found at {RegistryPath}; run Build Save System, then re-run this builder.");
            }

            UiSetupBuilder.SetReference(so, "catalog", catalog);
            UiSetupBuilder.SetReference(so, "preview", preview);
            UiSetupBuilder.SetReference(so, "titleText", widgets.Title);
            UiSetupBuilder.SetReference(so, "selectClassText", widgets.SelectClass);
            UiSetupBuilder.SetReference(so, "nameInput", widgets.NameInput);
            UiSetupBuilder.SetReference(so, "namePlaceholder", widgets.NamePlaceholder);
            UiSetupBuilder.SetReference(so, "previousButton", widgets.Previous);
            UiSetupBuilder.SetReference(so, "previousLabel", widgets.PreviousLabel);
            UiSetupBuilder.SetReference(so, "nextButton", widgets.Next);
            UiSetupBuilder.SetReference(so, "nextLabel", widgets.NextLabel);
            UiSetupBuilder.SetReference(so, "classNameText", widgets.ClassName);
            UiSetupBuilder.SetReference(so, "classDescText", widgets.ClassDesc);
            UiSetupBuilder.SetReference(so, "previewUnavailableText", widgets.PreviewUnavailable);
            UiSetupBuilder.SetReference(so, "createButton", widgets.Create);
            UiSetupBuilder.SetReference(so, "createLabel", widgets.CreateLabel);
            UiSetupBuilder.SetReference(so, "backButton", widgets.Back);
            UiSetupBuilder.SetReference(so, "backLabel", widgets.BackLabel);
            UiSetupBuilder.SetReference(so, "statusText", widgets.Status);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RenderTexture EnsureRenderTexture(string path, string assetName, int width, int height, int depth)
        {
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt != null && (rt.width != width || rt.height != height || rt.depth != depth))
            {
                AssetDatabase.DeleteAsset(path);
                rt = null;
            }
            if (rt == null)
            {
                rt = new RenderTexture(width, height, depth, RenderTextureFormat.ARGB32) { name = assetName };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }
    }
}
