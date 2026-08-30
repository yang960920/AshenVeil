using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click scene setup for the gameplay HUD (Docs/07 inventory MVP + HP bar).
    /// Menu: AshenVeil > Setup > Build Gameplay HUD.
    /// Creates HUD_Canvas (health bar, character window with bag grid + equipment slots, tooltip),
    /// ensures an EventSystem, creates ItemSlot.prefab if missing, and wires every serialized
    /// reference. Run it once in 02_Dungeon01_RuinedOutskirts (or any scene containing the Player instance),
    /// then save the scene. Idempotent guard: aborts when HUD_Canvas already exists.
    /// </summary>
    public static class UiSetupBuilder
    {
        private const string CanvasName = "HUD_Canvas";
        private const string SlotPrefabPath = "Assets/_Project/Prefabs/UI/ItemSlot.prefab";
        private const string NodeButtonPrefabPath = "Assets/_Project/Prefabs/UI/SkillNodeButton.prefab";
        private const string PotionIconPath = "Assets/_Project/Art/UI/Icons/Items/Item_EmberPotion.png";

        [MenuItem("AshenVeil/Setup/Build Gameplay HUD")]
        public static void BuildGameplayHud()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Gameplay HUD must run in Edit Mode, not Play Mode.");
                return;
            }

            if (GameObject.Find(CanvasName) != null)
            {
                Debug.LogError($"'{CanvasName}' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("No GameObject tagged 'Player' in the open scene. Open 02_Dungeon01_RuinedOutskirts (or a scene with the Player instance) and retry.");
                return;
            }

            ItemSlotUI slotPrefab = LoadOrCreateItemSlotPrefab();
            if (slotPrefab == null)
            {
                Debug.LogError($"Could not load or create {SlotPrefabPath}; aborting.");
                return;
            }

            Canvas canvas = CreateCanvas();
            EnsureEventSystem();
            CreateHealthBar(canvas.transform, player);
            CreateCharacterPanel(canvas.transform, player, slotPrefab);
            CreateTooltip(canvas.transform);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil gameplay HUD built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>
        /// Adds the progression UI (XP bar, Q/E/R skill bar, K-key skill tree window) to an
        /// existing HUD_Canvas. Run AFTER Build Gameplay HUD. Aborts when SkillTreePanel exists.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Progression UI")]
        public static void BuildProgressionUi()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Progression UI must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                Debug.LogError($"'{CanvasName}' not found. Run AshenVeil > Setup > Build Gameplay HUD first.");
                return;
            }

            if (GameObject.Find("SkillTreePanel") != null)
            {
                Debug.LogError("'SkillTreePanel' already exists in the scene. Delete it (and XpBar/SkillBar) first to rebuild.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("No GameObject tagged 'Player' in the open scene.");
                return;
            }

            GameObject nodeButtonPrefab = LoadOrCreateNodeButtonPrefab();
            if (nodeButtonPrefab == null)
            {
                Debug.LogError($"Could not load or create {NodeButtonPrefabPath}; aborting.");
                return;
            }

            Transform canvas = canvasGo.transform;
            CreateXpBar(canvas, player);
            CreateSkillBar(canvas, player);
            CreateSkillTreeWindow(canvas, player, nodeButtonPrefab);

            // Keep the tooltip rendering above every window.
            Transform tooltip = canvas.Find("ItemTooltip");
            if (tooltip != null)
            {
                tooltip.SetAsLastSibling();
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil progression UI built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>
        /// Adds the death overlay ("You Died" + respawn countdown) to an existing HUD_Canvas and
        /// creates the RespawnManager that drives it. Run AFTER Build Gameplay HUD.
        /// Aborts when DeathOverlay or RespawnManager already exists.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Death UI")]
        public static void BuildDeathUi()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Death UI must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                Debug.LogError($"'{CanvasName}' not found. Run AshenVeil > Setup > Build Gameplay HUD first.");
                return;
            }

            if (GameObject.Find("DeathOverlay") != null || GameObject.Find("RespawnManager") != null)
            {
                Debug.LogError("'DeathOverlay' or 'RespawnManager' already exists in the scene. Delete both first to rebuild.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("No GameObject tagged 'Player' in the open scene.");
                return;
            }

            DeathOverlayUI overlay = CreateDeathOverlay(canvasGo.transform);

            var managerGo = new GameObject("RespawnManager");
            var respawner = managerGo.AddComponent<PlayerRespawner>();
            var so = new SerializedObject(respawner);
            SetReference(so, "player", player.GetComponent<PlayerController>());
            SetReference(so, "playerHealth", player.GetComponent<Health>());
            SetReference(so, "overlay", overlay);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil death UI built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>
        /// Adds the screen-top boss health bar to an existing HUD_Canvas. Run AFTER Build
        /// Gameplay HUD. The bar stays hidden until a BossController calls BossHealthBarUI.Show.
        /// Aborts when BossBar already exists.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Boss UI")]
        public static void BuildBossUi()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Boss UI must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                Debug.LogError($"'{CanvasName}' not found. Run AshenVeil > Setup > Build Gameplay HUD first.");
                return;
            }

            if (GameObject.Find("BossBar") != null)
            {
                Debug.LogError("'BossBar' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            var root = new GameObject("BossBar", typeof(RectTransform));
            root.transform.SetParent(canvasGo.transform, false);
            var rootRt = (RectTransform)root.transform;
            rootRt.anchorMin = new Vector2(0.5f, 1f);
            rootRt.anchorMax = new Vector2(0.5f, 1f);
            rootRt.pivot = new Vector2(0.5f, 1f);
            rootRt.anchoredPosition = new Vector2(0f, -16f);
            rootRt.sizeDelta = new Vector2(620f, 48f);

            GameObject sliderGo = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sliderGo.name = "Bar";
            sliderGo.transform.SetParent(root.transform, false);
            var sliderRt = (RectTransform)sliderGo.transform;
            sliderRt.anchorMin = new Vector2(0f, 1f);
            sliderRt.anchorMax = new Vector2(1f, 1f);
            sliderRt.pivot = new Vector2(0.5f, 1f);
            sliderRt.anchoredPosition = new Vector2(0f, -20f);
            sliderRt.sizeDelta = new Vector2(0f, 22f);

            var slider = sliderGo.GetComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.handleRect = null;
            slider.targetGraphic = null;
            Transform handleArea = sliderGo.transform.Find("Handle Slide Area");
            if (handleArea != null)
            {
                Object.DestroyImmediate(handleArea.gameObject);
            }
            Transform background = sliderGo.transform.Find("Background");
            if (background != null)
            {
                background.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            }
            var fillArea = (RectTransform)sliderGo.transform.Find("Fill Area");
            if (fillArea != null)
            {
                fillArea.anchorMin = Vector2.zero;
                fillArea.anchorMax = Vector2.one;
                fillArea.offsetMin = Vector2.zero;
                fillArea.offsetMax = Vector2.zero;
                var fill = (RectTransform)fillArea.Find("Fill");
                if (fill != null)
                {
                    fill.sizeDelta = Vector2.zero;
                    fill.GetComponent<Image>().color = new Color(0.6f, 0.2f, 0.7f, 1f);
                }
            }

            TextMeshProUGUI nameText = CreateText(sliderGo.transform, "NameText", 18f, TextAlignmentOptions.Center);
            nameText.fontStyle = FontStyles.Bold;
            var nameRt = (RectTransform)nameText.transform;
            nameRt.anchorMin = new Vector2(0f, 1f);
            nameRt.anchorMax = new Vector2(1f, 1f);
            nameRt.pivot = new Vector2(0.5f, 0f);
            nameRt.anchoredPosition = new Vector2(0f, 2f);
            nameRt.sizeDelta = new Vector2(0f, 24f);

            var ui = root.AddComponent<BossHealthBarUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "barRoot", sliderGo);
            SetReference(so, "slider", slider);
            SetReference(so, "nameText", nameText);
            so.ApplyModifiedPropertiesWithoutUndo();

            sliderGo.SetActive(false);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil boss UI built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>
        /// Adds the HUD potion-flask widget (icon + charge count + recharge bar) to an existing
        /// HUD_Canvas. Run AFTER Build Gameplay HUD and after Player.prefab has a PotionFlask.
        /// The flask itself reads the "1" key; this widget only displays its state.
        /// Aborts when PotionWidget already exists.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Potion HUD")]
        public static void BuildPotionHud()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Potion HUD must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                Debug.LogError($"'{CanvasName}' not found. Run AshenVeil > Setup > Build Gameplay HUD first.");
                return;
            }

            if (GameObject.Find("PotionWidget") != null)
            {
                Debug.LogError("'PotionWidget' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("No GameObject tagged 'Player' in the open scene.");
                return;
            }

            var flask = player.GetComponent<PotionFlask>();
            if (flask == null)
            {
                Debug.LogError("Player has no PotionFlask component. Add PotionFlask to Player.prefab first, then re-run.");
                return;
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PotionIconPath);
            if (sprite == null)
            {
                Debug.LogWarning($"Potion icon sprite not found at {PotionIconPath} (is its Texture Type set to Sprite?). The widget will show an empty icon; assign the sprite to PotionWidget/Icon later.");
            }

            var root = new GameObject("PotionWidget", typeof(RectTransform));
            root.transform.SetParent(canvasGo.transform, false);
            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(392f, 16f);
            rt.sizeDelta = new Vector2(72f, 96f);

            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(root.transform, false);
            var iconRt = (RectTransform)iconGo.transform;
            iconRt.anchorMin = new Vector2(0.5f, 0f);
            iconRt.anchorMax = new Vector2(0.5f, 0f);
            iconRt.pivot = new Vector2(0.5f, 0f);
            iconRt.anchoredPosition = new Vector2(0f, 18f);
            iconRt.sizeDelta = new Vector2(64f, 64f);
            var iconImage = iconGo.GetComponent<Image>();
            iconImage.raycastTarget = false;
            iconImage.preserveAspect = true;
            if (sprite != null)
            {
                iconImage.sprite = sprite;
            }

            TextMeshProUGUI keyText = CreateText(root.transform, "KeyText", 15f, TextAlignmentOptions.TopLeft);
            keyText.fontStyle = FontStyles.Bold;
            keyText.text = "1";
            var keyRt = (RectTransform)keyText.transform;
            keyRt.anchorMin = new Vector2(0f, 1f);
            keyRt.anchorMax = new Vector2(0f, 1f);
            keyRt.pivot = new Vector2(0f, 1f);
            keyRt.anchoredPosition = new Vector2(2f, -2f);
            keyRt.sizeDelta = new Vector2(22f, 22f);

            TextMeshProUGUI chargeText = CreateText(root.transform, "ChargeText", 24f, TextAlignmentOptions.BottomRight);
            chargeText.fontStyle = FontStyles.Bold;
            var chargeRt = (RectTransform)chargeText.transform;
            chargeRt.anchorMin = new Vector2(1f, 0f);
            chargeRt.anchorMax = new Vector2(1f, 0f);
            chargeRt.pivot = new Vector2(1f, 0f);
            chargeRt.anchoredPosition = new Vector2(-2f, 14f);
            chargeRt.sizeDelta = new Vector2(40f, 32f);

            GameObject sliderGo = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sliderGo.name = "RechargeBar";
            sliderGo.transform.SetParent(root.transform, false);
            var sliderRt = (RectTransform)sliderGo.transform;
            sliderRt.anchorMin = new Vector2(0.5f, 0f);
            sliderRt.anchorMax = new Vector2(0.5f, 0f);
            sliderRt.pivot = new Vector2(0.5f, 0f);
            sliderRt.anchoredPosition = new Vector2(0f, 4f);
            sliderRt.sizeDelta = new Vector2(64f, 8f);

            var slider = sliderGo.GetComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.handleRect = null;
            slider.targetGraphic = null;
            Transform handleArea = sliderGo.transform.Find("Handle Slide Area");
            if (handleArea != null)
            {
                Object.DestroyImmediate(handleArea.gameObject);
            }
            Transform background = sliderGo.transform.Find("Background");
            if (background != null)
            {
                background.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            }
            var fillArea = (RectTransform)sliderGo.transform.Find("Fill Area");
            if (fillArea != null)
            {
                fillArea.anchorMin = Vector2.zero;
                fillArea.anchorMax = Vector2.one;
                fillArea.offsetMin = Vector2.zero;
                fillArea.offsetMax = Vector2.zero;
                var fill = (RectTransform)fillArea.Find("Fill");
                if (fill != null)
                {
                    fill.sizeDelta = Vector2.zero;
                    fill.GetComponent<Image>().color = new Color(0.75f, 0.2f, 0.2f, 1f);
                }
            }

            var ui = root.AddComponent<PotionHudUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "flask", flask);
            SetReference(so, "chargeText", chargeText);
            SetReference(so, "rechargeSlider", slider);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil potion HUD built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>
        /// Adds the demo intro (class select + controls) and the demo ending (wishlist CTA)
        /// panels to an existing HUD_Canvas. Run AFTER Build Gameplay HUD.
        /// Aborts when ClassSelectPanel or DemoEndPanel already exists.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Demo Flow UI")]
        public static void BuildDemoFlowUi()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Demo Flow UI must run in Edit Mode, not Play Mode.");
                return;
            }

            GameObject canvasGo = GameObject.Find(CanvasName);
            if (canvasGo == null)
            {
                Debug.LogError($"'{CanvasName}' not found. Run AshenVeil > Setup > Build Gameplay HUD first.");
                return;
            }

            if (GameObject.Find("ClassSelectPanel") != null || GameObject.Find("DemoEndPanel") != null)
            {
                Debug.LogError("'ClassSelectPanel' or 'DemoEndPanel' already exists in the scene. Delete both first to rebuild.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("No GameObject tagged 'Player' in the open scene.");
                return;
            }

            var berserker = AssetDatabase.LoadAssetAtPath<PlayerClassData>(
                "Assets/_Project/ScriptableObjects/Characters/Class_AshboundBerserker.asset");
            var arcanist = AssetDatabase.LoadAssetAtPath<PlayerClassData>(
                "Assets/_Project/ScriptableObjects/Characters/Class_EmberArcanist.asset");
            if (berserker == null || arcanist == null)
            {
                Debug.LogError("Could not load the two demo class assets under ScriptableObjects/Characters/; aborting.");
                return;
            }

            Transform canvas = canvasGo.transform;
            CreateClassSelectPanel(canvas, player, berserker, arcanist);
            CreateDemoEndPanel(canvas);

            // Keep the death overlay above the demo flow panels.
            Transform deathOverlay = canvas.Find("DeathOverlay");
            if (deathOverlay != null)
            {
                deathOverlay.SetAsLastSibling();
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil demo flow UI built and wired. Save the scene (Ctrl+S) to keep it.");
        }

        private static void CreateClassSelectPanel(Transform canvas, GameObject player,
            PlayerClassData berserker, PlayerClassData arcanist)
        {
            var root = new GameObject("ClassSelectPanel", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            StretchFull((RectTransform)root.transform);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.05f, 0.92f);

            TextMeshProUGUI title = CreateText(panel.transform, "TitleText", 44f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            PlaceCentered((RectTransform)title.transform, new Vector2(0f, 150f), new Vector2(800f, 60f));

            TextMeshProUGUI controls = CreateText(panel.transform, "ControlsText", 17f, TextAlignmentOptions.Center);
            controls.color = new Color(0.8f, 0.78f, 0.74f, 1f);
            PlaceCentered((RectTransform)controls.transform, new Vector2(0f, -160f), new Vector2(760f, 100f));

            Button berserkerButton = CreateMenuButton(panel.transform, "BerserkerButton",
                new Vector2(-150f, -20f), new Vector2(250f, 60f), out TextMeshProUGUI berserkerLabel);
            Button arcanistButton = CreateMenuButton(panel.transform, "ArcanistButton",
                new Vector2(150f, -20f), new Vector2(250f, 60f), out TextMeshProUGUI arcanistLabel);

            var ui = root.AddComponent<ClassSelectUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "player", player.GetComponent<PlayerController>());
            SetReference(so, "berserkerData", berserker);
            SetReference(so, "arcanistData", arcanist);
            SetReference(so, "panelRoot", panel);
            SetReference(so, "titleText", title);
            SetReference(so, "controlsText", controls);
            SetReference(so, "berserkerButton", berserkerButton);
            SetReference(so, "berserkerLabel", berserkerLabel);
            SetReference(so, "arcanistButton", arcanistButton);
            SetReference(so, "arcanistLabel", arcanistLabel);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateDemoEndPanel(Transform canvas)
        {
            var root = new GameObject("DemoEndPanel", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            StretchFull((RectTransform)root.transform);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.05f, 0.92f);

            TextMeshProUGUI title = CreateText(panel.transform, "TitleText", 38f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            PlaceCentered((RectTransform)title.transform, new Vector2(0f, 130f), new Vector2(900f, 56f));

            TextMeshProUGUI body = CreateText(panel.transform, "BodyText", 19f, TextAlignmentOptions.Center);
            PlaceCentered((RectTransform)body.transform, new Vector2(0f, 10f), new Vector2(760f, 120f));

            Button wishlistButton = CreateMenuButton(panel.transform, "WishlistButton",
                new Vector2(-140f, -120f), new Vector2(250f, 56f), out TextMeshProUGUI wishlistLabel);
            wishlistButton.GetComponent<Image>().color = new Color(0.16f, 0.35f, 0.55f, 1f);
            Button continueButton = CreateMenuButton(panel.transform, "ContinueButton",
                new Vector2(150f, -120f), new Vector2(220f, 56f), out TextMeshProUGUI continueLabel);

            var ui = root.AddComponent<DemoEndUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "panelRoot", panel);
            SetReference(so, "titleText", title);
            SetReference(so, "bodyText", body);
            SetReference(so, "wishlistButton", wishlistButton);
            SetReference(so, "wishlistLabel", wishlistLabel);
            SetReference(so, "continueButton", continueButton);
            SetReference(so, "continueLabel", continueLabel);
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);
        }

        // Internal so other builder menus (e.g. Build Save System) can add matching buttons.
        internal static Button CreateMenuButton(Transform parent, string name, Vector2 anchoredPosition,
            Vector2 size, out TextMeshProUGUI label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            PlaceCentered((RectTransform)go.transform, anchoredPosition, size);

            // Design system (2026-08-08): flat button authored at hover brightness; the flat
            // ColorBlock darkens it at rest. Apply UI Theme re-classifies the variant by name.
            var image = go.GetComponent<Image>();
            Color fill = AshenVeil.UI.UiTheme.FillOf(AshenVeil.UI.UiTheme.ButtonVariant.Secondary);
            image.color = new Color(fill.r * 1.25f, fill.g * 1.25f, fill.b * 1.25f, 1f);

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.colors = AshenVeil.UI.UiTheme.FlatButtonColors();

            label = CreateText(go.transform, "Label", 20f, TextAlignmentOptions.Midline);
            StretchFull((RectTransform)label.transform);
            return button;
        }

        internal static void PlaceCentered(RectTransform rt, Vector2 anchoredPosition, Vector2 size)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
        }

        private static DeathOverlayUI CreateDeathOverlay(Transform canvas)
        {
            // Root stays active so PlayerRespawner can always call into the component;
            // only the dim panel child is toggled.
            var root = new GameObject("DeathOverlay", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            StretchFull((RectTransform)root.transform);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            StretchFull((RectTransform)panel.transform);
            // Raycast target stays on so the dim panel blocks UI clicks while dead.
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);

            TextMeshProUGUI title = CreateText(panel.transform, "TitleText", 64f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.75f, 0.15f, 0.12f, 1f);
            var titleRt = (RectTransform)title.transform;
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.pivot = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0f, 50f);
            titleRt.sizeDelta = new Vector2(800f, 90f);

            TextMeshProUGUI countdown = CreateText(panel.transform, "CountdownText", 24f, TextAlignmentOptions.Center);
            countdown.color = new Color(0.85f, 0.82f, 0.78f, 1f);
            var countdownRt = (RectTransform)countdown.transform;
            countdownRt.anchorMin = new Vector2(0.5f, 0.5f);
            countdownRt.anchorMax = new Vector2(0.5f, 0.5f);
            countdownRt.pivot = new Vector2(0.5f, 0.5f);
            countdownRt.anchoredPosition = new Vector2(0f, -30f);
            countdownRt.sizeDelta = new Vector2(600f, 36f);

            var overlay = root.AddComponent<DeathOverlayUI>();
            var so = new SerializedObject(overlay);
            SetReference(so, "panelRoot", panel);
            SetReference(so, "titleText", title);
            SetReference(so, "countdownText", countdown);
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);
            // The death overlay draws above everything, including the tooltip.
            root.transform.SetAsLastSibling();
            return overlay;
        }

        private static void CreateXpBar(Transform canvas, GameObject player)
        {
            GameObject sliderGo = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sliderGo.name = "XpBar";
            sliderGo.transform.SetParent(canvas, false);

            var rt = (RectTransform)sliderGo.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(24f, -56f);
            rt.sizeDelta = new Vector2(320f, 14f);

            var slider = sliderGo.GetComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;

            slider.handleRect = null;
            slider.targetGraphic = null;
            Transform handleArea = sliderGo.transform.Find("Handle Slide Area");
            if (handleArea != null)
            {
                Object.DestroyImmediate(handleArea.gameObject);
            }

            Transform background = sliderGo.transform.Find("Background");
            if (background != null)
            {
                background.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            }

            var fillArea = (RectTransform)sliderGo.transform.Find("Fill Area");
            if (fillArea != null)
            {
                fillArea.anchorMin = Vector2.zero;
                fillArea.anchorMax = Vector2.one;
                fillArea.offsetMin = Vector2.zero;
                fillArea.offsetMax = Vector2.zero;

                var fill = (RectTransform)fillArea.Find("Fill");
                if (fill != null)
                {
                    fill.sizeDelta = Vector2.zero;
                    fill.GetComponent<Image>().color = new Color(0.85f, 0.7f, 0.25f, 1f);
                }
            }

            TextMeshProUGUI levelText = CreateText(sliderGo.transform, "LevelText", 12f, TextAlignmentOptions.MidlineLeft);
            var levelRt = (RectTransform)levelText.transform;
            levelRt.anchorMin = new Vector2(0f, 0f);
            levelRt.anchorMax = new Vector2(0f, 1f);
            levelRt.pivot = new Vector2(0f, 0.5f);
            levelRt.anchoredPosition = new Vector2(6f, 0f);
            levelRt.sizeDelta = new Vector2(80f, 0f);

            TextMeshProUGUI pointsText = CreateText(canvas, "SkillPointsText", 14f, TextAlignmentOptions.TopLeft);
            pointsText.color = new Color(1f, 0.85f, 0.4f, 1f);
            PlaceTopLeft((RectTransform)pointsText.transform, 24f, -76f, 320f, 22f);

            var ui = sliderGo.AddComponent<LevelXpUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "progression", player.GetComponent<PlayerProgression>());
            SetReference(so, "slider", slider);
            SetReference(so, "levelText", levelText);
            SetReference(so, "pointsText", pointsText);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateSkillBar(Transform canvas, GameObject player)
        {
            var barGo = new GameObject("SkillBar", typeof(RectTransform));
            barGo.transform.SetParent(canvas, false);
            var rt = (RectTransform)barGo.transform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 20f);
            rt.sizeDelta = new Vector2(660f, 28f);

            var texts = new TextMeshProUGUI[3];
            for (int i = 0; i < 3; i++)
            {
                texts[i] = CreateText(barGo.transform, "Slot" + i, 16f, TextAlignmentOptions.Midline);
                var slotRt = (RectTransform)texts[i].transform;
                slotRt.anchorMin = new Vector2(0f, 0f);
                slotRt.anchorMax = new Vector2(0f, 1f);
                slotRt.pivot = new Vector2(0f, 0.5f);
                slotRt.anchoredPosition = new Vector2(i * 220f, 0f);
                slotRt.sizeDelta = new Vector2(210f, 0f);
            }

            var ui = barGo.AddComponent<SkillBarUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "caster", player.GetComponent<SkillCaster>());
            SetReference(so, "skillTree", player.GetComponent<PlayerSkillTree>());
            SerializedProperty array = so.FindProperty("slotTexts");
            if (array != null)
            {
                array.arraySize = 3;
                for (int i = 0; i < 3; i++)
                {
                    array.GetArrayElementAtIndex(i).objectReferenceValue = texts[i];
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateSkillTreeWindow(Transform canvas, GameObject player, GameObject nodeButtonPrefab)
        {
            var panelGo = new GameObject("SkillTreePanel", typeof(RectTransform));
            panelGo.transform.SetParent(canvas, false);
            StretchFull((RectTransform)panelGo.transform);

            var window = new GameObject("TreeWindow", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(panelGo.transform, false);
            var wrt = (RectTransform)window.transform;
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.pivot = new Vector2(0.5f, 0.5f);
            wrt.anchoredPosition = Vector2.zero;
            wrt.sizeDelta = new Vector2(620f, 420f);
            window.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f, 0.94f);

            TextMeshProUGUI title = CreateText(window.transform, "Title", 20f, TextAlignmentOptions.TopLeft);
            PlaceTopLeft((RectTransform)title.transform, 16f, -12f, 300f, 28f);

            TextMeshProUGUI points = CreateText(window.transform, "PointsText", 16f, TextAlignmentOptions.TopRight);
            points.color = new Color(1f, 0.85f, 0.4f, 1f);
            var pointsRt = (RectTransform)points.transform;
            pointsRt.anchorMin = new Vector2(1f, 1f);
            pointsRt.anchorMax = new Vector2(1f, 1f);
            pointsRt.pivot = new Vector2(1f, 1f);
            pointsRt.anchoredPosition = new Vector2(-16f, -12f);
            pointsRt.sizeDelta = new Vector2(220f, 28f);

            var rows = new GameObject("Rows", typeof(RectTransform), typeof(VerticalLayoutGroup));
            rows.transform.SetParent(window.transform, false);
            PlaceTopLeft((RectTransform)rows.transform, 16f, -48f, 588f, 356f);
            var layout = rows.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var ui = panelGo.AddComponent<SkillTreeUI>();
            var so = new SerializedObject(ui);
            SetReference(so, "playerSkillTree", player.GetComponent<PlayerSkillTree>());
            SetReference(so, "progression", player.GetComponent<PlayerProgression>());
            SetReference(so, "windowRoot", window);
            SetReference(so, "rowsParent", rows.transform);
            SetReference(so, "nodeButtonPrefab", nodeButtonPrefab);
            SetReference(so, "titleText", title);
            SetReference(so, "pointsText", points);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject LoadOrCreateNodeButtonPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(NodeButtonPrefabPath);
            if (existing != null)
            {
                return existing;
            }

            var root = new GameObject("SkillNodeButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            ((RectTransform)root.transform).sizeDelta = new Vector2(130f, 40f);
            var image = root.GetComponent<Image>();
            image.color = new Color(0.2f, 0.22f, 0.28f, 1f);
            var layoutElement = root.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = 130f;
            layoutElement.preferredHeight = 40f;

            var button = root.GetComponent<Button>();
            button.targetGraphic = image;

            TextMeshProUGUI label = CreateText(root.transform, "Label", 11f, TextAlignmentOptions.Midline);
            var labelRt = (RectTransform)label.transform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(4f, 2f);
            labelRt.offsetMax = new Vector2(-4f, -2f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, NodeButtonPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Canvas CreateCanvas()
        {
            var go = new GameObject(CanvasName, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }
            // The project uses the new Input System, so the UI module must be the Input System one.
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void CreateHealthBar(Transform canvas, GameObject player)
        {
            GameObject sliderGo = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sliderGo.name = "HealthBar";
            sliderGo.transform.SetParent(canvas, false);

            var rt = (RectTransform)sliderGo.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(24f, -24f);
            rt.sizeDelta = new Vector2(320f, 26f);

            var slider = sliderGo.GetComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;

            // Display-only bar: drop the handle and stretch the fill across the whole rect.
            slider.handleRect = null;
            slider.targetGraphic = null;
            Transform handleArea = sliderGo.transform.Find("Handle Slide Area");
            if (handleArea != null)
            {
                Object.DestroyImmediate(handleArea.gameObject);
            }

            Transform background = sliderGo.transform.Find("Background");
            if (background != null)
            {
                background.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.9f);
            }

            var fillArea = (RectTransform)sliderGo.transform.Find("Fill Area");
            if (fillArea != null)
            {
                fillArea.anchorMin = Vector2.zero;
                fillArea.anchorMax = Vector2.one;
                fillArea.offsetMin = Vector2.zero;
                fillArea.offsetMax = Vector2.zero;

                var fill = (RectTransform)fillArea.Find("Fill");
                if (fill != null)
                {
                    fill.sizeDelta = Vector2.zero;
                    fill.GetComponent<Image>().color = new Color(0.8f, 0.2f, 0.2f, 1f);
                }
            }

            TextMeshProUGUI valueText = CreateText(sliderGo.transform, "ValueText", 16f, TextAlignmentOptions.Center);
            StretchFull((RectTransform)valueText.transform);

            var bar = sliderGo.AddComponent<PlayerHealthBarUI>();
            var so = new SerializedObject(bar);
            SetReference(so, "playerHealth", player.GetComponent<Health>());
            SetReference(so, "slider", slider);
            SetReference(so, "valueText", valueText);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateCharacterPanel(Transform canvas, GameObject player, ItemSlotUI slotPrefab)
        {
            var panelGo = new GameObject("CharacterPanel", typeof(RectTransform));
            panelGo.transform.SetParent(canvas, false);
            StretchFull((RectTransform)panelGo.transform);

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(panelGo.transform, false);
            var wrt = (RectTransform)window.transform;
            wrt.anchorMin = new Vector2(1f, 0.5f);
            wrt.anchorMax = new Vector2(1f, 0.5f);
            wrt.pivot = new Vector2(1f, 0.5f);
            wrt.anchoredPosition = new Vector2(-24f, 0f);
            wrt.sizeDelta = new Vector2(470f, 500f);
            window.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f, 0.94f);

            TextMeshProUGUI equipTitle = CreateText(window.transform, "EquipmentTitle", 20f, TextAlignmentOptions.TopLeft);
            PlaceTopLeft((RectTransform)equipTitle.transform, 16f, -12f, 300f, 28f);

            var equipGrid = new GameObject("EquipmentSlots", typeof(RectTransform), typeof(GridLayoutGroup));
            equipGrid.transform.SetParent(window.transform, false);
            PlaceTopLeft((RectTransform)equipGrid.transform, 16f, -46f, 438f, 88f);
            ConfigureGrid(equipGrid.GetComponent<GridLayoutGroup>(), new Vector2(64f, 80f), 6);

            TextMeshProUGUI invTitle = CreateText(window.transform, "InventoryTitle", 20f, TextAlignmentOptions.TopLeft);
            PlaceTopLeft((RectTransform)invTitle.transform, 16f, -150f, 300f, 28f);

            var invGrid = new GameObject("InventoryGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            invGrid.transform.SetParent(window.transform, false);
            PlaceTopLeft((RectTransform)invGrid.transform, 16f, -184f, 438f, 280f);
            ConfigureGrid(invGrid.GetComponent<GridLayoutGroup>(), new Vector2(64f, 64f), 6);

            var inventory = player.GetComponent<Inventory.Inventory>();
            var equipment = player.GetComponent<Inventory.Equipment>();
            var service = player.GetComponent<Inventory.EquipmentService>();
            if (inventory == null || equipment == null || service == null)
            {
                Debug.LogError("Player is missing Inventory/Equipment/EquipmentService; panel references are incomplete. Check Player.prefab.", player);
            }

            var invPanel = panelGo.AddComponent<InventoryPanelUI>();
            var invSo = new SerializedObject(invPanel);
            SetReference(invSo, "inventory", inventory);
            SetReference(invSo, "equipment", equipment);
            SetReference(invSo, "equipmentService", service);
            SetReference(invSo, "slotPrefab", slotPrefab);
            SetReference(invSo, "gridParent", invGrid.transform);
            SetReference(invSo, "panelRoot", window);
            SetReference(invSo, "titleText", invTitle);
            invSo.ApplyModifiedPropertiesWithoutUndo();

            var equipPanel = panelGo.AddComponent<EquipmentPanelUI>();
            var equipSo = new SerializedObject(equipPanel);
            SetReference(equipSo, "equipment", equipment);
            SetReference(equipSo, "equipmentService", service);
            SetReference(equipSo, "slotPrefab", slotPrefab);
            SetReference(equipSo, "slotParent", equipGrid.transform);
            SetReference(equipSo, "titleText", equipTitle);
            equipSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateTooltip(Transform canvas)
        {
            // Added last so the tooltip draws on top of the character window.
            var root = new GameObject("ItemTooltip", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            var rootRt = (RectTransform)root.transform;
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.zero;
            rootRt.pivot = new Vector2(0f, 1f);
            rootRt.sizeDelta = Vector2.zero;

            var content = new GameObject("Content", typeof(RectTransform), typeof(Image));
            content.transform.SetParent(root.transform, false);
            var contentRt = (RectTransform)content.transform;
            // Runtime ItemTooltipUI can place a cloned card beside this one for comparison.
            // Keep the authored card at the same dimensions used by that two-card layout.
            PlaceTopLeft(contentRt, 0f, 0f, 320f, 196f);
            var contentImage = content.GetComponent<Image>();
            contentImage.color = new Color(0.08f, 0.08f, 0.1f, 0.95f);
            // The tooltip must never intercept pointer events, or hovering it would fire the slot's exit.
            contentImage.raycastTarget = false;

            TextMeshProUGUI nameText = CreateText(content.transform, "NameText", 18f, TextAlignmentOptions.TopLeft);
            nameText.fontStyle = FontStyles.Bold;
            PlaceTopLeft((RectTransform)nameText.transform, 16f, -12f, 288f, 48f);

            TextMeshProUGUI bodyText = CreateText(content.transform, "BodyText", 14f, TextAlignmentOptions.TopLeft);
            PlaceTopLeft((RectTransform)bodyText.transform, 16f, -68f, 288f, 112f);

            var tooltip = root.AddComponent<ItemTooltipUI>();
            var so = new SerializedObject(tooltip);
            SetReference(so, "content", content);
            SetReference(so, "nameText", nameText);
            SetReference(so, "bodyText", bodyText);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ItemSlotUI LoadOrCreateItemSlotPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(SlotPrefabPath);
            if (existing != null)
            {
                return existing.GetComponent<ItemSlotUI>();
            }

            var root = new GameObject("ItemSlot", typeof(RectTransform), typeof(Image));
            ((RectTransform)root.transform).sizeDelta = new Vector2(64f, 64f);
            var backgroundImage = root.GetComponent<Image>();
            backgroundImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(root.transform, false);
            var iconRt = (RectTransform)iconGo.transform;
            iconRt.anchorMin = Vector2.zero;
            iconRt.anchorMax = Vector2.one;
            iconRt.offsetMin = new Vector2(4f, 4f);
            iconRt.offsetMax = new Vector2(-4f, -4f);
            var iconImage = iconGo.GetComponent<Image>();
            iconImage.raycastTarget = false;
            iconImage.enabled = false;

            TextMeshProUGUI labelText = CreateText(root.transform, "Label", 11f, TextAlignmentOptions.Bottom);
            var labelRt = (RectTransform)labelText.transform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(2f, 2f);
            labelRt.offsetMax = new Vector2(-2f, -2f);

            var slotUi = root.AddComponent<ItemSlotUI>();
            var so = new SerializedObject(slotUi);
            SetReference(so, "background", backgroundImage);
            SetReference(so, "icon", iconImage);
            SetReference(so, "label", labelText);
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, SlotPrefabPath);
            Object.DestroyImmediate(root);
            return prefab != null ? prefab.GetComponent<ItemSlotUI>() : null;
        }

        private static void ConfigureGrid(GridLayoutGroup grid, Vector2 cellSize, int columns)
        {
            grid.cellSize = cellSize;
            grid.spacing = new Vector2(8f, 8f);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
        }

        // Internal so other builder menus (e.g. Build Town Scene) can create matching labels.
        internal static TextMeshProUGUI CreateText(Transform parent, string name, float fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = string.Empty;
            text.fontSize = fontSize;
            text.alignment = alignment;
            // Design system (2026-08-08): primary ash text instead of pure white.
            text.color = AshenVeil.UI.UiTheme.TextPrimary;
            text.raycastTarget = false;
            return text;
        }

        private static void PlaceTopLeft(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(width, height);
        }

        internal static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        internal static void SetReference(SerializedObject so, string fieldName, Object value)
        {
            SerializedProperty property = so.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"Serialized field '{fieldName}' not found on {so.targetObject.GetType().Name}; update UiSetupBuilder after renaming fields.");
                return;
            }
            property.objectReferenceValue = value;
        }
    }
}
