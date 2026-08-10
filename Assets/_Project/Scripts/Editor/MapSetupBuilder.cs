using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using AshenVeil.Cameras;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click tutorial field geometry for the open scene.
    /// Menu: AshenVeil > Setup > Build Tutorial Field.
    /// Creates a Grid with a Ground tilemap (visual) and a Walls tilemap (Obstacle layer,
    /// TilemapCollider2D merged into a static CompositeCollider2D), generates the two Tile
    /// assets from the project's square sprite if missing, fills a 40x24 arena (border walls
    /// plus a few pillars placed clear of the spawner ring), and attaches CameraFollow to the
    /// main camera wired to the Player. Idempotent guard: aborts when TutorialField exists.
    /// </summary>
    public static class MapSetupBuilder
    {
        private const string FieldRootName = "TutorialField";
        private const string TilesFolder = "Assets/_Project/Art/Tilesets";
        private const string GroundTilePath = TilesFolder + "/Tile_Ground.asset";
        private const string WallTilePath = TilesFolder + "/Tile_Wall.asset";

        // The plain square sprite already used by enemy/drop placeholders.
        internal const string SquareSpriteGuid = "311925a002f4447b3a28927169b83ea6";

        // Arena cell bounds (inclusive). 40 x 24 cells centered near the origin.
        // Internal so DungeonSetupBuilder can cut its corridor through the east wall (MaxX).
        internal const int MinX = -20, MaxX = 19, MinY = -12, MaxY = 11;

        // 2x2 pillar bottom-left corners. All at least 10 units from the EnemySpawner position
        // in 02_Dungeon01_RuinedOutskirts (-2.9, -1.8) so spawned enemies cannot appear inside a pillar.
        // Internal so DungeonEntranceArtBuilder can dress the same pillars with the delivered art.
        internal static readonly Vector2Int[] PillarCorners =
        {
            new Vector2Int(8, 6),
            new Vector2Int(12, -5),
            new Vector2Int(-12, 6),
            new Vector2Int(-13, -6),
            new Vector2Int(5, -9),
        };

        [MenuItem("AshenVeil/Setup/Build Tutorial Field")]
        public static void BuildTutorialField()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Tutorial Field must run in Edit Mode, not Play Mode.");
                return;
            }

            if (GameObject.Find(FieldRootName) != null)
            {
                Debug.LogError($"'{FieldRootName}' already exists in the scene. Delete it first to rebuild.");
                return;
            }

            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                Debug.LogError("Layer 'Obstacle' is missing. Pull the latest ProjectSettings/TagManager.asset and retry.");
                return;
            }

            Tile groundTile = LoadOrCreateTile(GroundTilePath, "Tile_Ground", new Color(0.27f, 0.24f, 0.22f, 1f));
            Tile wallTile = LoadOrCreateTile(WallTilePath, "Tile_Wall", new Color(0.13f, 0.11f, 0.14f, 1f));
            if (groundTile == null || wallTile == null)
            {
                return;
            }

            var gridGo = new GameObject(FieldRootName, typeof(Grid));

            Tilemap ground = CreateTilemapChild(gridGo.transform, "Ground", sortingOrder: -10, layer: 0);
            Tilemap walls = CreateTilemapChild(gridGo.transform, "Walls", sortingOrder: -5, layer: obstacleLayer);

            // Static composite so the wall collider is one merged shape instead of per-cell boxes.
            var wallsCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
            wallsCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var wallsBody = walls.gameObject.GetComponent<Rigidbody2D>();
            if (wallsBody == null)
            {
                wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
            }
            wallsBody.bodyType = RigidbodyType2D.Static;
            walls.gameObject.AddComponent<CompositeCollider2D>();

            FillArena(ground, walls, groundTile, wallTile);
            AttachCameraFollow();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil tutorial field built (ground, walls, camera follow). Save the scene (Ctrl+S) to keep it.");
        }

        internal static Tilemap CreateTilemapChild(Transform parent, string name, int sortingOrder, int layer)
        {
            var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(parent, false);
            go.layer = layer;
            go.GetComponent<TilemapRenderer>().sortingOrder = sortingOrder;
            return go.GetComponent<Tilemap>();
        }

        private static void FillArena(Tilemap ground, Tilemap walls, Tile groundTile, Tile wallTile)
        {
            for (int x = MinX; x <= MaxX; x++)
            {
                for (int y = MinY; y <= MaxY; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    ground.SetTile(cell, groundTile);

                    bool border = x == MinX || x == MaxX || y == MinY || y == MaxY;
                    if (border)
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

        private static void AttachCameraFollow()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                Debug.LogWarning("No main camera found; add CameraFollow to your camera manually.");
                return;
            }

            if (camera.GetComponent<CameraFollow>() != null)
            {
                return;
            }

            var follow = camera.gameObject.AddComponent<CameraFollow>();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var so = new SerializedObject(follow);
                SerializedProperty property = so.FindProperty("target");
                if (property != null)
                {
                    property.objectReferenceValue = player.transform;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        internal static Tile LoadOrCreateTile(string path, string name, Color color)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (existing != null)
            {
                return existing;
            }

            string spritePath = AssetDatabase.GUIDToAssetPath(SquareSpriteGuid);
            Sprite sprite = string.IsNullOrEmpty(spritePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                Debug.LogError("Could not load the square placeholder sprite; cannot create tile assets.");
                return null;
            }

            if (!AssetDatabase.IsValidFolder(TilesFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art", "Tilesets");
            }

            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.name = name;
            tile.sprite = sprite;
            tile.color = color;
            AssetDatabase.CreateAsset(tile, path);
            return tile;
        }
    }
}
