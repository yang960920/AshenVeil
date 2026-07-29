using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click character roster scene (owner request 2026-07-29, slice 2). Menu:
    /// AshenVeil > Setup > Build Character Roster Scene creates/refreshes
    /// Scenes/00_CharacterRoster.unity: camera + directional light + EventSystem, the
    /// crossfade video background (CharacterRoster_Background.mp4 through TWO non-looping
    /// VideoPlayers / RenderTextures / RawImages driven by the proven
    /// MainMenuVideoCrossLooper - no visible loop seam), the reused vignette + AshenVeil
    /// logo/scrim placed top-LEFT, the feet-anchored CharacterPreviewRoot showing the
    /// SELECTED character's class as a southwest-facing idle (CharacterPreviewRig +
    /// PreviewCamera -> transparent depth-24 RenderTexture -> RawImage, sharing the create
    /// screen's CharacterCreateCatalog; added 2026-07-29 after the slice-3 실측 pass), the
    /// right-hand roster panel (3 slots + create/delete/import), the bottom Play/Back
    /// buttons, the delete-confirm and legacy-import modals, an inactive LoadingScreen
    /// overlay instance, and a fully wired CharacterRosterUI.
    ///
    /// The scene is NOT registered as a menu destination yet - Build Settings gain it as the
    /// LAST entry (index 4) through the shared canonical list, the existing four indices stay
    /// fixed, and MainMenu's Start Game keeps its current flow until the create screen lands.
    /// Editor-safety mirrors the loading builder: additive scene work only (the user's open
    /// scenes are never switched), no dialogs, and the scene is 100% generated - re-running
    /// regenerates it wholesale, so nothing can ever duplicate.
    /// </summary>
    public static class CharacterRosterSceneBuilder
    {
        internal const string ScenePath = "Assets/_Project/Scenes/00_CharacterRoster.unity";

        private const string VideoPath = "Assets/_Project/Art/UI/Video/CharacterRoster_Background.mp4";
        private const string RenderTexturePathA = "Assets/_Project/Art/UI/Video/CharacterRoster_VideoRT.renderTexture";
        private const string RenderTexturePathB = "Assets/_Project/Art/UI/Video/CharacterRoster_VideoRT_B.renderTexture";
        private const string PreviewTexturePath = "Assets/_Project/Art/UI/Video/CharacterRoster_PreviewRT.renderTexture";

        // Preview framing: the RawImage fills the 720x780 CharacterPreviewRoot and the
        // RenderTexture matches that aspect exactly (2x for crispness on large screens).
        private static readonly Vector2Int PreviewTextureSize = new Vector2Int(1440, 1560);
        private const string LogoPath = "Assets/_Project/Art/MainMenu/MainMenu_Logo.png";
        private const string VignettePath = "Assets/_Project/Art/MainMenu/MainMenu_Vignette.png";
        private const string LogoScrimPath = "Assets/_Project/Art/MainMenu/MainMenu_LogoScrim.png";
        private const string LoadingPrefabPath = "Assets/_Project/Prefabs/UI/LoadingScreen.prefab";
        private const string RegistryPath = "Assets/_Project/ScriptableObjects/SaveRegistry.asset";

        // Roster slot geometry inside the right panel (reference resolution 1920x1080).
        private static readonly Vector2 SlotSize = new Vector2(370f, 140f);
        private const float SlotSpacing = 16f;

        private static readonly Color PanelFill = new Color(0.09f, 0.08f, 0.07f, 0.92f);
        private static readonly Color SlotFill = new Color(0.13f, 0.12f, 0.11f, 1f);
        private static readonly Color ButtonFill = new Color(0.17f, 0.16f, 0.15f, 1f);

        [MenuItem("AshenVeil/Setup/Build Character Roster Scene")]
        public static void BuildCharacterRosterScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Character Roster Scene must run in Edit Mode, not Play Mode.");
                return;
            }

            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(VideoPath);
            if (clip == null)
            {
                Debug.LogError($"Roster background video not found or not imported yet: {VideoPath}. Let Unity finish importing, then re-run.");
                return;
            }

            Scene alreadyOpen = SceneManager.GetSceneByPath(ScenePath);
            if (alreadyOpen.IsValid() && alreadyOpen.isLoaded)
            {
                Debug.LogError("00_CharacterRoster is currently open in the editor; close it and re-run the builder.");
                return;
            }

            RenderTexture rtA = EnsureRenderTexture(RenderTexturePathA, "CharacterRoster_VideoRT", (int)clip.width, (int)clip.height, depth: 0);
            RenderTexture rtB = EnsureRenderTexture(RenderTexturePathB, "CharacterRoster_VideoRT_B", (int)clip.width, (int)clip.height, depth: 0);
            // Camera OUTPUT textures need a depth buffer (URP render graph); video RTs stay depthless.
            RenderTexture previewRt = EnsureRenderTexture(PreviewTexturePath, "CharacterRoster_PreviewRT",
                PreviewTextureSize.x, PreviewTextureSize.y, depth: 24);

            // Shared class-preview data (created by the create-scene builder when missing).
            CharacterCreateClassCatalog catalog = CharacterCreateSceneBuilder.EnsureCatalog();
            if (catalog == null)
            {
                Debug.LogWarning("Class catalog unavailable; the roster scene is built WITHOUT the character preview.");
            }

            // Fully generated scene: rebuild additively from scratch every run - regeneration is
            // what makes the builder idempotent (no duplicate cameras/players/panels possible).
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                BuildCameraAndLight(scene);
                (VideoPlayer playerA, VideoPlayer playerB, GameObject videoRoot) = BuildVideoPlayers(scene, clip, rtA, rtB);
                CharacterRosterPreview preview = catalog != null ? BuildPreviewRig(scene, previewRt, catalog) : null;
                BuildUi(scene, videoRoot, playerA, playerB, rtA, rtB, previewRt, preview);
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
            Debug.Log("AshenVeil character roster scene built (00_CharacterRoster): crossfade video background, " +
                      "top-left logo, selected-character preview (southwest idle via PreviewCamera + RenderTexture), " +
                      "3-slot roster panel, Play/Back, delete-confirm + legacy-import modals. " +
                      "Build Settings canonical order preserved.");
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
            cam.cullingMask = 0; // nothing in the world to draw; the screen is video + overlay UI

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
            player.audioOutputMode = VideoAudioOutputMode.None; // the clip is silent by spec
            return player;
        }

        private static void BuildEventSystem(Scene scene)
        {
            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(esGo, scene);
        }

        /// <summary>
        /// World-side preview rig for the selected character (2026-07-29, post slice-3): far
        /// from the origin, one orthographic PreviewCamera into the transparent preview
        /// RenderTexture; CharacterRosterPreview spawns the cached class instances at runtime.
        /// </summary>
        private static CharacterRosterPreview BuildPreviewRig(Scene scene, RenderTexture previewRt,
            CharacterCreateClassCatalog catalog)
        {
            var rigGo = new GameObject("CharacterPreviewRig");
            SceneManager.MoveGameObjectToScene(rigGo, scene);
            rigGo.transform.position = new Vector3(1000f, 0f, 0f);
            var preview = rigGo.AddComponent<CharacterRosterPreview>();

            var camGo = new GameObject("PreviewCamera", typeof(Camera));
            camGo.transform.SetParent(rigGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 1.1f; // 2.2 world units tall; the 2-unit character nearly fills the frame
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // transparent - the video shows through
            cam.targetTexture = previewRt;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 100f;

            var previewSo = new SerializedObject(preview);
            UiSetupBuilder.SetReference(previewSo, "previewCamera", cam);
            UiSetupBuilder.SetReference(previewSo, "catalog", catalog);
            previewSo.ApplyModifiedPropertiesWithoutUndo();
            return preview;
        }

        // ---- UI ----

        private static void BuildUi(Scene scene, GameObject videoRoot, VideoPlayer playerA, VideoPlayer playerB,
            RenderTexture rtA, RenderTexture rtB, RenderTexture previewRt, CharacterRosterPreview preview)
        {
            var canvasGo = new GameObject("CharacterRoster_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(canvasGo, scene);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;

            // Bottom layer: the two crossfading video images (EnvelopeParent keeps the 1916x1080
            // clip aspect on 16:10/21:9 - center crop, never stretched).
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

            // Empty feet-anchored preview root: the future class idle/select animations attach
            // here. ~720x780 display area, max character height ~760, feet at (0.53, 0.12)
            // (= about (1010, 130) at 1920x1080) - clear of the right panel and bottom buttons.
            var previewGo = new GameObject("CharacterPreviewRoot", typeof(RectTransform));
            previewGo.transform.SetParent(root, false);
            var previewRect = (RectTransform)previewGo.transform;
            previewRect.anchorMin = previewRect.anchorMax = new Vector2(0.53f, 0.12f);
            previewRect.pivot = new Vector2(0.5f, 0f); // feet-based, so art grows upward
            previewRect.anchoredPosition = Vector2.zero;
            previewRect.sizeDelta = new Vector2(720f, 780f);

            // The transparent PreviewCamera output fills the root (same aspect as the RT, so
            // the selected character's southwest idle is never stretched).
            if (preview != null)
            {
                var previewImageGo = new GameObject("CharacterPreviewImage", typeof(RawImage));
                previewImageGo.transform.SetParent(previewRect, false);
                UiSetupBuilder.StretchFull((RectTransform)previewImageGo.transform);
                var previewImage = previewImageGo.GetComponent<RawImage>();
                previewImage.texture = previewRt;
                previewImage.raycastTarget = false;
            }

            RosterWidgets widgets = BuildRosterPanel(root);
            BuildActionButtons(root, widgets);
            BuildDeleteConfirmPanel(root, widgets);
            BuildImportPanel(root, widgets);

            // Loading overlay connection point: inactive LoadingScreen prefab instance on top.
            LoadingScreenView overlay = null;
            var loadingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPrefabPath);
            if (loadingPrefab != null)
            {
                var overlayGo = (GameObject)PrefabUtility.InstantiatePrefab(loadingPrefab, scene);
                overlayGo.name = "LoadingOverlay";
                overlayGo.transform.SetParent(root, false);
                overlayGo.transform.SetAsLastSibling();
                overlayGo.SetActive(false);
                overlay = overlayGo.GetComponent<LoadingScreenView>();
            }
            else
            {
                Debug.LogWarning($"LoadingScreen prefab not found at {LoadingPrefabPath}; the roster scene gets no overlay connection point.");
            }

            WireRosterUi(canvasGo, widgets, previewRect, overlay, preview);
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

        /// <summary>Top-LEFT logo (~430x190, margins 45/40) over a soft 620x300 scrim - readable even on the bright moon.</summary>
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
                // Logo top-left corner (45, -40), size 430x190 => logo center (260, -135).
                scrimRect.anchoredPosition = new Vector2(260f, -135f);
                scrimRect.sizeDelta = new Vector2(620f, 300f);
                var scrimImage = scrimGo.GetComponent<Image>();
                scrimImage.sprite = scrim;
                scrimImage.raycastTarget = false;
            }

            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            if (logo == null)
            {
                Debug.LogWarning($"Logo sprite not found: {LogoPath}; the roster scene shows no logo.");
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

        /// <summary>Everything the CharacterRosterUI wiring needs, collected while building.</summary>
        private class RosterWidgets
        {
            public TMP_Text Title;
            public readonly Button[] SlotButtons = new Button[CharacterRosterUI.SlotCount];
            public readonly Image[] SlotFrames = new Image[CharacterRosterUI.SlotCount];
            public readonly TMP_Text[] SlotNames = new TMP_Text[CharacterRosterUI.SlotCount];
            public readonly TMP_Text[] SlotClasses = new TMP_Text[CharacterRosterUI.SlotCount];
            public readonly TMP_Text[] SlotInfos = new TMP_Text[CharacterRosterUI.SlotCount];
            public Button Play, Back, Create, Delete, Import;
            public TextMeshProUGUI PlayLabel, BackLabel, CreateLabel, DeleteLabel, ImportLabel;
            public TMP_Text Status;
            public GameObject DeleteConfirmPanel, ImportPanel;
            public TMP_Text DeleteConfirmText;
            public TextMeshProUGUI DeleteConfirmLabel, DeleteCancelLabel;
            public Button DeleteConfirm, DeleteCancel;
            public TMP_Text ImportPrompt, ImportInfo;
            public TextMeshProUGUI ImportConfirmLabel, ImportCancelLabel;
            public Button ImportConfirm, ImportCancel;
            public TMP_InputField ImportNameInput;
        }

        /// <summary>Right-hand roster panel: x 1480..1880, top margin 70 down to 920 - title, 3 slots, status, roster buttons.</summary>
        private static RosterWidgets BuildRosterPanel(Transform canvas)
        {
            var widgets = new RosterWidgets();

            var panelGo = new GameObject("CharacterRosterPanel", typeof(RectTransform), typeof(Image));
            panelGo.transform.SetParent(canvas, false);
            var panelRect = (RectTransform)panelGo.transform;
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(1f, 1f);
            panelRect.pivot = new Vector2(0.5f, 1f);
            panelRect.anchoredPosition = new Vector2(-240f, -70f); // center x = 1680 -> spans 1480..1880
            panelRect.sizeDelta = new Vector2(400f, 850f);
            var panelImage = panelGo.GetComponent<Image>();
            panelImage.color = PanelFill;
            Transform panel = panelGo.transform;

            widgets.Title = UiSetupBuilder.CreateText(panel, "TitleText", 30f, TextAlignmentOptions.Center);
            widgets.Title.fontStyle = FontStyles.Bold;
            widgets.Title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.Title.transform, new Vector2(0f, 390f), new Vector2(360f, 44f));

            for (int i = 0; i < CharacterRosterUI.SlotCount; i++)
            {
                float top = 340f - i * (SlotSize.y + SlotSpacing);
                BuildSlot(panel, i, new Vector2(0f, top - SlotSize.y * 0.5f), widgets);
            }

            widgets.Status = UiSetupBuilder.CreateText(panel, "StatusText", 18f, TextAlignmentOptions.Center);
            widgets.Status.color = new Color(0.9f, 0.45f, 0.35f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.Status.transform, new Vector2(0f, -140f), new Vector2(370f, 48f));

            widgets.Create = TownSceneBuilder.CreateFramedButton(panel, "CreateButton",
                new Vector2(0f, -205f), new Vector2(370f, 52f), ButtonFill, out widgets.CreateLabel);
            widgets.Delete = TownSceneBuilder.CreateFramedButton(panel, "DeleteButton",
                new Vector2(0f, -270f), new Vector2(370f, 52f), new Color(0.32f, 0.13f, 0.11f, 1f), out widgets.DeleteLabel);
            widgets.Import = TownSceneBuilder.CreateFramedButton(panel, "ImportButton",
                new Vector2(0f, -335f), new Vector2(370f, 52f), ButtonFill, out widgets.ImportLabel);
            return widgets;
        }

        /// <summary>One slot: brass frame (ember when selected) + name / class / info lines.</summary>
        private static void BuildSlot(Transform panel, int index, Vector2 center, RosterWidgets widgets)
        {
            var frameGo = new GameObject($"Slot_{index}", typeof(RectTransform), typeof(Image), typeof(Button));
            frameGo.transform.SetParent(panel, false);
            UiSetupBuilder.PlaceCentered((RectTransform)frameGo.transform, center, SlotSize);
            var frame = frameGo.GetComponent<Image>();
            frame.color = TownSceneBuilder.FrameColor;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(frameGo.transform, false);
            var fillRect = (RectTransform)fillGo.transform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            var fill = fillGo.GetComponent<Image>();
            fill.color = SlotFill;
            fill.raycastTarget = false;

            var button = frameGo.GetComponent<Button>();
            button.targetGraphic = fill;

            TMP_Text name = UiSetupBuilder.CreateText(frameGo.transform, "NameText", 24f, TextAlignmentOptions.Left);
            name.fontStyle = FontStyles.Bold;
            UiSetupBuilder.PlaceCentered((RectTransform)name.transform, new Vector2(10f, 38f), new Vector2(330f, 32f));

            TMP_Text className = UiSetupBuilder.CreateText(frameGo.transform, "ClassText", 19f, TextAlignmentOptions.Left);
            className.color = new Color(0.85f, 0.72f, 0.5f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)className.transform, new Vector2(10f, 6f), new Vector2(330f, 26f));

            TMP_Text info = UiSetupBuilder.CreateText(frameGo.transform, "InfoText", 17f, TextAlignmentOptions.Left);
            info.color = new Color(0.8f, 0.78f, 0.74f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)info.transform, new Vector2(10f, -30f), new Vector2(330f, 26f));

            widgets.SlotButtons[index] = button;
            widgets.SlotFrames[index] = frame;
            widgets.SlotNames[index] = name;
            widgets.SlotClasses[index] = className;
            widgets.SlotInfos[index] = info;
        }

        private static void BuildActionButtons(Transform canvas, RosterWidgets widgets)
        {
            var rowGo = new GameObject("ActionButtons", typeof(RectTransform));
            rowGo.transform.SetParent(canvas, false);
            var rowRect = (RectTransform)rowGo.transform;
            rowRect.anchorMin = rowRect.anchorMax = new Vector2(0.5f, 0f);
            rowRect.pivot = new Vector2(0.5f, 0f);
            rowRect.anchoredPosition = new Vector2(0f, 60f);
            rowRect.sizeDelta = new Vector2(700f, 70f);

            widgets.Play = TownSceneBuilder.CreateFramedButton(rowGo.transform, "PlayButton",
                new Vector2(-170f, 0f), new Vector2(300f, 60f), new Color(0.27f, 0.2f, 0.11f, 1f), out widgets.PlayLabel);
            widgets.Back = TownSceneBuilder.CreateFramedButton(rowGo.transform, "BackButton",
                new Vector2(170f, 0f), new Vector2(300f, 60f), ButtonFill, out widgets.BackLabel);
        }

        private static void BuildDeleteConfirmPanel(Transform canvas, RosterWidgets widgets)
        {
            (GameObject rootGo, Transform window) = BuildModalWindow(canvas, "DeleteConfirmPanel", new Vector2(560f, 260f));
            widgets.DeleteConfirmPanel = rootGo;

            widgets.DeleteConfirmText = UiSetupBuilder.CreateText(window, "MessageText", 22f, TextAlignmentOptions.Center);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.DeleteConfirmText.transform, new Vector2(0f, 40f), new Vector2(500f, 110f));

            widgets.DeleteConfirm = TownSceneBuilder.CreateFramedButton(window, "ConfirmButton",
                new Vector2(-125f, -80f), new Vector2(220f, 52f), new Color(0.32f, 0.13f, 0.11f, 1f), out widgets.DeleteConfirmLabel);
            widgets.DeleteCancel = TownSceneBuilder.CreateFramedButton(window, "CancelButton",
                new Vector2(125f, -80f), new Vector2(220f, 52f), ButtonFill, out widgets.DeleteCancelLabel);
        }

        private static void BuildImportPanel(Transform canvas, RosterWidgets widgets)
        {
            (GameObject rootGo, Transform window) = BuildModalWindow(canvas, "LegacyImportPanel", new Vector2(640f, 360f));
            widgets.ImportPanel = rootGo;

            widgets.ImportPrompt = UiSetupBuilder.CreateText(window, "PromptText", 24f, TextAlignmentOptions.Center);
            widgets.ImportPrompt.fontStyle = FontStyles.Bold;
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.ImportPrompt.transform, new Vector2(0f, 120f), new Vector2(580f, 40f));

            widgets.ImportInfo = UiSetupBuilder.CreateText(window, "InfoText", 20f, TextAlignmentOptions.Center);
            widgets.ImportInfo.color = new Color(0.85f, 0.72f, 0.5f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)widgets.ImportInfo.transform, new Vector2(0f, 70f), new Vector2(580f, 32f));

            widgets.ImportNameInput = BuildNameInput(window);

            widgets.ImportConfirm = TownSceneBuilder.CreateFramedButton(window, "ConfirmButton",
                new Vector2(-140f, -120f), new Vector2(240f, 52f), new Color(0.27f, 0.2f, 0.11f, 1f), out widgets.ImportConfirmLabel);
            widgets.ImportCancel = TownSceneBuilder.CreateFramedButton(window, "CancelButton",
                new Vector2(140f, -120f), new Vector2(240f, 52f), ButtonFill, out widgets.ImportCancelLabel);
        }

        private static (GameObject, Transform) BuildModalWindow(Transform canvas, string name, Vector2 windowSize)
        {
            var rootGo = new GameObject(name, typeof(RectTransform), typeof(Image));
            rootGo.transform.SetParent(canvas, false);
            UiSetupBuilder.StretchFull((RectTransform)rootGo.transform);
            rootGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f); // dim + click shield

            Image windowFill = TownSceneBuilder.CreateFramedBox(rootGo.transform, "Window",
                Vector2.zero, windowSize, TownSceneBuilder.WindowFillColor, borderWidth: 3f);
            rootGo.SetActive(false);
            return (rootGo, windowFill.transform.parent);
        }

        /// <summary>Framed single-line TMP input field for the imported character's name.</summary>
        private static TMP_InputField BuildNameInput(Transform window)
        {
            var inputGo = new GameObject("NameInput", typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            inputGo.transform.SetParent(window, false);
            UiSetupBuilder.PlaceCentered((RectTransform)inputGo.transform, new Vector2(0f, 0f), new Vector2(420f, 54f));
            var backdrop = inputGo.GetComponent<Image>();
            backdrop.color = new Color(0.06f, 0.055f, 0.05f, 1f);

            var areaGo = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            areaGo.transform.SetParent(inputGo.transform, false);
            var areaRect = (RectTransform)areaGo.transform;
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(12f, 6f);
            areaRect.offsetMax = new Vector2(-12f, -6f);

            TMP_Text text = UiSetupBuilder.CreateText(areaGo.transform, "Text", 22f, TextAlignmentOptions.Left);
            UiSetupBuilder.StretchFull((RectTransform)text.transform);

            var input = inputGo.GetComponent<TMP_InputField>();
            input.textViewport = areaRect;
            input.textComponent = (TextMeshProUGUI)text;
            input.characterLimit = 24;
            input.lineType = TMP_InputField.LineType.SingleLine;
            return input;
        }

        private static void WireRosterUi(GameObject canvasGo, RosterWidgets widgets, RectTransform previewRoot,
            LoadingScreenView overlay, CharacterRosterPreview preview)
        {
            var ui = canvasGo.AddComponent<CharacterRosterUI>();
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

            UiSetupBuilder.SetReference(so, "titleText", widgets.Title);
            WireArray(so, "slotButtons", widgets.SlotButtons);
            WireArray(so, "slotFrames", widgets.SlotFrames);
            WireArray(so, "slotNameLabels", widgets.SlotNames);
            WireArray(so, "slotClassLabels", widgets.SlotClasses);
            WireArray(so, "slotInfoLabels", widgets.SlotInfos);
            UiSetupBuilder.SetReference(so, "playButton", widgets.Play);
            UiSetupBuilder.SetReference(so, "playLabel", widgets.PlayLabel);
            UiSetupBuilder.SetReference(so, "backButton", widgets.Back);
            UiSetupBuilder.SetReference(so, "backLabel", widgets.BackLabel);
            UiSetupBuilder.SetReference(so, "createButton", widgets.Create);
            UiSetupBuilder.SetReference(so, "createLabel", widgets.CreateLabel);
            UiSetupBuilder.SetReference(so, "deleteButton", widgets.Delete);
            UiSetupBuilder.SetReference(so, "deleteLabel", widgets.DeleteLabel);
            UiSetupBuilder.SetReference(so, "importButton", widgets.Import);
            UiSetupBuilder.SetReference(so, "importLabel", widgets.ImportLabel);
            UiSetupBuilder.SetReference(so, "statusText", widgets.Status);
            UiSetupBuilder.SetReference(so, "deleteConfirmPanel", widgets.DeleteConfirmPanel);
            UiSetupBuilder.SetReference(so, "deleteConfirmText", widgets.DeleteConfirmText);
            UiSetupBuilder.SetReference(so, "deleteConfirmButton", widgets.DeleteConfirm);
            UiSetupBuilder.SetReference(so, "deleteConfirmLabel", widgets.DeleteConfirmLabel);
            UiSetupBuilder.SetReference(so, "deleteCancelButton", widgets.DeleteCancel);
            UiSetupBuilder.SetReference(so, "deleteCancelLabel", widgets.DeleteCancelLabel);
            UiSetupBuilder.SetReference(so, "importPanel", widgets.ImportPanel);
            UiSetupBuilder.SetReference(so, "importPromptText", widgets.ImportPrompt);
            UiSetupBuilder.SetReference(so, "importInfoText", widgets.ImportInfo);
            UiSetupBuilder.SetReference(so, "importNameInput", widgets.ImportNameInput);
            UiSetupBuilder.SetReference(so, "importConfirmButton", widgets.ImportConfirm);
            UiSetupBuilder.SetReference(so, "importConfirmLabel", widgets.ImportConfirmLabel);
            UiSetupBuilder.SetReference(so, "importCancelButton", widgets.ImportCancel);
            UiSetupBuilder.SetReference(so, "importCancelLabel", widgets.ImportCancelLabel);
            UiSetupBuilder.SetReference(so, "characterPreviewRoot", previewRoot);
            if (preview != null)
            {
                UiSetupBuilder.SetReference(so, "characterPreview", preview);
            }
            if (overlay != null)
            {
                UiSetupBuilder.SetReference(so, "loadingOverlay", overlay);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireArray(SerializedObject so, string propertyName, UnityEngine.Object[] values)
        {
            SerializedProperty array = so.FindProperty(propertyName);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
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
