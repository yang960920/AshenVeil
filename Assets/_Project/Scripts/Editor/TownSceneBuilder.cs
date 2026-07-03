using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using AshenVeil.Boss;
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
    /// dungeon tilemaps, spawners, boss, dungeon gate, the return portal) and ADDING a small walled town
    /// room, an Emberkeeper healer, and a Waystone portal into the combat scene. Finally it makes Town
    /// the first Build Settings scene (combat second).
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

        // Scenery / one-off objects removed by name. Enemies, spawners and the boss are removed by
        // COMPONENT below (robust against any count or naming - e.g. hand-placed Enemy_* instances that
        // a name list would miss). MapResetService is combat-only: leaving it in Town would let it
        // consume the regenerate request before the player ever reaches the dungeon. Missing names skip.
        private static readonly string[] CombatOnlyObjects =
        {
            "TutorialField", "DungeonField", "DungeonGridField", "DungeonGate_Demo01", "Portal_To_Town",
            "MapResetService",
        };

        // Small walled town room, inclusive cell bounds, centred on the origin.
        private const int MinX = -11, MaxX = 11, MinY = -8, MaxY = 8;

        private static readonly Vector3 PlayerSpawn = new Vector3(0f, 0f, 0f);
        private static readonly Vector3 HealerPosition = new Vector3(-6f, 0f, 0f);
        private static readonly Vector3 PortalPosition = new Vector3(6f, 0f, 0f);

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

            EditorSceneManager.MarkSceneDirty(town);
            EditorSceneManager.SaveScene(town);

            SetBuildSettings();

            Debug.Log("AshenVeil Town scene built (01_Town): combat objects stripped, town room + Emberkeeper + " +
                      "Waystone added, Build Settings set to Town first. Add the Portal_To_Town return portal to " +
                      "04_Test_Combat if it is not there yet.");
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

        /// <summary>Builds a small walled room so the safe zone is enclosed (reuses the tutorial tiles).</summary>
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

            var gridGo = new GameObject("TownField", typeof(Grid));
            Tilemap ground = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Ground", sortingOrder: -10, layer: 0);
            Tilemap walls = MapSetupBuilder.CreateTilemapChild(gridGo.transform, "Walls", sortingOrder: -5, layer: obstacleLayer);

            var wallsCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
            wallsCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
            wallsBody.bodyType = RigidbodyType2D.Static;
            walls.gameObject.AddComponent<CompositeCollider2D>();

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

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            UiSetupBuilder.StretchFull((RectTransform)panel.transform);
            panel.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.05f, 0.8f);

            TextMeshProUGUI title = UiSetupBuilder.CreateText(panel.transform, "TitleText", 34f, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.color = new Color(0.95f, 0.8f, 0.45f, 1f);
            UiSetupBuilder.PlaceCentered((RectTransform)title.transform, new Vector2(0f, 120f), new Vector2(700f, 50f));

            Button healButton = UiSetupBuilder.CreateMenuButton(panel.transform, "HealButton",
                new Vector2(0f, 30f), new Vector2(340f, 54f), out TextMeshProUGUI healLabel);
            Button resetButton = UiSetupBuilder.CreateMenuButton(panel.transform, "ResetButton",
                new Vector2(0f, -40f), new Vector2(340f, 54f), out TextMeshProUGUI resetLabel);
            // Reddish tint: this choice refills the whole dungeon, visually set apart from resting.
            resetButton.GetComponent<Image>().color = new Color(0.45f, 0.2f, 0.2f, 1f);
            Button closeButton = UiSetupBuilder.CreateMenuButton(panel.transform, "CloseButton",
                new Vector2(0f, -110f), new Vector2(340f, 54f), out TextMeshProUGUI closeLabel);

            var ui = root.AddComponent<HealerDialogueUI>();
            var so = new SerializedObject(ui);
            UiSetupBuilder.SetReference(so, "panelRoot", panel);
            UiSetupBuilder.SetReference(so, "titleText", title);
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

        private static void CreatePortalToCombat()
        {
            GameObject go = CreateMarker("Waystone_To_Dungeon01", PortalPosition, new Color(0.3f, 0.45f, 0.85f, 0.95f));
            var portal = go.AddComponent<ScenePortal>();
            var so = new SerializedObject(portal);
            so.FindProperty("targetSceneName").stringValue = CombatSceneName;
            so.FindProperty("walkInActivate").boolValue = false;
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
