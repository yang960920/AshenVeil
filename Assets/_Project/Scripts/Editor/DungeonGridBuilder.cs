using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using AshenVeil.Enemy;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click bake of the ~10x dungeon room grid (Docs/12 2026-07-03) into the open scene,
    /// east of the tutorial field, replacing the legacy 40x30 DungeonField.
    /// Menu: AshenVeil > Setup > Build Dungeon Grid.
    ///
    /// Loads (or first creates) the DungeonLayout_Demo01 config asset, generates the deterministic
    /// layout via <see cref="GridLayoutModel"/>, then stamps it: Ground/Walls tilemaps (same
    /// merged-static-CompositeCollider2D recipe as the other fields), the connecting corridor from
    /// the tutorial field's east wall, door/entry/boss-exit openings, 2x2 pillars, a walled dead-end
    /// stub behind the boss exit (so the opened gate never leads into the void), the rebuilt
    /// DungeonGate_Demo01 in the boss exit opening, one EnemySpawner per non-waypoint normal room
    /// with a DEPTH-TIERED one-shot population (10/12/14 per room, light rosters near the entry,
    /// elite-heavy toward the boss; no over-time respawn - the town rest refills the field;
    /// waypoint rooms stay safe rooms), a town-return gateway placeholder in each waypoint room,
    /// and Boss_Veilwarden moved to the boss room center.
    /// The full layout Signature is logged for grep-verification of the bake.
    /// Idempotent guard: aborts when DungeonGridField exists. Requires Build Tutorial Field first.
    /// </summary>
    public static class DungeonGridBuilder
    {
        private const string GridRootName = "DungeonGridField";
        private const string LegacyDungeonRootName = "DungeonField";
        private const string LegacySpawnerName = "EnemySpawner_Dungeon";
        private const string GateName = "DungeonGate_Demo01";
        private const string BossName = "Boss_Veilwarden";
        private const string GateBossId = "veilwarden";

        // Town-return gateways dropped into the waypoint (safe) rooms so the player can bail to town
        // from deep in the dungeon (owner 2026-07-16). Box placeholders for now - positions are
        // baked here and hand-mirrored in 02_Dungeon01_RuinedOutskirts so a re-bake reproduces them exactly.
        private const string TownSceneName = "01_Town";

        private const string ConfigFolder = "Assets/_Project/ScriptableObjects/World";
        private const string ConfigPath = ConfigFolder + "/DungeonLayout_Demo01.asset";

        private const string GroundTilePath = "Assets/_Project/Art/Tilesets/Tile_DungeonGround.asset";
        private const string WallTilePath = "Assets/_Project/Art/Tilesets/Tile_DungeonWall.asset";

        private const string EnemyBasePrefabPath = "Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab";
        private const string EnemyDataFolder = "Assets/_Project/ScriptableObjects/Enemies";

        // Corridor between the tutorial east wall gap and the grid's west entry opening. Floor rows
        // -1..1 walled at -2 and 2 - identical to the legacy corridor it replaces.
        private const int CorridorFloorMinY = -1, CorridorFloorMaxY = 1;

        // World cell X of the grid's west outer wall (local x = 0). Same start as the legacy
        // dungeon, keeping the corridor at x 20..27.
        private const int GridWestWorldX = 28;

        // Depth behind the boss exit opening of the walled dead-end stub (future next-map hookup).
        private const int BossExitStubDepth = 3;

        /// <summary>One enemy-density tier; rooms use the deepest tier whose MinDepth they reach.
        /// InitialCount is the room's WHOLE population (owner decision 2026-07-03: at least 10 per
        /// room, no over-time respawn - the town rest refills the field via MapResetService).</summary>
        private struct DensityTier
        {
            public int MinDepth;
            public int InitialCount;
            public (string suffix, int weight)[] Roster;
        }

        // Ordered shallow -> deep. Weights follow the LootRoller-safe weighted-roster semantics of
        // EnemySpawner; suffixes are EnemyData_* asset names. Elite share: 0% / ~5% / 16% (deep tier
        // matches the legacy elite-heavy dungeon spawner).
        private static readonly DensityTier[] Tiers =
        {
            new DensityTier
            {
                MinDepth = 1, InitialCount = 10,
                Roster = new[]
                {
                    ("HollowThrall", 90), ("RotHound", 90), ("BoneArcher", 55),
                    ("AshCaster", 55), ("GraveBrute", 35), ("EmberCrawler", 35),
                },
            },
            new DensityTier
            {
                MinDepth = 3, InitialCount = 12,
                Roster = new[]
                {
                    ("HollowThrall", 80), ("RotHound", 80), ("BoneArcher", 60),
                    ("AshCaster", 60), ("GraveBrute", 45), ("EmberCrawler", 45),
                    ("CursedCaptain", 10), ("BurningWarden", 10),
                },
            },
            new DensityTier
            {
                MinDepth = 5, InitialCount = 14,
                Roster = new[]
                {
                    ("HollowThrall", 80), ("RotHound", 80), ("BoneArcher", 70),
                    ("AshCaster", 70), ("GraveBrute", 60), ("EmberCrawler", 60),
                    ("CursedCaptain", 40), ("BurningWarden", 40),
                },
            },
        };

        [MenuItem("AshenVeil/Setup/Build Dungeon Grid")]
        public static void BuildDungeonGrid()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Dungeon Grid must run in Edit Mode, not Play Mode.");
                return;
            }

            if (GameObject.Find(GridRootName) != null)
            {
                Debug.LogError($"'{GridRootName}' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            GameObject tutorial = GameObject.Find("TutorialField");
            Transform tutorialWallsTransform = tutorial != null ? tutorial.transform.Find("Walls") : null;
            Tilemap tutorialWalls = tutorialWallsTransform != null ? tutorialWallsTransform.GetComponent<Tilemap>() : null;
            if (tutorialWalls == null)
            {
                Debug.LogError("TutorialField/Walls not found. Run AshenVeil > Setup > Build Tutorial Field first.");
                return;
            }

            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                Debug.LogError("Layer 'Obstacle' is missing. Pull the latest ProjectSettings/TagManager.asset and retry.");
                return;
            }

            DungeonLayoutConfig config = LoadOrCreateConfig();
            DungeonLayout layout = GridLayoutModel.Generate(config.ToSettings());
            if (layout.entryOpeningMinX != 0)
            {
                Debug.LogError("Entry Corner must be a WEST corner (SouthWest/NorthWest) so the grid can connect to the tutorial-field corridor.");
                return;
            }
            // The tutorial-field corridor is fixed at rows -1..1; a wider entry opening would open
            // past the corridor walls into untiled void (player could walk out of the map).
            if (layout.entryOpeningWidth != CorridorFloorMaxY - CorridorFloorMinY + 1)
            {
                Debug.LogError("Door Width must be 3 to match the fixed tutorial-field corridor (rows -1..1). Set doorWidth back to 3 in DungeonLayout_Demo01 and re-run.");
                return;
            }

            if (!RemoveLegacyDungeon())
            {
                return; // owner cancelled the legacy-field replacement
            }

            Tile groundTile = MapSetupBuilder.LoadOrCreateTile(GroundTilePath, "Tile_DungeonGround", new Color(0.16f, 0.14f, 0.18f, 1f));
            Tile wallTile = MapSetupBuilder.LoadOrCreateTile(WallTilePath, "Tile_DungeonWall", new Color(0.07f, 0.06f, 0.09f, 1f));
            if (groundTile == null || wallTile == null)
            {
                return;
            }

            var gridGo = new GameObject(GridRootName, typeof(Grid));
            Tilemap ground = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Ground", sortingOrder: -10, layer: 0);
            Tilemap walls = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Walls", sortingOrder: -5, layer: obstacleLayer);

            // Static composite so the wall collider is one merged shape, same as the other fields.
            var wallsCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
            wallsCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
            wallsBody.bodyType = RigidbodyType2D.Static;
            walls.gameObject.AddComponent<CompositeCollider2D>();

            // World placement: local (0,0) lands at (GridWestWorldX, offsetY), where offsetY aligns
            // the entry opening rows with the corridor floor rows.
            int offsetX = GridWestWorldX;
            int offsetY = CorridorFloorMinY - layout.entryOpeningMinY;

            OpenTutorialEastWall(tutorialWalls);
            FillCorridor(ground, walls, groundTile, wallTile);
            StampGrid(layout, ground, walls, groundTile, wallTile, offsetX, offsetY);
            BuildBossExitStub(layout, ground, walls, groundTile, wallTile, offsetX, offsetY);
            RebuildGate(layout, offsetX, offsetY, obstacleLayer);
            CreateRoomSpawners(layout, gridGo.transform, offsetX, offsetY);
            CreateWaypointPortals(layout, gridGo.transform, offsetX, offsetY);
            MoveBossIntoBossRoom(layout, offsetX, offsetY);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log($"AshenVeil dungeon grid built at offset ({offsetX},{offsetY}): {layout.settings.gridWidth}x{layout.settings.gridHeight} rooms, "
                + $"{layout.doors.Count} doors, footprint {layout.FootprintWidth}x{layout.FootprintHeight} cells. Save the scene (Ctrl+S) to keep it.\n"
                + "Layout signature (grep-verify against GridLayoutModelTests golden lines when using the default seed):\n"
                + layout.Signature());
        }

        private static DungeonLayoutConfig LoadOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<DungeonLayoutConfig>(ConfigPath);
            if (config != null)
            {
                return config;
            }
            if (!AssetDatabase.IsValidFolder(ConfigFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "World");
            }
            config = ScriptableObject.CreateInstance<DungeonLayoutConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Created default layout config at {ConfigPath} (seed 20261003). Tune it there and re-run the menu to re-bake.");
            return config;
        }

        /// <summary>Deletes the legacy 40x30 dungeon (field, its spawner, and the old gate object)
        /// after owner confirmation. Returns false when the owner cancels.</summary>
        private static bool RemoveLegacyDungeon()
        {
            GameObject legacyField = GameObject.Find(LegacyDungeonRootName);
            if (legacyField != null)
            {
                if (!EditorUtility.DisplayDialog(
                    "Replace legacy dungeon?",
                    $"'{LegacyDungeonRootName}' (the 40x30 arena) and '{LegacySpawnerName}' will be DELETED and replaced by the new room grid.\n\n"
                    + $"'{GateName}' is rebuilt in the new boss exit opening and '{BossName}' is moved into the new boss room.",
                    "Replace", "Cancel"))
                {
                    Debug.LogWarning("Build Dungeon Grid cancelled.");
                    return false;
                }
                Object.DestroyImmediate(legacyField);
            }

            GameObject legacySpawner = GameObject.Find(LegacySpawnerName);
            if (legacySpawner != null)
            {
                Object.DestroyImmediate(legacySpawner);
            }

            // The old gate sat behind the boss inside the legacy arena; a fresh one is rebuilt in
            // the grid's boss exit opening with identical wiring.
            GameObject legacyGate = GameObject.Find(GateName);
            if (legacyGate != null)
            {
                Object.DestroyImmediate(legacyGate);
            }
            return true;
        }

        /// <summary>Clears the corridor-height cells out of the tutorial field's east border wall
        /// (idempotent: the cells may already be open from the legacy corridor).</summary>
        private static void OpenTutorialEastWall(Tilemap tutorialWalls)
        {
            for (int y = CorridorFloorMinY; y <= CorridorFloorMaxY; y++)
            {
                tutorialWalls.SetTile(new Vector3Int(MapSetupBuilder.MaxX, y, 0), null);
            }
        }

        private static void FillCorridor(Tilemap ground, Tilemap walls, Tile groundTile, Tile wallTile)
        {
            for (int x = MapSetupBuilder.MaxX + 1; x < GridWestWorldX; x++)
            {
                for (int y = CorridorFloorMinY - 1; y <= CorridorFloorMaxY + 1; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    ground.SetTile(cell, groundTile);
                    if (y == CorridorFloorMinY - 1 || y == CorridorFloorMaxY + 1)
                    {
                        walls.SetTile(cell, wallTile);
                    }
                }
            }
        }

        private static void StampGrid(DungeonLayout layout, Tilemap ground, Tilemap walls,
            Tile groundTile, Tile wallTile, int offsetX, int offsetY)
        {
            int stride = layout.settings.roomInterior + 1;

            // Wall cells that stay open: door windows, the entry opening, and the boss exit opening.
            var openings = new HashSet<long>();
            foreach (DungeonDoor door in layout.doors)
            {
                for (int i = 0; i < door.width; i++)
                {
                    openings.Add(CellKey(
                        door.wallIsVertical ? door.cellMinX : door.cellMinX + i,
                        door.wallIsVertical ? door.cellMinY + i : door.cellMinY));
                }
            }
            for (int i = 0; i < layout.entryOpeningWidth; i++)
            {
                openings.Add(CellKey(layout.entryOpeningMinX, layout.entryOpeningMinY + i));
            }
            for (int i = 0; i < layout.bossExitOpeningWidth; i++)
            {
                openings.Add(CellKey(layout.bossExitOpeningMinX, layout.bossExitOpeningMinY + i));
            }

            for (int x = 0; x < layout.FootprintWidth; x++)
            {
                for (int y = 0; y < layout.FootprintHeight; y++)
                {
                    var cell = new Vector3Int(offsetX + x, offsetY + y, 0);
                    ground.SetTile(cell, groundTile);

                    bool onWallLine = x % stride == 0 || y % stride == 0
                        || x == layout.FootprintWidth - 1 || y == layout.FootprintHeight - 1;
                    if (onWallLine && !openings.Contains(CellKey(x, y)))
                    {
                        walls.SetTile(cell, wallTile);
                    }
                }
            }

            foreach (DungeonRoom room in layout.rooms)
            {
                foreach (PillarSpot pillar in room.pillars)
                {
                    for (int dx = 0; dx < 2; dx++)
                    {
                        for (int dy = 0; dy < 2; dy++)
                        {
                            walls.SetTile(new Vector3Int(offsetX + pillar.x + dx, offsetY + pillar.y + dy, 0), wallTile);
                        }
                    }
                }
            }
        }

        /// <summary>Walled dead-end pocket behind the boss exit opening, so the opened gate reveals
        /// floor instead of the void. The next-map corridor replaces its cap wall later.</summary>
        private static void BuildBossExitStub(DungeonLayout layout, Tilemap ground, Tilemap walls,
            Tile groundTile, Tile wallTile, int offsetX, int offsetY)
        {
            int direction = layout.bossExitOpeningMinX == 0 ? -1 : 1;
            int wallX = offsetX + layout.bossExitOpeningMinX;
            int minY = offsetY + layout.bossExitOpeningMinY - 1;
            int maxY = offsetY + layout.bossExitOpeningMinY + layout.bossExitOpeningWidth;

            for (int step = 1; step <= BossExitStubDepth + 1; step++)
            {
                int x = wallX + direction * step;
                bool cap = step == BossExitStubDepth + 1;
                for (int y = minY; y <= maxY; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    ground.SetTile(cell, groundTile);
                    if (cap || y == minY || y == maxY)
                    {
                        walls.SetTile(cell, wallTile);
                    }
                }
            }
        }

        /// <summary>Creates the boss-clear gate inside the boss exit opening: blocking collider and
        /// barrier visual span the opening; DungeonGate opens both permanently once veilwarden is
        /// cleared. The boss room's entrance door is deliberately NOT gated (softlock guard).</summary>
        private static void RebuildGate(DungeonLayout layout, int offsetX, int offsetY, int obstacleLayer)
        {
            float centerX = offsetX + layout.bossExitOpeningMinX + 0.5f;
            float centerY = offsetY + layout.bossExitOpeningMinY + layout.bossExitOpeningWidth * 0.5f;

            var gateGo = new GameObject(GateName);
            // Obstacle layer, like the legacy gate: SkillCaster's dash sweep and Projectile's
            // blocker mask only respect Obstacle - on Default the closed gate could be dashed/shot
            // through.
            gateGo.layer = obstacleLayer;
            gateGo.transform.position = new Vector3(centerX, centerY, 0f);
            // Scale spans the opening; the unit-size sprite and collider inherit it (marker pattern).
            gateGo.transform.localScale = new Vector3(1f, layout.bossExitOpeningWidth, 1f);

            var sprite = gateGo.AddComponent<SpriteRenderer>();
            string spritePath = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            sprite.sprite = string.IsNullOrEmpty(spritePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sprite.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            sprite.color = new Color(0.55f, 0.2f, 0.65f, 0.9f);
            sprite.sortingOrder = -4; // just above the walls layer

            var collider = gateGo.AddComponent<BoxCollider2D>();
            collider.isTrigger = false;
            collider.size = Vector2.one;

            var gate = gateGo.AddComponent<DungeonGate>();
            var serialized = new SerializedObject(gate);
            serialized.FindProperty("requiredBossId").stringValue = GateBossId;
            serialized.FindProperty("blockingCollider").objectReferenceValue = collider;
            serialized.FindProperty("barrierVisual").objectReferenceValue = sprite;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>One depth-tiered spawner per non-waypoint normal room, parented under the grid
        /// root (so TownSceneBuilder's strip list removes them with the field). Waypoint rooms stay
        /// spawner-free safe rooms by the layout contract.</summary>
        private static void CreateRoomSpawners(DungeonLayout layout, Transform root, int offsetX, int offsetY)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyBasePrefabPath);
            EnemyController prefabController = prefab != null ? prefab.GetComponent<EnemyController>() : null;
            if (prefabController == null)
            {
                Debug.LogError($"Could not load {EnemyBasePrefabPath}; no room spawners were created.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            int created = 0;
            foreach (DungeonRoom room in layout.rooms)
            {
                if (!room.hasSpawner)
                {
                    continue;
                }
                DensityTier tier = TierForDepth(room.distanceFromEntry);

                var spawnerGo = new GameObject($"EnemySpawner_R{room.index}", typeof(EnemySpawner));
                spawnerGo.transform.SetParent(root, false);
                spawnerGo.transform.position = new Vector3(offsetX + room.spawnerX + 0.5f, offsetY + room.spawnerY + 0.5f, 0f);

                var serialized = new SerializedObject(spawnerGo.GetComponent<EnemySpawner>());
                serialized.FindProperty("enemyPrefab").objectReferenceValue = prefabController;
                serialized.FindProperty("initialCount").intValue = tier.InitialCount;
                if (player != null)
                {
                    serialized.FindProperty("player").objectReferenceValue = player.transform;
                }

                SerializedProperty roster = serialized.FindProperty("roster");
                roster.arraySize = tier.Roster.Length;
                for (int i = 0; i < tier.Roster.Length; i++)
                {
                    string path = $"{EnemyDataFolder}/EnemyData_{tier.Roster[i].suffix}.asset";
                    var data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                    if (data == null)
                    {
                        Debug.LogWarning($"Missing enemy data at {path}; the roster row stays empty (weight 0 rows are ignored at runtime).");
                    }
                    SerializedProperty element = roster.GetArrayElementAtIndex(i);
                    element.FindPropertyRelative("data").objectReferenceValue = data;
                    element.FindPropertyRelative("weight").intValue = data != null ? tier.Roster[i].weight : 0;
                }
                serialized.ApplyModifiedPropertiesWithoutUndo();
                created++;
            }
            Debug.Log($"Created {created} depth-tiered room spawners (waypoint rooms are safe rooms).");
        }

        /// <summary>One town-return gateway per waypoint (safe) room, parented under the grid root
        /// (so TownSceneBuilder's strip list removes them with the field, and a re-bake recreates
        /// them). Box placeholders (blue square, 1.8x2.6 footprint) at each room's waypoint cell -
        /// the 3x3 pillar-free clearance around it guarantees the box fits. E-press to travel to
        /// town, matching the town-side waystone.</summary>
        private static void CreateWaypointPortals(DungeonLayout layout, Transform root, int offsetX, int offsetY)
        {
            string squarePath = AssetDatabase.GUIDToAssetPath(MapSetupBuilder.SquareSpriteGuid);
            Sprite square = string.IsNullOrEmpty(squarePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(squarePath);
            Material spriteMat = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

            int created = 0;
            foreach (DungeonRoom room in layout.rooms)
            {
                if (!room.hasWaypoint)
                {
                    continue;
                }
                var go = new GameObject($"Gateway_ToTown_R{room.index}");
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(offsetX + room.waypointX + 0.5f, offsetY + room.waypointY + 0.5f, 0f);
                go.transform.localScale = new Vector3(1.8f, 2.6f, 1f); // box placeholder footprint

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = square;
                sr.sharedMaterial = spriteMat;
                sr.color = new Color(0.3f, 0.45f, 0.85f, 0.95f);
                sr.sortingOrder = 0;

                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = Vector2.one; // world 1.8x2.6 via the transform scale, matching the town waystone box

                var portal = go.AddComponent<ScenePortal>();
                var so = new SerializedObject(portal);
                so.FindProperty("targetSceneName").stringValue = TownSceneName;
                so.FindProperty("walkInActivate").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                created++;
            }
            Debug.Log($"Created {created} town-return gateway placeholders in waypoint (safe) rooms.");
        }

        private static DensityTier TierForDepth(int depth)
        {
            DensityTier tier = Tiers[0];
            foreach (DensityTier candidate in Tiers)
            {
                if (depth >= candidate.MinDepth)
                {
                    tier = candidate;
                }
            }
            return tier;
        }

        /// <summary>Moves the existing boss scene instance into the new boss room's center.</summary>
        private static void MoveBossIntoBossRoom(DungeonLayout layout, int offsetX, int offsetY)
        {
            GameObject boss = GameObject.Find(BossName);
            DungeonRoom bossRoom = layout.rooms[layout.bossRoomIndex];
            var position = new Vector3(
                offsetX + bossRoom.interiorMinX + bossRoom.interiorSize / 2 + 0.5f,
                offsetY + bossRoom.interiorMinY + bossRoom.interiorSize / 2 + 0.5f, 0f);
            if (boss == null)
            {
                Debug.LogWarning($"'{BossName}' not found in the scene; place the boss at {position} manually.");
                return;
            }
            boss.transform.position = position;
        }

        private static long CellKey(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }
    }
}
