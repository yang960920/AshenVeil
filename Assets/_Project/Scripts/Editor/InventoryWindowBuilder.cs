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
    /// Rebuilds the Inventory + Equipment window to the REVISED Claude Design section-08 layout
    /// (owner direction 2026-08-09, screenshot-confirmed "forge" look): the six equipment slots
    /// sit AROUND a center character mannequin with thin connector lines and labels below each
    /// slot, headings glow in muted forge gold with trailing rules, dividers carry a rotated
    /// diamond ornament, the window wears the darker forge fill with corner rivets, and bag
    /// cells show rarity as border + corner diamond marker. Menu: AshenVeil > Setup >
    /// Build Inventory Window Layout.
    /// Geometry (1920x1080 reference units): right-anchored 648-wide window (48 side / 56
    /// top+bottom margins), 26/30 padding, equipment zone 586x354 with slots at the prototype's
    /// exact coordinates (Weapon 96,84 / Amulet 96,174 left; Armor 420,40 / Gloves 420,130 /
    /// Ring 420,220 right; Boots 258,262 bottom-center), 6x4 bag at 72px cells / 11px gaps,
    /// bottom-anchored footer hints.
    /// The mannequin Image auto-upgrades from Assets/_Project/Art/UI/Mannequin_Character.png
    /// once the owner delivers a transparent cutout (2:3, e.g. 480x720); until then it stays
    /// disabled and the layout reads fine without it.
    /// In-place and idempotent: CharacterPanel/Window, all serialized references and the
    /// hand-added UiWindowDrag survive; slot widgets stay runtime-instantiated -
    /// EquipmentPanelUI fills the new per-slot anchors so an equipped item appears in its own
    /// position around the body.
    /// </summary>
    public static class InventoryWindowBuilder
    {
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatScenePath = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string ItemSlotPrefabPath = "Assets/_Project/Prefabs/UI/ItemSlot.prefab";
        private const string MannequinArtPath = "Assets/_Project/Art/UI/Mannequin_Character.png";

        // Section-08 geometry (reference units; the window stretches vertically with the canvas).
        private const float WindowWidth = 648f;
        private const float SideMargin = 48f;
        private const float VerticalMargin = 56f;
        private const float PadX = 30f;
        private const float ContentWidth = WindowWidth - 2f - PadX * 2f; // 586 (1px border each side)
        private const float Cell = 72f;
        private const float Gap = 11f;

        // Forge palette (section-08 local colors; deliberately NOT global UiTheme tokens - the
        // rest of the UI keeps the R1 set, this window uses the design's warmer variant).
        private static readonly Color WindowFill = new Color32(0x18, 0x14, 0x10, 0xFA);
        private static readonly Color WindowBorder = new Color32(0x3A, 0x2E, 0x20, 0xFF);
        private static readonly Color RivetColor = new Color32(0x6B, 0x52, 0x33, 0xFF);
        private static readonly Color TitleColor = new Color32(0xED, 0xE3, 0xCF, 0xFF);
        private static readonly Color ChipFill = new Color32(0x21, 0x1B, 0x15, 0xFF);
        private static readonly Color ChipBorder = new Color32(0x4A, 0x3A, 0x28, 0xFF);
        private static readonly Color ChipText = new Color32(0xC9, 0xBE, 0xA6, 0xFF);
        private static readonly Color HeadingGold = new Color32(0x9C, 0x7B, 0x4A, 0xFF);
        private static readonly Color RuleGold = new Color(0.612f, 0.482f, 0.29f, 0.35f);      // rgba(156,123,74,.35)
        private static readonly Color RuleGoldSoft = new Color(0.612f, 0.482f, 0.29f, 0.3f);
        private static readonly Color OrnamentGold = new Color32(0x9C, 0x7B, 0x4A, 0xFF);
        private static readonly Color ArchFill = new Color32(0x13, 0x10, 0x0C, 0xFF);
        private static readonly Color CounterColor = new Color32(0x8C, 0x72, 0x48, 0xFF);
        private static readonly Color HintsColor = new Color32(0x8C, 0x83, 0x75, 0xFF);
        private static readonly Color SlotLabelColor = new Color32(0xC9, 0xBE, 0xA6, 0xFF);
        private static readonly Color SlotFill = new Color32(0x10, 0x0E, 0x0B, 0xFF);

        [MenuItem("AshenVeil/Setup/Build Inventory Window Layout")]
        public static void BuildInventoryWindowLayout()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Inventory Window Layout must run in Edit Mode, not Play Mode.");
                return;
            }

            RestyleSlotPrefab();
            RebuildInSceneAtPath(TownScenePath);
            RebuildInSceneAtPath(CombatScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Inventory window rebuilt to the revised section-08 mannequin layout in both gameplay scenes "
                + "(forge window chrome, slots around the character, connector lines, rarity markers, ornamented dividers).");
        }

        // ---- ItemSlot prefab: below-slot label + rotated-diamond rarity marker ----

        private static void RestyleSlotPrefab()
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
                    background.color = SlotFill;
                }

                var label = root.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    // Design: the label hangs BELOW the slot (equipment names around the
                    // mannequin); bag slots leave it empty so nothing shows there.
                    var rt = (RectTransform)label.transform;
                    rt.anchorMin = new Vector2(0f, 0f);
                    rt.anchorMax = new Vector2(1f, 0f);
                    rt.pivot = new Vector2(0.5f, 1f);
                    rt.anchoredPosition = new Vector2(0f, -5f);
                    rt.sizeDelta = new Vector2(44f, 14f); // wider than the slot; nowrap centered
                    label.fontSize = 9.5f;
                    label.alignment = TextAlignmentOptions.Center;
                    label.color = SlotLabelColor;
                    label.textWrappingMode = TextWrappingModes.NoWrap;
                    label.overflowMode = TextOverflowModes.Overflow;
                }

                // Rotated-diamond rarity marker (top-right corner).
                Transform markerTr = root.transform.Find("Marker");
                GameObject markerGo = markerTr != null ? markerTr.gameObject : null;
                if (markerGo == null)
                {
                    markerGo = new GameObject("Marker", typeof(RectTransform), typeof(Image));
                    markerGo.transform.SetParent(root.transform, false);
                }
                var markerRt = (RectTransform)markerGo.transform;
                markerRt.anchorMin = new Vector2(1f, 1f);
                markerRt.anchorMax = new Vector2(1f, 1f);
                markerRt.pivot = new Vector2(0.5f, 0.5f);
                markerRt.anchoredPosition = new Vector2(-9f, -9f);
                markerRt.sizeDelta = new Vector2(7f, 7f);
                markerRt.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var markerImage = markerGo.GetComponent<Image>();
                markerImage.raycastTarget = false;
                markerImage.enabled = false; // ItemSlotUI enables it for Magic/Rare/Relic

                var slotUi = root.GetComponent<ItemSlotUI>();
                if (slotUi != null)
                {
                    var so = new SerializedObject(slotUi);
                    so.FindProperty("emptyColor").colorValue = SlotFill;
                    UiSetupBuilder.SetReference(so, "rarityMarker", markerImage);
                    so.ApplyModifiedPropertiesWithoutUndo();
                }

                PrefabUtility.SaveAsPrefabAsset(root, ItemSlotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ---- scenes ----

        private static void RebuildInSceneAtPath(string scenePath)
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
                if (RebuildInScene(scene))
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"Inventory window layout rebuilt: {scenePath}");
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

        private static bool RebuildInScene(Scene scene)
        {
            InventoryPanelUI panel = FindComponent<InventoryPanelUI>(scene);
            EquipmentPanelUI equipPanel = FindComponent<EquipmentPanelUI>(scene);
            if (panel == null || equipPanel == null)
            {
                Debug.LogError($"No Inventory/Equipment panel in '{scene.name}'; run Build Gameplay HUD first.");
                return false;
            }

            Transform window = panel.transform.Find("Window");
            if (window == null)
            {
                Debug.LogError($"CharacterPanel in '{scene.name}' has no Window child; run Build Gameplay HUD first.");
                return false;
            }

            var titleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSetupBuilder.CinzelRegularAssetPath);
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSetupBuilder.SansKrAssetPath);

            // Yesterday's strip-layout leftovers that the revised design replaces outright.
            RemoveChild(window, "Divider1");
            RemoveChild(window, "Divider2");
            RemoveChild(window, "FooterDivider");

            // ---- window shell: forge fill, single border line, corner rivets ----
            var wrt = (RectTransform)window;
            wrt.anchorMin = new Vector2(1f, 0f);
            wrt.anchorMax = new Vector2(1f, 1f);
            wrt.pivot = new Vector2(1f, 0.5f);
            wrt.anchoredPosition = new Vector2(-SideMargin, 0f);
            wrt.sizeDelta = new Vector2(WindowWidth, -VerticalMargin * 2f);
            var windowImage = window.GetComponent<Image>();
            if (windowImage != null)
            {
                windowImage.color = WindowFill;
            }
            var windowOutline = window.GetComponent<Outline>();
            if (windowOutline != null)
            {
                windowOutline.effectColor = WindowBorder;
            }
            BuildRivets(window);

            // ---- title row ----
            var title = FindText(window, "InventoryTitle");
            if (title != null)
            {
                PlaceTopLeft((RectTransform)title.transform, PadX, -24f, 360f, 36f);
                title.fontSize = 27f;
                title.characterSpacing = 24f; // ~.24em
                title.alignment = TextAlignmentOptions.TopLeft;
                title.color = TitleColor;
                if (titleFont != null)
                {
                    title.font = titleFont;
                }
            }
            BuildKeyChip(window, bodyFont);
            Button close = BuildCloseButton(window, bodyFont);

            // ---- header ornament row (rule + rotated diamond + rule) ----
            BuildOrnamentRow(window, "HeaderOrnament", -70f, 7f, ornamentBorder: true);

            // ---- equipment heading + trailing rule ----
            var equipTitle = FindText(window, "EquipmentTitle");
            if (equipTitle != null)
            {
                StyleHeading(equipTitle, bodyFont);
                PlaceTopLeft((RectTransform)equipTitle.transform, PadX, -92f, 260f, 18f);
            }
            BuildRule(window, "EquipHeadingRule", 250f, -100f, PadX + ContentWidth - 250f, RuleGoldSoft);

            // ---- equipment zone: mannequin + connectors + per-slot anchors ----
            Transform zone = window.Find("EquipmentSlots");
            if (zone == null)
            {
                var zoneGo = new GameObject("EquipmentSlots", typeof(RectTransform));
                zoneGo.transform.SetParent(window, false);
                zone = zoneGo.transform;
            }
            PlaceTopLeft((RectTransform)zone, PadX, -118f, ContentWidth, 354f);
            var legacyGrid = zone.GetComponent<GridLayoutGroup>();
            if (legacyGrid != null)
            {
                // The zone is absolute-positioned now; a layout group would stack the anchors.
                Object.DestroyImmediate(legacyGrid);
            }
            BuildEquipmentZone(zone, equipPanel);

            // ---- bag heading + counter + trailing rule ----
            TextMeshProUGUI bagTitle = FindText(window, "BagTitle");
            if (bagTitle == null)
            {
                bagTitle = CreateText(window, "BagTitle", 12f, TextAlignmentOptions.TopLeft);
            }
            StyleHeading(bagTitle, bodyFont);
            PlaceTopLeft((RectTransform)bagTitle.transform, PadX, -492f, 170f, 18f);

            TextMeshProUGUI bagCounter = FindText(window, "BagCounter");
            if (bagCounter == null)
            {
                bagCounter = CreateText(window, "BagCounter", 11f, TextAlignmentOptions.TopLeft);
            }
            PlaceTopLeft((RectTransform)bagCounter.transform, PadX + 165f, -494f, 100f, 16f);
            bagCounter.fontSize = 11f;
            bagCounter.alignment = TextAlignmentOptions.TopLeft;
            bagCounter.color = CounterColor;
            if (bodyFont != null)
            {
                bagCounter.font = bodyFont;
            }
            BuildRule(window, "BagHeadingRule", 285f, -500f, PadX + ContentWidth - 285f, RuleGoldSoft);

            // ---- bag grid ----
            Transform invGrid = window.Find("InventoryGrid");
            if (invGrid != null)
            {
                PlaceTopLeft((RectTransform)invGrid, PadX, -520f, Cell * 6f + Gap * 5f, Cell * 4f + Gap * 3f);
                var grid = invGrid.GetComponent<GridLayoutGroup>();
                if (grid != null)
                {
                    grid.cellSize = new Vector2(Cell, Cell);
                    grid.spacing = new Vector2(Gap, Gap);
                    grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
                    grid.startAxis = GridLayoutGroup.Axis.Horizontal;
                    grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                    grid.constraintCount = 6;
                }
            }

            // ---- footer: ornament row + input hints (bottom-anchored) ----
            BuildFooterOrnament(window, 66f);
            TextMeshProUGUI hints = FindText(window, "HintsText");
            if (hints == null)
            {
                hints = CreateText(window, "HintsText", 12f, TextAlignmentOptions.MidlineLeft);
            }
            var hintsRt = (RectTransform)hints.transform;
            hintsRt.anchorMin = new Vector2(0f, 0f);
            hintsRt.anchorMax = new Vector2(0f, 0f);
            hintsRt.pivot = new Vector2(0f, 0f);
            hintsRt.anchoredPosition = new Vector2(PadX, 20f);
            hintsRt.sizeDelta = new Vector2(ContentWidth, 38f);
            hints.fontSize = 12f;
            hints.alignment = TextAlignmentOptions.MidlineLeft;
            hints.color = HintsColor;
            if (bodyFont != null)
            {
                hints.font = bodyFont;
            }

            // ---- wiring ----
            var so = new SerializedObject(panel);
            UiSetupBuilder.SetReference(so, "closeButton", close);
            UiSetupBuilder.SetReference(so, "bagTitleText", bagTitle);
            UiSetupBuilder.SetReference(so, "bagCounterText", bagCounter);
            UiSetupBuilder.SetReference(so, "hintsText", hints);
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        /// <summary>
        /// The mannequin backdrop, the character image (auto-upgrades when the cutout PNG
        /// exists), the five connector lines and the six 72px slot anchors at the prototype's
        /// coordinates - then wires EquipmentPanelUI.slotAnchors in EquipmentSlot enum order.
        /// </summary>
        private static void BuildEquipmentZone(Transform zone, EquipmentPanelUI equipPanel)
        {
            // Dark backdrop behind the figure (flat stand-in for the design's peaked arch).
            RectTransform backdrop = EnsureChildRect(zone, "MannequinBackdrop");
            PlaceTopLeft(backdrop, 218f, -4f, 152f, 326f);
            var backdropImage = backdrop.GetComponent<Image>();
            if (backdropImage == null)
            {
                backdropImage = backdrop.gameObject.AddComponent<Image>();
            }
            backdropImage.color = ArchFill;
            backdropImage.raycastTarget = false;
            backdrop.SetAsFirstSibling();

            // Character render: enabled only once the transparent cutout is delivered.
            RectTransform figure = EnsureChildRect(zone, "MannequinImage");
            PlaceTopLeft(figure, 174f, -2f, 240f, 360f);
            var figureImage = figure.GetComponent<Image>();
            if (figureImage == null)
            {
                figureImage = figure.gameObject.AddComponent<Image>();
            }
            var mannequin = AssetDatabase.LoadAssetAtPath<Sprite>(MannequinArtPath);
            figureImage.sprite = mannequin;
            figureImage.preserveAspect = true;
            figureImage.raycastTarget = false;
            figureImage.enabled = mannequin != null;
            figure.SetSiblingIndex(1);

            // Connector lines (Boots has none by design).
            BuildZoneRule(zone, "Connector_Weapon", 170f, -120f, 62f);
            BuildZoneRule(zone, "Connector_Amulet", 170f, -210f, 88f);
            BuildZoneRule(zone, "Connector_Armor", 333f, -76f, 85f);
            BuildZoneRule(zone, "Connector_Gloves", 356f, -166f, 62f);
            BuildZoneRule(zone, "Connector_Ring", 326f, -256f, 92f);

            // Slot anchors, indexed by EquipmentSlot enum value (Weapon 0 .. Ring 5).
            RectTransform[] anchors =
            {
                EnsureAnchor(zone, "Anchor_Weapon", 96f, -84f),
                EnsureAnchor(zone, "Anchor_Armor", 420f, -40f),
                EnsureAnchor(zone, "Anchor_Gloves", 420f, -130f),
                EnsureAnchor(zone, "Anchor_Boots", 258f, -262f),
                EnsureAnchor(zone, "Anchor_Amulet", 96f, -174f),
                EnsureAnchor(zone, "Anchor_Ring", 420f, -220f),
            };

            var so = new SerializedObject(equipPanel);
            SerializedProperty list = so.FindProperty("slotAnchors");
            list.arraySize = anchors.Length;
            for (int i = 0; i < anchors.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = anchors[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform EnsureAnchor(Transform zone, string name, float x, float y)
        {
            RectTransform anchor = EnsureChildRect(zone, name);
            PlaceTopLeft(anchor, x, y, Cell, Cell);
            return anchor;
        }

        /// <summary>4 corner rivets (built-in Knob circle sprite, forge bronze).</summary>
        private static void BuildRivets(Transform window)
        {
            Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            var corners = new (string name, Vector2 anchor, Vector2 pos)[]
            {
                ("Rivet_TL", new Vector2(0f, 1f), new Vector2(8f, -8f)),
                ("Rivet_TR", new Vector2(1f, 1f), new Vector2(-8f, -8f)),
                ("Rivet_BL", new Vector2(0f, 0f), new Vector2(8f, 8f)),
                ("Rivet_BR", new Vector2(1f, 0f), new Vector2(-8f, 8f)),
            };
            foreach (var (name, anchor, pos) in corners)
            {
                RectTransform rivet = EnsureChildRect(window, name);
                rivet.anchorMin = anchor;
                rivet.anchorMax = anchor;
                rivet.pivot = new Vector2(0.5f, 0.5f);
                rivet.anchoredPosition = pos;
                rivet.sizeDelta = new Vector2(6f, 6f);
                var image = rivet.GetComponent<Image>();
                if (image == null)
                {
                    image = rivet.gameObject.AddComponent<Image>();
                }
                image.sprite = knob;
                image.color = RivetColor;
                image.raycastTarget = false;
            }
        }

        private static void BuildKeyChip(Transform window, TMP_FontAsset bodyFont)
        {
            RectTransform chip = EnsureChildRect(window, "KeyChip");
            PlaceTopLeft(chip, 320f, -28f, 24f, 22f);
            var chipImage = chip.GetComponent<Image>();
            if (chipImage == null)
            {
                chipImage = chip.gameObject.AddComponent<Image>();
            }
            chipImage.color = ChipFill;
            chipImage.raycastTarget = false;
            var chipOutline = chip.GetComponent<Outline>();
            if (chipOutline == null)
            {
                chipOutline = chip.gameObject.AddComponent<Outline>();
            }
            chipOutline.effectColor = ChipBorder;
            chipOutline.effectDistance = new Vector2(1f, -1f);
            chipOutline.useGraphicAlpha = false;

            TextMeshProUGUI keyText = FindText(chip, "KeyText");
            if (keyText == null)
            {
                keyText = CreateText(chip, "KeyText", 11f, TextAlignmentOptions.Center);
                StretchFull((RectTransform)keyText.transform);
            }
            keyText.text = "I"; // key glyph, not prose (PotionHudUI "1" precedent)
            keyText.fontSize = 11f;
            keyText.fontStyle = FontStyles.Bold;
            keyText.color = ChipText;
            if (bodyFont != null)
            {
                keyText.font = bodyFont;
            }
        }

        private static Button BuildCloseButton(Transform window, TMP_FontAsset bodyFont)
        {
            Transform existing = window.Find("CloseButton");
            GameObject go = existing != null ? existing.gameObject : null;
            if (go == null)
            {
                go = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(window, false);
            }
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-24f, -24f);
            rt.sizeDelta = new Vector2(30f, 30f);

            var image = go.GetComponent<Image>();
            image.color = ChipFill;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.colors = UiTheme.FlatButtonColors();

            // Static chip border + separate ember focus ring (distance tags tell them apart).
            bool hasBorder = false;
            bool hasRing = false;
            var ringDistance = new Vector2(UiTheme.FocusOutlineSize, -UiTheme.FocusOutlineSize);
            foreach (Outline outline in go.GetComponents<Outline>())
            {
                if (outline.effectDistance == ringDistance)
                {
                    hasRing = true;
                    outline.effectColor = UiTheme.FocusRing;
                    outline.enabled = false;
                }
                else
                {
                    hasBorder = true;
                    outline.effectColor = ChipBorder;
                    outline.effectDistance = new Vector2(1f, -1f);
                    outline.enabled = true;
                }
            }
            if (!hasBorder)
            {
                var border = go.AddComponent<Outline>();
                border.effectColor = ChipBorder;
                border.effectDistance = new Vector2(1f, -1f);
                border.useGraphicAlpha = false;
            }
            if (!hasRing)
            {
                var ring = go.AddComponent<Outline>();
                ring.effectColor = UiTheme.FocusRing;
                ring.effectDistance = ringDistance;
                ring.useGraphicAlpha = false;
                ring.enabled = false;
            }
            if (go.GetComponent<UiButtonFocusOutline>() == null)
            {
                go.AddComponent<UiButtonFocusOutline>();
            }

            TextMeshProUGUI label = FindText(rt, "Label");
            if (label == null)
            {
                label = CreateText(rt, "Label", 14f, TextAlignmentOptions.Center);
                StretchFull((RectTransform)label.transform);
            }
            label.text = "×"; // window-close glyph (U+00D7), not prose
            label.fontSize = 14f;
            label.color = ChipText;
            if (bodyFont != null)
            {
                label.font = bodyFont;
            }
            return button;
        }

        /// <summary>Divider row: two rules meeting a rotated-diamond ornament in the center.</summary>
        private static void BuildOrnamentRow(Transform window, string baseName, float y, float diamondSize, bool ornamentBorder)
        {
            float center = PadX + ContentWidth * 0.5f;
            float gapEachSide = 10f + diamondSize;
            BuildRule(window, baseName + "_RuleL", PadX, y, center - gapEachSide - PadX, RuleGold);
            BuildRule(window, baseName + "_RuleR", center + gapEachSide, y, PadX + ContentWidth - (center + gapEachSide), RuleGold);

            RectTransform diamond = EnsureChildRect(window, baseName + "_Diamond");
            diamond.anchorMin = new Vector2(0f, 1f);
            diamond.anchorMax = new Vector2(0f, 1f);
            diamond.pivot = new Vector2(0.5f, 0.5f);
            diamond.anchoredPosition = new Vector2(center, y);
            diamond.sizeDelta = new Vector2(diamondSize, diamondSize);
            diamond.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var image = diamond.GetComponent<Image>();
            if (image == null)
            {
                image = diamond.gameObject.AddComponent<Image>();
            }
            image.color = OrnamentGold;
            image.raycastTarget = false;
            if (ornamentBorder)
            {
                var edge = diamond.GetComponent<Outline>();
                if (edge == null)
                {
                    edge = diamond.gameObject.AddComponent<Outline>();
                }
                edge.effectColor = new Color(0f, 0f, 0f, 0.6f);
                edge.effectDistance = new Vector2(1f, -1f);
                edge.useGraphicAlpha = false;
            }
        }

        /// <summary>Footer ornament: bottom-anchored rules + small flat diamond.</summary>
        private static void BuildFooterOrnament(Transform window, float yFromBottom)
        {
            float center = PadX + ContentWidth * 0.5f;
            float gapEachSide = 10f + 5f;
            var parts = new (string name, float x, float width)[]
            {
                ("FooterOrnament_RuleL", PadX, center - gapEachSide - PadX),
                ("FooterOrnament_RuleR", center + gapEachSide, PadX + ContentWidth - (center + gapEachSide)),
            };
            foreach (var (name, x, width) in parts)
            {
                RectTransform rule = EnsureChildRect(window, name);
                rule.anchorMin = new Vector2(0f, 0f);
                rule.anchorMax = new Vector2(0f, 0f);
                rule.pivot = new Vector2(0f, 0.5f);
                rule.anchoredPosition = new Vector2(x, yFromBottom);
                rule.sizeDelta = new Vector2(width, 1f);
                var image = rule.GetComponent<Image>();
                if (image == null)
                {
                    image = rule.gameObject.AddComponent<Image>();
                }
                image.color = RuleGold;
                image.raycastTarget = false;
            }

            RectTransform diamond = EnsureChildRect(window, "FooterOrnament_Diamond");
            diamond.anchorMin = new Vector2(0f, 0f);
            diamond.anchorMax = new Vector2(0f, 0f);
            diamond.pivot = new Vector2(0.5f, 0.5f);
            diamond.anchoredPosition = new Vector2(center, yFromBottom);
            diamond.sizeDelta = new Vector2(5f, 5f);
            diamond.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var diamondImage = diamond.GetComponent<Image>();
            if (diamondImage == null)
            {
                diamondImage = diamond.gameObject.AddComponent<Image>();
            }
            diamondImage.color = new Color(0.612f, 0.482f, 0.29f, 0.4f);
            diamondImage.raycastTarget = false;
        }

        private static void StyleHeading(TMP_Text heading, TMP_FontAsset bodyFont)
        {
            heading.fontSize = 12f;
            heading.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            heading.characterSpacing = 30f; // ~.3em
            heading.color = HeadingGold;
            heading.alignment = TextAlignmentOptions.TopLeft;
            if (bodyFont != null)
            {
                heading.font = bodyFont;
            }
        }

        // ---- shared helpers ----

        /// <summary>1px horizontal rule inside the WINDOW (top-left coordinates).</summary>
        private static void BuildRule(Transform window, string name, float x, float y, float width, Color color)
        {
            RectTransform rule = EnsureChildRect(window, name);
            PlaceTopLeft(rule, x, y, Mathf.Max(width, 0f), 1f);
            var image = rule.GetComponent<Image>();
            if (image == null)
            {
                image = rule.gameObject.AddComponent<Image>();
            }
            image.color = color;
            image.raycastTarget = false;
        }

        /// <summary>1px connector line inside the equipment ZONE.</summary>
        private static void BuildZoneRule(Transform zone, string name, float x, float y, float width)
        {
            RectTransform rule = EnsureChildRect(zone, name);
            PlaceTopLeft(rule, x, y, width, 1f);
            var image = rule.GetComponent<Image>();
            if (image == null)
            {
                image = rule.gameObject.AddComponent<Image>();
            }
            image.color = RuleGold;
            image.raycastTarget = false;
        }

        private static void RemoveChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                Object.DestroyImmediate(child.gameObject);
            }
        }

        private static T FindComponent<T>(Scene scene) where T : Component
        {
            foreach (GameObject rootGo in scene.GetRootGameObjects())
            {
                T found = rootGo.GetComponentInChildren<T>(true);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static TextMeshProUGUI FindText(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            return child != null ? child.GetComponent<TextMeshProUGUI>() : null;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, float fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = string.Empty;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = UiTheme.TextPrimary;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform EnsureChildRect(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return (RectTransform)existing;
            }
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void PlaceTopLeft(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(width, height);
        }
    }
}
