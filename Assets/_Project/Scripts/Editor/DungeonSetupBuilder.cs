using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using AshenVeil.Enemy;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click dungeon map for the open scene, east of the tutorial field and connected by a
    /// corridor - same scene, no scene-transition system in the demo (Docs/12).
    /// Menu: AshenVeil > Setup > Build Dungeon Map.
    /// Cuts a 3-cell gap through the tutorial field's east wall, builds a walled corridor and a
    /// darker 40x30 dungeon arena (own Grid + Ground/Walls tilemaps mirroring the tutorial
    /// structure), partitions off a boss room with a doorway, creates the elite-heavy
    /// EnemySpawner_Dungeon, and moves the Boss_Veilwarden scene instance into the boss room.
    /// Idempotent guard: aborts when DungeonField exists. Requires Build Tutorial Field first.
    /// </summary>
    public static class DungeonSetupBuilder
    {
        private const string DungeonRootName = "DungeonField";
        private const string TutorialRootName = "TutorialField";
        private const string SpawnerName = "EnemySpawner_Dungeon";
        private const string BossName = "Boss_Veilwarden";

        private const string GroundTilePath = "Assets/_Project/Art/Tilesets/Tile_DungeonGround.asset";
        private const string WallTilePath = "Assets/_Project/Art/Tilesets/Tile_DungeonWall.asset";

        private const string EnemyBasePrefabPath = "Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab";
        private const string EnemyDataFolder = "Assets/_Project/ScriptableObjects/Enemies";

        // Corridor between the tutorial east wall gap and the dungeon's west opening.
        // Floor rows -1..1 walled at -2 and 2; both ends meet existing border walls flush.
        private const int CorridorMinX = MapSetupBuilder.MaxX + 1;
        private const int CorridorMaxX = 27;
        private const int CorridorFloorMinY = -1, CorridorFloorMaxY = 1;

        // Dungeon arena cell bounds (inclusive). 40 x 30 cells east of the tutorial field.
        private const int MinX = 28, MaxX = 67, MinY = -15, MaxY = 14;

        // North-south partition wall; everything east of it is the boss room.
        private const int PartitionX = 54;
        private const int DoorMinY = -2, DoorMaxY = 2;

        private static readonly Vector3 SpawnerPosition = new Vector3(42f, 0f, 0f);
        private static readonly Vector3 BossPosition = new Vector3(60f, 0f, 0f);

        // 2x2 pillar bottom-left corners. All at least 10 units from SpawnerPosition so the
        // spawn ring (radius 4..8) can never place enemies inside geometry (tutorial-field rule).
        private static readonly Vector2Int[] PillarCorners =
        {
            new Vector2Int(33, 8),
            new Vector2Int(33, -9),
            new Vector2Int(48, 9),
            new Vector2Int(48, -10),
            new Vector2Int(37, -13),
        };

        // Elite-heavy weighted roster (EnemyData asset suffix, weight). Elites carry 80/500 = 16%
        // combined weight here versus their rare appearance in the tutorial field spawner.
        private static readonly (string suffix, int weight)[] DungeonRoster =
        {
            ("HollowThrall", 80),
            ("RotHound", 80),
            ("BoneArcher", 70),
            ("AshCaster", 70),
            ("GraveBrute", 60),
            ("EmberCrawler", 60),
            ("CursedCaptain", 40),
            ("BurningWarden", 40),
        };

        [MenuItem("AshenVeil/Setup/Build Dungeon Map")]
        public static void BuildDungeonMap()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Dungeon Map must run in Edit Mode, not Play Mode.");
                return;
            }

            if (GameObject.Find(DungeonRootName) != null)
            {
                Debug.LogError($"'{DungeonRootName}' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            // The 10x room grid (Build Dungeon Grid, Docs/12 2026-07-03) replaced this legacy arena
            // and occupies the same world area; stamping both would corrupt the baked map.
            if (GameObject.Find("DungeonGridField") != null)
            {
                Debug.LogError("'DungeonGridField' exists - the legacy 40x30 dungeon was replaced by AshenVeil > Setup > Build Dungeon Grid. Delete 'DungeonGridField' first if you really want the legacy arena back.");
                return;
            }

            GameObject tutorial = GameObject.Find(TutorialRootName);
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

            Tile groundTile = MapSetupBuilder.LoadOrCreateTile(GroundTilePath, "Tile_DungeonGround", new Color(0.16f, 0.14f, 0.18f, 1f));
            Tile wallTile = MapSetupBuilder.LoadOrCreateTile(WallTilePath, "Tile_DungeonWall", new Color(0.07f, 0.06f, 0.09f, 1f));
            if (groundTile == null || wallTile == null)
            {
                return;
            }

            var gridGo = new GameObject(DungeonRootName, typeof(Grid));

            Tilemap ground = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Ground", sortingOrder: -10, layer: 0);
            Tilemap walls = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Walls", sortingOrder: -5, layer: obstacleLayer);

            // Static composite so the wall collider is one merged shape, same as the tutorial field.
            var wallsCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
            wallsCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var wallsBody = walls.gameObject.GetComponent<Rigidbody2D>();
            if (wallsBody == null)
            {
                wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
            }
            wallsBody.bodyType = RigidbodyType2D.Static;
            walls.gameObject.AddComponent<CompositeCollider2D>();

            OpenTutorialEastWall(tutorialWalls);
            FillCorridor(ground, walls, groundTile, wallTile);
            FillDungeon(ground, walls, groundTile, wallTile);
            CreateDungeonSpawner();
            MoveBossIntoBossRoom();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil dungeon map built (corridor, arena, boss room, dungeon spawner, boss moved). Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>Clears the corridor-height cells out of the tutorial field's east border wall.</summary>
        private static void OpenTutorialEastWall(Tilemap tutorialWalls)
        {
            for (int y = CorridorFloorMinY; y <= CorridorFloorMaxY; y++)
            {
                tutorialWalls.SetTile(new Vector3Int(MapSetupBuilder.MaxX, y, 0), null);
            }
        }

        private static void FillCorridor(Tilemap ground, Tilemap walls, Tile groundTile, Tile wallTile)
        {
            for (int x = CorridorMinX; x <= CorridorMaxX; x++)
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

        private static void FillDungeon(Tilemap ground, Tilemap walls, Tile groundTile, Tile wallTile)
        {
            for (int x = MinX; x <= MaxX; x++)
            {
                for (int y = MinY; y <= MaxY; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    ground.SetTile(cell, groundTile);

                    bool border = x == MinX || x == MaxX || y == MinY || y == MaxY;
                    bool westOpening = x == MinX && y >= CorridorFloorMinY && y <= CorridorFloorMaxY;
                    bool partition = x == PartitionX && (y < DoorMinY || y > DoorMaxY);
                    if ((border && !westOpening) || partition)
                    {
                        walls.SetTile(cell, wallTile);
                    }
                }
            }

            foreach (Vector2Int corner in PillarCorners)
            {
                for (int x = 0; x < 2; x++)
                {
                    for (int y = 0; y < 2; y++)
                    {
                        walls.SetTile(new Vector3Int(corner.x + x, corner.y + y, 0), wallTile);
                    }
                }
            }
        }

        /// <summary>Creates and wires the elite-heavy dungeon spawner (skipped when it already exists).</summary>
        private static void CreateDungeonSpawner()
        {
            if (GameObject.Find(SpawnerName) != null)
            {
                Debug.Log($"'{SpawnerName}' already exists; keeping its current wiring.");
                return;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyBasePrefabPath);
            EnemyController prefabController = prefab != null ? prefab.GetComponent<EnemyController>() : null;
            if (prefabController == null)
            {
                Debug.LogError($"Could not load {EnemyBasePrefabPath}; the dungeon spawner was not created.");
                return;
            }

            var spawnerGo = new GameObject(SpawnerName, typeof(EnemySpawner));
            spawnerGo.transform.position = SpawnerPosition;

            var serialized = new SerializedObject(spawnerGo.GetComponent<EnemySpawner>());
            serialized.FindProperty("enemyPrefab").objectReferenceValue = prefabController;
            serialized.FindProperty("spawnInterval").floatValue = 3.5f;
            serialized.FindProperty("maxAlive").intValue = 8;
            serialized.FindProperty("initialCount").intValue = 4;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                serialized.FindProperty("player").objectReferenceValue = player.transform;
            }

            SerializedProperty roster = serialized.FindProperty("roster");
            roster.arraySize = DungeonRoster.Length;
            for (int i = 0; i < DungeonRoster.Length; i++)
            {
                string path = $"{EnemyDataFolder}/EnemyData_{DungeonRoster[i].suffix}.asset";
                var data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                if (data == null)
                {
                    Debug.LogWarning($"Missing enemy data at {path}; the roster row stays empty (weight 0 rows are ignored at runtime).");
                }
                SerializedProperty element = roster.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("data").objectReferenceValue = data;
                element.FindPropertyRelative("weight").intValue = data != null ? DungeonRoster[i].weight : 0;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Moves the existing boss scene instance into the boss room.</summary>
        private static void MoveBossIntoBossRoom()
        {
            GameObject boss = GameObject.Find(BossName);
            if (boss == null)
            {
                Debug.LogWarning($"'{BossName}' not found in the scene; place the boss at {BossPosition} manually.");
                return;
            }
            boss.transform.position = BossPosition;
        }
    }
}
