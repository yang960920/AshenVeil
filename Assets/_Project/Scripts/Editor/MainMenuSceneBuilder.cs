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
    /// One-click main menu scene (owner request 2026-07-16): looping fullscreen background video,
    /// the AshenVeil logo top-center with a top margin (Diablo-2 style header), and a bottom-right
    /// vertical button stack (Start Game / Settings / Community / Quit Game) plus the settings
    /// overlay (master volume, UI/font size, language). Menu: AshenVeil > Setup > Build Main Menu Scene.
    ///
    /// The video renders through a RenderTexture into a RawImage stretched behind the UI —
    /// VideoPlayer's Camera Far Plane mode does not render under URP (this project uses the URP
    /// 2D renderer), so the RenderTexture path is the reliable one. TWO player/texture/image
    /// sets alternate through MainMenuVideoCrossLooper so the loop seam crossfades instead of
    /// hard-cutting (owner report 2026-07-19: the clip's last frame does not match its first).
    /// An AspectRatioFitter in Envelope Parent mode crops instead of stretching on non-16:9
    /// displays. The clip's embedded audio is MUTED: a dedicated MenuBgm AudioSource loops the
    /// menu theme independently of the video's crossfade cycle (owner request 2026-07-19), and
    /// the settings master volume (AudioListener.volume) covers it like every other source.
    ///
    /// Re-run safe: when 00_MainMenu.unity already exists it asks for confirmation, then
    /// overwrites it. Also (re)writes Build Settings through the shared canonical list to
    /// [0] 00_MainMenu, [1] 01_Town, [2] 02_Dungeon01_RuinedOutskirts, [3] 99_Loading.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/00_MainMenu.unity";
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatScenePath = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";

        private const string VideoPath = "Assets/_Project/Art/MainMenu/MainMenu_Background.mp4";
        private const string LogoPath = "Assets/_Project/Art/MainMenu/MainMenu_Logo.png";
        private const string VignettePath = "Assets/_Project/Art/MainMenu/MainMenu_Vignette.png";
        private const string LogoScrimPath = "Assets/_Project/Art/MainMenu/MainMenu_LogoScrim.png";
        private const string RenderTexturePath = "Assets/_Project/Art/MainMenu/MainMenu_VideoRT.renderTexture";
        private const string RenderTexturePathB = "Assets/_Project/Art/MainMenu/MainMenu_VideoRT_B.renderTexture";
        private const string FontPath = "Assets/_Project/Art/Fonts/NotoSansKR-Regular SDF.asset";
        private const string BgmPath = "Assets/_Project/Audio/BGM/MainMenu_Theme_Loop.wav";

        // Video pulled back below full cover (owner 2026-07-17: the v2 cut crowded the logo).
        // The revealed border is hidden by the black camera clear + the vignette overlay, so no
        // hard margin line ever shows. 1 = exact cover; smaller = more zoom-out, thicker fade.
        private const float VideoZoom = 0.92f;

        // Start Game destination since slice 3 (2026-07-29): the character roster screen.
        // The roster's Play confirmation is what continues into Town.
        private const string StartSceneName = "00_CharacterRoster";
        private const string CommunityUrl = "https://www.mongma-studio.com/";

        // Menu button stack (reference resolution 1920x1080): bottom-right, top-to-bottom order.
        private static readonly Vector2 MenuButtonSize = new Vector2(340f, 64f);
        private const float MenuButtonSpacing = 14f;
        private const float MenuRightMargin = 80f;
        private const float MenuBottomMargin = 80f;

        // Design system tokens (2026-08-08): flat secondary button authored at hover brightness
        // (the flat ColorBlock darkens it at rest) and the secondary label tone.
        private static readonly Color ButtonBackColor = new Color(
            AshenVeil.UI.UiTheme.SecondaryFill.r * 1.25f,
            AshenVeil.UI.UiTheme.SecondaryFill.g * 1.25f,
            AshenVeil.UI.UiTheme.SecondaryFill.b * 1.25f, 1f);
        private static readonly Color LabelColor = AshenVeil.UI.UiTheme.SecondaryLabel;

        [MenuItem("AshenVeil/Setup/Build Main Menu Scene")]
        public static void BuildMainMenuScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Main Menu Scene must run in Edit Mode, not Play Mode.");
                return;
            }

            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(VideoPath);
            if (clip == null)
            {
                Debug.LogError($"Main menu video not found or not imported yet: {VideoPath}. Let Unity finish importing, then re-run.");
                return;
            }
            Sprite logo = LoadUiSprite(LogoPath);
            if (logo == null)
            {
                Debug.LogError($"Main menu logo not found or not imported yet: {LogoPath}. Let Unity finish importing, then re-run.");
                return;
            }
            Sprite vignette = LoadUiSprite(VignettePath);
            if (vignette == null)
            {
                Debug.LogError($"Vignette texture not found or not imported yet: {VignettePath}. Let Unity finish importing, then re-run.");
                return;
            }
            Sprite logoScrim = LoadUiSprite(LogoScrimPath);
            if (logoScrim == null)
            {
                Debug.LogError($"Logo scrim texture not found or not imported yet: {LogoScrimPath}. Let Unity finish importing, then re-run.");
                return;
            }
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
            {
                Debug.LogError($"Font asset not found: {FontPath}.");
                return;
            }
            var bgm = AssetDatabase.LoadAssetAtPath<AudioClip>(BgmPath);
            if (bgm == null)
            {
                // Soft: the menu still works silent; the theme lands when the clip imports.
                Debug.LogWarning($"Menu BGM not found or not imported yet: {BgmPath}. Building without music - re-run after import.");
            }

            if (System.IO.File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Build Main Menu Scene",
                    "00_MainMenu.unity already exists and will be overwritten (manual edits are lost). Continue?",
                    "Overwrite", "Cancel"))
            {
                return;
            }

            RenderTexture videoRt = EnsureRenderTexture(RenderTexturePath, "MainMenu_VideoRT", (int)clip.width, (int)clip.height);
            RenderTexture videoRtB = EnsureRenderTexture(RenderTexturePathB, "MainMenu_VideoRT_B", (int)clip.width, (int)clip.height);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            (VideoPlayer playerA, VideoPlayer playerB, GameObject videoRoot) =
                BuildCameraAndVideo(clip, videoRt, videoRtB, bgm);
            (RawImage imageA, RawImage imageB) = BuildUi(logo, vignette, logoScrim, font, videoRt, videoRtB);
            WireCrossLooper(videoRoot, playerA, playerB, imageA, imageB);
            EnsureEventSystem();

            EditorSceneManager.SaveScene(scene, ScenePath);
            // AFTER SaveScene on purpose: while the new scene was still unsaved it occupied
            // ScenePath, so a build-settings entry made before saving resolved to a zero scene
            // GUID (2026-07-19 audit finding: startup scene registered as 00000000...).
            SetBuildSettings();
            Debug.Log("AshenVeil main menu scene built (00_MainMenu): crossfade-looping background video, logo header, " +
                      "Start/Settings/Community/Quit stack, settings overlay. Build Settings rewritten " +
                      "(see the Build Settings log line above for the exact scene list).");
        }

        private static Sprite LoadUiSprite(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return null;
            }
            // The project's default import preset auto-slices new textures into Multiple sprites
            // (observed 2026-07-17: the logo arrived as 6 letter-cluster sub-sprites and the menu
            // showed only the first piece). Force ONE full-rect UI sprite regardless of preset.
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.maxTextureSize = 2048;
                // Uncompressed: block compression bands smooth alpha gradients (the vignette).
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static RenderTexture EnsureRenderTexture(string path, string assetName, int width, int height)
        {
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt != null && (rt.width != width || rt.height != height))
            {
                AssetDatabase.DeleteAsset(path);
                rt = null;
            }
            if (rt == null)
            {
                rt = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32) { name = assetName };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }

        private static (VideoPlayer, VideoPlayer, GameObject) BuildCameraAndVideo(
            VideoClip clip, RenderTexture videoRt, RenderTexture videoRtB, AudioClip bgm)
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0; // nothing in the world to draw; the menu is video + overlay UI

            var videoRoot = new GameObject("VideoBackground");
            VideoPlayer playerA = CreateVideoPlayer(videoRoot.transform, "VideoPlayer_A", clip, videoRt);
            VideoPlayer playerB = CreateVideoPlayer(videoRoot.transform, "VideoPlayer_B", clip, videoRtB);

            // Dedicated menu theme, looping on its own clock - deliberately independent of the
            // video pair's crossfade cycle (owner request 2026-07-19). AudioListener.volume
            // (settings master volume) covers it like every other source.
            if (bgm != null)
            {
                var bgmGo = new GameObject("MenuBgm", typeof(AudioSource));
                var bgmSource = bgmGo.GetComponent<AudioSource>();
                bgmSource.clip = bgm;
                bgmSource.loop = true;
                bgmSource.playOnAwake = true;
                bgmSource.spatialBlend = 0f; // flat 2D music
            }

            return (playerA, playerB, videoRoot);
        }

        private static VideoPlayer CreateVideoPlayer(Transform parent, string name, VideoClip clip,
            RenderTexture target)
        {
            var go = new GameObject(name, typeof(VideoPlayer));
            go.transform.SetParent(parent, false);
            VideoPlayer player = go.GetComponent<VideoPlayer>();

            player.clip = clip;
            // MainMenuVideoCrossLooper starts, alternates and retires the pair; a self-looping
            // or auto-playing player would fight the crossfade handoff.
            player.playOnAwake = false;
            player.isLooping = false;
            player.waitForFirstFrame = true;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = target;
            // The clip's embedded audio stays muted: the dedicated MenuBgm source is the menu's
            // music, and double audio would also cut at every crossfade handoff.
            player.audioOutputMode = VideoAudioOutputMode.None;
            return player;
        }

        private static void WireCrossLooper(GameObject videoRoot, VideoPlayer playerA, VideoPlayer playerB,
            RawImage imageA, RawImage imageB)
        {
            var looper = videoRoot.AddComponent<MainMenuVideoCrossLooper>();
            var so = new SerializedObject(looper);
            so.FindProperty("playerA").objectReferenceValue = playerA;
            so.FindProperty("playerB").objectReferenceValue = playerB;
            so.FindProperty("imageA").objectReferenceValue = imageA;
            so.FindProperty("imageB").objectReferenceValue = imageB;
            // audioA/audioB stay null: video audio is muted and the looper's audio crossfade
            // code is null-safe - the BGM loops independently on the MenuBgm source.
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static (RawImage, RawImage) BuildUi(Sprite logo, Sprite vignette, Sprite logoScrim, TMP_FontAsset font,
            RenderTexture videoRt, RenderTexture videoRtB)
        {
            var canvasGo = new GameObject("MainMenu_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            (RawImage imageA, RawImage imageB) = BuildVideoImages(canvasGo.transform, videoRt, videoRtB);
            BuildVignette(canvasGo.transform, vignette);
            BuildLogoScrim(canvasGo.transform, logoScrim);
            BuildLogo(canvasGo.transform, logo);

            (Button startBtn, TMP_Text startLbl) = CreateMenuButton(canvasGo.transform, "Btn_Start", 3, font);
            (Button settingsBtn, TMP_Text settingsLbl) = CreateMenuButton(canvasGo.transform, "Btn_Settings", 2, font);
            (Button communityBtn, TMP_Text communityLbl) = CreateMenuButton(canvasGo.transform, "Btn_Community", 1, font);
            (Button quitBtn, TMP_Text quitLbl) = CreateMenuButton(canvasGo.transform, "Btn_Quit", 0, font);

            GameObject settingsPanel = BuildSettingsPanel(canvasGo.transform, font);

            var menuUi = canvasGo.AddComponent<MainMenuUI>();
            var so = new SerializedObject(menuUi);
            so.FindProperty("startSceneName").stringValue = StartSceneName;
            so.FindProperty("communityUrl").stringValue = CommunityUrl;
            so.FindProperty("startButton").objectReferenceValue = startBtn;
            so.FindProperty("startLabel").objectReferenceValue = startLbl;
            so.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("settingsLabel").objectReferenceValue = settingsLbl;
            so.FindProperty("communityButton").objectReferenceValue = communityBtn;
            so.FindProperty("communityLabel").objectReferenceValue = communityLbl;
            so.FindProperty("quitButton").objectReferenceValue = quitBtn;
            so.FindProperty("quitLabel").objectReferenceValue = quitLbl;
            so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            so.ApplyModifiedPropertiesWithoutUndo();

            settingsPanel.SetActive(false);
            return (imageA, imageB);
        }

        private static (RawImage, RawImage) BuildVideoImages(Transform canvas, RenderTexture rtA, RenderTexture rtB)
        {
            // Dedicated bottom layer so the crossfader can reorder its two images freely
            // without ever climbing above the vignette/logo/buttons.
            var layerGo = new GameObject("VideoLayer", typeof(RectTransform));
            layerGo.transform.SetParent(canvas, false);
            var layerRect = (RectTransform)layerGo.transform;
            layerRect.anchorMin = Vector2.zero;
            layerRect.anchorMax = Vector2.one;
            layerRect.offsetMin = Vector2.zero;
            layerRect.offsetMax = Vector2.zero;

            RawImage imageA = CreateVideoImage(layerRect, rtA, "Video_A", 1f);
            RawImage imageB = CreateVideoImage(layerRect, rtB, "Video_B", 0f);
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

            // Pull back below full cover; the vignette hides the revealed border.
            go.transform.localScale = new Vector3(VideoZoom, VideoZoom, 1f);
            return raw;
        }

        /// <summary>
        /// Fullscreen radial dark fade over the video: blends the zoom-out border into black
        /// (no hard margin line) and darkens the top so the logo stays readable over the video.
        /// </summary>
        private static void BuildVignette(Transform canvas, Sprite vignette)
        {
            var go = new GameObject("Vignette", typeof(Image));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.GetComponent<Image>();
            image.sprite = vignette;
            image.raycastTarget = false;
        }

        /// <summary>
        /// Soft radial shadow patch behind the logo (owner pick 2026-07-17, "invisible
        /// signboard"): keeps the logo readable over ANY background video without moving it
        /// or adding plaque art. Centered on the logo's center, ~1.6x its footprint so the
        /// fade finishes well clear of the lettering.
        /// </summary>
        private static void BuildLogoScrim(Transform canvas, Sprite logoScrim)
        {
            var go = new GameObject("LogoScrim", typeof(Image));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f); // top center, like the logo
            rect.pivot = new Vector2(0.5f, 0.5f);
            // Logo: top margin 80, height 267 => logo center sits 213.5 below the top edge.
            rect.anchoredPosition = new Vector2(0f, -213f);
            rect.sizeDelta = new Vector2(960f, 430f);

            var image = go.GetComponent<Image>();
            image.sprite = logoScrim;
            image.raycastTarget = false;
        }

        private static void BuildLogo(Transform canvas, Sprite logo)
        {
            var go = new GameObject("Logo", typeof(Image));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f); // top center
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -80f); // top margin so it does not touch the edge
            // Keep the source 1881x836 aspect (~2.25) so the carved lettering is not squashed.
            // 600 wide per the owner's red-box mock (2026-07-17); was 800 and read too large.
            rect.sizeDelta = new Vector2(600f, 267f);

            var image = go.GetComponent<Image>();
            image.sprite = logo;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        /// <summary>slotFromBottom 0 = lowest button (Quit); 3 = highest (Start).</summary>
        private static (Button, TMP_Text) CreateMenuButton(Transform canvas, string name, int slotFromBottom, TMP_FontAsset font)
        {
            float y = MenuBottomMargin + slotFromBottom * (MenuButtonSize.y + MenuButtonSpacing);
            var rect = CreateRect(canvas, name, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-MenuRightMargin, y), MenuButtonSize, new Vector2(1f, 0f));
            return FinishButton(rect, font, 30f);
        }

        private static (Button, TMP_Text) FinishButton(RectTransform rect, TMP_FontAsset font, float fontSize)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = ButtonBackColor;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            // Shared flat state block + ember focus ring second-signal (design system 2026-08-08).
            button.colors = AshenVeil.UI.UiTheme.FlatButtonColors();

            var focusRing = rect.gameObject.AddComponent<Outline>();
            focusRing.effectColor = AshenVeil.UI.UiTheme.FocusRing;
            focusRing.effectDistance = new Vector2(
                AshenVeil.UI.UiTheme.FocusOutlineSize, -AshenVeil.UI.UiTheme.FocusOutlineSize);
            focusRing.useGraphicAlpha = false;
            focusRing.enabled = false;
            rect.gameObject.AddComponent<AshenVeil.UI.UiButtonFocusOutline>();

            TMP_Text label = CreateText(rect, "Label", Vector2.zero, rect.sizeDelta, font,
                fontSize, TextAlignmentOptions.Center, LabelColor);
            var labelRect = (RectTransform)label.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return (button, label);
        }

        /// <summary>Internal: PauseMenuBuilder builds the identical settings overlay in game scenes.</summary>
        internal static GameObject BuildSettingsPanel(Transform canvas, TMP_FontAsset font)
        {
            // Full-screen dim that also blocks clicks on the menu behind it.
            var panelRect = CreateRect(canvas, "SettingsPanel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            var dim = panelRect.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.6f);

            var windowRect = CreateRect(panelRect, "Window", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(720f, 560f));
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            var back = windowRect.gameObject.AddComponent<Image>();
            back.color = new Color(0.09f, 0.08f, 0.08f, 0.97f);

            TMP_Text title = CreateText(windowRect, "Title", new Vector2(360f, -52f), new Vector2(600f, 50f),
                font, 38f, TextAlignmentOptions.Center, LabelColor);
            var titleRect = (RectTransform)title.transform;
            titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.anchoredPosition = new Vector2(360f, -52f); // re-assert: pivot changed after placement

            TMP_Text volumeLabel = CreateRowLabel(windowRect, "VolumeLabel", -140f, font);
            Slider volumeSlider = CreateSlider(windowRect, "VolumeSlider", -140f);
            TMP_Text volumeValue = CreateRowValue(windowRect, "VolumeValue", -140f, font);

            TMP_Text scaleLabel = CreateRowLabel(windowRect, "UiScaleLabel", -215f, font);
            Slider scaleSlider = CreateSlider(windowRect, "UiScaleSlider", -215f);
            TMP_Text scaleValue = CreateRowValue(windowRect, "UiScaleValue", -215f, font);

            TMP_Text languageLabel = CreateRowLabel(windowRect, "LanguageLabel", -290f, font);

            string[] codes = { "en", "ko", "ja", "zh-Hans", "zh-Hant" };
            string[] keys =
            {
                "ui.settings.lang_en", "ui.settings.lang_ko", "ui.settings.lang_ja",
                "ui.settings.lang_zh_hans", "ui.settings.lang_zh_hant",
            };
            // Demo scope: only en/ko are translated (Docs/10); ja/zh stay visible but grayed out.
            bool[] selectable = { true, true, false, false, false };
            var langButtons = new Button[5];
            var langLabels = new TMP_Text[5];
            for (int i = 0; i < 5; i++)
            {
                var btnRect = CreateRect(windowRect, "Btn_Lang_" + codes[i], new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(38f + i * 130f, -360f), new Vector2(124f, 48f));
                (langButtons[i], langLabels[i]) = FinishButton(btnRect, font, 20f);
                langButtons[i].interactable = selectable[i];
                // Long labels ("Chinese (Traditional)") shrink to fit the 124px button.
                langLabels[i].enableAutoSizing = true;
                langLabels[i].fontSizeMin = 11f;
                langLabels[i].fontSizeMax = 20f;
            }

            var closeRect = CreateRect(windowRect, "Btn_Close", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 42f), new Vector2(220f, 54f), new Vector2(0.5f, 0f));
            (Button closeButton, TMP_Text closeLabel) = FinishButton(closeRect, font, 26f);

            var panelUi = panelRect.gameObject.AddComponent<SettingsPanelUI>();
            var so = new SerializedObject(panelUi);
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("volumeLabel").objectReferenceValue = volumeLabel;
            so.FindProperty("volumeSlider").objectReferenceValue = volumeSlider;
            so.FindProperty("volumeValueText").objectReferenceValue = volumeValue;
            so.FindProperty("uiScaleLabel").objectReferenceValue = scaleLabel;
            so.FindProperty("uiScaleSlider").objectReferenceValue = scaleSlider;
            so.FindProperty("uiScaleValueText").objectReferenceValue = scaleValue;
            so.FindProperty("languageLabel").objectReferenceValue = languageLabel;
            so.FindProperty("closeButton").objectReferenceValue = closeButton;
            so.FindProperty("closeLabel").objectReferenceValue = closeLabel;
            SerializedProperty array = so.FindProperty("languageButtons");
            array.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("localeCode").stringValue = codes[i];
                element.FindPropertyRelative("labelKey").stringValue = keys[i];
                element.FindPropertyRelative("button").objectReferenceValue = langButtons[i];
                element.FindPropertyRelative("label").objectReferenceValue = langLabels[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            return panelRect.gameObject;
        }

        private static TMP_Text CreateRowLabel(RectTransform window, string name, float y, TMP_FontAsset font)
        {
            return CreateText(window, name, new Vector2(46f, y), new Vector2(230f, 40f), font, 26f,
                TextAlignmentOptions.MidlineLeft, LabelColor);
        }

        private static TMP_Text CreateRowValue(RectTransform window, string name, float y, TMP_FontAsset font)
        {
            return CreateText(window, name, new Vector2(596f, y), new Vector2(90f, 40f), font, 24f,
                TextAlignmentOptions.MidlineLeft, LabelColor);
        }

        private static Slider CreateSlider(RectTransform window, string name, float y)
        {
            var root = CreateRect(window, name, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(292f, y), new Vector2(280f, 24f));
            var slider = root.gameObject.AddComponent<Slider>();

            var backRect = CreateRect(root, "Background", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            backRect.offsetMin = new Vector2(0f, 8f);
            backRect.offsetMax = new Vector2(0f, -8f);
            var backImage = backRect.gameObject.AddComponent<Image>();
            backImage.color = new Color(0.25f, 0.23f, 0.22f, 0.9f);

            var fillArea = CreateRect(root, "Fill Area", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fillArea.offsetMin = new Vector2(6f, 8f);
            fillArea.offsetMax = new Vector2(-6f, -8f);
            var fillRect = CreateRect(fillArea, "Fill", Vector2.zero, new Vector2(0f, 1f), Vector2.zero,
                new Vector2(12f, 0f), new Vector2(0.5f, 0.5f));
            var fillImage = fillRect.gameObject.AddComponent<Image>();
            fillImage.color = new Color(0.85f, 0.55f, 0.25f, 1f);

            var handleArea = CreateRect(root, "Handle Slide Area", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            handleArea.offsetMin = new Vector2(10f, 0f);
            handleArea.offsetMax = new Vector2(-10f, 0f);
            var handleRect = CreateRect(handleArea, "Handle", Vector2.zero, new Vector2(0f, 1f), Vector2.zero,
                new Vector2(20f, 0f), new Vector2(0.5f, 0.5f));
            var handleImage = handleRect.gameObject.AddComponent<Image>();
            handleImage.color = new Color(0.92f, 0.88f, 0.82f, 1f);

            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private static TMP_Text CreateText(Transform parent, string name, Vector2 anchoredPos, Vector2 size,
            TMP_FontAsset font, float fontSize, TextAlignmentOptions alignment, Color color)
        {
            var rect = CreateRect(parent, name, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPos, size);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform CreateRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            // Pivot before position: the anchoredPosition value is pivot-relative.
            rect.pivot = pivot ?? new Vector2(0f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            return rect;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void SetBuildSettings()
        {
            // Shared canonical list (LoadingSetupBuilder): [0] 00_MainMenu, [1] 01_Town,
            // [2] 02_Dungeon01_RuinedOutskirts, [3] 99_Loading. GUID-based entries, missing
            // scenes skipped - so rebuilding the menu never drops 99_Loading and never writes
            // a zero-GUID entry (2026-07-19 audit finding).
            LoadingSetupBuilder.ApplyBuildSettings();
        }
    }
}
