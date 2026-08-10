using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Applies the AshenVeil Unified UI Design System (Claude Design R1, owner request
    /// 2026-08-08) to every EXISTING scene and UI prefab IN PLACE. Menu: AshenVeil > Setup >
    /// Apply UI Theme To All Scenes.
    /// Deliberately a restyle pass, not a rebuild: no GameObject is created or destroyed except
    /// the additive Outline/UiButtonFocusOutline components, so hand-placed pieces
    /// (UiWindowDrag), LoadingOverlay wiring, ContinueSavedButton and every serialized reference
    /// survive untouched. Idempotent - re-running re-asserts the same colors/fonts/state blocks.
    /// What it does per scene:
    ///   - Buttons: variant classification by name (Primary/Secondary/Destructive/Ghost), frame
    ///     as the state graphic at hover brightness + shared ColorBlock, fill/label per variant,
    ///     ember focus Outline + UiButtonFocusOutline (design: focus is never tint alone).
    ///   - Windows/frames: oxidized frame line + raised panel fill; flat windows gain a 1px
    ///     Outline border; dividers turn divider-gold; backdrop dims normalized to the base hue.
    ///   - Typography: Cinzel for titles and button labels (serif KR fallback baked by Build UI
    ///     Fonts), Noto Sans KR for everything else; ash/muted text tiers.
    ///   - HUD: HP/boss fills blood red, XP/loading fills ember gold, wells + soft frames.
    /// Prefabs: ItemSlot (well fill + rarity border outline), SkillNodeButton (deep panel +
    /// state border), LoadingScreen (well track + ember fill).
    /// Editor-safety mirrors WaypointSetupBuilder: no dialogs, never switches the active scene
    /// (in-place edit when open, additive open/save/close otherwise).
    /// </summary>
    public static class UiThemeApplier
    {
        private static readonly string[] ScenePaths =
        {
            "Assets/_Project/Scenes/00_MainMenu.unity",
            "Assets/_Project/Scenes/00_CharacterRoster.unity",
            "Assets/_Project/Scenes/00_CharacterCreate.unity",
            "Assets/_Project/Scenes/01_Town.unity",
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity",
            "Assets/_Project/Scenes/99_Loading.unity",
        };

        private const string ItemSlotPrefabPath = "Assets/_Project/Prefabs/UI/ItemSlot.prefab";
        private const string NodeButtonPrefabPath = "Assets/_Project/Prefabs/UI/SkillNodeButton.prefab";
        private const string LoadingPrefabPath = "Assets/_Project/Prefabs/UI/LoadingScreen.prefab";

        // Variant classification by baked GameObject name. Anything unlisted is Secondary - the
        // safe neutral. Skill node buttons never appear here (they are prefab instances spawned
        // at runtime and style themselves through SkillTreeUI).
        private static readonly HashSet<string> PrimaryButtons = new HashSet<string>
        {
            "HealButton", "PlayButton", "CreateButton", "ImportConfirmButton", "WishlistButton",
            "Btn_Start", "ContinueButton", "ContinueSavedButton", "BerserkerButton", "ArcanistButton",
        };

        private static readonly HashSet<string> DestructiveButtons = new HashSet<string>
        {
            "ResetButton", "QuitButton", "MainMenuButton", "DeleteButton", "DeleteConfirmButton", "Btn_Quit",
        };

        private static readonly HashSet<string> GhostButtons = new HashSet<string>
        {
            "PreviousButton", "NextButton",
        };

        // Resting border tones for the always-on border of FLAT buttons (framed buttons rest via
        // the ColorBlock darkening their frame instead).
        private static readonly Color PrimaryBorderResting = new Color32(0x8A, 0x6A, 0x3A, 0xFF);
        private static readonly Color DestructiveBorderResting = new Color32(0x5E, 0x32, 0x2E, 0xFF);

        [MenuItem("AshenVeil/Setup/Apply UI Theme To All Scenes")]
        public static void ApplyThemeEverywhere()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Apply UI Theme must run in Edit Mode, not Play Mode.");
                return;
            }

            ApplyToItemSlotPrefab();
            ApplyToNodeButtonPrefab();
            ApplyToLoadingPrefab();

            foreach (string path in ScenePaths)
            {
                ApplySceneAtPath(path);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("UI theme applied: 3 UI prefabs + 6 scenes restyled to the unified design system "
                + "(buttons/windows/typography/HUD). Structure, wiring and behavior untouched.");
        }

        // ---- prefabs ----

        private static void ApplyToItemSlotPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(ItemSlotPrefabPath);
            if (root == null)
            {
                Debug.LogError($"ItemSlot prefab missing at {ItemSlotPrefabPath}; run Build Gameplay HUD first.");
                return;
            }
            try
            {
                var background = root.GetComponent<Image>();
                if (background != null)
                {
                    background.color = UiTheme.WellFill;
                }
                Outline border = EnsureOutline(root, UiTheme.FrameLineSoft, new Vector2(1f, -1f), enabled: true);

                var label = root.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    label.color = UiTheme.TextDisabled;
                }

                var slotUi = root.GetComponent<ItemSlotUI>();
                if (slotUi != null)
                {
                    var so = new SerializedObject(slotUi);
                    so.FindProperty("emptyColor").colorValue = UiTheme.WellFill;
                    SerializedProperty outlineProp = so.FindProperty("rarityOutline");
                    if (outlineProp != null)
                    {
                        outlineProp.objectReferenceValue = border;
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }

                PrefabUtility.SaveAsPrefabAsset(root, ItemSlotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ApplyToNodeButtonPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(NodeButtonPrefabPath);
            if (root == null)
            {
                Debug.LogError($"SkillNodeButton prefab missing at {NodeButtonPrefabPath}; run Build Progression UI first.");
                return;
            }
            try
            {
                var image = root.GetComponent<Image>();
                if (image != null)
                {
                    image.color = UiTheme.PanelDeep;
                }
                EnsureOutline(root, UiTheme.FrameLine, new Vector2(1f, -1f), enabled: true);

                var button = root.GetComponent<Button>();
                if (button != null)
                {
                    button.colors = UiTheme.NodeButtonColors();
                }

                var label = root.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    label.color = UiTheme.TextPrimary;
                }

                PrefabUtility.SaveAsPrefabAsset(root, NodeButtonPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ApplyToLoadingPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(LoadingPrefabPath);
            if (root == null)
            {
                // The loading screen is optional here - the prefab exists only after Build Loading Screen.
                Debug.LogWarning($"LoadingScreen prefab missing at {LoadingPrefabPath}; skipped.");
                return;
            }
            try
            {
                Transform bar = root.transform.Find("ProgressBar");
                if (bar != null)
                {
                    var frame = bar.GetComponent<Image>();
                    if (frame != null)
                    {
                        frame.color = new Color(UiTheme.BgBase.r, UiTheme.BgBase.g, UiTheme.BgBase.b, 0.95f);
                    }
                    Transform track = bar.Find("Track");
                    var trackImage = track != null ? track.GetComponent<Image>() : null;
                    if (trackImage != null)
                    {
                        trackImage.color = UiTheme.WellFill;
                    }
                    Transform fill = bar.Find("Fill");
                    var fillImage = fill != null ? fill.GetComponent<Image>() : null;
                    if (fillImage != null)
                    {
                        fillImage.color = UiTheme.EmberGold;
                    }
                }
                PrefabUtility.SaveAsPrefabAsset(root, LoadingPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ---- scenes ----

        private static void ApplySceneAtPath(string scenePath)
        {
            Scene scene = SceneManager.GetSceneByPath(scenePath);
            bool openedHere = false;
            if (!scene.IsValid() || !scene.isLoaded)
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                openedHere = true;
            }
            try
            {
                ApplyToScene(scene);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"UI theme applied: {scenePath}");
            }
            finally
            {
                if (openedHere)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        private static void ApplyToScene(Scene scene)
        {
            var titleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSetupBuilder.CinzelRegularAssetPath);
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSetupBuilder.SansKrAssetPath);
            if (titleFont == null)
            {
                Debug.LogWarning("Cinzel SDF not found - run AshenVeil > Setup > Build UI Fonts first; fonts left unchanged this pass.");
            }

            foreach (GameObject rootGo in scene.GetRootGameObjects())
            {
                // Buttons first: their labels get the title font + variant color, and the text
                // pass below skips anything living under a Button.
                foreach (Button button in rootGo.GetComponentsInChildren<Button>(true))
                {
                    ApplyToButton(button, titleFont);
                }

                foreach (Image image in rootGo.GetComponentsInChildren<Image>(true))
                {
                    ApplyToImage(image);
                }

                foreach (Slider slider in rootGo.GetComponentsInChildren<Slider>(true))
                {
                    ApplyToSlider(slider);
                }

                foreach (TMP_Text text in rootGo.GetComponentsInChildren<TMP_Text>(true))
                {
                    ApplyToText(text, titleFont, bodyFont);
                }
            }
        }

        // ---- buttons ----

        private static UiTheme.ButtonVariant ClassifyButton(string name)
        {
            if (PrimaryButtons.Contains(name))
            {
                return UiTheme.ButtonVariant.Primary;
            }
            if (DestructiveButtons.Contains(name))
            {
                return UiTheme.ButtonVariant.Destructive;
            }
            if (GhostButtons.Contains(name))
            {
                return UiTheme.ButtonVariant.Ghost;
            }
            return UiTheme.ButtonVariant.Secondary;
        }

        private static void ApplyToButton(Button button, TMP_FontAsset titleFont)
        {
            UiTheme.ButtonVariant variant = ClassifyButton(button.gameObject.name);
            var frame = button.GetComponent<Image>();
            Transform fillTransform = button.transform.Find("Fill");
            var fill = fillTransform != null ? fillTransform.GetComponent<Image>() : null;

            // Multi-text buttons (the roster's character slots) style themselves at runtime
            // (CharacterRosterUI selection frames); they only receive the focus second-signal.
            TMP_Text[] labels = button.GetComponentsInChildren<TMP_Text>(true);
            if (labels.Length > 1)
            {
                WireFocusRing(button);
                return;
            }

            if (frame != null && fill != null)
            {
                // Framed button (CreateFramedButton structure): the FRAME becomes the state
                // graphic, authored at hover brightness; the shared block darkens it at rest.
                if (variant == UiTheme.ButtonVariant.Ghost)
                {
                    frame.color = UiTheme.FrameLine;
                    fill.color = Color.clear;
                    button.targetGraphic = frame;
                    button.colors = UiTheme.GhostButtonColors();
                }
                else
                {
                    frame.color = UiTheme.FrameOf(variant);
                    fill.color = UiTheme.FillOf(variant);
                    button.targetGraphic = frame;
                    button.colors = UiTheme.FrameButtonColors();
                }
            }
            else if (frame != null)
            {
                // Flat single-image button (main menu stack, language rows, roster slots):
                // authored at hover brightness, resting via the flat block, plus an always-on
                // 1px border outline in the variant's resting border tone.
                Color baseFill = Brighten(UiTheme.FillOf(variant), 1.25f);
                if (variant == UiTheme.ButtonVariant.Ghost)
                {
                    frame.color = UiTheme.GhostHoverFill;
                    button.colors = UiTheme.GhostButtonColors();
                }
                else
                {
                    frame.color = new Color(baseFill.r, baseFill.g, baseFill.b, 1f);
                    button.colors = UiTheme.FlatButtonColors();
                }
                button.targetGraphic = frame;
                EnsureOutline(button.gameObject, RestingBorderOf(variant), new Vector2(1f, -1f), enabled: true);
            }

            WireFocusRing(button);

            // Button label: title font + variant label color.
            if (labels.Length == 1)
            {
                if (titleFont != null)
                {
                    labels[0].font = titleFont;
                }
                labels[0].color = UiTheme.LabelOf(variant);
            }
        }

        /// <summary>
        /// Focus second-signal: ember ring Outline + relay component (design: focus is never
        /// color tint alone). The ring is a SEPARATE Outline wired explicitly so a flat button's
        /// always-on border outline is never mistaken for it.
        /// </summary>
        private static void WireFocusRing(Button button)
        {
            Outline focusRing = FindOrAddFocusRing(button.gameObject);
            var relay = button.GetComponent<UiButtonFocusOutline>();
            if (relay == null)
            {
                relay = button.gameObject.AddComponent<UiButtonFocusOutline>();
            }
            var so = new SerializedObject(relay);
            SerializedProperty ringProp = so.FindProperty("focusOutline");
            if (ringProp != null && ringProp.objectReferenceValue != focusRing)
            {
                ringProp.objectReferenceValue = focusRing;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static Color RestingBorderOf(UiTheme.ButtonVariant variant)
        {
            switch (variant)
            {
                case UiTheme.ButtonVariant.Primary: return PrimaryBorderResting;
                case UiTheme.ButtonVariant.Destructive: return DestructiveBorderResting;
                default: return UiTheme.FrameLine;
            }
        }

        /// <summary>
        /// The dedicated ember focus ring outline (2px). Tagged by its exact effect distance so
        /// re-runs find it again next to a flat button's 1px border outline.
        /// </summary>
        private static Outline FindOrAddFocusRing(GameObject go)
        {
            var ringDistance = new Vector2(UiTheme.FocusOutlineSize, -UiTheme.FocusOutlineSize);
            foreach (Outline outline in go.GetComponents<Outline>())
            {
                if (outline.effectDistance == ringDistance)
                {
                    outline.effectColor = UiTheme.FocusRing;
                    outline.enabled = false;
                    return outline;
                }
            }
            var ring = go.AddComponent<Outline>();
            ring.effectColor = UiTheme.FocusRing;
            ring.effectDistance = ringDistance;
            ring.useGraphicAlpha = false;
            ring.enabled = false;
            return ring;
        }

        // ---- images (frames, fills, dims, HUD) ----

        private static void ApplyToImage(Image image)
        {
            // Never touch button graphics again (handled above), video RawImages are not Images,
            // and sprite-carrying images (icons, logo, vignette, portraits) keep their art.
            if (image.GetComponent<Button>() != null || image.transform.parent == null)
            {
                return;
            }
            var parentButton = image.GetComponentInParent<Button>();
            if (parentButton != null && parentButton.transform != image.transform)
            {
                return; // fills/labels inside buttons were styled with their button
            }
            if (image.sprite != null && image.GetComponent<Slider>() == null)
            {
                bool isSliderPart = image.GetComponentInParent<Slider>() != null;
                if (!isSliderPart)
                {
                    return;
                }
            }

            string name = image.gameObject.name;
            string parentName = image.transform.parent != null ? image.transform.parent.name : string.Empty;

            switch (name)
            {
                // The inventory window owns its forge-variant chrome (InventoryWindowBuilder,
                // owner-approved 2026-08-09) - a theme re-run must not repaint it.
                case "Window" when image.GetComponentInParent<InventoryPanelUI>(true) != null:
                    return;

                // Framed window/box outer frames (child "Fill" carries the fill).
                case "Window" when image.transform.Find("Fill") != null:
                case "PortraitFrame" when image.transform.Find("Fill") != null:
                    image.color = UiTheme.FrameLine;
                    return;

                case "Fill" when parentName == "Window" || parentName == "PortraitFrame":
                    image.color = new Color(UiTheme.Panel1.r, UiTheme.Panel1.g, UiTheme.Panel1.b, UiTheme.WindowFillAlpha);
                    return;

                // Flat windows get the raised panel fill + a 1px border outline.
                case "Window":
                case "TreeWindow":
                    image.color = new Color(UiTheme.Panel1.r, UiTheme.Panel1.g, UiTheme.Panel1.b, UiTheme.WindowFillAlpha);
                    EnsureOutline(image.gameObject, UiTheme.FrameLine, new Vector2(1f, -1f), enabled: true);
                    return;

                case "Divider":
                    image.color = UiTheme.DividerGold;
                    return;

                // Backdrop dims: keep each screen's alpha decision, normalize the hue to the
                // design's deep base; the pause dim rises to the design's 70%.
                case "Panel" when IsDimBackdrop(image):
                    float alpha = parentName == "PauseMenuPanel" ? UiTheme.PauseDimAlpha : image.color.a;
                    image.color = new Color(0.047f, 0.043f, 0.051f, alpha);
                    return;

                // Item tooltip card.
                case "Content" when parentName == "ItemTooltip":
                    image.color = new Color(UiTheme.PanelDeep.r, UiTheme.PanelDeep.g, UiTheme.PanelDeep.b, 0.97f);
                    EnsureOutline(image.gameObject, UiTheme.TooltipFrame, new Vector2(1f, -1f), enabled: true);
                    return;
            }
        }

        /// <summary>A "Panel" image counts as a dim backdrop when it is a screen-wide dark wash.</summary>
        private static bool IsDimBackdrop(Image image)
        {
            Color c = image.color;
            return c.r < 0.1f && c.g < 0.1f && c.b < 0.12f && c.a >= 0.4f;
        }

        // ---- sliders ----

        private static void ApplyToSlider(Slider slider)
        {
            var fillImage = slider.fillRect != null ? slider.fillRect.GetComponent<Image>() : null;
            var handleImage = slider.handleRect != null ? slider.handleRect.GetComponent<Image>() : null;

            // Display bars (HP/XP/boss/potion) are non-interactable; interactive sliders are the
            // settings controls.
            if (slider.interactable)
            {
                if (fillImage != null)
                {
                    fillImage.color = UiTheme.EmberGold;
                }
                if (handleImage != null)
                {
                    handleImage.color = UiTheme.TextPrimary;
                }
                StyleSliderTrack(slider, UiTheme.WellFill);
                return;
            }

            string name = slider.gameObject.name;
            if (fillImage != null)
            {
                switch (name)
                {
                    case "XpBar":
                        fillImage.color = UiTheme.EmberGold;
                        break;
                    case "HealthBar":
                    case "Bar": // boss bar slider child
                    case "RechargeBar":
                        fillImage.color = UiTheme.BloodRed;
                        break;
                }
            }
            StyleSliderTrack(slider, UiTheme.WellFill);
        }

        private static void StyleSliderTrack(Slider slider, Color trackColor)
        {
            Transform background = slider.transform.Find("Background");
            if (background == null)
            {
                background = slider.transform.Find("Track");
            }
            var image = background != null ? background.GetComponent<Image>() : null;
            if (image != null)
            {
                image.color = trackColor;
                EnsureOutline(image.gameObject, UiTheme.FrameLineSoft, new Vector2(1f, -1f), enabled: true);
            }
        }

        // ---- text ----

        private static void ApplyToText(TMP_Text text, TMP_FontAsset titleFont, TMP_FontAsset bodyFont)
        {
            // Button labels were fully styled with their button.
            if (text.GetComponentInParent<Button>() != null)
            {
                return;
            }

            string name = text.gameObject.name;
            bool isTitle = name == "TitleText" || name == "Title";

            if (isTitle)
            {
                if (titleFont != null)
                {
                    text.font = titleFont;
                }
                // The death overlay keeps its blood identity; every other window title reads ash.
                bool deathTitle = text.transform.parent != null
                    && text.GetComponentInParent<DeathOverlayUI>() != null;
                text.color = deathTitle ? UiTheme.BloodRed : UiTheme.TextPrimary;
                return;
            }

            if (bodyFont != null)
            {
                text.font = bodyFont;
            }

            // Targeted color roles; anything unlisted keeps its current color so runtime-driven
            // texts (skill bar rich text, points counters, status lines) stay authoritative.
            switch (name)
            {
                case "SkillPointsText":
                case "PointsText":
                    text.color = UiTheme.EmberGold;
                    break;
                case "BodyText":
                case "ControlsText":
                case "CountdownText":
                    text.color = UiTheme.TextPrimary;
                    break;
            }
        }

        // ---- shared ----

        private static Color Brighten(Color color, float factor)
        {
            return new Color(
                Mathf.Clamp01(color.r * factor),
                Mathf.Clamp01(color.g * factor),
                Mathf.Clamp01(color.b * factor),
                color.a);
        }

        /// <summary>
        /// Ensures exactly one non-focus Outline with the wanted distance exists and is styled.
        /// The focus ring (2px distance) is deliberately excluded from the match.
        /// </summary>
        private static Outline EnsureOutline(GameObject go, Color color, Vector2 distance, bool enabled)
        {
            var ringDistance = new Vector2(UiTheme.FocusOutlineSize, -UiTheme.FocusOutlineSize);
            foreach (Outline outline in go.GetComponents<Outline>())
            {
                if (outline.effectDistance == ringDistance)
                {
                    continue; // that's the focus ring
                }
                outline.effectColor = color;
                outline.effectDistance = distance;
                outline.useGraphicAlpha = false;
                outline.enabled = enabled;
                return outline;
            }
            var created = go.AddComponent<Outline>();
            created.effectColor = color;
            created.effectDistance = distance;
            created.useGraphicAlpha = false;
            created.enabled = enabled;
            return created;
        }
    }
}
