using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.Skills;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Creates an isolated copy of the production dungeon scene and applies the first art-HUD
    /// integration pass. The production scene and Build Settings are deliberately untouched.
    /// Re-running rebuilds only ASHENVEIL_HUD_Rework inside the candidate scene.
    /// </summary>
    public static class DungeonHudCandidateBuilder
    {
        private const string SourceScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string CandidateScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts_HUDCandidate.unity";

        private const string HudRootName = "ASHENVEIL_HUD_Rework";
        private const string HudCanvasName = "HUD_Canvas";

        private const string ArtFolder = "Assets/_Project/Art/UI/HUDRework/Incoming";
        private const string PlinthPath = ArtFolder + "/UI_HUD_Plinth_NoPotion_01.png";
        private const string OrbFramePath = ArtFolder + "/UI_HealthOrb_Frame_01.png";
        private const string OrbBackPath = ArtFolder + "/UI_HealthOrb_Back_01.png";
        private const string OrbLiquidPath = ArtFolder + "/UI_HealthOrb_Liquid_01.png";
        private const string OrbGlassPath = ArtFolder + "/UI_OrbGlass_Neutral_01.png";
        private const string PotionBackPath = ArtFolder + "/UI_PotionGauge_Back_01.png";
        private const string PotionMaskPath = ArtFolder + "/UI_PotionGauge_Mask_01.png";
        private const string PotionLiquidPath = ArtFolder + "/UI_PotionGauge_Liquid_01.png";
        private const string PotionGlassPath = ArtFolder + "/UI_PotionGauge_Glass_01.png";
        private const string PotionFramePath = ArtFolder + "/UI_PotionGauge_Frame_01.png";
        private const string XpCenterCapPath = ArtFolder + "/UI_XpCenterCap_01.png";

        private const string BerserkerIconFolder =
            "Assets/_Project/Art/UI/SkillIcons/Berserker";
        private const string RuinLeapIconPath =
            BerserkerIconFolder + "/UI_SkillIcon_Berserker_RuinLeap_01.png";
        private const string BloodRoarIconPath =
            BerserkerIconFolder + "/UI_SkillIcon_Berserker_BloodRoar_01.png";
        private const string ExecutionSpinIconPath =
            BerserkerIconFolder + "/UI_SkillIcon_Berserker_ExecutionSpin_01.png";

        private const string SkillAssetFolder = "Assets/_Project/ScriptableObjects/Skills";
        private const string RuinLeapSkillPath = SkillAssetFolder + "/Skill_RuinLeap.asset";
        private const string BloodRoarSkillPath = SkillAssetFolder + "/Skill_BloodRoar.asset";
        private const string ExecutionSpinSkillPath = SkillAssetFolder + "/Skill_ExecutionSpin.asset";

        // The plinth's bottom edge is the XP frame's bottom edge. Keep it on y=0 so there is no
        // exposed gameplay strip between the experience rail and the bottom of the screen.
        private static readonly Vector2 PlinthPosition = new Vector2(420f, 0f);
        private static readonly Vector2 PlinthSize = new Vector2(1150f, 203f);
        private static readonly Vector2 OrbPosition = new Vector2(320f, 0f);
        private static readonly Vector2 OrbSize = new Vector2(240f, 240f);
        private static readonly Vector2 OrbInnerPosition = new Vector2(71f, 51f);
        private static readonly Vector2 OrbInnerSize = new Vector2(118f, 118f);
        // All potion layers share the same normalized 1254px canvas and RectTransform. The
        // deliberately non-square display rect compensates for the large horizontal padding in
        // the generated square source while preserving the intended narrow flask silhouette.
        private static readonly Vector2 PotionPosition = new Vector2(1158f, 15f);
        private static readonly Vector2 PotionSize = new Vector2(190f, 145f);
        private static readonly Vector2 PotionFillAreaPosition = new Vector2(72.6f, 19.4f);
        private static readonly Vector2 PotionFillAreaSize = new Vector2(44.8f, 79.6f);
        // The mask opening is y 398..1086 in top-origin source pixels. Map logical 0..1 fill to
        // only that opening so each charge consumes exactly one fifth of the visible liquid.
        private const float PotionLiquidEmptyFill = 168f / 1254f;
        private const float PotionLiquidFullFill = 856f / 1254f;

        [MenuItem("AshenVeil/Setup/Build Dungeon HUD Candidate")]
        public static void BuildDungeonHudCandidate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Dungeon HUD Candidate must run in Edit Mode, not Play Mode.");
                return;
            }

            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScenePath))
            {
                Debug.LogError($"Source dungeon scene is missing: {SourceScenePath}");
                return;
            }

            Sprite plinth = EnsureUiSprite(PlinthPath);
            Sprite frame = EnsureUiSprite(OrbFramePath);
            Sprite back = EnsureUiSprite(OrbBackPath);
            Sprite liquid = EnsureUiSprite(OrbLiquidPath);
            Sprite glass = EnsureUiSprite(OrbGlassPath);
            Sprite potionBackSprite = EnsureUiSprite(PotionBackPath);
            Sprite potionMaskSprite = EnsureUiSprite(PotionMaskPath);
            Sprite potionLiquidSprite = EnsureUiSprite(PotionLiquidPath);
            Sprite potionGlassSprite = EnsureUiSprite(PotionGlassPath);
            Sprite potionFrameSprite = EnsureUiSprite(PotionFramePath);
            Sprite xpCenterCapSprite = EnsureUiSprite(XpCenterCapPath);
            Sprite ruinLeapIcon = EnsureUiSprite(RuinLeapIconPath, 512);
            Sprite bloodRoarIcon = EnsureUiSprite(BloodRoarIconPath, 512);
            Sprite executionSpinIcon = EnsureUiSprite(ExecutionSpinIconPath, 512);
            if (plinth == null || frame == null || back == null || liquid == null || glass == null
                || potionBackSprite == null || potionMaskSprite == null
                || potionLiquidSprite == null || potionGlassSprite == null
                || potionFrameSprite == null || xpCenterCapSprite == null
                || ruinLeapIcon == null || bloodRoarIcon == null || executionSpinIcon == null)
            {
                return;
            }

            if (!AssignSkillIcon(RuinLeapSkillPath, ruinLeapIcon)
                || !AssignSkillIcon(BloodRoarSkillPath, bloodRoarIcon)
                || !AssignSkillIcon(ExecutionSpinSkillPath, executionSpinIcon))
            {
                return;
            }

            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(CandidateScenePath))
            {
                if (!AssetDatabase.CopyAsset(SourceScenePath, CandidateScenePath))
                {
                    Debug.LogError($"Could not copy the candidate scene to {CandidateScenePath}");
                    return;
                }

                AssetDatabase.ImportAsset(CandidateScenePath, ImportAssetOptions.ForceSynchronousImport);
            }

            Scene scene = EditorSceneManager.OpenScene(CandidateScenePath, OpenSceneMode.Single);
            GameObject canvasObject = FindInScene(scene, HudCanvasName);
            if (canvasObject == null || canvasObject.GetComponent<Canvas>() == null)
            {
                Debug.LogError($"'{HudCanvasName}' was not found in the candidate scene.");
                return;
            }

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
            }

            Transform existingRoot = FindChildRecursive(canvasObject.transform, HudRootName);
            if (existingRoot != null)
            {
                Object.DestroyImmediate(existingRoot.gameObject);
            }

            GameObject legacyHealthBar = FindInScene(scene, "HealthBar");
            PlayerHealthBarUI legacyHealthUi = legacyHealthBar != null
                ? legacyHealthBar.GetComponent<PlayerHealthBarUI>()
                : null;
            Health playerHealth = ReadObjectReference<Health>(legacyHealthUi, "playerHealth");
            if (playerHealth == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                playerHealth = player != null ? player.GetComponent<Health>() : null;
            }

            if (legacyHealthBar != null)
            {
                legacyHealthBar.SetActive(false);
            }

            GameObject legacyPotionWidget = FindInScene(scene, "PotionWidget");
            PotionHudUI legacyPotionUi = legacyPotionWidget != null
                ? legacyPotionWidget.GetComponent<PotionHudUI>()
                : null;
            PotionFlask playerFlask = ReadObjectReference<PotionFlask>(legacyPotionUi, "flask");
            if (playerFlask == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                playerFlask = player != null ? player.GetComponent<PotionFlask>() : null;
            }

            // The candidate uses the potion-shaped slot baked into the new plinth. Remove the old
            // icon/count/recharge-bar widget completely so it cannot overlap or update off-screen.
            if (legacyPotionWidget != null)
            {
                Object.DestroyImmediate(legacyPotionWidget);
            }

            RectTransform hudRoot = CreateRect(HudRootName, canvasObject.transform);
            StretchFull(hudRoot);
            hudRoot.SetAsFirstSibling();

            Image plinthImage = CreateImage("HUD_Plinth", hudRoot, plinth);
            PlaceBottomLeft((RectTransform)plinthImage.transform, PlinthPosition, PlinthSize);

            RectTransform orbRoot = CreateRect("HealthOrb", hudRoot);
            PlaceBottomLeft(orbRoot, OrbPosition, OrbSize);

            RectTransform inner = CreateRect("HealthOrb_Inner", orbRoot);
            PlaceBottomLeft(inner, OrbInnerPosition, OrbInnerSize);

            Image backImage = CreateImage("HealthOrb_Back", inner, back);
            StretchFull((RectTransform)backImage.transform);

            Image trailImage = CreateImage("HealthOrb_DamageTrail", inner, liquid);
            StretchFull((RectTransform)trailImage.transform);
            ConfigureVerticalFill(trailImage);
            trailImage.color = new Color(1f, 0.58f, 0.40f, 0.72f);

            Image liquidImage = CreateImage("HealthOrb_Liquid", inner, liquid);
            StretchFull((RectTransform)liquidImage.transform);
            ConfigureVerticalFill(liquidImage);

            Image glassImage = CreateImage("HealthOrb_Glass", inner, glass);
            StretchFull((RectTransform)glassImage.transform);
            glassImage.color = new Color(1f, 1f, 1f, 0.35f);

            Image frameImage = CreateImage("HealthOrb_Frame", orbRoot, frame);
            StretchFull((RectTransform)frameImage.transform);

            PlayerHealthBarUI healthUi = orbRoot.gameObject.AddComponent<PlayerHealthBarUI>();
            SerializedObject healthSerialized = new SerializedObject(healthUi);
            SetReference(healthSerialized, "playerHealth", playerHealth);
            SetReference(healthSerialized, "slider", null);
            SetReference(healthSerialized, "healthLiquid", liquidImage);
            SetReference(healthSerialized, "damageTrailLiquid", trailImage);
            SetReference(healthSerialized, "valueText", null);
            SerializedProperty trailSpeed = healthSerialized.FindProperty("damageTrailSpeed");
            if (trailSpeed != null)
            {
                trailSpeed.floatValue = 0.45f;
            }
            healthSerialized.ApplyModifiedPropertiesWithoutUndo();

            RectTransform potionRoot = CreateRect("PotionGauge", hudRoot);
            PlaceBottomLeft(potionRoot, PotionPosition, PotionSize);

            Image potionBack = CreateImage("PotionGauge_Back", potionRoot, potionBackSprite);
            StretchFull((RectTransform)potionBack.transform);
            potionBack.preserveAspect = false;

            Image potionMaskImage = CreateImage("PotionGauge_Mask", potionRoot, potionMaskSprite);
            StretchFull((RectTransform)potionMaskImage.transform);
            potionMaskImage.preserveAspect = false;
            Mask potionMask = potionMaskImage.gameObject.AddComponent<Mask>();
            potionMask.showMaskGraphic = false;

            Image potionLiquid = CreateImage(
                "PotionGauge_Liquid",
                potionMaskImage.transform,
                potionLiquidSprite);
            StretchFull((RectTransform)potionLiquid.transform);
            ConfigureVerticalFill(potionLiquid);
            potionLiquid.preserveAspect = false;

            // Four subtle dividers make the five usable charges legible while the active fifth
            // still recharges smoothly between the steps. They are children of the mask so no
            // divider pixel can escape the inner glass opening.
            for (int i = 1; i < 5; i++)
            {
                Image divider = CreateImage(
                    $"PotionGauge_Divider_{i}",
                    potionMaskImage.transform,
                    null);
                PlaceBottomLeft(
                    (RectTransform)divider.transform,
                    PotionFillAreaPosition + new Vector2(0f, PotionFillAreaSize.y * i / 5f),
                    new Vector2(PotionFillAreaSize.x, 1f));
                divider.preserveAspect = false;
                divider.color = new Color(0.10f, 0.015f, 0.01f, 0.72f);
            }

            Image potionGlass = CreateImage(
                "PotionGauge_Glass",
                potionMaskImage.transform,
                potionGlassSprite);
            StretchFull((RectTransform)potionGlass.transform);
            potionGlass.preserveAspect = false;
            potionGlass.color = new Color(1f, 1f, 1f, 0.35f);

            Image potionFrame = CreateImage("PotionGauge_Frame", potionRoot, potionFrameSprite);
            StretchFull((RectTransform)potionFrame.transform);
            potionFrame.preserveAspect = false;

            PotionHudUI potionUi = potionRoot.gameObject.AddComponent<PotionHudUI>();
            SerializedObject potionSerialized = new SerializedObject(potionUi);
            SetReference(potionSerialized, "flask", playerFlask);
            SetReference(potionSerialized, "chargeText", null);
            SetReference(potionSerialized, "rechargeSlider", null);
            SetReference(potionSerialized, "potionLiquid", potionLiquid);
            SetFloat(potionSerialized, "potionLiquidEmptyFill", PotionLiquidEmptyFill);
            SetFloat(potionSerialized, "potionLiquidFullFill", PotionLiquidFullFill);
            potionSerialized.ApplyModifiedPropertiesWithoutUndo();

            ArrangeLegacyRuntimeWidgets(scene, xpCenterCapSprite);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, CandidateScenePath))
            {
                Debug.LogError($"Failed to save the HUD candidate scene: {CandidateScenePath}");
                return;
            }

            Selection.activeGameObject = hudRoot.gameObject;
            Debug.Log($"Dungeon HUD candidate built and saved: {CandidateScenePath}. "
                + "The production dungeon scene and Build Settings were not changed.");
        }

        private static void ArrangeLegacyRuntimeWidgets(Scene scene, Sprite xpCenterCapSprite)
        {
            GameObject skillBar = FindInScene(scene, "SkillBar");
            if (skillBar != null && skillBar.transform is RectTransform skillRect)
            {
                PlaceBottomLeft(skillRect, new Vector2(779f, 54f), new Vector2(330f, 78f));
                string[] slots = { "Slot0", "Slot1", "Slot2" };
                var icons = new Image[slots.Length];
                var labels = new TMP_Text[slots.Length];
                for (int i = 0; i < slots.Length; i++)
                {
                    Transform slot = FindChildRecursive(skillRect, slots[i]);
                    if (slot is not RectTransform slotRect)
                    {
                        continue;
                    }

                    PlaceBottomLeft(slotRect, new Vector2(i * 104f, 0f), new Vector2(96f, 78f));
                    Transform existingIcon = FindChildRecursive(slotRect, "SkillIcon");
                    if (existingIcon != null)
                    {
                        Object.DestroyImmediate(existingIcon.gameObject);
                    }

                    Transform existingLabel = FindChildRecursive(slotRect, "SkillLabel");
                    if (existingLabel != null)
                    {
                        Object.DestroyImmediate(existingLabel.gameObject);
                    }

                    TextMeshProUGUI legacyText = slotRect.GetComponent<TextMeshProUGUI>();
                    if (legacyText != null)
                    {
                        legacyText.enabled = false;
                    }

                    Image icon = CreateImage("SkillIcon", slotRect, null);
                    PlaceBottomLeft((RectTransform)icon.transform, new Vector2(12f, 3f), new Vector2(72f, 72f));
                    icon.preserveAspect = true;
                    icon.enabled = false;
                    icons[i] = icon;

                    RectTransform labelRect = CreateRect("SkillLabel", slotRect);
                    StretchFull(labelRect);
                    TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
                    if (legacyText != null)
                    {
                        label.font = legacyText.font;
                    }
                    label.enableAutoSizing = true;
                    label.fontSizeMin = 10f;
                    label.fontSizeMax = 14f;
                    label.alignment = TextAlignmentOptions.BottomRight;
                    label.margin = new Vector4(2f, 2f, 5f, 3f);
                    label.textWrappingMode = TextWrappingModes.Normal;
                    label.color = Color.white;
                    label.outlineColor = new Color32(0x10, 0x0C, 0x0A, 0xFF);
                    label.outlineWidth = 0.22f;
                    label.raycastTarget = false;
                    labels[i] = label;
                }

                SkillBarUI skillBarUi = skillBar.GetComponent<SkillBarUI>();
                if (skillBarUi != null)
                {
                    SerializedObject skillBarSerialized = new SerializedObject(skillBarUi);
                    SetObjectArray(skillBarSerialized, "slotTexts", labels);
                    SetObjectArray(skillBarSerialized, "slotIcons", icons);
                    skillBarSerialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            GameObject xpBar = FindInScene(scene, "XpBar");
            if (xpBar != null && xpBar.transform is RectTransform xpRect)
            {
                // The plinth art already contains the complete XP frame. Keep only the live
                // Slider fill and place it inside the dark trough instead of drawing a second
                // bar below the HUD.
                PlaceBottomLeft(xpRect, new Vector2(500f, 24f), new Vector2(930f, 10f));

                Transform background = FindChildRecursive(xpRect, "Background");
                if (background != null && background.TryGetComponent(out Image backgroundImage))
                {
                    backgroundImage.enabled = false;
                }

                Transform fillArea = FindChildRecursive(xpRect, "Fill Area");
                if (fillArea is RectTransform fillAreaRect)
                {
                    fillAreaRect.anchorMin = Vector2.zero;
                    fillAreaRect.anchorMax = Vector2.one;
                    fillAreaRect.offsetMin = new Vector2(1f, 1f);
                    fillAreaRect.offsetMax = new Vector2(-1f, -1f);

                    Transform fill = FindChildRecursive(fillAreaRect, "Fill");
                    if (fill != null && fill.TryGetComponent(out Image fillImage))
                    {
                        fillImage.color = new Color(0.92f, 0.66f, 0.20f, 0.96f);
                        fillImage.raycastTarget = false;
                    }
                }

                Transform level = FindChildRecursive(xpRect, "LevelText");
                if (level != null && level.TryGetComponent(out TextMeshProUGUI levelText))
                {
                    levelText.fontSize = 9f;
                    levelText.alignment = TextAlignmentOptions.MidlineLeft;
                }

                Transform existingCenterCap = FindChildRecursive(xpRect, "XpCenterCap");
                if (existingCenterCap != null)
                {
                    Object.DestroyImmediate(existingCenterCap.gameObject);
                }

                Image centerCap = CreateImage("XpCenterCap", xpRect, xpCenterCapSprite);
                PlaceBottomLeft(
                    (RectTransform)centerCap.transform,
                    new Vector2(453.3f, -24f),
                    new Vector2(73.8f, 52.3f));
                centerCap.preserveAspect = false;
            }
        }

        private static Sprite EnsureUiSprite(string path, int maxTextureSize = 2048)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"HUD art is missing or not imported: {path}");
                return null;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.mipmapEnabled = false;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.filterMode = FilterMode.Bilinear;
            settings.alphaIsTransparency = true;
            settings.npotScale = TextureImporterNPOTScale.None;
            settings.spritePixelsPerUnit = 100f;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = maxTextureSize;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static bool AssignSkillIcon(string skillPath, Sprite icon)
        {
            SkillData skill = AssetDatabase.LoadAssetAtPath<SkillData>(skillPath);
            if (skill == null)
            {
                Debug.LogError($"Skill asset is missing: {skillPath}");
                return false;
            }

            SerializedObject serialized = new SerializedObject(skill);
            SerializedProperty property = serialized.FindProperty("icon");
            if (property == null)
            {
                Debug.LogError($"SkillData icon property is missing: {skillPath}");
                return false;
            }

            property.objectReferenceValue = icon;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(skill);
            return true;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private static void ConfigureVerticalFill(Image image)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Vertical;
            image.fillOrigin = (int)Image.OriginVertical.Bottom;
            image.fillAmount = 1f;
            image.fillClockwise = true;
            image.preserveAspect = true;
        }

        private static void PlaceBottomLeft(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localScale = Vector3.one;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private static GameObject FindInScene(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform found = FindChildRecursive(root.transform, name);
                if (found != null)
                {
                    return found.gameObject;
                }
            }

            return null;
        }

        private static Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent.name == name)
            {
                return parent;
            }

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform found = FindChildRecursive(parent.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static T ReadObjectReference<T>(Object component, string propertyName)
            where T : Object
        {
            if (component == null)
            {
                return null;
            }

            SerializedProperty property = new SerializedObject(component).FindProperty(propertyName);
            return property != null ? property.objectReferenceValue as T : null;
        }

        private static void SetReference(SerializedObject serializedObject, string propertyName, Object value)
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.objectReferenceValue = value;
            }
        }

        private static void SetFloat(SerializedObject serializedObject, string propertyName, float value)
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.floatValue = value;
            }
        }

        private static void SetObjectArray<T>(SerializedObject serializedObject, string propertyName, T[] values)
            where T : Object
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                return;
            }

            property.arraySize = values != null ? values.Length : 0;
            for (int i = 0; values != null && i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }
    }
}
