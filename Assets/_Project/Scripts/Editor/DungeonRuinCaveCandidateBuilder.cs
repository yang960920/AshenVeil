using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Boss;
using AshenVeil.Cameras;
using AshenVeil.Enemy;
using AshenVeil.Progression;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Rebuilds only the copied dungeon candidate from the modular ruin-cave art set.
    /// Room01 Base remains a layout reference only and is never rendered in the scene.
    /// The production dungeon and Build Settings are never touched. Re-running is idempotent.
    /// </summary>
    public static partial class DungeonRuinCaveCandidateBuilder
    {
        private const string CandidateScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts_HUDCandidate.unity";
        private const string OldGridName = "DungeonGridField";
        private const string ArtRootName = "DungeonArt_RuinCaveVerticalSlice";
        private const string VisionCanvasName = "DungeonVision_Canvas";
        private const string RetainedSpawnerName = "EnemySpawner_R1";
        private const string FinalGameplayRootName = "DungeonGameplay_Final";

        private const string BossPrefabPath =
            "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab";
        private const string GatewaySpritePath =
            "Assets/_Project/Art/Town/Gateway.png";
        private const string EnemyDataFolder =
            "Assets/_Project/ScriptableObjects/Enemies";

        private const string ArtFolder = "Assets/_Project/Art/Environment/DungeonRuinCave";
        private const string ExteriorBedrockPath =
            "Assets/_Project/Art/Environment/DungeonEntrance_Bedrock.png";
        private const string VisionMaterialPath = ArtFolder + "/DungeonPlayerVision.mat";
        private const string RoomMaterialPath = ArtFolder + "/DungeonRoom_Unlit.mat";
        private const string FloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather.mat";
        private const string MidFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_Depths.mat";
        private const string DeepFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_FarDepths.mat";
        private const string GalleryFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_BlackGallery.mat";
        private const string TurnFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_ChasmTurn.mat";
        private const string VaultFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_DeepVault.mat";
        private const string SanctumFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_SanctumRise.mat";
        private const string BossFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_BossApproach.mat";
        private const string StairAFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_StairA.mat";
        private const string StairBFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_StairB.mat";
        private const string StairCFloorBlendMaterialPath = ArtFolder + "/DungeonFloor_Feather_StairC.mat";
        private const string EntranceWaypointPath =
            "Assets/_Project/ScriptableObjects/World/Waypoints/Waypoint_Dungeon01_Entrance.asset";
        private const string DepthsWaypointPath =
            "Assets/_Project/ScriptableObjects/World/Waypoints/Waypoint_Dungeon01_Depths.asset";
        private const string FarDepthsWaypointPath =
            "Assets/_Project/ScriptableObjects/World/Waypoints/Waypoint_Dungeon01_FarDepths.asset";

        private const float RoomPixelsPerUnit = 50f;
        private const float ModularPixelsPerUnit = 200f;
        private const float RoomPixelWidth = 1672f;
        private const float RoomPixelHeight = 941f;
        private const int FloorOrder = -100;
        private const int ExteriorRockOrder = -120;
        private const int BackWallOrder = -30;
        private const int BackDecorationOrder = -15;
        private const int ForegroundOrder = 60;
        private const int StairOrder = -5;
        private const float ExpandedBoundaryThickness = 0.42f;

        // Both room plates use the same center pivot, PPU and transform. Never offset one layer.
        private static readonly Vector2 RoomCenter = new Vector2(40f, 0f);
        private static readonly Vector2 PlayerStartPixel = new Vector2(280f, 690f);
        private static readonly Vector2 EncounterCenterPixel = new Vector2(1160f, 580f);

        private static Rect DungeonBounds = new Rect(17f, -10f, 215f, 86f);
        private static readonly Vector2 ExpandedPlayerStart = new Vector2(28.9f, -4.4f);
        private static readonly Vector2 StairACenter = new Vector2(51.05f, -0.42f);
        private static readonly Vector2 StairBCenter = new Vector2(74.87f, 10.59f);
        private static readonly Vector2 StairCCenter = new Vector2(164f, 48f);
        private static readonly Vector2 StairCLogicalOpening = new Vector2(161.7f, 165.6f);
        // Boundary strips no longer extend into authored passages. Keep the visual and
        // physical Stair C opening on the same logical endpoints.
        private static readonly Vector2 StairCVisibleOpening = StairCLogicalOpening;
        private static readonly Vector2 BossSpawnAnchor = new Vector2(214f, 59.5f);
        private static readonly Vector2 NextRegionPortalAnchor = new Vector2(222f, 61f);
        private static readonly Vector2 TownPortalAnchor = new Vector2(24.5f, -4.4f);
        private static readonly Vector2[] WaypointAnchors =
        {
            new Vector2(31f, -3.8f),
            new Vector2(115.5f, 27.5f),
            new Vector2(160f, 59f),
        };

        private sealed class SectionSpec
        {
            public string Name;
            public float Top;
            public float Bottom;
            public float TopLeft;
            public float TopRight;
            public float BottomLeft;
            public float BottomRight;
            public Vector2[] TopOpenings = Array.Empty<Vector2>();
            public Vector2[] BottomOpenings = Array.Empty<Vector2>();
            public Vector2 LeftOpeningT = new Vector2(-1f, -1f);
            public Vector2 RightOpeningT = new Vector2(-1f, -1f);
            public int FloorVariationSeed;
            public int FloorVariationDensityPermille = 300;

            public Rect Bounds
            {
                get
                {
                    float minX = Mathf.Min(TopLeft, BottomLeft);
                    float maxX = Mathf.Max(TopRight, BottomRight);
                    return Rect.MinMaxRect(minX, Bottom, maxX, Top);
                }
            }
        }

        private static readonly SectionSpec EntranceSection = new SectionSpec
        {
            Name = "Entrance",
            Top = WalkableTop,
            Bottom = WalkableBottom,
            TopLeft = WalkableTopLeft,
            TopRight = WalkableTopRight,
            BottomLeft = WalkableBottomLeft,
            BottomRight = WalkableBottomRight,
            RightOpeningT = new Vector2(0.61f, 0.82f),
            FloorVariationSeed = 1013,
            FloorVariationDensityPermille = 200,
        };

        private static readonly SectionSpec DepthsSection = new SectionSpec
        {
            Name = "Depths",
            Top = 11.2f,
            Bottom = 0f,
            TopLeft = 53f,
            TopRight = 80f,
            BottomLeft = 51.5f,
            BottomRight = 84f,
            TopOpenings = new[] { new Vector2(72.8f, 76.0f) },
            LeftOpeningT = new Vector2(0f, 0.18f),
            FloorVariationSeed = 2027,
            FloorVariationDensityPermille = 300,
        };

        private static readonly SectionSpec FarDepthsSection = new SectionSpec
        {
            Name = "FarDepths",
            Top = 27f,
            Bottom = 12f,
            TopLeft = 75f,
            TopRight = 100f,
            BottomLeft = 68f,
            BottomRight = 104f,
            BottomOpenings = new[] { new Vector2(72.8f, 76.0f) },
            RightOpeningT = new Vector2(0.28f, 0.72f),
            FloorVariationSeed = 3041,
            FloorVariationDensityPermille = 340,
        };

        private static readonly SectionSpec BlackGallerySection = new SectionSpec
        {
            Name = "BlackGallery",
            Top = 29.5f,
            Bottom = 16.5f,
            TopLeft = 99f,
            TopRight = 132f,
            BottomLeft = 100.5f,
            BottomRight = 139f,
            TopOpenings = new[] { new Vector2(121f, 128f) },
            LeftOpeningT = new Vector2(0f, 0.52f),
            FloorVariationSeed = 4051,
            FloorVariationDensityPermille = 380,
        };

        private static readonly SectionSpec ChasmTurnSection = new SectionSpec
        {
            Name = "ChasmTurn",
            Top = 45.5f,
            Bottom = 28f,
            TopLeft = 113f,
            TopRight = 143f,
            BottomLeft = 119f,
            BottomRight = 151f,
            BottomOpenings = new[] { new Vector2(121f, 128f) },
            // ChasmTurn and DeepVault overlap across this whole side. Treat that overlap as
            // one broad passage instead of leaving parallel wall strips on visible floor.
            RightOpeningT = new Vector2(0.31f, 1f),
            FloorVariationSeed = 5077,
            FloorVariationDensityPermille = 360,
        };

        private static readonly SectionSpec DeepVaultSection = new SectionSpec
        {
            Name = "DeepVault",
            Top = 47.5f,
            Bottom = 33.5f,
            TopLeft = 142f,
            TopRight = 179f,
            BottomLeft = 141f,
            BottomRight = 183f,
            TopOpenings = new[] { StairCLogicalOpening },
            LeftOpeningT = new Vector2(0f, 0.86f),
            FloorVariationSeed = 6091,
            FloorVariationDensityPermille = 400,
        };

        private static readonly SectionSpec SanctumRiseSection = new SectionSpec
        {
            Name = "SanctumRise",
            Top = 63.5f,
            Bottom = 48.5f,
            TopLeft = 157f,
            TopRight = 187f,
            BottomLeft = 153f,
            BottomRight = 190f,
            // This row is visual-only. Align its visible opening with the inner faces of the
            // authoritative DeepVault top colliders so no floor-looking strip remains blocked.
            BottomOpenings = new[] { StairCVisibleOpening },
            RightOpeningT = new Vector2(0.38f, 0.85f),
            FloorVariationSeed = 7103,
            FloorVariationDensityPermille = 420,
        };

        private static readonly SectionSpec BossApproachSection = new SectionSpec
        {
            Name = "BossApproach",
            Top = 67f,
            Bottom = 52f,
            TopLeft = 185f,
            TopRight = 222f,
            BottomLeft = 181f,
            BottomRight = 226f,
            LeftOpeningT = new Vector2(0.15f, 0.65f),
            FloorVariationSeed = 8111,
            FloorVariationDensityPermille = 340,
        };

        // A stair sprite is visual art, not a walkable-floor definition. These narrow,
        // clipped floor bridges follow the centre of each stair and overlap both adjoining
        // section plates. They keep the approved room silhouettes intact while ensuring a
        // player-sized footprint never has to cross an unrendered or logically invalid gap.
        private static readonly SectionSpec StairABridgeSection = new SectionSpec
        {
            Name = "StairABridge",
            Top = 2.45f,
            Bottom = -2.75f,
            TopLeft = 52.10f,
            TopRight = 54.20f,
            BottomLeft = 48.30f,
            BottomRight = 50.40f,
            FloorVariationSeed = 9013,
            FloorVariationDensityPermille = 0,
        };

        private static readonly SectionSpec StairBBridgeSection = new SectionSpec
        {
            Name = "StairBBridge",
            Top = 13.30f,
            Bottom = 8.30f,
            TopLeft = 71.82f,
            TopRight = 73.92f,
            BottomLeft = 75.51f,
            BottomRight = 77.61f,
            FloorVariationSeed = 9029,
            FloorVariationDensityPermille = 0,
        };

        private static readonly SectionSpec StairCBridgeSection = new SectionSpec
        {
            Name = "StairCBridge",
            Top = 50.60f,
            Bottom = 45.40f,
            TopLeft = 164.85f,
            TopRight = 166.95f,
            BottomLeft = 161.05f,
            BottomRight = 163.15f,
            FloorVariationSeed = 9041,
            FloorVariationDensityPermille = 0,
        };

        private static readonly SectionSpec[] AllSections =
        {
            EntranceSection,
            DepthsSection,
            FarDepthsSection,
            BlackGallerySection,
            ChasmTurnSection,
            DeepVaultSection,
            SanctumRiseSection,
            BossApproachSection,
        };

        private static readonly SectionSpec[] StairBridgeSections =
        {
            StairABridgeSection,
            StairBBridgeSection,
            StairCBridgeSection,
        };

        // The visible wall rows and the collision boundary share these inner-floor edges.
        // Keeping one source of truth prevents invisible blockers from drifting away from art.
        private const float WallLeftPivot = 24.9f;
        private const float WallRightPivot = 55.1f;
        private const float ForegroundWallPivotY = -9.80f;
        private const float WalkableTop = 2.25f;
        private const float WalkableBottom = -6.55f;
        private const float WalkableTopLeft = 30.8f;
        private const float WalkableTopRight = 49.2f;
        private const float WalkableBottomLeft = 23.8f;
        private const float WalkableBottomRight = 56.2f;

        // Floor-facing alpha contour of ENV_ForegroundOccluder_02. The foreground art has
        // deep U-shaped gaps, so a straight bottom collider would block visibly open floor.
        // Alternating flipX keeps neighbouring endpoints at the same height.
        private static readonly Vector2[] ForegroundFloorContour =
        {
            new Vector2(-4.230f, 2.885f),
            new Vector2(-4.035f, 3.295f),
            new Vector2(-3.635f, 3.410f),
            new Vector2(-3.235f, 3.395f),
            new Vector2(-2.835f, 3.580f),
            new Vector2(-2.435f, 3.215f),
            new Vector2(-2.035f, 2.905f),
            new Vector2(-1.635f, 2.685f),
            new Vector2(-1.235f, 2.345f),
            new Vector2(-0.835f, 2.250f),
            new Vector2(-0.435f, 2.120f),
            new Vector2(-0.035f, 2.070f),
            new Vector2(0.365f, 2.035f),
            new Vector2(0.765f, 2.010f),
            new Vector2(1.165f, 1.950f),
            new Vector2(1.565f, 2.170f),
            new Vector2(1.965f, 2.195f),
            new Vector2(2.365f, 2.550f),
            new Vector2(2.765f, 2.365f),
            new Vector2(3.165f, 2.040f),
            new Vector2(3.565f, 1.860f),
            new Vector2(3.965f, 1.700f),
            new Vector2(4.220f, 1.350f),
        };

        private static Rect RoomCanvasBounds => new Rect(
            RoomCenter.x - RoomPixelWidth / (2f * RoomPixelsPerUnit),
            RoomCenter.y - RoomPixelHeight / (2f * RoomPixelsPerUnit),
            RoomPixelWidth / RoomPixelsPerUnit,
            RoomPixelHeight / RoomPixelsPerUnit);

        private sealed class ArtSet
        {
            public Sprite FloorA;
            public Sprite FloorB;
            public Sprite BackWallA;
            public Sprite BackWallB;
            public Sprite SideWallA;
            public Sprite SideWallB;
            public Sprite ForegroundA;
            public Sprite ForegroundB;
            public Sprite InnerCorner;
            public Sprite OuterCorner;
            public Sprite EndCap;
            public Sprite DoorArch;
            public Sprite BrokenPillar;
            public Sprite RubbleA;
            public Sprite RubbleB;
            public Sprite RubbleHero;
            public Sprite StalagmiteA;
            public Sprite StalagmiteB;
            public Sprite Brazier;
            public Sprite StairA;
            public Sprite StairB;
            public Sprite ExteriorBedrock;
            public Sprite RockMassBackfill;
            public Sprite CliffFaceFill;
            public Sprite CliffTopStrip;
            public Sprite CliffUpperMass;
            public Sprite CliffGapPatch;
        }

        [MenuItem("AshenVeil/Setup/Build Dungeon Ruin Cave Candidate")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Dungeon Ruin Cave Candidate must run in Edit Mode.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CandidateScenePath) == null)
            {
                Debug.LogError($"Candidate scene is missing: {CandidateScenePath}");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ArtSet art = LoadArtSet();
            if (art == null)
            {
                return;
            }

            Material roomMaterial = EnsureMaterial(
                RoomMaterialPath,
                "Universal Render Pipeline/2D/Sprite-Unlit-Default");
            string[] floorMaterialPaths =
            {
                FloorBlendMaterialPath,
                MidFloorBlendMaterialPath,
                DeepFloorBlendMaterialPath,
                GalleryFloorBlendMaterialPath,
                TurnFloorBlendMaterialPath,
                VaultFloorBlendMaterialPath,
                SanctumFloorBlendMaterialPath,
                BossFloorBlendMaterialPath,
            };
            var floorMaterials = new Material[floorMaterialPaths.Length];
            for (int i = 0; i < floorMaterialPaths.Length; i++)
            {
                floorMaterials[i] = EnsureMaterial(
                    floorMaterialPaths[i], "AshenVeil/Environment/SpriteEdgeFeather");
            }
            string[] stairFloorMaterialPaths =
            {
                StairAFloorBlendMaterialPath,
                StairBFloorBlendMaterialPath,
                StairCFloorBlendMaterialPath,
            };
            var stairFloorMaterials = new Material[stairFloorMaterialPaths.Length];
            for (int i = 0; i < stairFloorMaterialPaths.Length; i++)
            {
                stairFloorMaterials[i] = EnsureMaterial(
                    stairFloorMaterialPaths[i], "AshenVeil/Environment/SpriteEdgeFeather");
            }
            Material visionMaterial = EnsureMaterial(
                VisionMaterialPath,
                "AshenVeil/UI/PlayerVision");
            if (roomMaterial == null || visionMaterial == null
                || Array.Exists(floorMaterials, material => material == null)
                || Array.Exists(stairFloorMaterials, material => material == null))
            {
                return;
            }
            for (int i = 0; i < AllSections.Length; i++)
            {
                ConfigureFloorMaterial(floorMaterials[i], AllSections[i]);
            }
            for (int i = 0; i < StairBridgeSections.Length; i++)
            {
                ConfigureFloorMaterial(stairFloorMaterials[i], StairBridgeSections[i]);
            }

            Scene scene = EditorSceneManager.OpenScene(CandidateScenePath, OpenSceneMode.Single);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Camera camera = Camera.main;
            if (player == null || camera == null)
            {
                Debug.LogError("The candidate requires a Player-tagged object and Main Camera.");
                return;
            }

            EnemySpawner retainedSpawner = DetachRetainedSpawner(scene);
            DestroyIfPresent(scene, ArtRootName);
            DestroyIfPresent(scene, VisionCanvasName);
            DestroyIfPresent(scene, OldGridName);

            GameObject root = new GameObject(ArtRootName);
            PrepareFourfoldLayout();
            BuildExpandedDungeon(root.transform, art, roomMaterial, floorMaterials,
                stairFloorMaterials);
            BuildExpandedBoundary(root.transform);
            BuildFourfoldRooms(root.transform, art, roomMaterial);
            BuildExpandedEncounters(root.transform, retainedSpawner, player.transform);
            BuildProgressionWaypoints(root.transform, scene);
            BuildFinalGameplay(root.transform, scene, player);
            CompleteFourfoldProgression(root.transform, scene, player);

            ConfigurePlayerAndCamera(player, camera);
            ConfigureHudCanvas(scene);
            ConfigureLighting(player);
            BuildVisionOverlay(player.transform, camera, visionMaterial);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, CandidateScenePath))
            {
                Debug.LogError($"Failed to save candidate scene: {CandidateScenePath}");
                return;
            }

            // The floor boundary values live on a material asset. Persist them explicitly so
            // the exterior masking survives an Editor restart instead of reverting to defaults.
            AssetDatabase.SaveAssets();

            Selection.activeGameObject = root;
            Debug.Log("Fourfold ruin-cave candidate rebuilt as 32 original-size rooms with "
                + "three walkable stairs, 56 proximity-activated encounter areas, three progression "
                + "waypoints, the Veilwarden encounter and a boss-clear next-region portal placeholder. "
                + "Base/Master plates remain references only. Production dungeon remains untouched.");
        }

        private static ArtSet LoadArtSet()
        {
            var art = new ArtSet
            {
                FloorA = EnsureSprite("ENV_DungeonFloor_Master_01_SeamFix.png", SpriteAlignment.Center),
                FloorB = EnsureSprite("ENV_DungeonFloor_Master_02.png", SpriteAlignment.Center),
                BackWallA = EnsureSprite("ENV_BackWall_Segment_01.png", SpriteAlignment.BottomCenter),
                BackWallB = EnsureSprite("ENV_BackWall_Segment_02.png", SpriteAlignment.BottomCenter),
                SideWallA = EnsureSprite("ENV_SideWall_Segment_01.png", SpriteAlignment.BottomCenter),
                SideWallB = EnsureSprite("ENV_SideWall_Segment_Opposite_01.png", SpriteAlignment.BottomCenter),
                ForegroundA = EnsureSprite("ENV_ForegroundOccluder_01.png", SpriteAlignment.BottomCenter),
                ForegroundB = EnsureSprite("ENV_ForegroundOccluder_02.png", SpriteAlignment.BottomCenter),
                InnerCorner = EnsureSprite("ENV_WallCorner_Inner_01.png", SpriteAlignment.BottomCenter),
                OuterCorner = EnsureSprite("ENV_WallCorner_Outer_01.png", SpriteAlignment.BottomCenter),
                EndCap = EnsureSprite("ENV_Wall_EndCap_01.png", SpriteAlignment.BottomCenter),
                DoorArch = EnsureSprite("ENV_DoorArch_Broken_01.png", SpriteAlignment.BottomCenter),
                BrokenPillar = EnsureSprite("ENV_Pillar_Broken_01.png", SpriteAlignment.BottomCenter),
                RubbleA = EnsureSprite("ENV_RubbleCluster_01.png", SpriteAlignment.BottomCenter),
                RubbleB = EnsureSprite("ENV_RubbleCluster_02.png", SpriteAlignment.BottomCenter),
                RubbleHero = EnsureSprite("ENV_RubbleHero_CollapsedArch_01.png", SpriteAlignment.BottomCenter),
                StalagmiteA = EnsureSprite("ENV_StalagmiteCluster_01.png", SpriteAlignment.BottomCenter),
                StalagmiteB = EnsureSprite("ENV_StalagmiteCluster_02.png", SpriteAlignment.BottomCenter),
                Brazier = EnsureSprite("ENV_Brazier_01.png", SpriteAlignment.BottomCenter),
                StairA = EnsureSprite("ENV_Stair_Walkable_DiagonalA_01.png", SpriteAlignment.Center),
                StairB = EnsureSprite("ENV_Stair_Walkable_DiagonalB_01.png", SpriteAlignment.Center),
                RockMassBackfill = EnsureSprite("ENV_Dungeon_RockMass_Backfill_01.png",
                    SpriteAlignment.Center, 125.4f),
                CliffFaceFill = EnsureSprite("ENV_Dungeon_CliffFace_Fill_01.png",
                    SpriteAlignment.BottomCenter),
                // The delivered CliffTop image is a transparent horizontal cliff strip.
                CliffTopStrip = EnsureSprite("ENV_Dungeon_CliffTop_Fill_01.png",
                    SpriteAlignment.BottomCenter),
                // The delivered CliffLip image is an opaque square rock-mass texture.
                CliffUpperMass = EnsureSprite("ENV_Dungeon_CliffLip_Transition_01.png",
                    SpriteAlignment.Center, 125.4f),
                CliffGapPatch = EnsureSprite("ENV_Dungeon_CliffGap_Patch_01.png",
                    SpriteAlignment.Center),
                // This asset already has a shared 10-unit tiling import contract. Load it without
                // EnsureSprite so this candidate builder cannot alter the production entrance art.
                ExteriorBedrock = AssetDatabase.LoadAssetAtPath<Sprite>(ExteriorBedrockPath),
            };

            foreach (FieldInfo field in typeof(ArtSet).GetFields())
            {
                if (field.GetValue(art) == null)
                {
                    Debug.LogError($"Dungeon Room01 art set is incomplete: {field.Name}");
                    return null;
                }
            }

            return art;
        }

        private static Sprite EnsureSprite(string fileName, SpriteAlignment alignment,
            float pixelsPerUnit = ModularPixelsPerUnit)
        {
            string path = ArtFolder + "/" + fileName;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Dungeon modular art is missing or not imported: {path}");
                return null;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool dirty =
                settings.textureType != TextureImporterType.Sprite
                || settings.spriteMode != (int)SpriteImportMode.Single
                || settings.spriteMeshType != SpriteMeshType.FullRect
                || settings.mipmapEnabled
                || settings.wrapMode != TextureWrapMode.Clamp
                || settings.filterMode != FilterMode.Bilinear
                || !settings.alphaIsTransparency
                || settings.npotScale != TextureImporterNPOTScale.None
                || !Mathf.Approximately(settings.spritePixelsPerUnit, pixelsPerUnit)
                || settings.spriteAlignment != (int)alignment;

            if (dirty)
            {
                settings.textureType = TextureImporterType.Sprite;
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.mipmapEnabled = false;
                settings.wrapMode = TextureWrapMode.Clamp;
                settings.filterMode = FilterMode.Bilinear;
                settings.alphaIsTransparency = true;
                settings.npotScale = TextureImporterNPOTScale.None;
                settings.spritePixelsPerUnit = pixelsPerUnit;
                settings.spriteAlignment = (int)alignment;
                settings.spritePivot = alignment == SpriteAlignment.BottomCenter
                    ? new Vector2(0.5f, 0f)
                    : new Vector2(0.5f, 0.5f);
                importer.SetTextureSettings(settings);
            }

            if (importer.maxTextureSize != 2048)
            {
                importer.maxTextureSize = 2048;
                dirty = true;
            }
            if (importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                // Preserve the baked floor detail and soft alpha edges without block seams/halos.
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                dirty = true;
            }
            if (dirty)
            {
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Material EnsureMaterial(string path, string shaderName)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError($"Required shader was not found: {shaderName}");
                return null;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }
            return material;
        }

        private static void ConfigureFloorMaterial(Material material, SectionSpec section)
        {
            if (material == null || section == null)
            {
                return;
            }

            material.SetFloat("_Feather", 0.12f);
            material.SetFloat("_ClipToRoom", 1f);
            material.SetFloat("_RoomBoundaryFeather", 0.42f);
            material.SetVector("_RoomYLimits",
                new Vector4(section.Top, section.Bottom, 0f, 0f));
            material.SetVector("_RoomXTop",
                new Vector4(section.TopLeft, section.TopRight, 0f, 0f));
            material.SetVector("_RoomXBottom",
                new Vector4(section.BottomLeft, section.BottomRight, 0f, 0f));
            EditorUtility.SetDirty(material);
        }

        private static void BuildExpandedDungeon(Transform root, ArtSet art, Material material,
            Material[] floorMaterials, Material[] stairFloorMaterials)
        {
            BuildExpandedExteriorRockFill(root, art.RockMassBackfill, material);

            // Preserve the approved entrance chamber, then continue it as one authored,
            // non-grid route. Every section owns a separate clip material so its floor ends
            // exactly at the same visible wall line used by collision and enemy placement.
            BuildModularRoom(root, art, material, floorMaterials[0]);
            for (int i = 1; i < AllSections.Length; i++)
            {
                BuildExpandedSection(root, art, material, floorMaterials[i], AllSections[i]);
            }
            BuildStairFloorBridges(root, art, stairFloorMaterials);
            BuildStairConnections(root, art, material);
            BuildTransitionLandingAccents(root, art, floorMaterials);
            BuildExpansionProps(root, art, material, floorMaterials[7]);
        }

        private static void BuildStairFloorBridges(Transform root, ArtSet art,
            Material[] stairFloorMaterials)
        {
            Transform bridges = NewGroup(root, "Floor_StairWalkableBridges");
            for (int i = 0; i < StairBridgeSections.Length; i++)
            {
                BuildSectionFloor(bridges, art, stairFloorMaterials[i],
                    StairBridgeSections[i]);
            }
        }

        private static void BuildExpandedExteriorRockFill(Transform root, Sprite rockMass,
            Material material)
        {
            Transform exterior = NewGroup(root, "Exterior_ExpandedSolidRock");
            GameObject fill = CreateTiledSprite(exterior, "ExteriorRock_ExpandedUnderlay",
                rockMass, material, DungeonBounds.center,
                new Vector2(DungeonBounds.width + 8f, DungeonBounds.height + 8f),
                0f, ExteriorRockOrder - 5);
            // The delivered rock mass is already very dark. Keep it un-tinted so it reads as
            // solid cave outside the playable plates instead of becoming another black void.
            // This renderer is visual-only; the authored section boundary remains authoritative.
            fill.GetComponent<SpriteRenderer>().color = Color.white;
        }

        private static void BuildExpandedSection(Transform root, ArtSet art, Material material,
            Material floorMaterial, SectionSpec section)
        {
            Transform sectionRoot = NewGroup(root, $"Section_{section.Name}");
            BuildSectionFloor(sectionRoot, art, floorMaterial, section);
            BuildSectionExteriorMass(sectionRoot, art, material, section);
            BuildSectionWalls(sectionRoot, art, material, section);
        }

        private static void BuildSectionFloor(Transform parent, ArtSet art, Material floorMaterial,
            SectionSpec section)
        {
            Transform floor = NewGroup(parent, $"Floor_{section.Name}");
            Rect bounds = section.Bounds;
            Vector2 underlaySize = new Vector2(bounds.width + 4f, bounds.height + 4f);
            Vector2 underlayScale = new Vector2(
                underlaySize.x / art.FloorA.bounds.size.x,
                underlaySize.y / art.FloorA.bounds.size.y);
            CreateSprite(floor, $"Floor_{section.Name}_Underlay", art.FloorA,
                floorMaterial, bounds.center, FloorOrder - 8, underlayScale, 0f);

            float tileStep = art.FloorA.bounds.size.x * 0.83f;
            int columns = Mathf.CeilToInt((bounds.width + tileStep * 2f) / tileStep);
            int rows = Mathf.CeilToInt((bounds.height + tileStep * 2f) / tileStep);
            float startX = bounds.center.x - columns * tileStep * 0.5f + tileStep * 0.5f;
            float startY = bounds.center.y - rows * tileStep * 0.5f + tileStep * 0.5f;

            for (int row = 0; row < rows; row++)
            {
                float rowOffset = (row & 1) == 0 ? 0f : tileStep * 0.5f;
                for (int column = 0; column < columns; column++)
                {
                    CreateSprite(floor, $"Floor_{section.Name}_{row:00}_{column:00}",
                        art.FloorA, floorMaterial,
                        new Vector2(startX + rowOffset + column * tileStep,
                            startY + row * tileStep),
                        FloorOrder, Vector2.one, 0f);
                }
            }

            // Overlay the alternate master with a deterministic cell hash. The base SeamFix
            // tiles stay untouched, while scale/rotation/jitter break the obvious repeated
            // crack motif in large rooms without introducing collision or runtime allocation.
            int variationIndex = 0;
            for (int row = 0; row < rows; row++)
            {
                float rowOffset = (row & 1) == 0 ? 0f : tileStep * 0.5f;
                for (int column = 0; column < columns; column++)
                {
                    uint hash = unchecked((uint)(section.FloorVariationSeed
                        ^ (row * 73856093) ^ (column * 19349663)));
                    hash ^= hash >> 13;
                    hash *= 1274126177u;
                    hash ^= hash >> 16;
                    if (hash % 1000u >= section.FloorVariationDensityPermille)
                    {
                        continue;
                    }

                    float jitterX = ((((hash >> 8) & 255u) / 255f) - 0.5f)
                        * tileStep * 0.42f;
                    float jitterY = ((((hash >> 16) & 255u) / 255f) - 0.5f)
                        * tileStep * 0.34f;
                    Vector2 position = new Vector2(
                        startX + rowOffset + column * tileStep + jitterX,
                        startY + row * tileStep + jitterY);
                    if (!IsInsideSection(section, position, 2.2f))
                    {
                        continue;
                    }

                    float scale = Mathf.Lerp(1.18f, 1.52f,
                        ((hash >> 5) & 255u) / 255f);
                    float alpha = Mathf.Lerp(0.26f, 0.38f,
                        ((hash >> 21) & 255u) / 255f);
                    float rotation = 90f * ((hash >> 29) & 3u);
                    GameObject variation = CreateSprite(floor,
                        $"Floor_{section.Name}_Variation_{variationIndex++:00}", art.FloorB,
                        floorMaterial, position, FloorOrder + 1,
                        new Vector2(scale, scale), rotation);
                    variation.GetComponent<SpriteRenderer>().color =
                        new Color(0.94f, 0.91f, 0.87f, alpha);
                }
            }
        }

        private static bool IsInsideSection(SectionSpec section, Vector2 position, float inset)
        {
            if (position.y < section.Bottom + inset || position.y > section.Top - inset)
            {
                return false;
            }

            float verticalT = Mathf.InverseLerp(section.Top, section.Bottom, position.y);
            float left = Mathf.Lerp(section.TopLeft, section.BottomLeft, verticalT) + inset;
            float right = Mathf.Lerp(section.TopRight, section.BottomRight, verticalT) - inset;
            return position.x >= left && position.x <= right;
        }

        private static void BuildSectionExteriorMass(Transform parent, ArtSet art,
            Material material, SectionSpec section)
        {
            Transform mass = NewGroup(parent, $"ExteriorMass_{section.Name}");
            BuildSectionOpaqueCliffBacking(mass, art, material, section);
            Color nearTint = new Color(0.72f, 0.70f, 0.68f, 1f);
            Color middleTint = new Color(0.62f, 0.60f, 0.58f, 1f);
            Vector2[] nearOpenings = ExpandOpenings(section.TopOpenings, 1.15f);
            Vector2[] middleOpenings = ExpandOpenings(section.TopOpenings, 1.65f);

            // Two close, staggered rows read as one heavy cliff. Four evenly spaced rows
            // created visible black channels and made the exterior look like a grid maze.
            PlaceBackWallRow(mass, $"ExteriorNear_{section.Name}", art, material,
                section.TopLeft - 2f, section.TopRight + 2f, section.Top + 1.15f,
                nearOpenings, 1.00f, -46, nearTint);
            PlaceBackWallRow(mass, $"ExteriorMiddle_{section.Name}", art, material,
                section.TopLeft - 4.5f, section.TopRight + 4.5f, section.Top + 2.35f,
                middleOpenings, 1.04f, -54, middleTint);

            // One tightly-overlapped exterior side layer hides the dark underlay exposed by
            // transparent wall silhouettes. It is visual-only and follows the same opening as
            // the authoritative inner boundary, so it cannot create a second collision channel
            // or the former multi-row grid appearance.
            const float sideOffset = 1.25f;
            Vector2 leftBottom = new Vector2(section.BottomLeft, section.Bottom);
            Vector2 leftTop = new Vector2(section.TopLeft, section.Top);
            Vector2 leftDirection = (leftTop - leftBottom).normalized;
            Vector2 leftOutward = new Vector2(-leftDirection.y, leftDirection.x);
            PlaceExteriorSideWallRow(mass, $"ExteriorSideNear_{section.Name}_Left",
                art.SideWallA, material, leftBottom + leftOutward * sideOffset,
                leftTop + leftOutward * sideOffset,
                ExpandNormalizedOpening(section.LeftOpeningT, 0.08f),
                BackWallOrder - 18, middleTint);

            Vector2 rightBottom = new Vector2(section.BottomRight, section.Bottom);
            Vector2 rightTop = new Vector2(section.TopRight, section.Top);
            Vector2 rightDirection = (rightTop - rightBottom).normalized;
            Vector2 rightOutward = new Vector2(rightDirection.y, -rightDirection.x);
            PlaceExteriorSideWallRow(mass, $"ExteriorSideNear_{section.Name}_Right",
                art.SideWallB, material, rightBottom + rightOutward * sideOffset,
                rightTop + rightOutward * sideOffset,
                ExpandNormalizedOpening(section.RightOpeningT, 0.08f),
                BackWallOrder - 16, middleTint);
        }

        private static void BuildSectionOpaqueCliffBacking(Transform parent, ArtSet art,
            Material material, SectionSpec section)
        {
            Transform backing = NewGroup(parent, $"OpaqueCliffBacking_{section.Name}");
            Vector2[] topSegments = GetClosedHorizontalSegments(
                section.TopLeft - 0.45f, section.TopRight + 0.45f,
                section.TopOpenings, 0.18f);

            // CliffFace is fully opaque and sits immediately behind the authored rear wall.
            // The transparent CliffTop strip is reserved for stair rails below: repeating it
            // across opening segments exposes the rectangular ends of its source canvas.
            for (int i = 0; i < topSegments.Length; i++)
            {
                Vector2 segment = topSegments[i];
                float width = segment.y - segment.x;
                if (width < 0.35f)
                {
                    continue;
                }

                Vector2 center = new Vector2((segment.x + segment.y) * 0.5f,
                    section.Top - 0.06f);
                CreateTiledSprite(backing,
                    $"CliffFaceBacking_{section.Name}_{i:00}", art.CliffFaceFill,
                    material, center, new Vector2(width, 1.70f), 0f,
                    BackWallOrder - 30);
            }

            Vector2 leftBottom = new Vector2(section.BottomLeft, section.Bottom);
            Vector2 leftTop = new Vector2(section.TopLeft, section.Top);
            Vector2 leftDirection = (leftTop - leftBottom).normalized;
            PlaceOpaqueSideBacking(backing, $"CliffSideBacking_{section.Name}_Left",
                art.CliffUpperMass, material, leftBottom, leftTop,
                new Vector2(-leftDirection.y, leftDirection.x),
                section.LeftOpeningT);

            Vector2 rightBottom = new Vector2(section.BottomRight, section.Bottom);
            Vector2 rightTop = new Vector2(section.TopRight, section.Top);
            Vector2 rightDirection = (rightTop - rightBottom).normalized;
            PlaceOpaqueSideBacking(backing, $"CliffSideBacking_{section.Name}_Right",
                art.CliffUpperMass, material, rightBottom, rightTop,
                new Vector2(rightDirection.y, -rightDirection.x),
                section.RightOpeningT);
        }

        private static Vector2[] GetClosedHorizontalSegments(float min, float max,
            Vector2[] openings, float openingMargin)
        {
            var segments = new List<Vector2>();
            if (openings == null || openings.Length == 0)
            {
                segments.Add(new Vector2(min, max));
                return segments.ToArray();
            }

            Vector2[] sorted = (Vector2[])openings.Clone();
            Array.Sort(sorted, (a, b) => a.x.CompareTo(b.x));
            float cursor = min;
            for (int i = 0; i < sorted.Length; i++)
            {
                float openingMin = Mathf.Clamp(sorted[i].x - openingMargin, min, max);
                float openingMax = Mathf.Clamp(sorted[i].y + openingMargin, min, max);
                if (openingMin > cursor)
                {
                    segments.Add(new Vector2(cursor, openingMin));
                }
                cursor = Mathf.Max(cursor, openingMax);
            }
            if (cursor < max)
            {
                segments.Add(new Vector2(cursor, max));
            }
            return segments.ToArray();
        }

        private static void PlaceOpaqueSideBacking(Transform parent, string prefix,
            Sprite sprite, Material material, Vector2 bottom, Vector2 top,
            Vector2 outward, Vector2 openingT)
        {
            // Keep the opaque square texture inside the silhouette of the authored side walls.
            // A broad strip becomes visible as a rectangular panel at long section edges.
            const float backingWidth = 1.10f;
            const float outwardClearance = -0.12f;
            Vector2 direction = (top - bottom).normalized;
            float rotation = Vector2.SignedAngle(Vector2.up, direction);
            Vector2[] segments = GetClosedNormalizedSegments(OpeningArray(openingT));
            for (int i = 0; i < segments.Length; i++)
            {
                Vector2 start = Vector2.Lerp(bottom, top, segments[i].x);
                Vector2 end = Vector2.Lerp(bottom, top, segments[i].y);
                float length = Vector2.Distance(start, end);
                if (length < 0.35f)
                {
                    continue;
                }

                Vector2 center = (start + end) * 0.5f
                    + outward.normalized * (backingWidth * 0.5f + outwardClearance);
                CreateTiledSprite(parent, $"{prefix}_{i:00}", sprite, material,
                    center, new Vector2(backingWidth, length), rotation,
                    BackWallOrder - 30);
            }
        }

        private static Vector2[] GetClosedNormalizedSegments(Vector2[] openings,
            float marginT = 0f)
        {
            if (openings == null || openings.Length == 0)
            {
                return new[] { new Vector2(0f, 1f) };
            }

            var validOpenings = new List<Vector2>(openings.Length);
            for (int i = 0; i < openings.Length; i++)
            {
                Vector2 opening = openings[i];
                if (opening.x < 0f || opening.y <= opening.x)
                {
                    continue;
                }

                validOpenings.Add(new Vector2(
                    Mathf.Clamp01(opening.x - marginT),
                    Mathf.Clamp01(opening.y + marginT)));
            }
            if (validOpenings.Count == 0)
            {
                return new[] { new Vector2(0f, 1f) };
            }

            validOpenings.Sort((a, b) => a.x.CompareTo(b.x));
            var segments = new List<Vector2>(validOpenings.Count + 1);
            float cursor = 0f;
            for (int i = 0; i < validOpenings.Count; i++)
            {
                Vector2 opening = validOpenings[i];
                if (opening.x > cursor + 0.0001f)
                {
                    segments.Add(new Vector2(cursor, opening.x));
                }
                cursor = Mathf.Max(cursor, opening.y);
            }
            if (cursor < 0.9999f)
            {
                segments.Add(new Vector2(cursor, 1f));
            }

            return segments.ToArray();
        }

        private static Vector2 ExpandNormalizedOpening(Vector2 opening, float margin)
        {
            if (opening.x < 0f || opening.y <= opening.x)
            {
                return opening;
            }

            return new Vector2(
                Mathf.Clamp01(opening.x - margin),
                Mathf.Clamp01(opening.y + margin));
        }

        private static void PlaceExteriorSideWallRow(Transform parent, string prefix,
            Sprite sprite, Material material, Vector2 bottom, Vector2 top,
            Vector2 openingT, int firstOrder, Color tint)
        {
            float length = Vector2.Distance(bottom, top);
            int count = Mathf.Max(1, Mathf.CeilToInt(length / 4.1f));
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count;
                if (IsInNormalizedOpening(t, openingT))
                {
                    continue;
                }

                Vector2 position = Vector2.Lerp(bottom, top, t);
                GameObject wall = Place(parent, $"{prefix}_{i:00}", sprite, material,
                    position.x, position.y, 0.76f, firstOrder + i, (i & 1) != 0);
                wall.GetComponent<SpriteRenderer>().color = tint;
            }
        }

        private static Vector2[] ExpandOpenings(Vector2[] openings, float margin)
        {
            if (openings == null || openings.Length == 0)
            {
                return Array.Empty<Vector2>();
            }

            Vector2[] expanded = new Vector2[openings.Length];
            for (int i = 0; i < openings.Length; i++)
            {
                expanded[i] = new Vector2(openings[i].x - margin, openings[i].y + margin);
            }
            return expanded;
        }


        private static void BuildSectionWalls(Transform parent, ArtSet art, Material material,
            SectionSpec section)
        {
            Transform walls = NewGroup(parent, $"Walls_{section.Name}");
            PlaceCliffFloorTransitionRow(walls, art, material, section);
            PlaceBackWallRow(walls, $"BackWall_{section.Name}", art, material,
                section.TopLeft, section.TopRight, section.Top, section.TopOpenings,
                0.88f, BackWallOrder, Color.white);
            PlaceForegroundWallRow(walls, art, material, section);
            PlaceSideWallRow(walls, $"SideWall_{section.Name}_Left", art.SideWallA,
                material, new Vector2(section.BottomLeft, section.Bottom),
                new Vector2(section.TopLeft, section.Top), section.LeftOpeningT,
                BackWallOrder + 6);
            PlaceSideWallRow(walls, $"SideWall_{section.Name}_Right", art.SideWallB,
                material, new Vector2(section.BottomRight, section.Bottom),
                new Vector2(section.TopRight, section.Top), section.RightOpeningT,
                BackWallOrder + 12);

            Place(walls, $"Corner_{section.Name}_TopLeft", art.OuterCorner, material,
                section.TopLeft, section.Top - 0.9f, 0.68f, BackWallOrder + 20);
            Place(walls, $"Corner_{section.Name}_TopRight", art.InnerCorner, material,
                section.TopRight, section.Top - 0.9f, 0.68f, BackWallOrder + 21);

            // Stair rails and overlapping section walls already finish horizontal openings.
            // Free-standing end caps here read as pillars in the middle of a valid path, so
            // leave the authored opening completely clear and let its adjacent wall cells end it.
        }

        private static void PlaceCliffFloorTransitionRow(Transform parent, ArtSet art,
            Material material, SectionSpec section)
        {
            Vector2[] closedSegments = GetClosedHorizontalSegments(
                section.TopLeft, section.TopRight, section.TopOpenings, 0.38f);
            const float targetStep = 3.8f;
            const float horizontalOverlap = 0.25f;
            const float verticalScale = 0.45f;
            // The visible pixels in the supplied BottomCenter-pivot strip begin about 1.5u
            // above its pivot. Lower the pivot so the irregular rock lip straddles the exact
            // floor clip line instead of floating halfway up the wall.
            const float pivotYOffset = -0.78f;

            for (int segmentIndex = 0; segmentIndex < closedSegments.Length; segmentIndex++)
            {
                Vector2 segment = closedSegments[segmentIndex];
                float width = segment.y - segment.x;
                if (width < 0.42f)
                {
                    continue;
                }

                int count = Mathf.Max(1, Mathf.RoundToInt(width / targetStep));
                float step = width / count;
                float xScale = Mathf.Clamp(
                    (step + horizontalOverlap) / art.CliffTopStrip.bounds.size.x,
                    0.42f, 0.50f);
                for (int i = 0; i < count; i++)
                {
                    float x = segment.x + (i + 0.5f) * step;
                    GameObject lip = CreateSprite(parent,
                        $"CliffFloorTransition_{section.Name}_{segmentIndex:00}_{i:00}",
                        art.CliffTopStrip, material,
                        new Vector2(x, section.Top + pivotYOffset),
                        BackWallOrder - 2 + (i & 1),
                        new Vector2((i & 1) == 0 ? xScale : -xScale, verticalScale), 0f);
                    lip.GetComponent<SpriteRenderer>().color =
                        new Color(0.96f, 0.94f, 0.91f, 1f);
                }
            }

            // Small visual-only rock clusters conceal the two cropped ends of each authored
            // opening. They stay outside the passage and never receive collision components.
            for (int openingIndex = 0; openingIndex < section.TopOpenings.Length; openingIndex++)
            {
                Vector2 opening = section.TopOpenings[openingIndex];
                Place(parent, $"CliffFloorTransition_{section.Name}_OpeningLeft_{openingIndex:00}",
                    art.CliffGapPatch, material, opening.x - 0.55f, section.Top + 0.05f,
                    0.16f, BackWallOrder - 1, openingIndex % 2 != 0);
                Place(parent, $"CliffFloorTransition_{section.Name}_OpeningRight_{openingIndex:00}",
                    art.CliffGapPatch, material, opening.y + 0.55f, section.Top + 0.05f,
                    0.16f, BackWallOrder - 1, openingIndex % 2 == 0);
            }
        }

        private static void PlaceBackWallRow(Transform parent, string prefix, ArtSet art,
            Material material, float minX, float maxX, float y, Vector2[] openings,
            float scale, int firstOrder, Color tint)
        {
            const float targetStep = 5.4f;
            int count = Mathf.Max(1, Mathf.CeilToInt((maxX - minX) / targetStep));
            float step = (maxX - minX) / count;
            for (int i = 0; i < count; i++)
            {
                float x = minX + (i + 0.5f) * step;
                float cellMin = x - step * 0.5f;
                float cellMax = x + step * 0.5f;
                Sprite sprite = (i & 1) == 0 ? art.BackWallA : art.BackWallB;
                int openingIndex = FindIntersectingOpening(cellMin, cellMax, openings);
                if (openingIndex >= 0)
                {
                    Vector2 opening = openings[openingIndex];
                    PlaceBackWallFragment(parent, $"{prefix}_{i:00}_LeftFragment", art.EndCap,
                        material, cellMin, Mathf.Min(cellMax, opening.x), y, scale,
                        firstOrder + i, tint, (i & 1) != 0);
                    PlaceBackWallFragment(parent, $"{prefix}_{i:00}_RightFragment", art.EndCap,
                        material, Mathf.Max(cellMin, opening.y), cellMax, y, scale,
                        firstOrder + i + 1, tint, (i & 1) == 0);
                    continue;
                }

                GameObject wall = Place(parent, $"{prefix}_{i:00}", sprite, material,
                    x, y, scale, firstOrder + i, (i & 1) != 0);
                wall.GetComponent<SpriteRenderer>().color = tint;
            }
        }

        private static void PlaceBackWallFragment(Transform parent, string name, Sprite sprite,
            Material material, float minX, float maxX, float pivotY, float referenceScale,
            int order, Color tint, bool flipX)
        {
            const float minimumVisibleWidth = 0.42f;
            float width = maxX - minX;
            if (width < minimumVisibleWidth || sprite == null || sprite.bounds.size.x <= 0f)
            {
                return;
            }

            float scale = Mathf.Min(referenceScale, width / sprite.bounds.size.x);
            float xScale = scale;
            if (flipX)
            {
                xScale = -xScale;
            }

            GameObject fragment = CreateSprite(parent, name, sprite, material,
                new Vector2((minX + maxX) * 0.5f, pivotY), order,
                new Vector2(xScale, scale), 0f);
            fragment.GetComponent<SpriteRenderer>().color = tint;
        }

        private static void PlaceForegroundWallRow(Transform parent, ArtSet art,
            Material material, SectionSpec section)
        {
            const float targetStep = 6.6f;
            int count = Mathf.Max(1,
                Mathf.CeilToInt((section.BottomRight - section.BottomLeft) / targetStep));
            float step = (section.BottomRight - section.BottomLeft) / count;
            float pivotY = section.Bottom - 3.20f;
            for (int i = 0; i < count; i++)
            {
                float x = section.BottomLeft + (i + 0.5f) * step;
                float cellMin = x - step * 0.5f;
                float cellMax = x + step * 0.5f;
                // Foreground sprites are wider than their pivot spacing. Testing only the
                // pivot can leave an adjacent sprite's alpha-contour collider stretched across
                // a stair opening. Keep the exact authored gap, but compress the remaining part
                // of an intersecting cell into a visible cliff fragment instead of omitting the
                // whole cell. Omitting it exposed several metres of floor that were still blocked
                // by the neighbouring section boundary.
                int openingIndex = FindIntersectingOpening(
                    cellMin, cellMax, section.BottomOpenings);
                if (openingIndex >= 0)
                {
                    Vector2 opening = section.BottomOpenings[openingIndex];
                    PlaceForegroundWallFragment(parent, art.EndCap, material, section,
                        i, "Left", cellMin, Mathf.Min(cellMax, opening.x), pivotY,
                        ForegroundOrder + i, (i & 1) != 0);
                    PlaceForegroundWallFragment(parent, art.EndCap, material, section,
                        i, "Right", Mathf.Max(cellMin, opening.y), cellMax, pivotY,
                        ForegroundOrder + i + 1, (i & 1) == 0);
                    continue;
                }

                GameObject wall = Place(parent,
                    $"ForegroundWall_{section.Name}_{i:00}", art.ForegroundB,
                    material, x, pivotY, 0.84f, ForegroundOrder + i,
                    (i & 1) != 0);
                AddForegroundContourCollider(wall);
            }
        }

        private static int FindIntersectingOpening(float min, float max, Vector2[] openings)
        {
            if (openings == null)
            {
                return -1;
            }

            for (int i = 0; i < openings.Length; i++)
            {
                if (max >= openings[i].x && min <= openings[i].y)
                {
                    return i;
                }
            }
            return -1;
        }

        private static void PlaceForegroundWallFragment(Transform parent, Sprite sprite,
            Material material, SectionSpec section, int cellIndex, string suffix,
            float minX, float maxX, float pivotY, int order, bool flipX)
        {
            const float minimumVisibleWidth = 0.42f;
            float width = maxX - minX;
            if (width < minimumVisibleWidth || sprite == null || sprite.bounds.size.x <= 0f)
            {
                return;
            }

            // Preserve the approved wall height while fitting its horizontal footprint exactly
            // inside the non-walkable remainder. This makes the visual cliff edge and collider
            // terminate at the same point as the authored stair opening.
            float scale = Mathf.Min(0.84f, width / sprite.bounds.size.x);
            float xScale = scale;
            if (flipX)
            {
                xScale = -xScale;
            }

            GameObject fragment = CreateSprite(parent,
                $"ForegroundWall_{section.Name}_{cellIndex:00}_{suffix}Fragment",
                sprite, material, new Vector2((minX + maxX) * 0.5f, pivotY), order,
                new Vector2(xScale, scale), 0f);

            // EndCap sprites are trimmed and their imported pivot is not guaranteed to sit at
            // the centre of the opaque bounds. Snap the opening-facing renderer edge after the
            // flip/scale is applied; otherwise a narrow floor-looking strip can remain visible
            // in front of an authoritative collider even when the requested interval is exact.
            SpriteRenderer renderer = fragment.GetComponent<SpriteRenderer>();
            bool closesFromLeft = suffix == "Left";
            float actualEdge = closesFromLeft ? renderer.bounds.max.x : renderer.bounds.min.x;
            float targetEdge = closesFromLeft ? maxX : minX;
            fragment.transform.position += Vector3.right * (targetEdge - actualEdge);
        }

        private static bool IntersectsAnyOpening(float min, float max, Vector2[] openings)
        {
            if (openings == null)
            {
                return false;
            }

            for (int i = 0; i < openings.Length; i++)
            {
                if (max >= openings[i].x && min <= openings[i].y)
                {
                    return true;
                }
            }
            return false;
        }

        private static void PlaceSideWallRow(Transform parent, string prefix, Sprite sprite,
            Material material, Vector2 bottom, Vector2 top, Vector2 openingT,
            int firstOrder)
        {
            const float targetStep = 4.1f;
            const float referenceScale = 0.72f;
            float fullLength = Vector2.Distance(bottom, top);
            Vector2[] closedSegments = GetClosedNormalizedSegments(OpeningArray(openingT));
            int pieceIndex = 0;
            for (int segmentIndex = 0; segmentIndex < closedSegments.Length; segmentIndex++)
            {
                Vector2 segment = closedSegments[segmentIndex];
                float segmentLength = fullLength * (segment.y - segment.x);
                if (segmentLength < 0.18f)
                {
                    continue;
                }

                int count = Mathf.Max(1, Mathf.CeilToInt(segmentLength / targetStep));
                float stepT = (segment.y - segment.x) / count;
                float stepLength = segmentLength / count;
                float scale = referenceScale * Mathf.Min(1f, stepLength / targetStep);
                for (int i = 0; i < count; i++)
                {
                    float t = segment.x + (i + 0.5f) * stepT;
                    Vector2 position = Vector2.Lerp(bottom, top, t);
                    Place(parent, $"{prefix}_{segmentIndex:00}_{i:00}", sprite, material,
                        position.x, position.y, scale, firstOrder + pieceIndex++);
                }
            }
        }

        private static bool IsInOpening(float value, Vector2[] openings)
        {
            if (openings == null)
            {
                return false;
            }
            for (int i = 0; i < openings.Length; i++)
            {
                if (value >= openings[i].x && value <= openings[i].y)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsInNormalizedOpening(float value, Vector2 opening)
        {
            return opening.x >= 0f && opening.y > opening.x
                && value >= opening.x && value <= opening.y;
        }

        private static void BuildStairConnections(Transform root, ArtSet art, Material material)
        {
            Transform stairs = NewGroup(root, "Transitions_WalkableStairs");
            CreateSprite(stairs, "Stair_A_EntranceToDepths", art.StairA, material,
                StairACenter, StairOrder, new Vector2(0.8f, 0.8f), 0f);
            CreateSprite(stairs, "Stair_B_DepthsToFarDepths", art.StairB, material,
                StairBCenter, StairOrder, new Vector2(0.8f, 0.8f), 0f);
            CreateSprite(stairs, "Stair_C_DeepVaultToSanctumRise", art.StairA, material,
                StairCCenter, StairOrder, new Vector2(0.8f, 0.8f), 0f);

            AddStairCliffRails(stairs, art, material, "Stair_A", StairACenter,
                new Vector2(0.589f, 0.808f), 1.14f, 1.12f,
                new Vector2(0.28f, 0.20f), new Vector2(0.25f, 0.19f), -0.05f, 0.05f);
            AddStairCliffRails(stairs, art, material, "Stair_B", StairBCenter,
                new Vector2(-0.593f, 0.805f), 1.12f, 1.16f,
                new Vector2(0.25f, 0.19f), new Vector2(0.28f, 0.20f), 0.05f, -0.05f);
            AddStairCliffRails(stairs, art, material, "Stair_C", StairCCenter,
                new Vector2(0.589f, 0.808f), 1.16f, 1.12f,
                new Vector2(0.27f, 0.20f), new Vector2(0.24f, 0.19f), -0.05f, 0.05f);

            // Each stair is a visual cut through the surrounding cliff. The supplied gap patch
            // finishes only the four outer shoulders; the existing rails continue to own
            // collision and the full playable centre lane remains untouched.
            AddStairCliffShoulders(stairs, art, material, "Stair_A", StairACenter,
                new Vector2(0.589f, 0.808f), 1.65f, 1.70f, 1.48f, 1.50f,
                new Vector4(0.18f, 0.18f, 0.18f, 0.19f));
            AddStairCliffShoulders(stairs, art, material, "Stair_B", StairBCenter,
                new Vector2(-0.593f, 0.805f), 1.65f, 1.70f, 1.48f, 1.50f,
                new Vector4(0.18f, 0.19f, 0.20f, 0.18f));
            AddStairCliffShoulders(stairs, art, material, "Stair_C", StairCCenter,
                new Vector2(0.589f, 0.808f), 1.65f, 1.70f, 1.48f, 1.50f,
                new Vector4(0.24f, 0.25f, 0.24f, 0.26f));

            AddStairSideColliders(stairs, "Stair_A", StairACenter,
                new Vector2(0.589f, 0.808f), 4.10f, 1.18f, 0.42f);
            AddStairSideColliders(stairs, "Stair_B", StairBCenter,
                new Vector2(-0.593f, 0.805f), 4.00f, 1.18f, 0.42f);
            AddStairSideColliders(stairs, "Stair_C", StairCCenter,
                new Vector2(0.589f, 0.808f), 4.15f, 1.18f, 0.42f);
        }

        private static void AddStairCliffShoulders(Transform parent, ArtSet art,
            Material material, string prefix, Vector2 center, Vector2 routeDirection,
            float lowerEndOffset, float upperEndOffset, float leftSideOffset,
            float rightSideOffset, Vector4 scales)
        {
            Vector2 direction = routeDirection.normalized;
            Vector2 side = new Vector2(-direction.y, direction.x);

            Vector2 lower = center - direction * lowerEndOffset;
            Vector2 upper = center + direction * upperEndOffset;
            Vector2[] positions =
            {
                lower + side * leftSideOffset,
                lower - side * rightSideOffset,
                upper + side * leftSideOffset,
                upper - side * rightSideOffset,
            };
            float[] patchScales = { scales.x, scales.y, scales.z, scales.w };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject shoulder = Place(parent, $"{prefix}_CliffShoulder_{i + 1:00}",
                    art.CliffGapPatch, material, positions[i].x, positions[i].y,
                    patchScales[i], BackDecorationOrder + 3 + i,
                    i == 1 || i == 2);
                shoulder.GetComponent<SpriteRenderer>().color =
                    new Color(0.94f, 0.92f, 0.89f, 1f);
            }
        }

        private static void AddStairCliffRails(Transform parent, ArtSet art,
            Material material, string prefix, Vector2 center, Vector2 routeDirection,
            float leftOffset, float rightOffset, Vector2 leftScale, Vector2 rightScale,
            float leftLongitudinalShift, float rightLongitudinalShift)
        {
            Vector2 direction = routeDirection.normalized;
            Vector2 side = new Vector2(-direction.y, direction.x);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            GameObject left = CreateSprite(parent, $"{prefix}_CliffRail_Left",
                art.CliffTopStrip, material,
                center + side * leftOffset + direction * leftLongitudinalShift,
                BackDecorationOrder + 2, leftScale, angle);
            GameObject right = CreateSprite(parent, $"{prefix}_CliffRail_Right",
                art.CliffTopStrip, material,
                center - side * rightOffset + direction * rightLongitudinalShift,
                BackDecorationOrder + 2, rightScale, angle);
            right.GetComponent<SpriteRenderer>().flipY = true;

            // Keep the narrow stair lip subordinate to the staircase and shoulder clusters.
            // The source strip is high-contrast; a darker neutral tint prevents it from
            // reading as a long root or rope laid across otherwise open floor.
            Color edgeTint = new Color(0.70f, 0.68f, 0.65f, 0.18f);
            left.GetComponent<SpriteRenderer>().color = edgeTint;
            right.GetComponent<SpriteRenderer>().color = edgeTint;
        }

        private static void BuildTransitionLandingAccents(Transform root, ArtSet art,
            Material[] floorMaterials)
        {
            Transform landings = NewGroup(root, "Floor_TransitionLandings");
            Vector2[] positions =
            {
                new Vector2(53.9f, 2.0f),
                new Vector2(73.7f, 13.5f),
                new Vector2(165.3f, 49.8f),
            };
            int[] materialIndices = { 1, 2, 6 };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject accent = CreateSprite(landings, $"LandingFloor_Upper_{i + 1:00}",
                    art.FloorB, floorMaterials[materialIndices[i]], positions[i],
                    FloorOrder + 2, new Vector2(1.15f, 0.92f), i == 1 ? 180f : 0f);
                accent.GetComponent<SpriteRenderer>().color =
                    new Color(0.96f, 0.92f, 0.86f, 0.30f);
            }
        }

        private static void AddStairSideColliders(Transform parent, string prefix,
            Vector2 center, Vector2 routeDirection, float railLength, float railOffset,
            float railThickness)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                return;
            }

            var collisionRoot = new GameObject($"Collision_{prefix}");
            collisionRoot.transform.SetParent(parent, false);
            collisionRoot.layer = obstacleLayer;
            Rigidbody2D body = collisionRoot.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;

            Vector2 direction = routeDirection.normalized;
            Vector2 side = new Vector2(-direction.y, direction.x);
            Vector2 halfRoute = direction * (railLength * 0.5f);

            CreateBoundaryStrip(collisionRoot.transform, $"{prefix}_Rail_Left",
                center - halfRoute + side * railOffset,
                center + halfRoute + side * railOffset,
                railThickness, obstacleLayer,
                railThickness * 0.5f, railThickness * 0.5f);
            CreateBoundaryStrip(collisionRoot.transform, $"{prefix}_Rail_Right",
                center - halfRoute - side * railOffset,
                center + halfRoute - side * railOffset,
                railThickness, obstacleLayer,
                railThickness * 0.5f, railThickness * 0.5f);
        }

        private static void BuildExpansionProps(Transform root, ArtSet art, Material material,
            Material bossFloorMaterial)
        {
            Transform props = NewGroup(root, "Props_ExpandedRoute");

            GameObject rubbleDepths = Place(props, "Rubble_Depths_Left", art.RubbleA, material,
                56.8f, 4.4f, 0.42f, BackDecorationOrder + 9);
            Place(props, "Stalagmites_Depths_Back", art.StalagmiteB, material,
                63.0f, 10.7f, 0.40f, BackDecorationOrder + 10);
            GameObject brokenPillarDepths = Place(props, "BrokenPillar_Depths_Right",
                art.BrokenPillar, material,
                80.0f, 3.2f, 0.43f, BackDecorationOrder + 11);
            GameObject rubbleFarDepths = Place(props, "Rubble_FarDepths_Left", art.RubbleB, material,
                72.8f, 17.5f, 0.44f, BackDecorationOrder + 12, true);
            GameObject collapsedArch = Place(props, "CollapsedArch_FarDepths", art.RubbleHero, material,
                96.8f, 25.8f, 0.45f, BackDecorationOrder + 13);
            Place(props, "Stalagmites_FarDepths_Right", art.StalagmiteA, material,
                101.2f, 16.4f, 0.42f, BackDecorationOrder + 14);
            GameObject rubbleGallery = Place(props, "Rubble_BlackGallery_Edge", art.RubbleA,
                material, 105.5f, 28.1f, 0.42f, BackDecorationOrder + 15, true);
            Place(props, "Stalagmites_BlackGallery_Back", art.StalagmiteB, material,
                132.0f, 28.7f, 0.40f, BackDecorationOrder + 16);
            GameObject rubbleTurn = Place(props, "Rubble_ChasmTurn_Left", art.RubbleB,
                material, 119.8f, 42.8f, 0.43f, BackDecorationOrder + 17);
            // Finish the short, legitimate outer edge between ChasmTurn and DeepVault with
            // irregular rock instead of a free-standing pillar on open floor. Collision stays
            // on the shared section boundary; these sprites only make its non-walkable side
            // read as solid cliff mass.
            Place(props, "Rubble_ChasmTurn_OuterSeam", art.RubbleA, material,
                151.2f, 32.0f, 0.42f, BackDecorationOrder + 18, true);
            Place(props, "Stalagmites_ChasmTurn_OuterSeam", art.StalagmiteB, material,
                152.4f, 30.2f, 0.38f, BackDecorationOrder + 19);
            Place(props, "Rubble_ChasmTurn_OuterMiddle", art.RubbleB, material,
                154.1f, 30.8f, 0.40f, BackDecorationOrder + 17, true);
            Place(props, "Rubble_ChasmTurn_OuterLower", art.RubbleHero, material,
                154.8f, 28.5f, 0.43f, BackDecorationOrder + 16);
            GameObject rubbleVault = Place(props, "Rubble_DeepVault_Right", art.RubbleHero,
                material, 177.5f, 46.0f, 0.40f, BackDecorationOrder + 19, true);
            Place(props, "Stalagmites_SanctumRise_Back", art.StalagmiteA, material,
                180.5f, 62.2f, 0.40f, BackDecorationOrder + 20);
            GameObject bossThreshold = Place(props, "CollapsedArch_BossApproach", art.RubbleHero,
                material, 220.5f, 65.7f, 0.44f, BackDecorationOrder + 21);
            GameObject bossRubbleLeft = Place(props, "Rubble_BossApproach_Left", art.RubbleA,
                material, 187.5f, 64.7f, 0.44f, BackDecorationOrder + 22, true);
            GameObject bossRubbleRight = Place(props, "Rubble_BossApproach_Right", art.RubbleB,
                material, 223.2f, 53.6f, 0.45f, BackDecorationOrder + 23);

            // Exterior landmarks grow away from the walkable floor and break the repeated
            // wall silhouette without introducing new navigation blockers.
            Place(props, "WallLandmark_Depths_Rubble", art.RubbleB, material,
                56.3f, 11.25f, 0.33f, BackDecorationOrder + 3, true);
            Place(props, "WallLandmark_Depths_Pillar", art.BrokenPillar, material,
                66.3f, 11.25f, 0.32f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_Depths_Patch", art.CliffGapPatch, material,
                79.0f, 11.85f, 0.18f, BackDecorationOrder + 5, true);
            Place(props, "WallLandmark_FarDepths_Rubble", art.RubbleA, material,
                79.4f, 27.05f, 0.34f, BackDecorationOrder + 3, true);
            Place(props, "WallLandmark_FarDepths_Pillar", art.BrokenPillar, material,
                86.2f, 27.05f, 0.32f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_BlackGallery_Pillar", art.BrokenPillar, material,
                113.8f, 29.55f, 0.31f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_BlackGallery_Patch", art.CliffGapPatch, material,
                130.5f, 30.15f, 0.18f, BackDecorationOrder + 5, true);
            Place(props, "WallLandmark_ChasmTurn_Patch", art.CliffGapPatch, material,
                115.0f, 46.10f, 0.18f, BackDecorationOrder + 3);
            Place(props, "WallLandmark_ChasmTurn_Pillar", art.BrokenPillar, material,
                126.0f, 45.55f, 0.32f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_ChasmTurn_Rubble", art.RubbleA, material,
                137.7f, 45.55f, 0.34f, BackDecorationOrder + 5, true);
            Place(props, "WallLandmark_DeepVault_Pillar", art.BrokenPillar, material,
                151.5f, 47.55f, 0.32f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_DeepVault_Rubble", art.RubbleB, material,
                173.0f, 47.55f, 0.33f, BackDecorationOrder + 5, true);
            Place(props, "WallLandmark_SanctumRise_Arch", art.RubbleHero, material,
                160.8f, 63.55f, 0.31f, BackDecorationOrder + 3, true);
            Place(props, "WallLandmark_SanctumRise_Pillar", art.BrokenPillar, material,
                168.4f, 63.55f, 0.33f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_SanctumRise_Patch", art.CliffGapPatch, material,
                185.2f, 64.15f, 0.17f, BackDecorationOrder + 5);
            Place(props, "WallLandmark_BossApproach_Patch", art.CliffGapPatch, material,
                194.0f, 67.65f, 0.18f, BackDecorationOrder + 3);
            Place(props, "WallLandmark_BossApproach_Pillar", art.BrokenPillar, material,
                203.5f, 67.05f, 0.35f, BackDecorationOrder + 4);
            Place(props, "WallLandmark_BossApproach_Rubble", art.RubbleB, material,
                212.6f, 67.05f, 0.36f, BackDecorationOrder + 5, true);

            // A broad, collision-free floor accent gives the final approach a readable centre
            // without stealing valid encounter points from the boss pack spawn area.
            GameObject bossArenaAccent = CreateSprite(props, "Floor_BossApproach_ArenaAccent",
                art.FloorB, bossFloorMaterial, new Vector2(216f, 60f), FloorOrder + 2,
                new Vector2(1.65f, 1.65f), 180f);
            bossArenaAccent.GetComponent<SpriteRenderer>().color =
                new Color(0.72f, 0.66f, 0.60f, 0.42f);

            GameObject depthsBrazierA = Place(props, "Brazier_Depths_A", art.Brazier,
                material, 61.0f, 3.7f, 0.32f, 8);
            GameObject depthsBrazierB = Place(props, "Brazier_Depths_B", art.Brazier,
                material, 76.8f, 6.7f, 0.32f, 8, true);
            GameObject farBrazierA = Place(props, "Brazier_FarDepths_A", art.Brazier,
                material, 78.5f, 16.2f, 0.32f, 8);
            GameObject farBrazierB = Place(props, "Brazier_FarDepths_B", art.Brazier,
                material, 96.0f, 20.4f, 0.32f, 8, true);
            GameObject galleryBrazier = Place(props, "Brazier_BlackGallery", art.Brazier,
                material, 115.0f, 20.5f, 0.31f, 8);
            GameObject turnBrazier = Place(props, "Brazier_ChasmTurn", art.Brazier,
                material, 130.0f, 34.2f, 0.31f, 8, true);
            GameObject vaultBrazier = Place(props, "Brazier_DeepVault", art.Brazier,
                material, 157.5f, 39.2f, 0.31f, 8);
            GameObject sanctumBrazier = Place(props, "Brazier_SanctumRise", art.Brazier,
                material, 176.0f, 54.0f, 0.31f, 8, true);
            GameObject bossBrazier = Place(props, "Brazier_BossApproach", art.Brazier,
                material, 208.5f, 57.0f, 0.32f, 8);
            GameObject bossBrazierUpper = Place(props, "Brazier_BossApproach_Upper", art.Brazier,
                material, 208.5f, 63.0f, 0.32f, 8, true);

            GameObject[] braziers =
            {
                depthsBrazierA, depthsBrazierB, farBrazierA, farBrazierB,
                galleryBrazier, turnBrazier, vaultBrazier, sanctumBrazier, bossBrazier,
                bossBrazierUpper,
            };
            AddStaticWorldFootprintCollider(rubbleDepths,
                new Vector2(1.40f, 0.62f), new Vector2(0f, 0.28f));
            AddStaticWorldFootprintCollider(brokenPillarDepths,
                new Vector2(0.90f, 0.65f), new Vector2(0f, 0.30f));
            AddStaticWorldFootprintCollider(rubbleFarDepths,
                new Vector2(1.45f, 0.65f), new Vector2(0f, 0.30f));
            AddStaticWorldFootprintCollider(collapsedArch,
                new Vector2(1.60f, 0.70f), new Vector2(0f, 0.36f));
            AddStaticWorldFootprintCollider(rubbleGallery,
                new Vector2(1.35f, 0.60f), new Vector2(0f, 0.28f));
            AddStaticWorldFootprintCollider(rubbleTurn,
                new Vector2(1.35f, 0.60f), new Vector2(0f, 0.28f));
            AddStaticWorldFootprintCollider(rubbleVault,
                new Vector2(1.55f, 0.70f), new Vector2(0f, 0.34f));
            AddStaticWorldFootprintCollider(bossThreshold,
                new Vector2(1.55f, 0.70f), new Vector2(0f, 0.36f));
            AddStaticWorldFootprintCollider(bossRubbleLeft,
                new Vector2(1.40f, 0.62f), new Vector2(0f, 0.28f));
            AddStaticWorldFootprintCollider(bossRubbleRight,
                new Vector2(1.40f, 0.62f), new Vector2(0f, 0.28f));
            for (int i = 0; i < braziers.Length; i++)
            {
                AddStaticPropCollider(braziers[i], 1.55f, new Vector2(0f, 0.42f));
                CreatePointLight(braziers[i].transform, $"BrazierLight_Expanded_{i:00}",
                    new Color(1f, 0.43f, 0.16f), 0.68f, 0.5f, 4.1f);
            }
        }

        private static void BuildModularRoom(Transform root, ArtSet art, Material material,
            Material floorBlendMaterial)
        {
            BuildFloor(root, art, material, floorBlendMaterial);
            Transform backing = NewGroup(root, "Walls_EntranceOpaqueBacking");
            BuildSectionOpaqueCliffBacking(backing, art, material, EntranceSection);
            BuildExteriorWallMass(root, art, material);
            BuildBackAndSideWalls(root, art, material);
            BuildForegroundWalls(root, art, material);
            BuildRoomProps(root, art, material);
        }

        private static void BuildFloor(Transform root, ArtSet art, Material material,
            Material floorBlendMaterial)
        {
            Transform floor = NewGroup(root, "Floor_ModularTiles");
            Rect bounds = RoomCanvasBounds;
            Vector2 underlaySize = new Vector2(bounds.width + 8f, bounds.height + 8f);
            Vector2 underlayScale = new Vector2(
                underlaySize.x / art.FloorA.bounds.size.x,
                underlaySize.y / art.FloorA.bounds.size.y);
            CreateSprite(floor, "Floor_ContinuousUnderlay", art.FloorA, floorBlendMaterial,
                bounds.center, FloorOrder - 10, underlayScale, 0f);

            float tileStep = art.FloorA.bounds.size.x * 0.83f;
            int columns = Mathf.CeilToInt((bounds.width + tileStep * 2f) / tileStep);
            int rows = Mathf.CeilToInt((bounds.height + tileStep * 2f) / tileStep);
            float startX = bounds.center.x - columns * tileStep * 0.5f + tileStep * 0.5f;
            float startY = bounds.center.y - rows * tileStep * 0.5f + tileStep * 0.5f;

            for (int row = 0; row < rows; row++)
            {
                float rowOffset = (row & 1) == 0 ? 0f : tileStep * 0.5f;
                for (int column = 0; column < columns; column++)
                {
                    // The SeamFix variant has matching edge pixels. Rotating it or mixing the
                    // second master at the tile boundary reintroduces visible square seams.
                    CreateSprite(floor, $"Floor_{row:00}_{column:00}", art.FloorA,
                        floorBlendMaterial,
                        new Vector2(startX + rowOffset + column * tileStep,
                            startY + row * tileStep),
                        FloorOrder, Vector2.one, 0f);
                }
            }

            Vector2[] variationPositions =
            {
                new Vector2(26.8f, -4.8f),
                new Vector2(33.5f, 0.8f),
                new Vector2(39.9f, -3.1f),
                new Vector2(46.2f, 1.2f),
                new Vector2(51.6f, -4.2f),
                new Vector2(56.0f, 1.8f),
            };
            for (int i = 0; i < variationPositions.Length; i++)
            {
                GameObject variation = CreateSprite(floor, $"Floor_Variation_{i:00}",
                    art.FloorB, floorBlendMaterial, variationPositions[i], FloorOrder + 1,
                    new Vector2(1.35f, 1.35f), (i % 4) * 90f);
                variation.GetComponent<SpriteRenderer>().color =
                    new Color(0.94f, 0.91f, 0.87f, 0.24f);
            }
        }

        private static void BuildBackAndSideWalls(Transform root, ArtSet art, Material material)
        {
            Transform back = NewGroup(root, "Walls_BackAndSide");
            PlaceCliffFloorTransitionRow(back, art, material, EntranceSection);

            // A single baseline plus deliberate overlap makes one continuous rear wall.
            float[] backWallX = { 34.0f, 40.0f, 46.0f };
            for (int i = 0; i < backWallX.Length; i++)
            {
                Sprite sprite = (i & 1) == 0 ? art.BackWallA : art.BackWallB;
                Place(back, $"BackWall_{i:00}", sprite, material,
                    backWallX[i], WalkableTop, 0.90f, BackWallOrder + i);
            }

            // Each side sprite is diagonal. The upper copy advances slightly less than one
            // segment length so the two alpha silhouettes overlap instead of leaving a seam.
            Place(back, "SideWall_Left_Upper", art.SideWallA, material,
                WallLeftPivot + 3.30f, -3.30f, 0.78f, BackWallOrder + 6);
            Place(back, "SideWall_Left_Lower", art.SideWallA, material,
                WallLeftPivot, -6.80f, 0.78f, BackWallOrder + 7);
            // The upper-right segment is intentionally open: Stair A crosses the former wall
            // here. Small caps terminate the remaining rock edge while the stair's own side
            // rocks cover the seam without blocking its central walkable lane.
            Place(back, "SideWall_Right_Lower", art.SideWallB, material,
                WallRightPivot, -6.80f, 0.78f, BackWallOrder + 9);
            Place(back, "StairA_OpeningCap_Upper", art.EndCap, material,
                50.68f, 0.39f, 0.44f, BackWallOrder + 8, true);
            Place(back, "StairA_OpeningCap_Lower", art.EndCap, material,
                51.80f, -1.01f, 0.44f, BackWallOrder + 9);

            Place(back, "Corner_Left", art.OuterCorner, material,
                WalkableTopLeft, 1.05f, 0.74f, BackWallOrder + 10);
            Place(back, "Corner_Right", art.InnerCorner, material,
                WalkableTopRight, 1.05f, 0.74f, BackWallOrder + 11);
            Place(back, "BrokenDoorArch", art.DoorArch, material,
                42.1f, WalkableTop, 0.68f, BackDecorationOrder);
        }

        private static void BuildExteriorRockFill(Transform root, Sprite bedrock, Material material)
        {
            Transform exterior = NewGroup(root, "Exterior_SolidRockUnderlay");
            Rect bounds = RoomCanvasBounds;
            CreateTiledSprite(exterior, "ExteriorRock_Underlay", bedrock, material,
                bounds.center, new Vector2(bounds.width + 8f, bounds.height + 8f),
                0f, ExteriorRockOrder);
        }

        private static void BuildExteriorWallMass(Transform root, ArtSet art, Material material)
        {
            Transform mass = NewGroup(root, "Walls_ExteriorMass");
            Color middleTint = new Color(0.76f, 0.74f, 0.72f, 1f);
            Color nearFillTintA = Color.Lerp(Color.white, middleTint, 0.33f);

            // Fill the vertical gaps between the playable rear wall and the two distant rows.
            // Without these rows the bedrock underlay reads as another walkable floor plane.
            // Keep the expansion side open. The former x >= 54 copies sat directly on the
            // Depths floor and made Stair A appear to terminate in a cliff pocket.
            float[] nearFillX = { 24f, 30f, 36f, 42f, 48f };
            for (int i = 0; i < nearFillX.Length; i++)
            {
                Sprite sprite = (i & 1) == 0 ? art.BackWallB : art.BackWallA;
                GameObject wall = Place(mass, $"ExteriorBack_NearFill_{i:00}", sprite, material,
                    nearFillX[i], 3.25f, 0.92f, -36 - (i & 1), (i & 1) == 0);
                wall.GetComponent<SpriteRenderer>().color = nearFillTintA;
            }

            // A second close, staggered row finishes one heavy cliff mass. Additional evenly
            // spaced rows created a striped maze silhouette and exposed black channels.
            float[] middleX = { 26.5f, 32.7f, 38.9f, 45.1f };
            for (int i = 0; i < middleX.Length; i++)
            {
                Sprite sprite = (i & 1) == 0 ? art.BackWallA : art.BackWallB;
                GameObject wall = Place(mass, $"ExteriorBack_Middle_{i:00}", sprite, material,
                    middleX[i], 4.45f, 1.00f, -42 + i, (i & 1) != 0);
                wall.GetComponent<SpriteRenderer>().color = middleTint;
            }

            Vector2[] leftNear = { new Vector2(27.20f, -2.30f), new Vector2(23.90f, -5.80f) };

            PlaceExteriorSideRow(mass, "ExteriorSide_Left_Near", art.SideWallA, material,
                leftNear, -30, nearFillTintA, 0.86f);

            // Small rubble clusters hide the most obvious repeated seams. They are visual only;
            // the single inner boundary remains the authoritative collision geometry.
            Place(mass, "ExteriorJointRubble_Left_Near", art.RubbleA, material,
                28.2f, 2.35f, 0.40f, -18);
            Place(mass, "ExteriorJointRubble_Left_Far", art.RubbleB, material,
                24.2f, 3.85f, 0.38f, -17, true);
            Place(mass, "ExteriorJointRubble_Left_Mid", art.RubbleHero, material,
                27.0f, -0.55f, 0.43f, -17);
            Place(mass, "ExteriorJointRubble_Left_Lower", art.RubbleA, material,
                24.7f, -4.05f, 0.41f, -17, true);
            Place(mass, "ExteriorJointRubble_StairA_Threshold", art.RubbleB, material,
                49.2f, 2.55f, 0.34f, -16, true);
        }

        private static void PlaceExteriorSideRow(Transform parent, string namePrefix, Sprite sprite,
            Material material, Vector2[] positions, int firstOrder, Color tint, float scale)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject wall = Place(parent, $"{namePrefix}_{i:00}", sprite, material,
                    positions[i].x, positions[i].y, scale, firstOrder + i,
                    (i & 1) != 0);
                wall.GetComponent<SpriteRenderer>().color = tint;
            }
        }

        private static void BuildForegroundWalls(Transform root, ArtSet art, Material material)
        {
            Transform foreground = NewGroup(root, "Walls_ForegroundOccluders");

            // ForegroundB has a continuous floor-facing rock edge. Repeating it with overlap
            // avoids the large transparent openings present in ForegroundA.
            float[] foregroundX = { 25.0f, 32.5f, 40.0f, 47.5f, 55.0f };
            for (int i = 0; i < foregroundX.Length; i++)
            {
                GameObject wall = Place(foreground, $"ForegroundWall_{i:00}", art.ForegroundB, material,
                    foregroundX[i], ForegroundWallPivotY, 0.90f, ForegroundOrder + i,
                    (i & 1) != 0);
                AddForegroundContourCollider(wall);
            }

            // A darker, visual-only row immediately behind the authoritative foreground wall
            // prevents the camera from reading the out-of-bounds underlay as more floor.
            for (int i = 0; i < foregroundX.Length; i++)
            {
                GameObject outerWall = Place(foreground, $"ForegroundExteriorMass_{i:00}",
                    art.ForegroundB, material, foregroundX[i] + 0.7f,
                    ForegroundWallPivotY - 1.45f, 0.94f, ForegroundOrder - 12 + i,
                    (i & 1) == 0);
                outerWall.GetComponent<SpriteRenderer>().color =
                    new Color(0.58f, 0.56f, 0.54f, 1f);
            }

            Place(foreground, "Foreground_EndCap_Left", art.EndCap, material,
                WallLeftPivot, ForegroundWallPivotY, 0.72f, ForegroundOrder + 5);
            Place(foreground, "Foreground_EndCap_Right", art.EndCap, material,
                WallRightPivot, ForegroundWallPivotY, 0.72f, ForegroundOrder + 6, true);
        }

        private static void BuildRoomProps(Transform root, ArtSet art, Material material)
        {
            Transform props = NewGroup(root, "Props_LayoutFinish");

            Place(props, "Rubble_Start_Left", art.RubbleA, material, 25.7f, -1.15f, 0.46f, BackDecorationOrder + 3);
            Place(props, "Stalagmites_Start", art.StalagmiteA, material, 32.6f, 1.65f, 0.43f, BackDecorationOrder + 4);
            Place(props, "BrokenPillar_Corridor", art.BrokenPillar, material, 38.3f, 2.25f, 0.48f, BackDecorationOrder + 5);
            // Keep Stair A and its upper landing visually open. These two large silhouettes
            // previously sat on the transition and made valid floor look like solid cliff.
            Place(props, "CollapsedArch_Encounter", art.RubbleHero, material, 45.5f, 2.55f, 0.44f, BackDecorationOrder + 6);
            Place(props, "Rubble_Encounter_Right", art.RubbleB, material, 47.8f, -4.75f, 0.42f, BackDecorationOrder + 7);
            Place(props, "Stalagmites_Encounter", art.StalagmiteB, material, 47.2f, 2.70f, 0.42f, BackDecorationOrder + 8);

            GameObject brazierStart = Place(props, "Brazier_Start", art.Brazier, material,
                30.8f, -1.75f, 0.34f, 8);
            GameObject brazierEncounter = Place(props, "Brazier_Encounter", art.Brazier, material,
                45.7f, 0.85f, 0.34f, 8, true);
            AddStaticPropCollider(brazierStart, 1.65f, new Vector2(0f, 0.45f));
            AddStaticPropCollider(brazierEncounter, 1.65f, new Vector2(0f, 0.45f));
            CreatePointLight(brazierStart.transform, "BrazierLight_Start",
                new Color(1f, 0.43f, 0.16f), 0.72f, 0.55f, 4.3f);
            CreatePointLight(brazierEncounter.transform, "BrazierLight_Encounter",
                new Color(1f, 0.43f, 0.16f), 0.72f, 0.55f, 4.3f);
        }

        private static GameObject Place(Transform parent, string name, Sprite sprite,
            Material material, float x, float y, float scale, int order, bool flipX = false)
        {
            Vector2 signedScale = new Vector2(flipX ? -scale : scale, scale);
            return CreateSprite(parent, name, sprite, material, new Vector2(x, y), order,
                signedScale, 0f);
        }

        private static void BuildBoundary(Transform root)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                Debug.LogError("Layer 'Obstacle' is required for the dungeon collision boundary.");
                return;
            }

            var boundary = new GameObject("Collision_Room01_InnerWalkableBoundary");
            boundary.transform.SetParent(root, false);
            boundary.layer = obstacleLayer;
            Rigidbody2D body = boundary.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;

            // Three strips match the rear and side silhouettes. The foreground uses an
            // art-contour EdgeCollider2D because its floor-facing edge is deliberately jagged.
            const float thickness = 0.45f;
            Vector2 topLeft = new Vector2(WalkableTopLeft, WalkableTop);
            Vector2 topRight = new Vector2(WalkableTopRight, WalkableTop);
            Vector2 bottomLeft = new Vector2(WalkableBottomLeft, WalkableBottom);
            Vector2 bottomRight = new Vector2(WalkableBottomRight, WalkableBottom);
            CreateBoundaryStrip(boundary.transform, "Collision_Wall_Top",
                topLeft, topRight, thickness, obstacleLayer,
                thickness * 0.5f, thickness * 0.5f);
            CreateBoundaryStrip(boundary.transform, "Collision_Wall_Left",
                bottomLeft, topLeft, thickness, obstacleLayer,
                thickness * 0.5f, thickness * 0.5f);
            CreateBoundaryStrip(boundary.transform, "Collision_Wall_Right",
                topRight, bottomRight, thickness, obstacleLayer,
                thickness * 0.5f, thickness * 0.5f);
        }

        private static void BuildExpandedBoundary(Transform root)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (obstacleLayer < 0)
            {
                Debug.LogError("Layer 'Obstacle' is required for the expanded dungeon boundary.");
                return;
            }

            var boundary = new GameObject("Collision_ExpandedWalkableBoundary");
            boundary.transform.SetParent(root, false);
            boundary.layer = obstacleLayer;
            Rigidbody2D body = boundary.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;

            // Every foreground row owns an alpha-contour collider, so the shared polygon
            // boundary only needs top/side segments. Openings are authored on both touching
            // sections and therefore remain physically identical to the visible passage.
            for (int i = 0; i < AllSections.Length; i++)
            {
                BuildSectionBoundary(boundary.transform, AllSections[i], obstacleLayer,
                    includeBottom: false);
            }
        }

        private static void BuildSectionBoundary(Transform parent, SectionSpec section,
            int obstacleLayer, bool includeBottom)
        {
            const float thickness = ExpandedBoundaryThickness;
            Vector2 topLeft = new Vector2(section.TopLeft, section.Top);
            Vector2 topRight = new Vector2(section.TopRight, section.Top);
            Vector2 bottomLeft = new Vector2(section.BottomLeft, section.Bottom);
            Vector2 bottomRight = new Vector2(section.BottomRight, section.Bottom);

            CreateBoundarySegments(parent, $"Collision_{section.Name}_Top",
                topLeft, topRight, NormalizeHorizontalOpenings(
                    section.TopOpenings, section.TopLeft, section.TopRight),
                thickness, obstacleLayer);
            if (includeBottom)
            {
                CreateBoundarySegments(parent, $"Collision_{section.Name}_Bottom",
                    bottomLeft, bottomRight, NormalizeHorizontalOpenings(
                        section.BottomOpenings, section.BottomLeft, section.BottomRight),
                    thickness, obstacleLayer);
            }

            CreateBoundarySegments(parent, $"Collision_{section.Name}_Left",
                bottomLeft, topLeft, OpeningArray(section.LeftOpeningT),
                thickness, obstacleLayer);
            CreateBoundarySegments(parent, $"Collision_{section.Name}_Right",
                bottomRight, topRight, OpeningArray(section.RightOpeningT),
                thickness, obstacleLayer);
        }

        private static Vector2[] NormalizeHorizontalOpenings(Vector2[] openings,
            float min, float max)
        {
            if (openings == null || openings.Length == 0 || max <= min)
            {
                return Array.Empty<Vector2>();
            }

            Vector2[] normalized = new Vector2[openings.Length];
            for (int i = 0; i < openings.Length; i++)
            {
                normalized[i] = new Vector2(
                    Mathf.InverseLerp(min, max, openings[i].x),
                    Mathf.InverseLerp(min, max, openings[i].y));
            }
            return normalized;
        }

        private static Vector2[] OpeningArray(Vector2 opening)
        {
            return opening.x >= 0f && opening.y > opening.x
                ? new[] { opening }
                : Array.Empty<Vector2>();
        }

        private static void CreateBoundarySegments(Transform parent, string prefix,
            Vector2 start, Vector2 end, Vector2[] openings, float thickness,
            int obstacleLayer)
        {
            Vector2[] closedSegments = GetClosedNormalizedSegments(openings);
            for (int segmentIndex = 0; segmentIndex < closedSegments.Length; segmentIndex++)
            {
                Vector2 segment = closedSegments[segmentIndex];
                float startExtension = segment.x <= 0.0001f ? thickness * 0.5f : 0f;
                float endExtension = segment.y >= 0.9999f ? thickness * 0.5f : 0f;
                CreateBoundaryStrip(parent, $"{prefix}_{segmentIndex:00}",
                    Vector2.Lerp(start, end, segment.x),
                    Vector2.Lerp(start, end, segment.y),
                    thickness, obstacleLayer, startExtension, endExtension);
            }
        }

        private static void CreateBoundaryStrip(Transform parent, string name,
            Vector2 start, Vector2 end, float thickness, int obstacleLayer,
            float startExtension = 0f, float endExtension = 0f)
        {
            var strip = new GameObject(name, typeof(BoxCollider2D));
            strip.transform.SetParent(parent, false);
            Vector2 direction = end - start;
            if (direction.sqrMagnitude <= 0.000001f)
            {
                UnityEngine.Object.DestroyImmediate(strip);
                return;
            }

            Vector2 axis = direction.normalized;
            Vector2 physicalStart = start - axis * Mathf.Max(0f, startExtension);
            Vector2 physicalEnd = end + axis * Mathf.Max(0f, endExtension);
            Vector2 physicalDirection = physicalEnd - physicalStart;
            strip.transform.position = (physicalStart + physicalEnd) * 0.5f;
            strip.transform.rotation = Quaternion.Euler(
                0f, 0f, Mathf.Atan2(physicalDirection.y, physicalDirection.x) * Mathf.Rad2Deg);
            strip.layer = obstacleLayer;
            strip.GetComponent<BoxCollider2D>().size =
                new Vector2(physicalDirection.magnitude, thickness);
        }

        private static void AddStaticPropCollider(GameObject prop, float radius, Vector2 offset)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (prop == null || obstacleLayer < 0)
            {
                return;
            }

            prop.layer = obstacleLayer;
            Rigidbody2D body = prop.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            CircleCollider2D collider = prop.AddComponent<CircleCollider2D>();
            collider.radius = radius;
            collider.offset = offset;
        }

        private static void AddStaticWorldFootprintCollider(GameObject prop, Vector2 worldSize,
            Vector2 worldOffset)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (prop == null || obstacleLayer < 0)
            {
                return;
            }

            float scaleX = Mathf.Max(0.0001f, Mathf.Abs(prop.transform.lossyScale.x));
            float scaleY = Mathf.Max(0.0001f, Mathf.Abs(prop.transform.lossyScale.y));
            prop.layer = obstacleLayer;
            Rigidbody2D body = prop.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            BoxCollider2D collider = prop.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(worldSize.x / scaleX, worldSize.y / scaleY);
            collider.offset = new Vector2(worldOffset.x / scaleX, worldOffset.y / scaleY);
        }

        private static void AddForegroundContourCollider(GameObject wall)
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            if (wall == null || obstacleLayer < 0)
            {
                return;
            }

            wall.layer = obstacleLayer;
            EdgeCollider2D collider = wall.AddComponent<EdgeCollider2D>();
            collider.points = ForegroundFloorContour;
            collider.edgeRadius = 0.06f;
        }

        private static void BuildEncounter(Transform root, EnemySpawner spawner)
        {
            Transform encounters = NewGroup(root, "Encounter");
            if (spawner == null)
            {
                Debug.LogWarning("EnemySpawner_R1 was not found; Room01 was built without enemies.");
                return;
            }

            spawner.transform.SetParent(encounters, true);
            spawner.transform.position = RoomPixelToWorld(EncounterCenterPixel);
            spawner.gameObject.SetActive(true);

            var serialized = new SerializedObject(spawner);
            SerializedProperty min = serialized.FindProperty("spawnRadiusMin");
            SerializedProperty max = serialized.FindProperty("spawnRadiusMax");
            if (min != null) min.floatValue = 2.5f;
            if (max != null) max.floatValue = 3f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildExpandedEncounters(Transform root, EnemySpawner template,
            Transform player)
        {
            Transform encounters = NewGroup(root, "Encounters_AuthoredSpawnZones");
            if (template == null)
            {
                Debug.LogWarning("EnemySpawner_R1 was not found; expanded dungeon was built without enemies.");
                return;
            }

            EnemyData[] definitions = LoadEncounterDefinitions();
            if (definitions == null)
            {
                Debug.LogError("Expanded encounters require all eight approved enemy definitions.");
                return;
            }

            Vector2[] centers =
            {
                new Vector2(46.2f, -2.8f),
                new Vector2(66.0f, 5.0f),
                new Vector2(72.5f, 5.0f),
                new Vector2(84.0f, 16.5f),
                new Vector2(93.5f, 16.2f),
                new Vector2(91.5f, 23.7f),
                new Vector2(104f, 19.2f),
                new Vector2(130.5f, 23.5f),
                new Vector2(135.5f, 37f),
                new Vector2(149.5f, 39f),
                new Vector2(173f, 42.5f),
                new Vector2(181f, 58.5f),
                new Vector2(194f, 57.5f),
                new Vector2(204f, 63f),
            };
            Vector2[] sizes =
            {
                new Vector2(5.5f, 4f),
                new Vector2(6f, 4.2f),
                new Vector2(5.5f, 3.5f),
                new Vector2(6f, 4f),
                new Vector2(7f, 4f),
                new Vector2(7f, 4f),
                new Vector2(4.5f, 2.6f),
                new Vector2(5.5f, 3.8f),
                new Vector2(7f, 4.5f),
                new Vector2(7f, 4.5f),
                new Vector2(7f, 4f),
                new Vector2(7f, 4.5f),
                new Vector2(8f, 4.5f),
                new Vector2(7f, 4f),
            };
            int[] counts = { 8, 8, 9, 8, 9, 10, 9, 10, 10, 10, 10, 10, 11, 12 };

            for (int i = 0; i < centers.Length; i++)
            {
                EnemySpawner spawner;
                if (i == 0)
                {
                    spawner = template;
                }
                else
                {
                    GameObject clone = UnityEngine.Object.Instantiate(template.gameObject);
                    spawner = clone.GetComponent<EnemySpawner>();
                }

                GameObject spawnerObject = spawner.gameObject;
                spawnerObject.name = i == 0 ? RetainedSpawnerName : $"EnemySpawner_Zone{i + 1:00}";
                spawnerObject.transform.SetParent(encounters, false);
                spawnerObject.transform.position = centers[i];
                spawnerObject.SetActive(true);

                Transform oldArea = spawnerObject.transform.Find("SpawnArea");
                if (oldArea != null)
                {
                    UnityEngine.Object.DestroyImmediate(oldArea.gameObject);
                }

                var areaObject = new GameObject("SpawnArea", typeof(BoxCollider2D));
                areaObject.transform.SetParent(spawnerObject.transform, false);
                BoxCollider2D area = areaObject.GetComponent<BoxCollider2D>();
                area.isTrigger = true;
                area.size = sizes[i];

                var serialized = new SerializedObject(spawner);
                SetReference(serialized, "player", player);
                SetReference(serialized, "spawnArea", area);
                SetInt(serialized, "initialCount", counts[i]);
                SetFloat(serialized, "activationDistance", 13f);
                SetString(serialized, "firstClearRoomId", $"dungeon01.encounter.{i + 1:00}");
                SetInt(serialized, "firstClearXp", i < 4 ? 15 : i < 12 ? 25 : 50);
                SetFloat(serialized, "spawnRadiusMin", 0f);
                SetFloat(serialized, "spawnRadiusMax", 1f);
                SetFloat(serialized, "minDistanceFromPlayer", 8f);
                // The roster includes large 1.4-1.5x silhouettes. Reserve enough wall
                // clearance for those variants instead of validating only the base prefab.
                SetFloat(serialized, "obstacleClearance", 1.10f);
                SerializedProperty blockers = serialized.FindProperty("spawnBlockerLayers");
                if (blockers != null)
                {
                    blockers.intValue = LayerMask.GetMask("Obstacle");
                }
                ConfigureEncounterRoster(serialized, definitions, i);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static EnemyData[] LoadEncounterDefinitions()
        {
            string[] names =
            {
                "HollowThrall",
                "RotHound",
                "EmberCrawler",
                "BoneArcher",
                "AshCaster",
                "GraveBrute",
                "CursedCaptain",
                "BurningWarden",
            };
            var definitions = new EnemyData[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                definitions[i] = AssetDatabase.LoadAssetAtPath<EnemyData>(
                    $"{EnemyDataFolder}/EnemyData_{names[i]}.asset");
                if (definitions[i] == null)
                {
                    Debug.LogError($"Enemy definition missing: {names[i]}");
                    return null;
                }
            }
            return definitions;
        }

        private static void ConfigureEncounterRoster(SerializedObject spawner,
            EnemyData[] definitions, int zoneIndex)
        {
            // Every zone advances the combat language instead of merely increasing health:
            // early melee packs -> mixed mid-route packs -> ranged/heavy late packs -> elites.
            int[] weights;
            if (zoneIndex < 4)
            {
                weights = new[] { 60, 40, 8, 6, 0, 0, 0, 0 };
            }
            else if (zoneIndex < 9)
            {
                weights = new[] { 20, 20, 35, 35, 8, 8, 0, 0 };
            }
            else if (zoneIndex < 12)
            {
                weights = new[] { 0, 0, 15, 20, 30, 25, 6, 4 };
            }
            else
            {
                weights = new[] { 0, 0, 0, 0, 15, 20, 35, 30 };
            }

            SerializedProperty roster = spawner.FindProperty("roster");
            if (roster == null)
            {
                return;
            }

            int activeRows = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] > 0) activeRows++;
            }
            roster.arraySize = activeRows;

            int row = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] <= 0) continue;
                SerializedProperty element = roster.GetArrayElementAtIndex(row++);
                element.FindPropertyRelative("data").objectReferenceValue = definitions[i];
                element.FindPropertyRelative("weight").intValue = weights[i];
            }
        }

        private static void BuildProgressionWaypoints(Transform root, Scene scene)
        {
            GameObject panel = FindInScene(scene, "WaypointSelectPanel");
            WaypointSelectUI ui = panel != null
                ? panel.GetComponentInChildren<WaypointSelectUI>(true)
                : null;
            if (ui == null)
            {
                Debug.LogError("WaypointSelectPanel/WaypointSelectUI is missing; progression waypoints were not built.");
                return;
            }

            WaypointData[] data =
            {
                AssetDatabase.LoadAssetAtPath<WaypointData>(EntranceWaypointPath),
                AssetDatabase.LoadAssetAtPath<WaypointData>(DepthsWaypointPath),
                AssetDatabase.LoadAssetAtPath<WaypointData>(FarDepthsWaypointPath),
            };
            string[] expectedIds =
            {
                "dungeon01_entrance",
                "dungeon01_depths",
                "dungeon01_far_depths",
            };
            string[] nodeNames =
            {
                "Waypoint_Dungeon01_Entrance",
                "Waypoint_Dungeon01_Depths",
                "Waypoint_Dungeon01_FarDepths",
            };

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == null || data[i].WaypointId != expectedIds[i]
                    || data[i].SortOrder != i)
                {
                    Debug.LogError($"Waypoint asset {i} is missing or violates the stable id/order contract.");
                    return;
                }
            }

            Transform waypoints = NewGroup(root, "Waypoints_Progression");
            for (int i = 0; i < data.Length; i++)
            {
                WaypointSetupBuilder.CreateWaypointNode(nodeNames[i], WaypointAnchors[i],
                    waypoints, scene, data[i], ui);
            }
        }

        private static EnemySpawner DetachRetainedSpawner(Scene scene)
        {
            GameObject existing = FindInScene(scene, RetainedSpawnerName);
            if (existing == null)
            {
                return null;
            }

            EnemySpawner spawner = existing.GetComponent<EnemySpawner>();
            if (spawner != null)
            {
                existing.transform.SetParent(null, true);
            }
            return spawner;
        }

        private static void ConfigurePlayerAndCamera(GameObject player, Camera camera)
        {
            Vector2 start = ExpandedPlayerStart;
            player.transform.position = new Vector3(start.x, start.y, 0f);

            // Keep enough distance to downsample the source art instead of magnifying it.
            // The modular floor extends beyond the camera bounds, so this wider Diablo-like
            // framing no longer exposes transparent edges from a single composite plate.
            camera.orthographicSize = 6.5f;
            Rect bounds = DungeonBounds;
            float halfHeight = camera.orthographicSize;
            float halfWidth = halfHeight * camera.aspect;
            float cameraX = ClampAxis(start.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
            float cameraY = ClampAxis(start.y, bounds.yMin + halfHeight, bounds.yMax - halfHeight);
            camera.transform.position = new Vector3(cameraX, cameraY, -10f);
            camera.backgroundColor = new Color(0.012f, 0.009f, 0.008f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;

            CameraFollow follow = camera.GetComponent<CameraFollow>();
            if (follow != null)
            {
                var serialized = new SerializedObject(follow);
                SerializedProperty target = serialized.FindProperty("target");
                SerializedProperty worldBounds = serialized.FindProperty("worldBounds");
                if (target != null) target.objectReferenceValue = player.transform;
                if (worldBounds != null) worldBounds.rectValue = bounds;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void ConfigureLighting(GameObject player)
        {
            GameObject global = GameObject.Find("Global Light 2D");
            if (global != null)
            {
                Component globalLight = FindLight2D(global);
                SetLightProperty(globalLight, "intensity", 0.42f);
                SetLightProperty(globalLight, "color", new Color(0.50f, 0.52f, 0.58f, 1f));
            }

            Transform old = player.transform.Find("DungeonVisionLight2D");
            if (old != null)
            {
                UnityEngine.Object.DestroyImmediate(old.gameObject);
            }
            CreatePointLight(player.transform, "DungeonVisionLight2D",
                new Color(0.94f, 0.78f, 0.62f), 1.15f, 2.2f, 7.5f);
        }

        private static void ConfigureHudCanvas(Scene scene)
        {
            GameObject hudCanvasObject = FindInScene(scene, "HUD_Canvas");
            if (hudCanvasObject == null)
            {
                Debug.LogWarning("HUD_Canvas was not found; Room01 was built without the combat HUD.");
                return;
            }

            hudCanvasObject.transform.localScale = Vector3.one;
            Canvas hudCanvas = hudCanvasObject.GetComponent<Canvas>();
            if (hudCanvas != null)
            {
                hudCanvas.overrideSorting = true;
                hudCanvas.sortingOrder = 100;
            }
        }

        private static void BuildVisionOverlay(Transform player, Camera camera, Material material)
        {
            material.SetVector("_Center", new Vector4(0.5f, 0.5f, 0f, 0f));
            material.SetFloat("_Radius", 0.38f);
            material.SetFloat("_Softness", 0.22f);
            material.SetFloat("_Darkness", 1.00f);
            material.SetFloat("_Aspect", 1.00f);
            EditorUtility.SetDirty(material);

            var canvasObject = new GameObject(VisionCanvasName, typeof(RectTransform), typeof(Canvas));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = -50;

            var overlayObject = new GameObject("PlayerVision_Darkness", typeof(RectTransform), typeof(Image));
            overlayObject.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = overlayObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = overlayObject.GetComponent<Image>();
            image.color = Color.white;
            image.material = material;
            image.raycastTarget = false;

            PlayerVisionOverlay controller = overlayObject.AddComponent<PlayerVisionOverlay>();
            var serialized = new SerializedObject(controller);
            SetReference(serialized, "target", player);
            SetReference(serialized, "worldCamera", camera);
            SetReference(serialized, "overlay", image);
            SetFloat(serialized, "clearRadius", 0.38f);
            SetFloat(serialized, "edgeSoftness", 0.22f);
            SetFloat(serialized, "outerDarkness", 1.00f);
            SetFloat(serialized, "aspectScale", 0.72f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildFinalGameplay(Transform dungeonRoot, Scene scene, GameObject player)
        {
            DestroyIfPresent(scene, FinalGameplayRootName);
            DestroyIfPresent(scene, "Boss_Veilwarden");
            DestroyIfPresent(scene, "DungeonGate_Demo01");
            DestroyIfPresent(scene, "Portal_To_Town");
            DestroyIfPresent(scene, "Portal_NextRegion");

            Transform gameplay = NewGroup(dungeonRoot, FinalGameplayRootName);
            BuildReturnPortal(gameplay);

            GameObject bossPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BossPrefabPath);
            if (bossPrefab == null)
            {
                Debug.LogError($"Boss prefab missing: {BossPrefabPath}");
                return;
            }

            var bossAnchor = new GameObject("BossSpawnAnchor");
            bossAnchor.transform.SetParent(gameplay, false);
            bossAnchor.transform.position = BossSpawnAnchor;

            GameObject boss = PrefabUtility.InstantiatePrefab(bossPrefab, scene) as GameObject;
            if (boss == null)
            {
                Debug.LogError("Boss_Veilwarden could not be instantiated into the candidate scene.");
                return;
            }
            boss.name = "Boss_Veilwarden";
            boss.transform.SetParent(bossAnchor.transform, false);
            boss.transform.localPosition = Vector3.zero;

            BuildNextRegionPortal(gameplay, player);
        }

        private static void BuildReturnPortal(Transform parent)
        {
            Sprite gateway = AssetDatabase.LoadAssetAtPath<Sprite>(GatewaySpritePath);
            if (gateway == null)
            {
                Debug.LogError($"Gateway sprite missing: {GatewaySpritePath}");
                return;
            }

            var portal = new GameObject("Portal_To_Town", typeof(SpriteRenderer),
                typeof(BoxCollider2D), typeof(ScenePortal));
            portal.transform.SetParent(parent, false);
            portal.transform.position = TownPortalAnchor;

            SpriteRenderer renderer = portal.GetComponent<SpriteRenderer>();
            renderer.sprite = gateway;
            renderer.sortingOrder = 7;
            renderer.color = new Color(0.72f, 0.82f, 0.92f, 0.95f);

            BoxCollider2D trigger = portal.GetComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.offset = new Vector2(0f, 1.1f);
            trigger.size = new Vector2(1.9f, 2.6f);

            var serialized = new SerializedObject(portal.GetComponent<ScenePortal>());
            SetString(serialized, "targetSceneName", "01_Town");
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildNextRegionPortal(Transform parent, GameObject player)
        {
            Sprite gateway = AssetDatabase.LoadAssetAtPath<Sprite>(GatewaySpritePath);
            if (gateway == null)
            {
                Debug.LogError($"Gateway sprite missing: {GatewaySpritePath}");
                return;
            }

            var portal = new GameObject("Portal_NextRegion", typeof(BoxCollider2D),
                typeof(ScenePortal), typeof(BossClearPortal));
            portal.transform.SetParent(parent, false);
            portal.transform.position = NextRegionPortalAnchor;

            var visual = new GameObject("PortalVisual", typeof(SpriteRenderer));
            visual.transform.SetParent(portal.transform, false);
            SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sprite = gateway;
            renderer.sortingOrder = 9;
            renderer.color = new Color(0.96f, 0.64f, 0.22f, 1f);
            CreatePointLight(visual.transform, "PortalEmberLight",
                new Color(1f, 0.37f, 0.08f), 1.4f, 0.8f, 4.8f);
            visual.SetActive(false);

            BoxCollider2D trigger = portal.GetComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.offset = new Vector2(0f, 1.1f);
            trigger.size = new Vector2(1.9f, 2.6f);
            trigger.enabled = false;

            ScenePortal scenePortal = portal.GetComponent<ScenePortal>();
            var portalSerialized = new SerializedObject(scenePortal);
            // The next region is not authored yet. Keeping this empty is deliberate: the portal
            // reveal can be reviewed now without allowing an invalid scene load.
            SetString(portalSerialized, "targetSceneName", string.Empty);
            portalSerialized.ApplyModifiedPropertiesWithoutUndo();
            scenePortal.enabled = false;

            BossClearPortal unlock = portal.GetComponent<BossClearPortal>();
            var unlockSerialized = new SerializedObject(unlock);
            SetString(unlockSerialized, "requiredBossId", "veilwarden");
            SetReference(unlockSerialized, "portalVisualRoot", visual);
            SetReference(unlockSerialized, "portalTrigger", trigger);
            SetReference(unlockSerialized, "scenePortal", scenePortal);
            SetReference(unlockSerialized, "playerProgression",
                player != null ? player.GetComponent<PlayerProgression>() : null);
            SetInt(unlockSerialized, "firstClearXp", 300);
            unlockSerialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Vector2 RoomPixelToWorld(Vector2 pixel)
        {
            return new Vector2(
                RoomCenter.x + (pixel.x - RoomPixelWidth * 0.5f) / RoomPixelsPerUnit,
                RoomCenter.y + (RoomPixelHeight * 0.5f - pixel.y) / RoomPixelsPerUnit);
        }

        private static float ClampAxis(float value, float min, float max)
        {
            return min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);
        }

        private static Transform NewGroup(Transform parent, string name)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            return group.transform;
        }

        private static GameObject CreateSprite(Transform parent, string name, Sprite sprite,
            Material material, Vector2 position, int order, Vector2 scale, float rotationZ)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            renderer.color = Color.white;
            renderer.drawMode = SpriteDrawMode.Simple;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return go;
        }

        private static GameObject CreateTiledSprite(Transform parent, string name, Sprite sprite,
            Material material, Vector2 position, Vector2 size, float rotationZ, int order)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            renderer.color = Color.white;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = size;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return go;
        }

        private static void CreatePointLight(Transform parent, string name, Color color,
            float intensity, float innerRadius, float outerRadius)
        {
            Type lightType = Type.GetType(
                "UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.2D.Runtime");
            if (lightType == null)
            {
                Debug.LogWarning("URP Light2D type was not found; Room01 remains usable without local lights.");
                return;
            }

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            Component light = go.AddComponent(lightType);
            PropertyInfo lightTypeProperty = lightType.GetProperty("lightType");
            if (lightTypeProperty != null)
            {
                object point = Enum.Parse(lightTypeProperty.PropertyType, "Point");
                lightTypeProperty.SetValue(light, point);
            }
            SetLightProperty(light, "color", color);
            SetLightProperty(light, "intensity", intensity);
            SetLightProperty(light, "falloffIntensity", 0.65f);
            SetLightProperty(light, "pointLightInnerRadius", innerRadius);
            SetLightProperty(light, "pointLightOuterRadius", outerRadius);
            SetLightProperty(light, "shadowsEnabled", true);
            SetLightProperty(light, "shadowIntensity", 0.35f);
        }

        private static Component FindLight2D(GameObject target)
        {
            foreach (Component component in target.GetComponents<Component>())
            {
                if (component != null && component.GetType().FullName ==
                    "UnityEngine.Rendering.Universal.Light2D")
                {
                    return component;
                }
            }
            return null;
        }

        private static void SetLightProperty(Component light, string propertyName, object value)
        {
            if (light == null)
            {
                return;
            }
            PropertyInfo property = light.GetType().GetProperty(propertyName);
            if (property != null && property.CanWrite)
            {
                property.SetValue(light, value);
                EditorUtility.SetDirty(light);
            }
        }

        private static void SetReference(SerializedObject serialized, string name,
            UnityEngine.Object value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.objectReferenceValue = value;
        }

        private static void SetFloat(SerializedObject serialized, string name, float value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.floatValue = value;
        }

        private static void SetInt(SerializedObject serialized, string name, int value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.intValue = value;
        }

        private static void SetString(SerializedObject serialized, string name, string value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.stringValue = value ?? string.Empty;
        }

        private static void DestroyIfPresent(Scene scene, string name)
        {
            GameObject existing = FindInScene(scene, name);
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }
        }

        private static GameObject FindInScene(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform found = FindRecursive(root.transform, name);
                if (found != null) return found.gameObject;
            }
            return null;
        }

        private static Transform FindRecursive(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindRecursive(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
