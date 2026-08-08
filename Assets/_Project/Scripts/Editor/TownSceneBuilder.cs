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
    /// Builds 01_Town.unity by CLONING the proven 02_Dungeon01_RuinedOutskirts scene (so Camera + CameraFollow,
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
    /// return portal) are authored directly in 02_Dungeon01_RuinedOutskirts, not here.
    /// </summary>
    public static class TownSceneBuilder
    {
        private const string CombatScenePath = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string TownScenePath = "Assets/_Project/Scenes/01_Town.unity";
        private const string CombatSceneName = "02_Dungeon01_RuinedOutskirts";

        private const string GroundTilePath = "Assets/_Project/Art/Tilesets/Tile_Ground.asset";
        private const string WallTilePath = "Assets/_Project/Art/Tilesets/Tile_Wall.asset";

        // Delivered town art (2026-07-14): the builder auto-upgrades from colored blockout to the
        // real assets whenever these files exist, so re-running the menu never regresses the look.
        private const string TownArtFolder = "Assets/_Project/Art/Town";
        private const string TownTileFolder = "Assets/_Project/Art/Tilesets/Town";

        // WallFaceTile's private serialized collider field, pinned to Grid wherever the town wall
        // tile is written (LoadOrCreateTownWallTile / RepairTownWallCollision) so the walls can
        // never silently regress to render-only. See BUG-012.
        private const string WallColliderTypeProperty = "colliderType";
        private const string TownWallTilePath = TownTileFolder + "/Tile_TownWall.asset";

        // Deterministic variant picks: rebuilding the town always stamps the same pattern.
        private const int TileVariantSeed = 20260714;

        // Road band from the plaza to the waystone (cells, inclusive).
        private const int RoadMinX = -4, RoadMaxX = 11, RoadMinY = -1, RoadMaxY = 0;

        // Dialogue window style (owner 2026-07-14: contained window instead of floating text).
        // Internal: PauseMenuBuilder reuses the dialogue window style for the ESC pause menu.
        // 2026-08-08: values now come from the unified design system tokens (UiTheme) - oxidized
        // frame line over the raised panel fill.
        internal static readonly Color FrameColor = AshenVeil.UI.UiTheme.FrameLine;
        internal static readonly Color WindowFillColor = new Color(
            AshenVeil.UI.UiTheme.Panel1.r, AshenVeil.UI.UiTheme.Panel1.g, AshenVeil.UI.UiTheme.Panel1.b,
            AshenVeil.UI.UiTheme.WindowFillAlpha);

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
            ConfigureTownCamera();

            EditorSceneManager.MarkSceneDirty(town);
            EditorSceneManager.SaveScene(town);

            SetBuildSettings();

            Debug.Log("AshenVeil Town scene built (01_Town): combat objects stripped, 33x23 town + Emberkeeper + " +
                      "Waystone + art blockout placeholders added, Town ambience set, Build Settings set to Town " +
                      "first. Add the Portal_To_Town return portal to 02_Dungeon01_RuinedOutskirts if it is not there yet.");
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
            TileBase townWall = LoadOrCreateTownWallTile();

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
                        walls.SetTile(cell, townWall != null ? townWall : (TileBase)wallTile);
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

            // The colliders above were attached BEFORE any tile existed, so the composite has never
            // seen the 108 wall cells. Without this bake the scene serializes an empty
            // CompositeCollider2D and the finished walls render but never collide (BUG-012).
            BakeWallCollision(walls, "Build Town Scene");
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
            var trigger = go.GetComponent<BoxCollider2D>(); // CreateMarker's 1x1 = the E-interaction range

            // Solid feet blocker so the player cannot walk through her (owner 2026-07-14); the
            // 1x1 trigger from CreateMarker stays the E-interaction range. Local units divide by
            // the marker's 1.8 x 2.6 scale: world ~0.7 x 0.5 at the bottom of the body box.
            var feet = go.AddComponent<BoxCollider2D>();
            feet.size = new Vector2(0.39f, 0.19f);
            feet.offset = new Vector2(0f, -0.4f);

            // Delivered 96-frame idle set (owner 2026-07-15): swap the green box for the animated
            // NPC. Feet-pivot art, 512px cell / PPU 256 = 2 units tall at scale 1; downscaled to
            // 0.85 because her art fills its cell fuller than the hero's, reading oversized next
            // to the player (owner 2026-07-16). Collider sizes below are local units, so the E
            // trigger and feet blocker shrink with her (feet land near the player's 0.55 x 0.5).
            Sprite[] idle = LoadEmberWardenFrames();
            if (idle.Length >= 2)
            {
                go.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                var sr = go.GetComponent<SpriteRenderer>();
                sr.sprite = idle[0];
                sr.color = Color.white;

                trigger.size = new Vector2(2.4f, 2.6f);
                trigger.offset = new Vector2(0f, 1.1f);
                feet.size = new Vector2(0.7f, 0.5f);
                feet.offset = new Vector2(0f, 0.25f);

                AnimateEmberWarden(go, idle);
            }

            var healer = go.AddComponent<TownHealer>(); // trigger BoxCollider2D from CreateMarker satisfies RequireComponent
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
        internal static Image CreateFramedBox(Transform parent, string name, Vector2 position,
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
        internal static Button CreateFramedButton(Transform parent, string name, Vector2 position,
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

            // Design system (2026-08-08): the FRAME is the state graphic - the shared ColorBlock
            // darkens it at rest and lets it glow at hover - and every button carries the ember
            // focus ring second-signal. Apply UI Theme re-classifies variants by name afterwards.
            var button = frame.GetComponent<Button>();
            button.targetGraphic = frame.GetComponent<Image>();
            button.colors = AshenVeil.UI.UiTheme.FrameButtonColors();

            var focusRing = frame.AddComponent<Outline>();
            focusRing.effectColor = AshenVeil.UI.UiTheme.FocusRing;
            focusRing.effectDistance = new Vector2(AshenVeil.UI.UiTheme.FocusOutlineSize, -AshenVeil.UI.UiTheme.FocusOutlineSize);
            focusRing.useGraphicAlpha = false;
            focusRing.enabled = false;
            frame.AddComponent<AshenVeil.UI.UiButtonFocusOutline>();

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

            // Delivered gateway art (2026-07-16): swap the blue box for the stone portal sprite.
            // Static (owner decision): the source sheet's 24 frames were independent generations
            // (~3-5px stone wobble per frame), so an animated loop trembled - a single clean frame
            // is used instead. Feet-pivot art at scale 1 (PPU 90 -> stone frame ~2.6 units tall),
            // grounded on the box's bottom edge; the trigger stays the E-interaction range.
            ApplyGatewayArt(go, boxHeight: 2.6f);
        }

        /// <summary>
        /// Swaps a portal marker's blue box for the delivered gateway sprite when Gateway.png exists
        /// (no-op otherwise, keeping the box fallback). Static single frame - the art pivots at the
        /// base, so the object is grounded on the box's bottom edge and the trigger is re-tuned in
        /// world units. Shared by the town waystone (and the same recipe mirrors to the dungeon
        /// returns once their box positions pass 실측).
        /// </summary>
        private static void ApplyGatewayArt(GameObject go, float boxHeight)
        {
            Sprite gateway = LoadTownSprite("Gateway");
            if (gateway == null)
            {
                return;
            }
            var sr = go.GetComponent<SpriteRenderer>();
            var trigger = go.GetComponent<BoxCollider2D>();
            go.transform.position -= new Vector3(0f, boxHeight * 0.5f, 0f);
            go.transform.localScale = Vector3.one;
            sr.sprite = gateway;
            sr.color = Color.white;
            if (trigger != null)
            {
                trigger.size = new Vector2(1.9f, 2.6f);
                trigger.offset = new Vector2(0f, 1.3f);
            }
        }

        /// <summary>
        /// Colored blockout placeholders for every town art asset from
        /// Docs/Planning/ArtRequest_DemoAssets_PromptList.md (legend in that doc's section 9).
        /// Names carry the art item id (PH_3.2-3_Campfire) so each delivered PNG replaces exactly
        /// one object's sprite (tint back to white, scale to 1) without touching anything else.
        /// Delivered props also get a solid footprint collider (owner 2026-07-14) - see
        /// CreatePlaceholder; blockout boxes and the road stay collider-free.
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
                Vector3.one, new Color(0.9f, 0.45f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Campfire",
                footprint: new Vector2(1.0f, 0.4f), footprintCenter: new Vector2(0f, 0.2f));
            AnimateCampfire(campfire);

            // Emberkeeper's hut (owner 2026-07-15): her home behind the plaza's west side, with
            // crates and a lantern dressing the yard. The pivot sits at the STRUCTURE base (not
            // the dirt-patch apron), so the player can stand on the front yard and still render
            // in front; the footprint blocks only the hut body.
            CreatePlaceholder(root.transform, "EmberkeeperHut", new Vector3(-12.8f, 3.8f, 0f),
                new Vector3(4.5f, 3.6f, 1f), new Color(0.4f, 0.3f, 0.2f, 0.95f), sortingOrder: 0, artFile: "EmberkeeperHut",
                footprint: new Vector2(3.4f, 1.7f), footprintCenter: new Vector2(0f, 0.85f));
            CreatePlaceholder(root.transform, "PH_3.2-6_Crates_C", new Vector3(-10.2f, 1.6f, 0f),
                new Vector3(0.8f, 0.8f, 1f), new Color(0.65f, 0.5f, 0.3f, 0.95f), sortingOrder: 0, artFile: "CrateBarrel",
                footprint: new Vector2(1.35f, 0.5f), footprintCenter: new Vector2(0f, 0.25f));
            CreatePlaceholder(root.transform, "PH_3.2-7_Lantern_C", new Vector3(-10.6f, 3.2f, 0f),
                new Vector3(0.4f, 1.5f, 1f), new Color(0.85f, 0.75f, 0.3f, 0.95f), sortingOrder: 0, artFile: "LanternPost",
                footprint: new Vector2(0.3f, 0.2f), footprintCenter: new Vector2(0f, 0.1f));

            // Tents (3.2-4): refugee camp cluster - Tent_A moved east (owner 2026-07-15: the hut
            // now occupies its old spot).
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_A", new Vector3(-4.5f, 6.2f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent",
                footprint: new Vector2(2.2f, 0.9f), footprintCenter: new Vector2(0f, 0.45f));
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_B", new Vector3(-8f, 6f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent",
                footprint: new Vector2(2.2f, 0.9f), footprintCenter: new Vector2(0f, 0.45f));
            CreatePlaceholder(root.transform, "PH_3.2-4_Tent_C", new Vector3(-13f, -5f, 0f),
                new Vector3(2.5f, 2f, 1f), new Color(0.55f, 0.4f, 0.25f, 0.95f), sortingOrder: 0, artFile: "Tent",
                footprint: new Vector2(2.2f, 0.9f), footprintCenter: new Vector2(0f, 0.45f));

            // Fence sections (3.2-5): camp boundary north of the tents.
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_A", new Vector3(-13f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence",
                footprint: new Vector2(0.95f, 0.25f), footprintCenter: new Vector2(0f, 0.12f));
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_B", new Vector3(-11f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence",
                footprint: new Vector2(0.95f, 0.25f), footprintCenter: new Vector2(0f, 0.12f));
            CreatePlaceholder(root.transform, "PH_3.2-5_Fence_C", new Vector3(-9f, 7.5f, 0f),
                new Vector3(1f, 0.3f, 1f), new Color(0.35f, 0.25f, 0.15f, 0.95f), sortingOrder: 0, artFile: "Fence",
                footprint: new Vector2(0.95f, 0.25f), footprintCenter: new Vector2(0f, 0.12f));

            // Crate/barrel set (3.2-6): supplies next to the tents.
            CreatePlaceholder(root.transform, "PH_3.2-6_Crates_A", new Vector3(-9.5f, 5f, 0f),
                new Vector3(0.8f, 0.8f, 1f), new Color(0.65f, 0.5f, 0.3f, 0.95f), sortingOrder: 0, artFile: "CrateBarrel",
                footprint: new Vector2(1.35f, 0.5f), footprintCenter: new Vector2(0f, 0.25f));
            CreatePlaceholder(root.transform, "PH_3.2-6_Crates_B", new Vector3(-12f, -3.5f, 0f),
                new Vector3(0.8f, 0.8f, 1f), new Color(0.65f, 0.5f, 0.3f, 0.95f), sortingOrder: 0, artFile: "CrateBarrel",
                footprint: new Vector2(1.35f, 0.5f), footprintCenter: new Vector2(0f, 0.25f));

            // Lantern posts (3.2-7): light the road at thirds.
            CreatePlaceholder(root.transform, "PH_3.2-7_Lantern_A", new Vector3(0f, 1.5f, 0f),
                new Vector3(0.4f, 1.5f, 1f), new Color(0.85f, 0.75f, 0.3f, 0.95f), sortingOrder: 0, artFile: "LanternPost",
                footprint: new Vector2(0.3f, 0.2f), footprintCenter: new Vector2(0f, 0.1f));
            CreatePlaceholder(root.transform, "PH_3.2-7_Lantern_B", new Vector3(8f, 1.5f, 0f),
                new Vector3(0.4f, 1.5f, 1f), new Color(0.85f, 0.75f, 0.3f, 0.95f), sortingOrder: 0, artFile: "LanternPost",
                footprint: new Vector2(0.3f, 0.2f), footprintCenter: new Vector2(0f, 0.1f));
        }

        /// <summary>First sprite of a delivered town art file, or null while it is missing.</summary>
        private static Sprite LoadTownSprite(string fileName)
        {
            return LoadTownSprites(fileName).FirstOrDefault();
        }

        /// <summary>All sprites of a delivered town art file in name order (empty while missing).</summary>
        private static Sprite[] LoadTownSprites(string fileName)
        {
            return AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/{fileName}.png")
                .OfType<Sprite>()
                .OrderBy(s => s.name, System.StringComparer.Ordinal)
                .ToArray();
        }

        /// <summary>
        /// The Emberkeeper's 96 idle frames, spanning two delivered sheets (000-063 on sheet 01,
        /// 064-095 on sheet 02). Three-digit sprite names keep the cross-sheet name sort correct.
        /// Empty while the sheets have not been delivered.
        /// </summary>
        private static Sprite[] LoadEmberWardenFrames()
        {
            return AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/EmberWarden/EmberWarden_Idle_Sheet_01.png")
                .Concat(AssetDatabase.LoadAllAssetsAtPath($"{TownArtFolder}/EmberWarden/EmberWarden_Idle_Sheet_02.png"))
                .OfType<Sprite>()
                .OrderBy(s => s.name, System.StringComparer.Ordinal)
                .ToArray();
        }

        /// <summary>
        /// Wires the 8fps looping idle onto the Emberkeeper. Unlike the builder's other loop
        /// clips (whose length ends at the LAST key, giving the final frame near-zero display
        /// time), this clip re-places frame 000 as a closing key at exactly 12.0s so all 96
        /// frames hold a full 1/8s and the loop length is exactly 12 seconds (owner spec
        /// 2026-07-15, a deliberate departure from the older pattern). Clip/controller are
        /// rebuilt in place (stable GUIDs) under Animation/Town.
        /// </summary>
        private static void AnimateEmberWarden(GameObject npc, Sprite[] frames)
        {
            const float fps = 8f;
            const string animFolder = "Assets/_Project/Animation/Town";
            if (!AssetDatabase.IsValidFolder(animFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Animation", "Town");
            }

            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }
            keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[0] };

            var clip = new AnimationClip { name = "EmberWarden_Idle", frameRate = fps };
            AnimationUtility.SetObjectReferenceCurve(clip,
                EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"), keys);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string clipPath = $"{animFolder}/EmberWarden_Idle.anim";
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

            string controllerPath = $"{animFolder}/EmberWarden.controller";
            var controller = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(controllerPath);
            if (controller == null)
            {
                controller = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPathWithClip(controllerPath, clip);
            }

            var animator = npc.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Mirrors the delivered palisade textures (TownWallTop 4x4 variants + TownWallFace
        /// horizontal variants) into a WallFaceTile asset - the same pseudo-3D wall scheme as the
        /// dungeon: south-facing border cells show the palisade front, everything else the log-end
        /// top pattern picked by cell position. Created once, then updated in place (stable GUID).
        /// Returns null while the textures have not been delivered - the caller falls back to the
        /// legacy solid wall tile.
        /// </summary>
        private static TileBase LoadOrCreateTownWallTile()
        {
            Sprite[] tops = LoadTownSprites("TownWallTop");
            Sprite[] faces = LoadTownSprites("TownWallFace");
            if (tops.Length < 16 || faces.Length == 0)
            {
                return null;
            }

            if (!AssetDatabase.IsValidFolder(TownTileFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art/Tilesets", "Town");
            }

            string path = TownWallTilePath;
            WallFaceTile tile = AssetDatabase.LoadAssetAtPath<WallFaceTile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<WallFaceTile>();
                tile.name = "Tile_TownWall";
                AssetDatabase.CreateAsset(tile, path);
            }

            var so = new SerializedObject(tile);
            SerializedProperty topList = so.FindProperty("topSprites");
            topList.arraySize = 16;
            for (int i = 0; i < 16; i++)
            {
                // WallFaceTile wants row-major from the image's BOTTOM-LEFT; the slices are
                // named top-left first, so flip the row when filling the list.
                int row = i / 4, col = i % 4;
                topList.GetArrayElementAtIndex(i).objectReferenceValue = tops[(3 - row) * 4 + col];
            }
            so.FindProperty("topGridWidth").intValue = 4;
            so.FindProperty("topGridHeight").intValue = 4;
            SerializedProperty faceList = so.FindProperty("faceSprites");
            faceList.arraySize = faces.Length;
            for (int i = 0; i < faces.Length; i++)
            {
                faceList.GetArrayElementAtIndex(i).objectReferenceValue = faces[i];
            }
            // WallFaceTile.GetTileData copies this value straight into tileData.colliderType, so a
            // None here produces walls that render but never collide. Pin it explicitly instead of
            // trusting the field initializer to survive future asset edits (BUG-012).
            so.FindProperty(WallColliderTypeProperty).enumValueIndex = (int)Tile.ColliderType.Grid;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tile);
            AssetDatabase.SaveAssets();
            return tile;
        }

        /// <summary>
        /// Repairs the wall collision of the ALREADY BUILT 01_Town scene in place - the targeted
        /// alternative to re-running Build Town Scene, which would overwrite the healer, portal, UI
        /// and every hand placement. Pins the wall tile's collider type, then rebakes and verifies
        /// the physics geometry. Edit Mode only; the scene is left dirty for a manual save.
        /// Menu: AshenVeil > Setup > Repair Town Wall Collision.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Repair Town Wall Collision")]
        public static void RepairTownWallCollision()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Repair Town Wall Collision must run in Edit Mode, not Play Mode.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (active.path != TownScenePath)
            {
                Debug.LogError($"Open {TownScenePath} and make it the active scene before running " +
                    $"Repair Town Wall Collision (active scene is '{active.path}').");
                return;
            }

            GameObject field = GameObject.Find("TownField");
            Transform wallsTransform = field != null ? field.transform.Find("Walls") : null;
            Tilemap walls = wallsTransform != null ? wallsTransform.GetComponent<Tilemap>() : null;
            if (walls == null)
            {
                Debug.LogError("TownField/Walls (with a Tilemap) was not found in the open Town scene.");
                return;
            }

            PinTownWallColliderType();

            if (!BakeWallCollision(walls, "Repair Town Wall Collision"))
            {
                return;
            }

            EditorSceneManager.MarkSceneDirty(active);
            Debug.Log("Town wall collision repaired. Save the scene (Ctrl+S) to keep it - the baked " +
                "CompositeCollider2D paths only survive a domain reload once the scene is written.");
        }

        /// <summary>
        /// Forces the existing Tile_TownWall asset back to a Grid collider without touching its
        /// sprites, so the repair path does not depend on the source textures still being present.
        /// Silently skips when the asset has not been created yet.
        /// </summary>
        private static void PinTownWallColliderType()
        {
            var tile = AssetDatabase.LoadAssetAtPath<WallFaceTile>(TownWallTilePath);
            if (tile == null)
            {
                return;
            }

            var so = new SerializedObject(tile);
            SerializedProperty colliderType = so.FindProperty(WallColliderTypeProperty);
            if (colliderType.enumValueIndex == (int)Tile.ColliderType.Grid)
            {
                return;
            }

            colliderType.enumValueIndex = (int)Tile.ColliderType.Grid;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tile);
            AssetDatabase.SaveAssets();
            Debug.Log("Tile_TownWall colliderType was not Grid; pinned it back to Grid.");
        }

        /// <summary>
        /// Rebuilds the wall tilemap's physics geometry, escalating through progressively harder
        /// rebuild paths until baked composite paths exist. The owner's first repair run
        /// (2026-07-29) proved the gentle chain alone can leave everything at zero even with
        /// healthy Grid tile data, so each stage attacks a different suspect and the logs carry
        /// enough numbers to pinpoint the failing side (tile data vs collider vs composite).
        /// Edit-time only - nothing here runs per frame.
        /// </summary>
        private static bool BakeWallCollision(Tilemap walls, string context)
        {
            var tilemapCollider = walls.GetComponent<TilemapCollider2D>();
            var composite = walls.GetComponent<CompositeCollider2D>();
            var body = walls.GetComponent<Rigidbody2D>();
            if (tilemapCollider == null || composite == null || body == null)
            {
                Debug.LogError($"{context}: TownField/Walls is missing TilemapCollider2D, " +
                    "CompositeCollider2D or Rigidbody2D - cannot bake wall collision.", walls);
                return false;
            }

            // Ground truth before touching anything: how many cells the TILEMAP itself reports as
            // collider-bearing. gridCells matching the tile count proves the tile data is healthy
            // and any remaining failure lives in the collider/composite chain, not the tiles.
            int tileCells = 0, gridCells = 0;
            foreach (Vector3Int cell in walls.cellBounds.allPositionsWithin)
            {
                if (walls.GetTile(cell) == null)
                {
                    continue;
                }
                tileCells++;
                if (walls.GetColliderType(cell) == Tile.ColliderType.Grid)
                {
                    gridCells++;
                }
            }
            Debug.Log($"{context}: diagnostics - cellBounds={walls.cellBounds}, tiles={tileCells}, " +
                $"gridColliderCells={gridCells}, colliderEnabled={tilemapCollider.enabled}, " +
                $"compositeEnabled={composite.enabled}, bodySimulated={body.simulated}, " +
                $"hasTilemapChanges={tilemapCollider.hasTilemapChanges}", walls);

            // Stage 1 - the documented refresh chain.
            string stage = "stage 1 (refresh chain)";
            walls.RefreshAllTiles();
            tilemapCollider.ProcessTilemapChanges();
            composite.GenerateGeometry();

            // Stage 2 - enabled-toggle full rebuild. ProcessTilemapChanges only consumes QUEUED
            // changes; a collider deserialized as "up to date, zero shapes" can have an empty queue,
            // and RefreshAllTiles does not necessarily requeue cells it considers unchanged.
            // Toggling the collider discards its state and rebuilds every shape from the tilemap.
            if (!HasBakedPaths(composite))
            {
                stage = "stage 2 (collider enabled-toggle)";
                tilemapCollider.enabled = false;
                tilemapCollider.enabled = true;
                tilemapCollider.ProcessTilemapChanges();
                composite.GenerateGeometry();
            }

            // Stage 3 - composite bisect. Detach the collider from the composite so it must build
            // STANDALONE shapes: shapeCount here is the decisive diagnostic (0 = the collider side
            // is broken, >0 = the tilemap collider is fine and only the merge is failing), then
            // re-merge and regenerate.
            int standaloneShapes = -1;
            if (!HasBakedPaths(composite))
            {
                stage = "stage 3 (composite bisect)";
                tilemapCollider.compositeOperation = Collider2D.CompositeOperation.None;
                tilemapCollider.ProcessTilemapChanges();
                standaloneShapes = tilemapCollider.shapeCount;
                tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
                tilemapCollider.ProcessTilemapChanges();
                composite.GenerateGeometry();
            }

            // Stage 4 - rebuild the CompositeCollider2D in place. Its serialized "zero paths,
            // nothing pending" state is the last suspect; a fresh component gets the same defaults
            // the dungeon uses (Outlines geometry, Synchronous generation) and forces a full bake.
            if (!HasBakedPaths(composite))
            {
                stage = "stage 4 (composite component rebuild)";
                Object.DestroyImmediate(composite);
                composite = walls.gameObject.AddComponent<CompositeCollider2D>();
                tilemapCollider.ProcessTilemapChanges();
                composite.GenerateGeometry();
            }

            EditorUtility.SetDirty(walls);
            EditorUtility.SetDirty(tilemapCollider);
            EditorUtility.SetDirty(composite);

            // shapeCount/attachedColliderCount are informational: a collider merged into a
            // composite legitimately reports 0 shapes, and edit-mode physics can attach lazily.
            // The serialized composite paths are what actually blocks the player.
            string measured = $"shapeCount={tilemapCollider.shapeCount}, " +
                $"bounds.size={tilemapCollider.bounds.size}, pathCount={composite.pathCount}, " +
                $"pointCount={composite.pointCount}, attachedColliderCount={body.attachedColliderCount}, " +
                $"standaloneShapeCount={(standaloneShapes < 0 ? "skipped" : standaloneShapes.ToString())}";

            if (!HasBakedPaths(composite))
            {
                Debug.LogError($"{context}: wall collision is still empty after all rebuild stages " +
                    $"({measured}). Interpretation: gridColliderCells={gridCells} - 0 means the tile " +
                    "data itself reports no collider; matching the tile count with " +
                    "standaloneShapeCount 0 means TilemapCollider2D cannot build shapes; matching " +
                    "with standaloneShapeCount > 0 means only the composite merge is failing.", walls);
                return false;
            }

            Debug.Log($"{context}: wall collision baked at {stage} ({measured}).", walls);
            return true;
        }

        /// <summary>Pass condition for the bake: real serialized composite paths. The attached
        /// collider count is deliberately NOT gated on - edit-mode physics may report attachment
        /// lazily, and the baked paths are what the scene persists and the player collides with.</summary>
        private static bool HasBakedPaths(CompositeCollider2D composite)
        {
            return composite != null && composite.pathCount > 0 && composite.pointCount > 0;
        }

        /// <summary>
        /// Art blockout entry (see CreateArtPlaceholders): the real sprite at
        /// Art/Town/{artFile}.png when delivered (white, scale 1 - the import PPU/pivot set the
        /// world size), otherwise a collider-free colored box.
        /// footprint/footprintCenter (world units, relative to the feet pivot): solid base
        /// collider so the player cannot walk through the prop (owner 2026-07-14). Only the
        /// FOOTPRINT blocks - the sprite's upper body stays walk-behind, quarter-view style.
        /// Zero footprint = decorative walk-through. Blockers go on the Obstacle layer like the
        /// walls, and only in the art branch (blockout boxes stay visual-only).
        /// </summary>
        private static GameObject CreatePlaceholder(Transform parent, string name, Vector3 position,
            Vector3 scale, Color color, int sortingOrder, string artFile,
            Vector2 footprint = default, Vector2 footprintCenter = default)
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

                if (footprint != Vector2.zero)
                {
                    int obstacleLayer = LayerMask.NameToLayer("Obstacle");
                    if (obstacleLayer >= 0)
                    {
                        go.layer = obstacleLayer;
                    }
                    var blocker = go.AddComponent<BoxCollider2D>();
                    blocker.size = footprint;
                    blocker.offset = footprintCenter;
                }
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
        /// The Town clone inherits the combat scene's camera bounds; re-bake them to the town's
        /// map rect (cells MinX..MaxX / MinY..MaxY -> world outer edges) so the view never shows
        /// the void outside the walls (owner 2026-07-15, A option).
        /// </summary>
        private static void ConfigureTownCamera()
        {
            AshenVeil.Cameras.CameraFollow follow =
                Object.FindFirstObjectByType<AshenVeil.Cameras.CameraFollow>(FindObjectsInactive.Include);
            if (follow == null)
            {
                Debug.LogWarning("No CameraFollow in the Town clone; camera bounds not configured.");
                return;
            }

            var so = new SerializedObject(follow);
            so.FindProperty("worldBounds").rectValue = new Rect(MinX, MinY, MaxX - MinX + 1, MaxY - MinY + 1);
            so.ApplyModifiedPropertiesWithoutUndo();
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
            // Shared canonical list (LoadingSetupBuilder): [0] 00_MainMenu, [1] 01_Town,
            // [2] 02_Dungeon01_RuinedOutskirts, [3] 99_Loading - scenes that do not exist yet
            // are skipped, so rebuilding the town can neither knock the menu/loading scenes out
            // of Build Settings nor shift the fixed indices.
            LoadingSetupBuilder.ApplyBuildSettings();
        }
    }
}
