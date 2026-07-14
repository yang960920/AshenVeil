using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using AshenVeil.Boss;
using AshenVeil.Core;
using AshenVeil.Enemy;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click minimal Town start scene (Docs/12 2026-06-21).
    /// Menu: AshenVeil > Setup > Build Town Scene.
    ///
    /// Builds 01_Town.unity by CLONING the proven 04_Test_Combat scene (so Camera + CameraFollow,
    /// Global Light 2D, EventSystem, HUD_Canvas with ClassSelectUI, Player, SaveManager, DungeonProgress
    /// and AudioManager all come over already wired), then STRIPPING the combat-only objects (tutorial/
    /// dungeon tilemaps, spawners, boss, dungeon gate, the return portal, the ambience zone trigger)
    /// and ADDING a walled town (33x23), an Emberkeeper healer, a Waystone portal, the colored art
    /// blockout placeholders (road/campfire/tents/fences/crates/lanterns - legend in
    /// Docs/Planning/ArtRequest_DemoAssets_PromptList.md section 9) and the Town ambience starting
    /// zone. Finally it makes Town the first Build Settings scene (combat second).
    ///
    /// Re-run safe: when 01_Town.unity already exists it asks for confirmation, then overwrites it
    /// with a fresh clone (manual Town edits are lost). Combat-side changes (the Portal_To_Town
    /// return portal) are authored directly in 04_Test_Combat, not here.
    /// </summary>
    public static class TownSceneBuilder
    {
        private const string CombatScenePath = "Assets/_Project/Scenes/04_Test_Combat.unity";
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatSceneName = "04_Test_Combat";

        private const string GroundTilePath = "Assets/_Project/Art/Tilesets/Tile_Ground.asset";
        private const string WallTilePath = "Assets/_Project/Art/Tilesets/Tile_Wall.asset";

        // Delivered town art (2026-07-14): the builder auto-upgrades from colored blockout to the
        // real assets whenever these files exist, so re-running the menu never regresses the look.
        private const string TownArtFolder = "Assets/_Project/Art/Town";
        private const string TownTileFolder = "Assets/_Project/Art/Tilesets/Town";

        // Deterministic variant picks: rebuilding the town always stamps the same pattern.
        private const int TileVariantSeed = 20260714;

        // Road band from the plaza to the waystone (cells, inclusive).
        private const int RoadMinX = -4, RoadMaxX = 11, RoadMinY = -1, RoadMaxY = 0;

        // Dialogue window style (owner 2026-07-14: contained window instead of floating text,
        // ash-brass frames): every framed element shares this border color over a near-black fill.
        private static readonly Color FrameColor = new Color(0.42f, 0.32f, 0.2f, 1f);
        private static readonly Color WindowFillColor = new Color(0.09f, 0.08f, 0.07f, 0.98f);

        // Scenery / one-off objects removed by name. Enemies, spawners and the boss are removed by
        // COMPONENT below (robust against any count or naming - e.g. hand-placed Enemy_* instances that
        // a name list would miss). MapResetService is combat-only: leaving it in Town would let it
        // consume the regenerate request before the player ever reaches the dungeon.
        // AmbienceZone_DungeonEntry is the combat scene's safe-zone music trigger - cloned Town must
        // not carry it (Town plays the Town ambience via ConfigureTownAmbience). Missing names skip.
        private static readonly string[] CombatOnlyObjects =
        {
            "TutorialField", "DungeonField", "DungeonGridField", "DungeonGate_Demo01", "Portal_To_Town",
            "MapResetService", "AmbienceZone_DungeonEntry",
        };

        // Walled town, inclusive cell bounds, centred on the origin. Widened 23x17 -> 33x23
        // (owner 2026-07-14) so the camp plaza in the west and the waystone in the east are far
        // enough apart for a real road between them.
        private const int MinX = -16, MaxX = 16, MinY = -11, MaxY = 11;

        // West camp plaza (spawn/campfire/healer) -> road east -> waystone. ~18 units of walk
        // from spawn to the waystone (was 6), leaving room for the road placeholder.
        private static readonly Vector3 PlayerSpawn = new Vector3(-6f, -2f, 0f);
        private static readonly Vector3 HealerPosition = new Vector3(-10f, 0f, 0f);
        private static readonly Vector3 PortalPosition = new Vector3(12f, 0f, 0f);

        [MenuItem("AshenVeil/Setup/Build Town Scene")]
        public static void BuildTownScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Town Scene must run in Edit Mode, not Play Mode.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CombatScenePath) == null)
            {
                Debug.LogError($"Combat scene not found at {CombatScenePath}; cannot clone it.");
                return;
            }

            // Re-runnable: overwrite an existing Town scene after confirmation (it is a generated clone).
            bool townExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(TownScenePath) != null;
            if (townExists && !EditorUtility.DisplayDialog(
                "Rebuild Town Scene?",
                $"{TownScenePath} already exists and will be overwritten with a fresh clone of the combat scene.\n\nAny manual edits to the Town scene will be lost.",
                "Rebuild", "Cancel"))
            {
                Debug.LogWarning("Build Town Scene cancelled.");
                return;
            }

            // Don't silently discard unsaved work in whatever scene is open.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("Build Town Scene cancelled (open scene not saved).");
                return;
            }

            // Move off the Town scene before overwriting it (you can't delete the open scene asset),
            // then replace any existing Town asset with a fresh clone of the combat scene.
            EditorSceneManager.OpenScene(CombatScenePath, OpenSceneMode.Single);
            if (townExists)
            {
                AssetDatabase.DeleteAsset(TownScenePath);
            }
            if (!AssetDatabase.CopyAsset(CombatScenePath, TownScenePath))
            {
                Debug.LogError($"Failed to clone {CombatScenePath} -> {TownScenePath}.");
                return;
            }
            AssetDatabase.Refresh();

            Scene town = EditorSceneManager.OpenScene(TownScenePath, OpenSceneMode.Single);

            StripCombatObjects();
            PlacePlayerAndSpawn();
            BuildTownRoom();
            HealerDialogueUI dialogue = CreateHealerDialogue();
            CreateHealer(dialogue);
            CreatePortalToCombat();
            CreateArtPlaceholders();
            ConfigureTownAmbience();

            EditorSceneManager.MarkSceneDirty(town);
            EditorSceneManager.SaveScene(town);

            SetBuildSettings();

            Debug.Log("AshenVeil Town scene built (01_Town): combat objects stripped, 33x23 town + Emberkeeper + " +
                      "Waystone + art blockout placeholders added, Town ambience set, Build Settings set to Town " +
                      "first. Add the Portal_To_Town return portal to 04_Test_Combat if it is not there yet.");
        }

        private static void StripCombatObjects()
        {
            // Component-based: removes every enemy, spawner and boss regardless of name or count,
            // including hand-placed Enemy_* prefab instances that a name list would miss.
            DestroyAll(Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            DestroyAll(Object.FindObjectsByType<EnemySpawner>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            DestroyAll(Object.FindObjectsByType<BossController>(FindObjectsInactive.Include, FindObjectsSortMode.None));

            // Name-based: scenery and one-off objects that carry none of the above components.
            foreach (string name in CombatOnlyObjects)
            {
                GameObject go = GameObject.Find(name);
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        private static void DestroyAll<T>(T[] components) where T : Component
        {
            foreach (T component in components)
            {
                if (component != null)
                {
                    Object.DestroyImmediate(component.gameObject);
                }
            }
        }

        private static void PlacePlayerAndSpawn()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = PlayerSpawn;
            }
            else
            {
                Debug.LogWarning("No Player found in the Town clone; check the source combat scene.");
            }

            if (GameObject.Find("PlayerSpawn") == null)
            {
                var marker = new GameObject("PlayerSpawn");
                marker.transform.position = PlayerSpawn;
            }
        }

        /// <summary>
        /// Builds the walled town. Ground uses the delivered TownGround tile variants when they
        /// exist (falls back to the legacy solid tile), and the road band toward the waystone is
        /// stamped from the TownRoad variants on its own collider-free tilemap between ground and
        /// walls. Variant picks are seeded, so a rebuild always produces the same pattern.
        /// </summary>
        private static void BuildTownRoom()
        {
            if (GameObject.Find("TownField") != null)
            {
                return;
            }

            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                Debug.LogError("Layer 'Obstacle' is missing; pull the latest ProjectSettings/TagManager.asset.");
                return;
            }

            Tile groundTile = MapSetupBuilder.LoadOrCreateTile(GroundTilePath, "Tile_Ground", new Color(0.22f, 0.21f, 0.26f, 1f));
            Tile wallTile = MapSetupBuilder.LoadOrCreateTile(WallTilePath, "Tile_Wall", new Color(0.13f, 0.11f, 0.14f, 1f));
            if (groundTile == null || wallTile == null)
            {
                return;
            }

            Tile[] townGround = LoadOrCreateTownTiles("TownGround", "Tile_TownGround");
            Tile[] townRoad = LoadOrCreateTownTiles("TownRoad", "Tile_TownRoad");

            var gridGo = new GameObject("TownField", typeof(Grid));
            Tilemap ground = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Ground", sortingOrder: -10, layer: 0);
            Tilemap walls = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Walls", sortingOrder: -5, layer: obstacleLayer);

            var wallsCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
            wallsCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
            wallsBody.bodyType = RigidbodyType2D.Static;
            walls.gameObject.AddComponent<CompositeCollider2D>();

            var rng = new System.Random(TileVariantSeed);
            for (int x = MinX; x <= MaxX; x++)
            {
                for (int y = MinY; y <= MaxY; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    ground.SetTile(cell, townGround != null ? townGround[rng.Next(townGround.Length)] : groundTile);
                    bool border = x == MinX || x == MaxX || y == MinY || y == MaxY;
                    if (border)
                    {
                        walls.SetTile(cell, wallTile);
                    }
                }
            }

            if (townRoad != null)
            {
                Tilemap road = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Road", sortingOrder: -9, layer: 0);
                for (int x = RoadMinX; x <= RoadMaxX; x++)
                {
                    for (int y = RoadMinY; y <= RoadMaxY; y++)
                    {
                        road.SetTile(new Vector3Int(x, y, 0), townRoad[rng.Next(townRoad.Length)]);
                    }
                }
            }
        }

        /// <summary>
        /// Loads the 16 sliced variants of a delivered town texture and mirrors them into Tile
        /// assets (created once, then updated in place so GUIDs and scene references hold).
        /// Returns null while the texture has not been delivered yet - callers fall back to
        /// the legacy blockout look.
        /// </summary>
        private static Tile[] LoadOrCreateTownTiles(string textureName, string tilePrefix)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/{textureName}.png")
                .OfType<Sprite>()
                .OrderBy(s => s.name, System.StringComparer.Ordinal)
                .ToArray();
            if (sprites.Length == 0)
            {
                return null;
            }

            if (!AssetDatabase.IsValidFolder(TownTileFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art/Tilesets", "Town");
            }

            var tiles = new Tile[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                string path = $"{TownTileFolder}/{tilePrefix}_{i:00}.asset";
                Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile == null)
                {
                    tile = ScriptableObject.CreateInstance<Tile>();
                    tile.name = $"{tilePrefix}_{i:00}";
                    AssetDatabase.CreateAsset(tile, path);
                }
                tile.sprite = sprites[i];
                tile.color = Color.white;
                tile.colliderType = Tile.ColliderType.None;
                EditorUtility.SetDirty(tile);
                tiles[i] = tile;
            }
            AssetDatabase.SaveAssets();
            return tiles;
        }

        private static void CreateHealer(HealerDialogueUI dialogue)
        {
            GameObject go = CreateMarker("Emberkeeper", HealerPosition, new Color(0.25f, 0.65f, 0.4f, 0.95f));
            var healer = go.AddComponent<TownHealer>(); // BoxCollider2D added first by CreateMarker satisfies RequireComponent
            if (dialogue != null)
            {
                var so = new SerializedObject(healer);
                UiSetupBuilder.SetReference(so, "dialogue", dialogue);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>
        /// Builds the Emberkeeper choice dialogue (Rest / Reset the Dungeon / Leave) under the
        /// cloned HUD_Canvas and returns it for the healer wiring. The panel starts hidden;
        /// HealerDialogueUI toggles it at runtime.
        /// </summary>
        private static HealerDialogueUI CreateHealerDialogue()
        {
            GameObject canvasGo = GameObject.Find("HUD_Canvas");
            if (canvasGo == null)
            {
                Debug.LogError("HUD_Canvas missing in the Town clone; the healer dialogue was not created (E falls back to instant heal).");
                return null;
            }

            var root = new GameObject("HealerDialoguePanel", typeof(RectTransform));
            root.transform.SetParent(canvasGo.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)root.transform);

            // Dim behind the window; also the object HealerDialogueUI toggles on Open/Close.
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

            // Contained dialogue window (owner 2026-07-14): the world no longer bleeds through
            // behind the text. Children are added after the fill, so they render on top of it.
            Image windowFill = CreateFramedBox(panel.transform, "Window",
                new Vector2(0f, -10f), new Vector2(980f, 420f), WindowFillColor, borderWidth: 3f);
            Transform window = windowFill.transform.parent;

            // Portrait in its own frame, left column of the window. The delivered art is
            // assigned when it exists; HealerDialogueUI hides the empty frame otherwise.
            Image portraitFill = CreateFramedBox(window, "PortraitFrame",
                new Vector2(-310f, 30f), new Vector2(292f, 292f), new Color(0.12f, 0.11f, 0.13f, 1f), borderWidth: 2f);
            var portraitGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            portraitGo.transform.SetParent(portraitFill.transform.parent, false);
            UiSetupBuilder.PlaceCentered((RectTransform)portraitGo.transform, Vector2.zero, new Vector2(284f, 284f));
            var portrait = portraitGo.GetComponent<Image>();
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            Sprite portraitArt = LoadTownSprite("EmberkeeperPortrait");
            if (portraitArt != null)
            {
                portrait.sprite = portraitArt;
                portrait.color = Color.white;
            }
            else
            {
                portrait.color = new Color(0.12f, 0.11f, 0.13f, 1f);
            }

            TextMeshProUGUI title = UiSetupBuilder.CreateText(window, "TitleText", 32f, TextAlignmentOptions.Left);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)title.transform, new Vector2(140f, 150f), new Vector2(560f, 44f));

            // Thin rule under the speaker's name, matching the frame tone.
            var dividerGo = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            dividerGo.transform.SetParent(window, false);
            UiSetupBuilder.PlaceCentered((RectTransform)dividerGo.transform, new Vector2(140f, 124f), new Vector2(560f, 2f));
            dividerGo.GetComponent<Image>().color = FrameColor;
            dividerGo.GetComponent<Image>().raycastTarget = false;

            // The Emberkeeper's line: greeting on open, then the chosen action's response.
            TextMeshProUGUI body = UiSetupBuilder.CreateText(window, "BodyText", 25f, TextAlignmentOptions.TopLeft);
            body.color = new Color(0.88f, 0.85f, 0.8f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)body.transform, new Vector2(140f, 10f), new Vector2(560f, 190f));

            // Choice row along the window's bottom: warm rest / red reset / neutral leave.
            Button healButton = CreateFramedButton(window, "HealButton",
                new Vector2(-330f, -165f), new Vector2(300f, 54f),
                new Color(0.27f, 0.2f, 0.11f, 1f), out TextMeshProUGUI healLabel);
            Button resetButton = CreateFramedButton(window, "ResetButton",
                new Vector2(0f, -165f), new Vector2(300f, 54f),
                new Color(0.32f, 0.13f, 0.11f, 1f), out TextMeshProUGUI resetLabel);
            Button closeButton = CreateFramedButton(window, "CloseButton",
                new Vector2(330f, -165f), new Vector2(300f, 54f),
                new Color(0.17f, 0.16f, 0.15f, 1f), out TextMeshProUGUI closeLabel);

            var ui = root.AddComponent<HealerDialogueUI>();
            var so = new SerializedObject(ui);
            UiSetupBuilder.SetReference(so, "panelRoot", panel);
            UiSetupBuilder.SetReference(so, "titleText", title);
            UiSetupBuilder.SetReference(so, "portraitImage", portrait);
            UiSetupBuilder.SetReference(so, "bodyText", body);
            UiSetupBuilder.SetReference(so, "healButton", healButton);
            UiSetupBuilder.SetReference(so, "healLabel", healLabel);
            UiSetupBuilder.SetReference(so, "resetButton", resetButton);
            UiSetupBuilder.SetReference(so, "resetLabel", resetLabel);
            UiSetupBuilder.SetReference(so, "closeButton", closeButton);
            UiSetupBuilder.SetReference(so, "closeLabel", closeLabel);
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);

            // Keep the death overlay above the dialogue, matching the HUD builder's ordering rule.
            Transform deathOverlay = canvasGo.transform.Find("DeathOverlay");
            if (deathOverlay != null)
            {
                deathOverlay.SetAsLastSibling();
            }
            return ui;
        }

        /// <summary>
        /// Framed rectangle in the dialogue style: an outer Image in FrameColor with an inset
        /// fill child. Returns the fill; siblings added to the same parent after this call
        /// render on top of it.
        /// </summary>
        private static Image CreateFramedBox(Transform parent, string name, Vector2 position,
            Vector2 size, Color fillColor, float borderWidth)
        {
            var frame = new GameObject(name, typeof(RectTransform), typeof(Image));
            frame.transform.SetParent(parent, false);
            UiSetupBuilder.PlaceCentered((RectTransform)frame.transform, position, size);
            frame.GetComponent<Image>().color = FrameColor;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(frame.transform, false);
            var fillRt = (RectTransform)fillGo.transform;
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(borderWidth, borderWidth);
            fillRt.offsetMax = new Vector2(-borderWidth, -borderWidth);
            var fill = fillGo.GetComponent<Image>();
            fill.color = fillColor;
            fill.raycastTarget = false;
            return fill;
        }

        /// <summary>
        /// Dialogue-style button: FrameColor border, dark fill (the Button's tint target, so
        /// hover/press shade the fill while the frame stays put) and a centered label.
        /// </summary>
        private static Button CreateFramedButton(Transform parent, string name, Vector2 position,
            Vector2 size, Color fillColor, out TextMeshProUGUI label)
        {
            var frame = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            frame.transform.SetParent(parent, false);
            UiSetupBuilder.PlaceCentered((RectTransform)frame.transform, position, size);
            frame.GetComponent<Image>().color = FrameColor;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(frame.transform, false);
            var fillRt = (RectTransform)fillGo.transform;
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            var fill = fillGo.GetComponent<Image>();
            fill.color = fillColor;
            fill.raycastTarget = false;

            var button = frame.GetComponent<Button>();
            button.targetGraphic = fill;

            label = UiSetupBuilder.CreateText(frame.transform, "Label", 20f, TextAlignmentOptions.Midline);
            UiSetupBuilder.StretchFull((RectTransform)label.transform);
            return button;
        }

        private static void CreatePortalToCombat()
        {
            GameObject go = CreateMarker("Waystone_To_Dungeon01", PortalPosition, new Color(0.3f, 0.45f, 0.85f, 0.95f));
            var portal = go.AddComponent<ScenePortal>();
            var so = new SerializedObject(portal);
            so.FindProperty("targetSceneName").stringValue = CombatSceneName;
            so.FindProperty("walkInActivate").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Colored blockout placeholders for every town art asset from
        /// Docs/Planning/ArtRequest_DemoAssets_PromptList.md (legend in that doc's section 9).
        /// Names carry the art item id (PH_3.2-3_Campfire) so each delivered PNG replaces exactly
        /// one object's sprite (tint back to white, scale to 1) without touching anything else.
        /// Purely visual: no colliders, so they can never block movement or interactions.
        /// </summary>
        private static void CreateArtPlaceholders()
        {
            var root = new GameObject("ArtPlaceholders");

            // Road (2.5 cobblestone accent): only while the road TILES are missing - once
            // delivered, BuildTownRoom stamps the real road tilemap instead of this band.
            if (LoadTownSprite("TownRoad") == null)
            {
                CreatePlaceholder(root.transform, "PH_2.5_Road", new Vector3(4f, 0f, 0f),
                    new Vector3(16f, 2f, 1f), new Color(0.45f, 0.4f, 0.35f, 0.55f), sortingOrder: -9, artFile: null);
            }

            // Campfire (3.2-3): the plaza's heart. The delivered sheet is 16 flicker frames,
            // so the campfire also gets a looping burn animation once the art exists.
            GameObject campfire = CreatePlaceholder(root.transform, "PH_3.2-3_Campfire", new Vector3(-6f, 1f, 0f),
                Vector3.one, new Color(0.9f, 0.45f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Campfire");
            AnimateCampfire(campfire);

            // Tents (3.2-4): refugee camp cluster in the west.
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_A", new Vector3(-12f, 5f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent");
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_B", new Vector3(-8f, 6f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent");
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_C", new Vector3(-13f, -5f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent");

            // Fence sections (3.2-5): camp boundary north of the tents.
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_A", new Vector3(-13f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence");
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_B", new Vector3(-11f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence");
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_C", new Vector3(-9f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence");

            // Crate/barrel set (3.2-6): supplies next to the tents.
            CreatePlaceholder(root.transform, "PH_3.2-6_Crates_A", new Vector3(-10.5f, 4.5f, 0f),
                new Vector3(0.8f, 0.8f, 1f), new Color(0.65f, 0.5f, 0.3f, 0.95f), sortingOrder: 0, artFile: "CrateBarrel");
            CreatePlaceholder(root.transform, "PH_3.2-6_Crates_B", new Vector3(-12f, -3.5f, 0f),
                new Vector3(0.8f, 0.8f, 1f), new Color(0.65f, 0.5f, 0.3f, 0.95f), sortingOrder: 0, artFile: "CrateBarrel");

            // Lantern posts (3.2-7): light the road at thirds.
            CreatePlaceholder(root.transform, "PH_3.2-7_Lantern_A", new Vector3(0f, 1.5f, 0f),
                new Vector3(0.4f, 1.5f, 1f), new Color(0.85f, 0.75f, 0.3f, 0.95f), sortingOrder: 0, artFile: "LanternPost");
            CreatePlaceholder(root.transform, "PH_3.2-7_Lantern_B", new Vector3(8f, 1.5f, 0f),
                new Vector3(0.4f, 1.5f, 1f), new Color(0.85f, 0.75f, 0.3f, 0.95f), sortingOrder: 0, artFile: "LanternPost");
        }

        /// <summary>First sprite of a delivered town art file, or null while it is missing.</summary>
        private static Sprite LoadTownSprite(string fileName)
        {
            return AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/{fileName}.png")
                .OfType<Sprite>()
                .FirstOrDefault();
        }

        /// <summary>
        /// Art blockout entry (see CreateArtPlaceholders): the real sprite at
        /// Art/Town/{artFile}.png when delivered (white, scale 1 - the import PPU/pivot set the
        /// world size), otherwise a collider-free colored box. Lantern posts sit on props via
        /// sortingOrder, everything else keeps the given order.
        /// </summary>
        private static GameObject CreatePlaceholder(Transform parent, string name, Vector3 position,
            Vector3 scale, Color color, int sortingOrder, string artFile)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            sr.sortingOrder = sortingOrder;

            Sprite art = artFile != null ? LoadTownSprite(artFile) : null;
            if (art != null)
            {
                // Prop art pivots at the feet (Bottom Center); the blockout boxes were centered.
                // Grounding the art on the box's bottom edge keeps the intended floor line.
                go.transform.position = position - new Vector3(0f, scale.y * 0.5f, 0f);
                go.transform.localScale = Vector3.one;
                sr.sprite = art;
                sr.color = Color.white;
                return go;
            }

            go.transform.localScale = scale;
            string spritePath = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            sr.sprite = string.IsNullOrEmpty(spritePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.color = color;
            return go;
        }

        /// <summary>
        /// Wires the looping burn animation onto the campfire once the 16-frame sheet exists
        /// (no-op while the campfire is still a blockout box). The clip plays the frames as a
        /// ping-pong (0..15..1) at 12fps: the sheet ramps from low to tall flames, so a straight
        /// loop would visibly snap back to the small fire every cycle. Each frame carries its own
        /// measured pivot (the source grid has a slight global perspective), so the stone ring
        /// stays planted while only the flames move. Clip/controller are rebuilt in place
        /// (stable GUIDs) under Animation/Town.
        /// </summary>
        private static void AnimateCampfire(GameObject campfire)
        {
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/Campfire.png")
                .OfType<Sprite>()
                .OrderBy(s => s.name, System.StringComparer.Ordinal)
                .ToArray();
            if (campfire == null || frames.Length < 2)
            {
                return;
            }

            const float fps = 12f;
            const string animFolder = "Assets/_Project/Animation/Town";
            if (!AssetDatabase.IsValidFolder(animFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Animation", "Town");
            }

            // Ping-pong key order: 0..N-1 then N-2..1, looped.
            int cycle = frames.Length * 2 - 2;
            var keys = new ObjectReferenceKeyframe[cycle];
            for (int i = 0; i < cycle; i++)
            {
                int frame = i < frames.Length ? i : cycle - i;
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[frame] };
            }

            var clip = new AnimationClip { name = "Campfire_Burn", frameRate = fps };
            AnimationUtility.SetObjectReferenceCurve(clip,
                EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"), keys);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string clipPath = $"{animFolder}/Campfire_Burn.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                clip = existing;
            }
            else
            {
                AssetDatabase.CreateAsset(clip, clipPath);
            }

            string controllerPath = $"{animFolder}/Campfire.controller";
            var controller = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(controllerPath);
            if (controller == null)
            {
                controller = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPathWithClip(controllerPath, clip);
            }

            var animator = campfire.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The Town clone inherits the combat scene's AudioManager override (startingZone =
        /// DungeonSafe); point it back at the Town ambience so the town plays its own bed.
        /// </summary>
        private static void ConfigureTownAmbience()
        {
            AudioManager audio = Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (audio == null)
            {
                Debug.LogWarning("No AudioManager in the Town clone; town ambience not configured.");
                return;
            }

            var so = new SerializedObject(audio);
            so.FindProperty("startingZone").intValue = (int)AmbienceZone.Town;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Creates a visible marker GameObject with a trigger BoxCollider2D (added before scripts).</summary>
        private static GameObject CreateMarker(string name, Vector3 position, Color color)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = new Vector3(1.8f, 2.6f, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            string spritePath = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            sr.sprite = string.IsNullOrEmpty(spritePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            sr.color = color;
            sr.sortingOrder = 0;

            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = Vector2.one;
            return go;
        }

        private static void SetBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(TownScenePath, true),
                new EditorBuildSettingsScene(CombatScenePath, true),
            };
            Debug.Log("Build Settings set: [0] 01_Town, [1] 04_Test_Combat.");
        }
    }
}
