using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click waypoint fast-travel setup (owner request 2026-07-29). Menu: AshenVeil > Setup >
    /// Build Waypoint System, in order:
    ///   1. Creates/refreshes the WaypointData assets (town + the three 02_Dungeon01 safe rooms)
    ///      and the WaypointCatalog under ScriptableObjects/World/Waypoints/. Dungeon waypoints
    ///      are named by ACTUAL depth (GridLayoutModel.WaypointRoomsByDepth over the baked
    ///      layout config): shallowest = Entrance, middle = Depths, deepest = Far Depths.
    ///   2. Town scene: adds the WaypointSelectPanel under HUD_Canvas and a Town_Waypoint node at
    ///      a spot physically separate from the Waystone_To_Dungeon01 direct portal (which is NOT
    ///      touched - portals and waypoints are different systems).
    ///   3. Dungeon scene: adds the panel and REPLACES the three Gateway_ToTown_R* ScenePortal
    ///      placeholders (safe-room boxes) with Waypoint_Dungeon01_R* nodes at the same spots.
    ///      Waystone_To_Dungeon01 / Portal_To_Town and every other ScenePortal stay untouched.
    ///
    /// Editor-safety mirrors LoadingSetupBuilder: no dialogs, never switches the active scene
    /// (in-place edit when a target scene is open, additive open/save/close otherwise), and every
    /// step is idempotent - re-running refreshes wiring without duplicating panels, nodes,
    /// colliders or components.
    /// </summary>
    public static class WaypointSetupBuilder
    {
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatScenePath = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string TownSceneName = "01_Town";
        private const string CombatSceneName = "02_Dungeon01_RuinedOutskirts";

        private const string WaypointFolder = "Assets/_Project/ScriptableObjects/World/Waypoints";
        private const string CatalogPath = WaypointFolder + "/WaypointCatalog.asset";
        private const string LayoutConfigPath = "Assets/_Project/ScriptableObjects/World/DungeonLayout_Demo01.asset";

        private const string PanelName = "WaypointSelectPanel";
        private const string TownNodeName = "Town_Waypoint";
        private const string DungeonNodePrefix = "Waypoint_Dungeon01_R";
        private const string LegacyGatewayPrefix = "Gateway_ToTown_R";

        // Town node placed south-center, well away from the Waystone (12,0) and the healer (-10,0)
        // so the two travel systems can never be confused for one another.
        private static readonly Vector3 TownNodePosition = new Vector3(0f, -7f, 0f);

        // Grid world placement, mirrored from DungeonGridBuilder (GridWestWorldX / corridor rows).
        private const int GridWestWorldX = 28;
        private const int CorridorFloorMinY = -1;

        // Waypoint look: teal/cyan crystal placeholder - deliberately NOT the portal's ember
        // gateway art or its blue box, so the two systems read differently at a glance.
        // Superseded by the delivered plate art below whenever both files exist (auto-upgrade,
        // TownSceneBuilder pattern); the teal box remains the fallback so a re-run never
        // regresses a scene to empty sprites.
        private static readonly Color NodeColor = new Color(0.25f, 0.85f, 0.8f, 0.95f);
        private static readonly Vector3 NodeVisualScale = new Vector3(1.1f, 1.7f, 1f);
        private static readonly Vector2 NodeTriggerSize = new Vector2(1.6f, 1.6f);

        // Delivered plate art (owner 2026-08-08): a flat rune plate on the floor. Closed = dormant
        // stone, Open = lit blue runes. The import PPU sets the world size; the builder bakes the
        // state matching the waypoint's default unlock and WaypointVisual swaps it live at runtime.
        private const string ClosedArtPath = "Assets/_Project/Art/Environment/Waypoint_Closed.png";
        private const string OpenArtPath = "Assets/_Project/Art/Environment/Waypoint_Open.png";

        // Floor decal: above the ground/road/walls tilemaps and the boss gate (-10/-9/-5/-4),
        // below every prop and the player at 0, so the player always walks OVER the plate.
        private const int PlateSortingOrder = -3;

        // ArrivalPoint sits south of the node: outside the 1.6-tall trigger (bottom edge -0.8)
        // but inside the layout's guaranteed pillar-free ring around the waypoint cell, so an
        // arriving player can neither re-trigger the node nor land inside a pillar.
        private static readonly Vector3 ArrivalLocalOffset = new Vector3(0f, -1.45f, 0f);

        // Row/close button fills in the dialogue button tone (TownSceneBuilder.CreateFramedButton).
        private static readonly Color RowFillColor = new Color(0.17f, 0.16f, 0.15f, 1f);

        [MenuItem("AshenVeil/Setup/Build Waypoint System")]
        public static void BuildWaypointSystem()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Waypoint System must run in Edit Mode, not Play Mode.");
                return;
            }

            WaypointAssets assets = EnsureWaypointAssets();
            if (assets == null)
            {
                return;
            }

            WireSceneAtPath(TownScenePath, assets);
            WireSceneAtPath(CombatScenePath, assets);
            Debug.Log("AshenVeil waypoint system built: 4 WaypointData assets + catalog, town node + panel, "
                + "3 dungeon gateway placeholders replaced by waypoint nodes (depth-ordered names). "
                + "Direct portals (Waystone_To_Dungeon01 / Portal_To_Town) untouched.");
        }

        // ---- assets ----

        private sealed class WaypointAssets
        {
            public WaypointCatalog Catalog;
            public WaypointData Town;
            public WaypointData[] DungeonByDepth; // [0] entrance, [1] depths, [2] far depths
        }

        /// <summary>
        /// Creates/updates the waypoint definition assets in place (stable GUIDs, so scene
        /// references survive re-runs). Ids and keys are the save/localization contract - the
        /// depth ORDER decides which safe room each asset lands on, not the other way around.
        /// </summary>
        private static WaypointAssets EnsureWaypointAssets()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/World"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "World");
            }
            if (!AssetDatabase.IsValidFolder(WaypointFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects/World", "Waypoints");
            }

            WaypointData town = EnsureWaypointAsset("Waypoint_Town",
                "town", TownSceneName, "ui.waypoint.town", 0, defaultUnlocked: true);
            WaypointData entrance = EnsureWaypointAsset("Waypoint_Dungeon01_Entrance",
                "dungeon01_entrance", CombatSceneName, "ui.waypoint.dungeon01.entrance", 0, defaultUnlocked: false);
            WaypointData depths = EnsureWaypointAsset("Waypoint_Dungeon01_Depths",
                "dungeon01_depths", CombatSceneName, "ui.waypoint.dungeon01.depths", 1, defaultUnlocked: false);
            WaypointData farDepths = EnsureWaypointAsset("Waypoint_Dungeon01_FarDepths",
                "dungeon01_far_depths", CombatSceneName, "ui.waypoint.dungeon01.far_depths", 2, defaultUnlocked: false);

            var catalog = AssetDatabase.LoadAssetAtPath<WaypointCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<WaypointCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            var so = new SerializedObject(catalog);
            SerializedProperty list = so.FindProperty("waypoints");
            list.arraySize = 4;
            list.GetArrayElementAtIndex(0).objectReferenceValue = town;
            list.GetArrayElementAtIndex(1).objectReferenceValue = entrance;
            list.GetArrayElementAtIndex(2).objectReferenceValue = depths;
            list.GetArrayElementAtIndex(3).objectReferenceValue = farDepths;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            return new WaypointAssets
            {
                Catalog = catalog,
                Town = town,
                DungeonByDepth = new[] { entrance, depths, farDepths },
            };
        }

        private static WaypointData EnsureWaypointAsset(string assetName, string id, string sceneName,
            string nameKey, int sortOrder, bool defaultUnlocked)
        {
            string path = $"{WaypointFolder}/{assetName}.asset";
            var data = AssetDatabase.LoadAssetAtPath<WaypointData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<WaypointData>();
                AssetDatabase.CreateAsset(data, path);
            }
            var so = new SerializedObject(data);
            so.FindProperty("waypointId").stringValue = id;
            so.FindProperty("sceneName").stringValue = sceneName;
            so.FindProperty("displayNameKey").stringValue = nameKey;
            so.FindProperty("sortOrder").intValue = sortOrder;
            so.FindProperty("defaultUnlocked").boolValue = defaultUnlocked;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
            return data;
        }

        /// <summary>
        /// The three dungeon WaypointData assets in depth order (entrance/depths/far depths),
        /// creating them if needed - shared with DungeonGridBuilder so a grid re-bake reproduces
        /// the same nodes.
        /// </summary>
        internal static WaypointData[] EnsureDungeonWaypointAssetsOrdered()
        {
            WaypointAssets assets = EnsureWaypointAssets();
            return assets != null ? assets.DungeonByDepth : null;
        }

        // ---- scene wiring ----

        private static void WireSceneAtPath(string scenePath, WaypointAssets assets)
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
                bool changed = scenePath == TownScenePath
                    ? WireTownScene(scene, assets)
                    : WireDungeonScene(scene, assets);
                if (changed)
                {
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"Waypoint system wired and saved: {scenePath}");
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

        private static bool WireTownScene(Scene scene, WaypointAssets assets)
        {
            bool changed = EnsureSelectPanel(scene, assets.Catalog, out WaypointSelectUI ui);

            GameObject node = FindInScene(scene, TownNodeName);
            if (node == null)
            {
                CreateWaypointNode(TownNodeName, TownNodePosition, null, scene, assets.Town, ui);
                changed = true;
            }
            else
            {
                changed |= EnsureNodeWiring(node, assets.Town, ui);
            }
            return changed;
        }

        private static bool WireDungeonScene(Scene scene, WaypointAssets assets)
        {
            bool changed = EnsureSelectPanel(scene, assets.Catalog, out WaypointSelectUI ui);

            var config = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfig>(LayoutConfigPath);
            if (config == null)
            {
                Debug.LogError($"Dungeon layout config not found: {LayoutConfigPath}; dungeon waypoints not wired.");
                return changed;
            }
            DungeonLayout layout = GridLayoutModel.Generate(config.ToSettings());
            List<DungeonRoom> byDepth = GridLayoutModel.WaypointRoomsByDepth(layout);
            if (byDepth.Count != assets.DungeonByDepth.Length)
            {
                Debug.LogError($"Layout has {byDepth.Count} waypoint rooms but {assets.DungeonByDepth.Length} waypoint assets exist; dungeon waypoints not wired.");
                return changed;
            }

            int offsetX = GridWestWorldX;
            int offsetY = CorridorFloorMinY - layout.entryOpeningMinY;

            for (int i = 0; i < byDepth.Count; i++)
            {
                DungeonRoom room = byDepth[i];
                WaypointData data = assets.DungeonByDepth[i];
                string nodeName = DungeonNodePrefix + room.index;

                GameObject node = FindInScene(scene, nodeName);
                if (node != null)
                {
                    changed |= EnsureNodeWiring(node, data, ui);
                    continue;
                }

                // Replace the legacy ScenePortal gateway placeholder in the same spot; fall back
                // to the layout's computed cell for scenes where it never existed (fresh bakes).
                Vector3 position = new Vector3(offsetX + room.waypointX + 0.5f, offsetY + room.waypointY + 0.5f, 0f);
                Transform parent = null;
                GameObject legacy = FindInScene(scene, LegacyGatewayPrefix + room.index);
                if (legacy != null)
                {
                    position = legacy.transform.position;
                    parent = legacy.transform.parent;
                    Object.DestroyImmediate(legacy);
                }
                else
                {
                    GameObject gridRoot = FindInScene(scene, "DungeonGridField");
                    parent = gridRoot != null ? gridRoot.transform : null;
                }

                CreateWaypointNode(nodeName, position, parent, scene, data, ui);
                changed = true;
            }
            return changed;
        }

        // ---- node construction ----

        /// <summary>
        /// Builds one waypoint node: teal crystal visual (distinct from portals), a trigger sized
        /// so the ArrivalPoint child sits outside it, and a wired WaypointInteractable. Shared
        /// with DungeonGridBuilder for grid re-bakes.
        /// </summary>
        internal static GameObject CreateWaypointNode(string name, Vector3 position, Transform parent,
            Scene scene, WaypointData data, WaypointSelectUI ui)
        {
            var go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            else if (scene.IsValid())
            {
                SceneManager.MoveGameObjectToScene(go, scene);
            }
            go.transform.position = position;

            string squarePath = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            Sprite square = string.IsNullOrEmpty(squarePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(squarePath);

            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(go.transform, false);
            visualGo.transform.localScale = NodeVisualScale;
            var sr = visualGo.AddComponent<SpriteRenderer>();
            sr.sprite = square;
            sr.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            sr.color = NodeColor;
            sr.sortingOrder = 0;

            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = NodeTriggerSize;

            var arrivalGo = new GameObject("ArrivalPoint");
            arrivalGo.transform.SetParent(go.transform, false);
            arrivalGo.transform.localPosition = ArrivalLocalOffset;

            var interactable = go.AddComponent<WaypointInteractable>();
            var so = new SerializedObject(interactable);
            so.FindProperty("waypoint").objectReferenceValue = data;
            so.FindProperty("arrivalPoint").objectReferenceValue = arrivalGo.transform;
            so.FindProperty("selectUi").objectReferenceValue = ui; // null ok - runtime scene search covers re-bakes
            so.ApplyModifiedPropertiesWithoutUndo();

            ApplyPlateArt(go, data);
            return go;
        }

        /// <summary>
        /// Upgrades a node's Visual child from the teal blockout to the delivered plate art and
        /// wires the WaypointVisual state swapper (owner request 2026-08-08: the town plate is
        /// always lit, dungeon plates start dormant and stay lit once discovered). No-op while
        /// either art file is missing. Returns true when something changed.
        /// </summary>
        private static bool ApplyPlateArt(GameObject node, WaypointData data)
        {
            var closed = AssetDatabase.LoadAssetAtPath<Sprite>(ClosedArtPath);
            var open = AssetDatabase.LoadAssetAtPath<Sprite>(OpenArtPath);
            if (closed == null || open == null)
            {
                return false;
            }

            Transform visual = node.transform.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
            if (sr == null)
            {
                Debug.LogError($"'{node.name}' has no Visual child with a SpriteRenderer; delete it and re-run Build Waypoint System.");
                return false;
            }

            bool changed = false;

            // Baked state = the pre-discovery look (town lit, dungeon dormant); WaypointVisual
            // re-applies the live state on scene load, so the bake only has to look right in
            // the editor and on a fresh run's first frame.
            Sprite baked = data != null && data.DefaultUnlocked ? open : closed;
            if (sr.sprite != baked)
            {
                sr.sprite = baked;
                changed = true;
            }
            if (sr.color != Color.white)
            {
                sr.color = Color.white;
                changed = true;
            }
            if (sr.sortingOrder != PlateSortingOrder)
            {
                sr.sortingOrder = PlateSortingOrder;
                changed = true;
            }
            if (visual.localScale != Vector3.one)
            {
                visual.localScale = Vector3.one; // the import PPU sets the world size (art convention)
                changed = true;
            }

            var swap = node.GetComponent<WaypointVisual>();
            if (swap == null)
            {
                swap = node.AddComponent<WaypointVisual>();
                changed = true;
            }
            var so = new SerializedObject(swap);
            SerializedProperty rendererProp = so.FindProperty("plateRenderer");
            SerializedProperty closedProp = so.FindProperty("closedSprite");
            SerializedProperty openProp = so.FindProperty("openSprite");
            if (rendererProp.objectReferenceValue != sr
                || closedProp.objectReferenceValue != closed
                || openProp.objectReferenceValue != open)
            {
                rendererProp.objectReferenceValue = sr;
                closedProp.objectReferenceValue = closed;
                openProp.objectReferenceValue = open;
                so.ApplyModifiedPropertiesWithoutUndo();
                changed = true;
            }
            return changed;
        }

        /// <summary>Re-asserts an existing node's data/arrival/UI wiring. Returns true when something changed.</summary>
        private static bool EnsureNodeWiring(GameObject node, WaypointData data, WaypointSelectUI ui)
        {
            var interactable = node.GetComponent<WaypointInteractable>();
            if (interactable == null)
            {
                Debug.LogError($"'{node.name}' exists but has no WaypointInteractable; delete it and re-run Build Waypoint System.");
                return false;
            }
            bool changed = false;
            var so = new SerializedObject(interactable);
            SerializedProperty waypointProp = so.FindProperty("waypoint");
            if (waypointProp.objectReferenceValue != data)
            {
                waypointProp.objectReferenceValue = data;
                changed = true;
            }
            SerializedProperty arrivalProp = so.FindProperty("arrivalPoint");
            if (arrivalProp.objectReferenceValue == null)
            {
                Transform arrival = node.transform.Find("ArrivalPoint");
                if (arrival == null)
                {
                    var arrivalGo = new GameObject("ArrivalPoint");
                    arrivalGo.transform.SetParent(node.transform, false);
                    arrivalGo.transform.localPosition = ArrivalLocalOffset;
                    arrival = arrivalGo.transform;
                }
                arrivalProp.objectReferenceValue = arrival;
                changed = true;
            }
            SerializedProperty uiProp = so.FindProperty("selectUi");
            if (ui != null && uiProp.objectReferenceValue != ui)
            {
                uiProp.objectReferenceValue = ui;
                changed = true;
            }
            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            changed |= ApplyPlateArt(node, data);
            return changed;
        }

        // ---- select panel ----

        /// <summary>
        /// Ensures the scene has one WaypointSelectPanel under HUD_Canvas, in the healer-dialogue
        /// frame style, with catalog + loading-overlay wiring. Idempotent: an existing panel only
        /// gets missing references re-asserted. Returns true when the scene changed.
        /// </summary>
        private static bool EnsureSelectPanel(Scene scene, WaypointCatalog catalog, out WaypointSelectUI ui)
        {
            ui = null;
            GameObject canvasGo = FindInScene(scene, "HUD_Canvas");
            if (canvasGo == null)
            {
                Debug.LogError($"HUD_Canvas missing in '{scene.name}'; the waypoint panel was not created.");
                return false;
            }
            Transform canvas = canvasGo.transform;

            Transform existing = canvas.Find(PanelName);
            if (existing != null)
            {
                ui = existing.GetComponent<WaypointSelectUI>();
                if (ui == null)
                {
                    Debug.LogError($"'{PanelName}' exists in '{scene.name}' without WaypointSelectUI; delete it and re-run.");
                    return false;
                }
                return EnsurePanelWiring(canvas, ui, catalog);
            }

            ui = BuildSelectPanel(canvas, catalog);
            FixOverlayOrder(canvas);
            return true;
        }

        private static bool EnsurePanelWiring(Transform canvas, WaypointSelectUI ui, WaypointCatalog catalog)
        {
            bool changed = false;
            var so = new SerializedObject(ui);
            SerializedProperty catalogProp = so.FindProperty("catalog");
            if (catalogProp.objectReferenceValue != catalog)
            {
                catalogProp.objectReferenceValue = catalog;
                changed = true;
            }
            SerializedProperty overlayProp = so.FindProperty("loadingOverlay");
            if (overlayProp.objectReferenceValue == null)
            {
                LoadingScreenView overlay = FindLoadingOverlay(canvas);
                if (overlay != null)
                {
                    overlayProp.objectReferenceValue = overlay;
                    changed = true;
                }
            }
            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            return changed;
        }

        private static WaypointSelectUI BuildSelectPanel(Transform canvas, WaypointCatalog catalog)
        {
            var root = new GameObject(PanelName, typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            UiSetupBuilder.StretchFull((RectTransform)root.transform);

            // Dim behind the window; also the object WaypointSelectUI toggles on Open/Close.
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

            Image windowFill = TownSceneBuilder.CreateFramedBox(panel.transform, "Window",
                new Vector2(0f, 0f), new Vector2(600f, 560f), TownSceneBuilder.WindowFillColor, borderWidth: 3f);
            Transform window = windowFill.transform.parent;

            TextMeshProUGUI title = UiSetupBuilder.CreateText(window, "TitleText", 32f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)title.transform, new Vector2(0f, 240f), new Vector2(520f, 44f));

            // Thin rule under the title, matching the healer dialogue.
            var dividerGo = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            dividerGo.transform.SetParent(window, false);
            UiSetupBuilder.PlaceCentered((RectTransform)dividerGo.transform, new Vector2(0f, 214f), new Vector2(520f, 2f));
            dividerGo.GetComponent<Image>().color = TownSceneBuilder.FrameColor;
            dividerGo.GetComponent<Image>().raycastTarget = false;

            // Destination rows stack top-down inside this container.
            var containerGo = new GameObject("RowContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            containerGo.transform.SetParent(window, false);
            UiSetupBuilder.PlaceCentered((RectTransform)containerGo.transform, new Vector2(0f, 30f), new Vector2(520f, 330f));
            var layoutGroup = containerGo.GetComponent<VerticalLayoutGroup>();
            layoutGroup.spacing = 10f;
            layoutGroup.childAlignment = TextAnchor.UpperCenter;
            layoutGroup.childControlWidth = false;
            layoutGroup.childControlHeight = false;
            layoutGroup.childForceExpandWidth = false;
            layoutGroup.childForceExpandHeight = false;

            Button rowTemplate = TownSceneBuilder.CreateFramedButton(containerGo.transform, "RowTemplate",
                Vector2.zero, new Vector2(500f, 54f), RowFillColor, out TextMeshProUGUI rowLabel);
            rowLabel.fontSize = 22f;
            rowTemplate.gameObject.SetActive(false);

            Button closeButton = TownSceneBuilder.CreateFramedButton(window, "CloseButton",
                new Vector2(0f, -240f), new Vector2(300f, 50f), RowFillColor, out TextMeshProUGUI closeLabel);

            var ui = root.AddComponent<WaypointSelectUI>();
            var so = new SerializedObject(ui);
            UiSetupBuilder.SetReference(so, "panelRoot", panel);
            UiSetupBuilder.SetReference(so, "titleText", title);
            UiSetupBuilder.SetReference(so, "rowContainer", containerGo.GetComponent<RectTransform>());
            UiSetupBuilder.SetReference(so, "rowTemplate", rowTemplate);
            UiSetupBuilder.SetReference(so, "closeButton", closeButton);
            UiSetupBuilder.SetReference(so, "closeLabel", closeLabel);
            UiSetupBuilder.SetReference(so, "catalog", catalog);
            LoadingScreenView overlay = FindLoadingOverlay(canvas);
            if (overlay != null)
            {
                UiSetupBuilder.SetReference(so, "loadingOverlay", overlay);
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);
            return ui;
        }

        /// <summary>Death overlay stays above dialogs, the loading overlay above everything (HUD ordering rule).</summary>
        private static void FixOverlayOrder(Transform canvas)
        {
            Transform deathOverlay = canvas.Find("DeathOverlay");
            if (deathOverlay != null)
            {
                deathOverlay.SetAsLastSibling();
            }
            Transform loadingOverlay = canvas.Find("LoadingOverlay");
            if (loadingOverlay != null)
            {
                loadingOverlay.SetAsLastSibling();
            }
        }

        private static LoadingScreenView FindLoadingOverlay(Transform canvas)
        {
            Transform overlay = canvas.Find("LoadingOverlay");
            return overlay != null ? overlay.GetComponent<LoadingScreenView>() : null;
        }

        private static GameObject FindInScene(Scene scene, string name)
        {
            foreach (GameObject rootGo in scene.GetRootGameObjects())
            {
                if (rootGo.name == name)
                {
                    return rootGo;
                }
                Transform found = FindRecursive(rootGo.transform, name);
                if (found != null)
                {
                    return found.gameObject;
                }
            }
            return null;
        }

        private static Transform FindRecursive(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == name)
                {
                    return child;
                }
                Transform found = FindRecursive(child, name);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }
    }
}
