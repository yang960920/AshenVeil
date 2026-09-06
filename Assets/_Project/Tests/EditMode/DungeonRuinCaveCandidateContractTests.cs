using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenVeil.Boss;
using AshenVeil.Enemy;
using AshenVeil.Player;
using AshenVeil.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Guards the authored expansion contract of the HUD candidate dungeon. The production
    /// dungeon is deliberately never opened by this fixture: every query is scoped to the
    /// dedicated candidate scene so iteration cannot silently become a production-scene bake.
    /// </summary>
    public sealed class DungeonRuinCaveCandidateContractTests
    {
        private const string CandidateScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts_HUDCandidate.unity";
        private const string ProductionScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";
        private const string DungeonArtFolder =
            "Assets/_Project/Art/Environment/DungeonRuinCave/";

        private const string RockMassBackfillAsset =
            DungeonArtFolder + "ENV_Dungeon_RockMass_Backfill_01.png";
        private const string CliffFaceFillAsset =
            DungeonArtFolder + "ENV_Dungeon_CliffFace_Fill_01.png";
        private const string CliffTopFillAsset =
            DungeonArtFolder + "ENV_Dungeon_CliffTop_Fill_01.png";
        private const string CliffLipTransitionAsset =
            DungeonArtFolder + "ENV_Dungeon_CliffLip_Transition_01.png";
        private const string CliffGapPatchAsset =
            DungeonArtFolder + "ENV_Dungeon_CliffGap_Patch_01.png";

        private static readonly string[] ExpectedStairNames =
        {
            "Stair_A_EntranceToDepths",
            "Stair_B_DepthsToFarDepths",
            "Stair_C_DeepVaultToSanctumRise",
        };

        private static readonly string[] ExpectedCliffBackingSections =
        {
            "Entrance",
            "Depths",
            "FarDepths",
            "BlackGallery",
            "ChasmTurn",
            "DeepVault",
            "SanctumRise",
            "BossApproach",
        };

        private static readonly (string Path, float PixelsPerUnit)[] ExpectedCliffAssets =
        {
            (RockMassBackfillAsset, 125.4f),
            (CliffFaceFillAsset, 200f),
            (CliffTopFillAsset, 200f),
            // The delivered CliffLip image is an opaque upper-rock mass, not a transparent lip.
            (CliffLipTransitionAsset, 125.4f),
            (CliffGapPatchAsset, 200f),
        };

        private const int MinimumEncounterZoneCount = 14;
        private const int MinimumInitialPopulation = 130;
        private const float MinimumSpawnerObstacleClearance = 1f;
        private const float MinimumWaypointSpawnAreaDistance = 9.5f;
        private const float MinimumExpandedWaypointRouteLength = 130f;
        private const float TraversalGridStep = 0.45f;
        private const float SideOpeningFaceTolerance = 0.03f;
        private static readonly Vector2 PlayerTraversalFootprint = new Vector2(0.55f, 0.5f);
        private static readonly Vector2Int[] TraversalNeighbourOffsets =
        {
            new Vector2Int(-1, -1),
            new Vector2Int(0, -1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 1),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
        };

        private static readonly (string Id, int Order)[] ExpectedWaypoints =
        {
            ("dungeon01_entrance", 0),
            ("dungeon01_depths", 1),
            ("dungeon01_far_depths", 2),
        };

        // Only props placed on playable floor belong in this ledger. Exterior seam rubble is
        // deliberately excluded because section boundaries, rather than decorative patches,
        // own collision outside the route.
        private static readonly string[] ExpectedSolidFloorProps =
        {
            "Brazier_Start",
            "Brazier_Encounter",
            "Rubble_Depths_Left",
            "BrokenPillar_Depths_Right",
            "Rubble_FarDepths_Left",
            "CollapsedArch_FarDepths",
            "Rubble_BlackGallery_Edge",
            "Rubble_ChasmTurn_Left",
            "Rubble_DeepVault_Right",
            "CollapsedArch_BossApproach",
            "Rubble_BossApproach_Left",
            "Rubble_BossApproach_Right",
            "Brazier_Depths_A",
            "Brazier_Depths_B",
            "Brazier_FarDepths_A",
            "Brazier_FarDepths_B",
            "Brazier_BlackGallery",
            "Brazier_ChasmTurn",
            "Brazier_DeepVault",
            "Brazier_SanctumRise",
            "Brazier_BossApproach",
            "Brazier_BossApproach_Upper",
        };

        private static readonly (string Section, string Side, float StartT, float EndT)[]
            ExpectedSideOpenings =
        {
            ("Entrance", "Right", 0.61f, 0.82f),
            ("Depths", "Left", 0f, 0.18f),
            ("FarDepths", "Right", 0.28f, 0.72f),
            ("BlackGallery", "Left", 0f, 0.52f),
            ("ChasmTurn", "Right", 0.31f, 1f),
            ("DeepVault", "Left", 0f, 0.86f),
            ("SanctumRise", "Right", 0.38f, 0.85f),
            ("BossApproach", "Left", 0.15f, 0.65f),
        };

        private static readonly (string Name, string ColliderPrefix, Vector2 Direction)[] StairRoutes =
        {
            ("Stair_A_EntranceToDepths", "Stair_A",
                new Vector2(0.589f, 0.808f).normalized),
            ("Stair_B_DepthsToFarDepths", "Stair_B",
                new Vector2(-0.593f, 0.805f).normalized),
            ("Stair_C_DeepVaultToSanctumRise", "Stair_C",
                new Vector2(0.589f, 0.808f).normalized),
        };

        private Scene candidateScene;
        private Scene originalActiveScene;
        private bool openedCandidateForTest;

        [OneTimeSetUp]
        public void OpenCandidateAdditively()
        {
            originalActiveScene = SceneManager.GetActiveScene();

            candidateScene = SceneManager.GetSceneByPath(CandidateScenePath);
            if (!candidateScene.IsValid() || !candidateScene.isLoaded)
            {
                candidateScene = EditorSceneManager.OpenScene(CandidateScenePath, OpenSceneMode.Additive);
                openedCandidateForTest = true;

                // Opening additively can change the active scene on some editor versions. The
                // fixture only reads the candidate, so immediately restore the user's active one.
                if (originalActiveScene.IsValid() && originalActiveScene.isLoaded)
                {
                    SceneManager.SetActiveScene(originalActiveScene);
                }
            }
        }

        [OneTimeTearDown]
        public void RestoreEditorSceneState()
        {
            // Never close a scene that was already open before the test began.
            if (openedCandidateForTest && candidateScene.IsValid() && candidateScene.isLoaded)
            {
                EditorSceneManager.CloseScene(candidateScene, removeScene: true);
            }

            if (originalActiveScene.IsValid() && originalActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(originalActiveScene);
            }
        }

        [Test]
        public void CandidatePath_IsDedicatedAndSceneIsLoadable()
        {
            Assert.That(CandidateScenePath, Is.Not.EqualTo(ProductionScenePath),
                "The expansion contract must never target the production dungeon scene.");
            Assert.That(CandidateScenePath, Does.EndWith("_HUDCandidate.unity"),
                "The guarded scene must remain the dedicated HUD candidate copy.");
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(CandidateScenePath), Is.Not.Null,
                "The dedicated candidate scene asset is missing.");
            Assert.That(candidateScene.IsValid() && candidateScene.isLoaded, Is.True,
                "The dedicated candidate scene could not be opened additively.");
            Assert.That(candidateScene.path, Is.EqualTo(CandidateScenePath));
        }

        [Test]
        public void CandidateCliffAssets_AreSingleSpritesWithApprovedPixelsPerUnit()
        {
            foreach ((string assetPath, float expectedPixelsPerUnit) in ExpectedCliffAssets)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                Assert.That(sprite, Is.Not.Null,
                    $"The approved cliff sprite is missing or not imported at '{assetPath}'.");

                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                Assert.That(importer, Is.Not.Null,
                    $"'{assetPath}' has no TextureImporter.");
                Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite),
                    $"'{assetPath}' must be imported as Sprite (2D and UI).");
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single),
                    $"'{assetPath}' must remain one authored sprite, not a sliced sheet.");
                Assert.That(importer.spritePixelsPerUnit,
                    Is.EqualTo(expectedPixelsPerUnit).Within(0.01f),
                    $"'{assetPath}' no longer uses its approved world scale.");
                Assert.That(sprite.pixelsPerUnit,
                    Is.EqualTo(expectedPixelsPerUnit).Within(0.01f),
                    $"'{assetPath}' was not reimported with the approved world scale.");
            }
        }

        [Test]
        public void CandidateScene_HasThreeAuthoredWalkableStairs()
        {
            List<Transform> transforms = GetCandidateTransforms();

            foreach (string expectedName in ExpectedStairNames)
            {
                Transform[] matches = transforms.Where(item => item.name == expectedName).ToArray();
                Assert.That(matches, Has.Length.EqualTo(1),
                    $"Expected exactly one authored stair named '{expectedName}'.");

                SpriteRenderer renderer = matches[0].GetComponent<SpriteRenderer>();
                Assert.That(renderer, Is.Not.Null, $"'{expectedName}' has no SpriteRenderer.");
                Assert.That(renderer.sprite, Is.Not.Null, $"'{expectedName}' has no staircase sprite assigned.");
            }
        }

        [Test]
        public void CandidateScene_StairCenterLanesAreNotBlocked()
        {
            int obstacleMask = LayerMask.GetMask("Obstacle");
            Assert.That(obstacleMask, Is.Not.Zero, "The Obstacle layer is required by the stair contract.");
            Physics2D.SyncTransforms();

            foreach ((string stairName, string _, Vector2 direction) in StairRoutes)
            {
                Transform stair = FindSingleCandidateTransform(stairName);
                Vector2 center = stair.position;
                for (int sample = 0; sample <= 12; sample++)
                {
                    float along = Mathf.Lerp(-2.15f, 2.15f, sample / 12f);
                    Vector2 point = center + direction * along;
                    Collider2D blocker = FindCandidateBlocker(point, 0.20f, obstacleMask);
                    Assert.That(blocker, Is.Null,
                        $"{stairName} center lane is blocked by '{blocker?.name}' near {point}.");
                }
            }
        }

        [Test]
        public void CandidateScene_StairUpperLandingsOpenOntoVisibleWalkableFloor()
        {
            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            Assert.That(floors.Length, Is.GreaterThanOrEqualTo(3),
                "The expanded route must expose authored floor clips for each major region.");

            int obstacleMask = LayerMask.GetMask("Obstacle");
            Assert.That(obstacleMask, Is.Not.Zero, "The Obstacle layer is required by the stair contract.");
            Physics2D.SyncTransforms();

            foreach ((string stairName, string _, Vector2 direction) in StairRoutes)
            {
                Transform stair = FindSingleCandidateTransform(stairName);
                Vector2 center = stair.position;
                Vector2 side = new Vector2(-direction.y, direction.x);

                // Sample a short, player-width landing lane beyond the top of the stair art.
                // This catches an attractive stair whose upper endpoint opens into clipped-away
                // floor or into a boundary/foreground collider.
                for (int forwardIndex = 0; forwardIndex <= 4; forwardIndex++)
                {
                    float forward = Mathf.Lerp(2.45f, 3.35f, forwardIndex / 4f);
                    for (int sideIndex = -1; sideIndex <= 1; sideIndex++)
                    {
                        Vector2 point = center + direction * forward + side * (sideIndex * 0.42f);
                        Assert.That(IsInsideAnyWalkableFloor(point, 0.16f, floors), Is.True,
                            $"{stairName} upper landing has no visible walkable floor near {point}.");

                        Collider2D blocker = FindCandidateBlocker(point, 0.18f, obstacleMask);
                        Assert.That(blocker, Is.Null,
                            $"{stairName} upper landing is blocked by '{blocker?.name}' near {point}.");
                    }
                }
            }
        }

        [Test]
        public void CandidateScene_StairCHasOpaqueCliffShouldersOutsideBothRails()
        {
            Transform stair = FindSingleCandidateTransform("Stair_C_DeepVaultToSanctumRise");
            Vector2 direction = new Vector2(0.589f, 0.808f).normalized;
            Vector2 side = new Vector2(-direction.y, direction.x);
            Vector2 center = stair.position;

            BoxCollider2D leftRail = FindSingleCandidateTransform("Stair_C_Rail_Left")
                .GetComponent<BoxCollider2D>();
            BoxCollider2D rightRail = FindSingleCandidateTransform("Stair_C_Rail_Right")
                .GetComponent<BoxCollider2D>();
            Assert.That(leftRail, Is.Not.Null);
            Assert.That(rightRail, Is.Not.Null);

            SpriteRenderer[] shoulders = GetCandidateComponents<SpriteRenderer>()
                .Where(renderer => renderer.name.StartsWith("Stair_C_CliffShoulder_"))
                .ToArray();
            Assert.That(shoulders, Has.Length.EqualTo(4),
                "Stair C needs four cliff shoulders so both non-walkable sides read as rock.");

            int leftCount = 0;
            int rightCount = 0;
            bool leftHasLower = false;
            bool leftHasUpper = false;
            bool rightHasLower = false;
            bool rightHasUpper = false;
            var checkedSprites = new HashSet<Sprite>();

            foreach (SpriteRenderer shoulder in shoulders)
            {
                Assert.That(shoulder.enabled, Is.True);
                Assert.That(shoulder.sprite, Is.Not.Null,
                    $"{shoulder.name} has no rubble sprite assigned.");
                Assert.That(shoulder.color.a, Is.GreaterThanOrEqualTo(0.99f),
                    $"{shoulder.name} is too transparent to close the cliff edge.");
                Assert.That(shoulder.bounds.size.x, Is.GreaterThanOrEqualTo(1.5f));
                Assert.That(shoulder.bounds.size.y, Is.GreaterThanOrEqualTo(1.5f));
                Assert.That(shoulder.bounds.Intersects(leftRail.bounds)
                    || shoulder.bounds.Intersects(rightRail.bounds), Is.True,
                    $"{shoulder.name} does not visually meet either collision rail.");

                if (checkedSprites.Add(shoulder.sprite))
                {
                    Assert.That(CalculateSourceOpaqueCoverage(shoulder.sprite),
                        Is.GreaterThanOrEqualTo(0.12f),
                        $"{shoulder.name}'s source art has too little opaque rock coverage.");
                }

                Vector2 offset = (Vector2)shoulder.transform.position - center;
                float sideDistance = Vector2.Dot(offset, side);
                float alongDistance = Vector2.Dot(offset, direction);
                Assert.That(Mathf.Abs(sideDistance), Is.GreaterThanOrEqualTo(1.25f),
                    $"{shoulder.name} intrudes into Stair C's walkable centre lane.");

                if (sideDistance > 0f)
                {
                    leftCount++;
                    leftHasLower |= alongDistance < -1f;
                    leftHasUpper |= alongDistance > 1f;
                }
                else
                {
                    rightCount++;
                    rightHasLower |= alongDistance < -1f;
                    rightHasUpper |= alongDistance > 1f;
                }
            }

            Assert.That(leftCount, Is.EqualTo(2));
            Assert.That(rightCount, Is.EqualTo(2));
            Assert.That(leftHasLower && leftHasUpper, Is.True,
                "Stair C's left cliff side must cover both the lower and upper rail ends.");
            Assert.That(rightHasLower && rightHasUpper, Is.True,
                "Stair C's right cliff side must cover both the lower and upper rail ends.");
        }

        [Test]
        public void CandidateScene_EveryStairHasFourVisualOnlyGapPatchShoulders()
        {
            Sprite approvedGapPatch = AssetDatabase.LoadAssetAtPath<Sprite>(CliffGapPatchAsset);
            Sprite approvedCliffRail = AssetDatabase.LoadAssetAtPath<Sprite>(CliffTopFillAsset);
            Assert.That(approvedGapPatch, Is.Not.Null,
                "The approved stair gap-patch sprite is missing.");
            Assert.That(approvedCliffRail, Is.Not.Null,
                "The approved transparent stair-edge sprite is missing.");

            foreach ((string _, string colliderPrefix, Vector2 _) in StairRoutes)
            {
                SpriteRenderer[] shoulders = GetCandidateComponents<SpriteRenderer>()
                    .Where(renderer =>
                        renderer.name.StartsWith($"{colliderPrefix}_CliffShoulder_"))
                    .ToArray();
                Assert.That(shoulders, Has.Length.EqualTo(4),
                    $"{colliderPrefix} needs four cliff shoulders around its two rail ends.");

                foreach (SpriteRenderer shoulder in shoulders)
                {
                    Assert.That(shoulder.sprite, Is.SameAs(approvedGapPatch),
                        $"{shoulder.name} must use the approved CliffGap patch art.");
                    Assert.That(shoulder.enabled, Is.True);
                    Assert.That(shoulder.color.a, Is.GreaterThanOrEqualTo(0.99f));
                    Assert.That(shoulder.GetComponentsInChildren<Collider2D>(true), Is.Empty,
                        $"{shoulder.name} is visual-only; the authored stair rails own collision.");
                    Assert.That(shoulder.GetComponentsInChildren<Rigidbody2D>(true), Is.Empty,
                        $"{shoulder.name} must not add a Rigidbody2D to a static visual patch.");
                }

                SpriteRenderer[] rails = GetCandidateComponents<SpriteRenderer>()
                    .Where(renderer =>
                        renderer.name.StartsWith($"{colliderPrefix}_CliffRail_"))
                    .ToArray();
                Assert.That(rails, Has.Length.EqualTo(2),
                    $"{colliderPrefix} needs two transparent cliff-edge visual rails.");
                Assert.That(rails.All(renderer => renderer.sprite == approvedCliffRail), Is.True,
                    $"{colliderPrefix}'s visual rails must use the approved CliffTop strip.");
                Assert.That(rails.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Collider2D>(true)), Is.Empty,
                    $"{colliderPrefix}'s visual rails must not duplicate stair collision.");
                Assert.That(rails.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Rigidbody2D>(true)), Is.Empty,
                    $"{colliderPrefix}'s visual rails must not add Rigidbody2D components.");
            }
        }

        [Test]
        public void CandidateScene_StairCVisibleOpeningMatchesAuthoritativeColliderFaces()
        {
            SpriteRenderer leftCover = FindSingleCandidateTransform(
                    "ForegroundWall_SanctumRise_01_LeftFragment")
                .GetComponent<SpriteRenderer>();
            SpriteRenderer rightCover = FindSingleCandidateTransform(
                    "ForegroundWall_SanctumRise_02_RightFragment")
                .GetComponent<SpriteRenderer>();
            BoxCollider2D leftBoundary = FindSingleCandidateTransform(
                    "Collision_DeepVault_Top_00")
                .GetComponent<BoxCollider2D>();
            BoxCollider2D rightBoundary = FindSingleCandidateTransform(
                    "Collision_DeepVault_Top_01")
                .GetComponent<BoxCollider2D>();

            Assert.That(leftCover, Is.Not.Null);
            Assert.That(rightCover, Is.Not.Null);
            Assert.That(leftBoundary, Is.Not.Null);
            Assert.That(rightBoundary, Is.Not.Null);

            Assert.That(leftCover.bounds.max.x,
                Is.EqualTo(leftBoundary.bounds.max.x).Within(0.03f),
                "Stair C left rock edge must end exactly where the blocking boundary ends.");
            Assert.That(rightCover.bounds.min.x,
                Is.EqualTo(rightBoundary.bounds.min.x).Within(0.03f),
                "Stair C right rock edge must start exactly where the blocking boundary starts.");
            Assert.That(rightCover.bounds.min.x - leftCover.bounds.max.x,
                Is.EqualTo(rightBoundary.bounds.min.x - leftBoundary.bounds.max.x).Within(0.03f),
                "Stair C must not expose a floor-looking strip outside its physical opening.");
        }

        [Test]
        public void CandidateScene_SideOpeningVisualEndsMatchBoundaryColliderFaces()
        {
            foreach ((string section, string side, float openingStartT, float openingEndT)
                in ExpectedSideOpenings)
            {
                string floorName = section == "Entrance"
                    ? "Floor_ContinuousUnderlay"
                    : $"Floor_{section}_Underlay";
                SpriteRenderer floor = GetWalkableFloorUnderlays().SingleOrDefault(renderer =>
                    renderer.name == floorName);
                Assert.That(floor, Is.Not.Null,
                    $"{section} has no clipped floor underlay for side-opening validation.");
                Assert.That(TryGetFloorClip(floor, out Vector2 yLimits,
                    out Vector2 xTop, out Vector2 xBottom, out _), Is.True);

                float bottomY = Mathf.Min(yLimits.x, yLimits.y);
                float topY = Mathf.Max(yLimits.x, yLimits.y);
                bool isLeft = side == "Left";
                Vector2 sideStart = new Vector2(isLeft ? xBottom.x : xBottom.y, bottomY);
                Vector2 sideEnd = new Vector2(isLeft ? xTop.x : xTop.y, topY);
                Vector2 axis = (sideEnd - sideStart).normalized;
                float length = Vector2.Distance(sideStart, sideEnd);
                float openingStart = length * openingStartT;
                float openingEnd = length * openingEndT;

                SpriteRenderer[] visuals = GetCandidateComponents<SpriteRenderer>()
                    .Where(renderer => renderer.name.StartsWith(
                        $"CliffSideBacking_{section}_{side}_"))
                    .ToArray();
                BoxCollider2D[] boundaries = GetCandidateComponents<BoxCollider2D>()
                    .Where(collider => collider.name.StartsWith(
                        $"Collision_{section}_{side}_"))
                    .ToArray();
                Assert.That(visuals, Is.Not.Empty,
                    $"{section} {side} opening has no visible side-wall pieces.");
                Assert.That(boundaries, Is.Not.Empty,
                    $"{section} {side} opening has no authoritative boundary colliders.");

                if (openingStartT > 0f)
                {
                    float visualFace = GetLowerVisualFace(visuals, sideStart, axis, openingStart);
                    float colliderFace = GetLowerColliderFace(
                        boundaries, sideStart, axis, openingStart);
                    Assert.That(Mathf.Abs(visualFace - colliderFace),
                        Is.LessThanOrEqualTo(SideOpeningFaceTolerance),
                        $"{section} {side} opening lower edge differs by "
                        + $"{Mathf.Abs(visualFace - colliderFace):F2}u between art and collision.");
                }

                if (openingEndT < 1f)
                {
                    float visualFace = GetUpperVisualFace(visuals, sideStart, axis, openingEnd);
                    float colliderFace = GetUpperColliderFace(
                        boundaries, sideStart, axis, openingEnd);
                    Assert.That(Mathf.Abs(visualFace - colliderFace),
                        Is.LessThanOrEqualTo(SideOpeningFaceTolerance),
                        $"{section} {side} opening upper edge differs by "
                        + $"{Mathf.Abs(visualFace - colliderFace):F2}u between art and collision.");
                }
            }
        }

        [Test]
        public void CandidateScene_HasStableThreeWaypointProgression()
        {
            WaypointInteractable[] waypoints = GetCandidateComponents<WaypointInteractable>();
            Assert.That(waypoints, Has.Length.EqualTo(ExpectedWaypoints.Length),
                "The candidate must contain entrance, depths, and far-depths waypoints only.");

            foreach ((string expectedId, int expectedOrder) in ExpectedWaypoints)
            {
                WaypointInteractable node = waypoints.SingleOrDefault(item =>
                    item.Waypoint != null && item.Waypoint.WaypointId == expectedId);

                Assert.That(node, Is.Not.Null, $"Waypoint '{expectedId}' is missing or unwired.");
                Assert.That(node.Waypoint.SortOrder, Is.EqualTo(expectedOrder),
                    $"Waypoint '{expectedId}' no longer has its stable progression order.");
                Assert.That(node.gameObject.scene.path, Is.EqualTo(CandidateScenePath));
            }
        }

        [Test]
        public void CandidateScene_WaypointRouteRepresentsMateriallyExpandedTravel()
        {
            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            WaypointInteractable[] ordered = GetCandidateComponents<WaypointInteractable>()
                .OrderBy(node => node.Waypoint != null ? node.Waypoint.SortOrder : int.MaxValue)
                .ToArray();

            Assert.That(ordered, Has.Length.EqualTo(ExpectedWaypoints.Length));

            float routeLength = 0f;
            for (int i = 0; i < ordered.Length; i++)
            {
                Vector2 nodePosition = ordered[i].transform.position;
                Assert.That(IsInsideAnyWalkableFloor(nodePosition, 0.25f, floors), Is.True,
                    $"Waypoint '{ordered[i].name}' is outside the authored walkable floor.");
                Assert.That(IsInsideAnyWalkableFloor(ordered[i].ArrivalPosition, 0.15f, floors), Is.True,
                    $"Waypoint '{ordered[i].name}' arrival point is outside the walkable floor.");

                if (i > 0)
                {
                    routeLength += Vector2.Distance(
                        ordered[i - 1].transform.position, ordered[i].transform.position);
                }
            }

            Assert.That(routeLength, Is.GreaterThanOrEqualTo(MinimumExpandedWaypointRouteLength),
                "The three progression anchors still describe the former compact candidate. "
                + "Their cumulative travel must be at least 130 world units after expansion.");
        }

        [Test]
        public void CandidateScene_PlayerFootprintCanReachAllWaypointsAndBossApproach()
        {
            PlayerController[] players = GetCandidateComponents<PlayerController>();
            Assert.That(players, Has.Length.EqualTo(1),
                "The candidate scene needs exactly one PlayerController route origin.");
            PlayerController player = players[0];

            WaypointInteractable[] orderedWaypoints = GetCandidateComponents<WaypointInteractable>()
                .OrderBy(node => node.Waypoint != null ? node.Waypoint.SortOrder : int.MaxValue)
                .ToArray();
            Assert.That(orderedWaypoints, Has.Length.EqualTo(ExpectedWaypoints.Length));

            Transform bossApproach = FindSingleCandidateTransform("Floor_BossApproach_ArenaAccent");
            var routeAnchors = new List<(string Name, Vector2 Point)>
            {
                ("Player start", player.transform.position),
            };
            routeAnchors.AddRange(orderedWaypoints.Select(waypoint =>
                ($"Waypoint '{waypoint.Waypoint.WaypointId}'", (Vector2)waypoint.transform.position)));
            routeAnchors.Add(("Boss approach", bossApproach.position));

            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            Assert.That(floors, Is.Not.Empty);
            int obstacleMask = LayerMask.GetMask("Obstacle");
            Assert.That(obstacleMask, Is.Not.Zero,
                "The Obstacle layer is required by route-footprint validation.");
            Physics2D.SyncTransforms();

            Rect envelope = GetFloorClipEnvelope(floors);
            var grid = new TraversalGrid(envelope, TraversalGridStep);
            foreach ((string anchorName, Vector2 anchorPoint) in routeAnchors)
            {
                Collider2D blocker = FindCandidateFootprintBlocker(
                    anchorPoint, PlayerTraversalFootprint, obstacleMask);
                Assert.That(IsInsideAnyWalkableFloor(anchorPoint,
                    PlayerTraversalFootprint.x * 0.5f, floors), Is.True,
                    $"{anchorName} does not fit inside visible walkable floor at {anchorPoint}.");
                Assert.That(blocker, Is.Null,
                    $"{anchorName} overlaps '{blocker?.name}' with the approved "
                    + $"{PlayerTraversalFootprint.x:F2}x{PlayerTraversalFootprint.y:F2} player footprint.");
            }

            for (int i = 1; i < routeAnchors.Count; i++)
            {
                (string fromName, Vector2 fromPoint) = routeAnchors[i - 1];
                (string toName, Vector2 toPoint) = routeAnchors[i];
                bool connected = HasFootprintPath(fromPoint, toPoint, grid, floors, obstacleMask,
                    out int exploredCells);
                Assert.That(connected, Is.True,
                    $"No collision-free player-footprint route connects {fromName} to {toName}. "
                    + $"The 2D sampler explored {exploredCells} cells at {TraversalGridStep:F2}u resolution.");
            }
        }

        [Test]
        public void CandidateScene_HasFinalBossAndSafeNextRegionPortalBehindIt()
        {
            BossController[] bosses = GetCandidateComponents<BossController>();
            Assert.That(bosses, Has.Length.EqualTo(1),
                "The approved final route must contain exactly one Veilwarden boss.");
            Assert.That(bosses[0].BossId, Is.EqualTo("veilwarden"));
            Assert.That(bosses[0].transform.parent, Is.Not.Null);
            Assert.That(bosses[0].transform.parent.name, Is.EqualTo("BossSpawnAnchor"));

            BossClearPortal[] unlockPortals = GetCandidateComponents<BossClearPortal>();
            Assert.That(unlockPortals, Has.Length.EqualTo(1));
            BossClearPortal unlock = unlockPortals[0];
            Assert.That(unlock.RequiredBossId, Is.EqualTo("veilwarden"));
            Assert.That(unlock.transform.position.x,
                Is.GreaterThan(bosses[0].transform.position.x),
                "The next-region portal must remain behind the boss along the route.");

            ScenePortal nextScenePortal = unlock.GetComponent<ScenePortal>();
            BoxCollider2D nextTrigger = unlock.GetComponent<BoxCollider2D>();
            Transform visual = unlock.transform.Find("PortalVisual");
            Assert.That(nextScenePortal, Is.Not.Null);
            Assert.That(nextScenePortal.TargetSceneName, Is.Empty,
                "The placeholder cannot load a destination until the next region exists.");
            Assert.That(nextScenePortal.enabled, Is.False);
            Assert.That(nextTrigger, Is.Not.Null);
            Assert.That(nextTrigger.enabled, Is.False);
            Assert.That(visual, Is.Not.Null);
            Assert.That(visual.gameObject.activeSelf, Is.False,
                "The next-region portal visual is revealed only after the boss clear.");

            Transform townPortalTransform = FindSingleCandidateTransform("Portal_To_Town");
            ScenePortal townPortal = townPortalTransform.GetComponent<ScenePortal>();
            Assert.That(townPortal, Is.Not.Null);
            Assert.That(townPortal.TargetSceneName, Is.EqualTo("01_Town"));
        }

        [Test]
        public void CandidateScene_DeepWaypointsKeepNinePointFiveUnitsFromEverySpawnArea()
        {
            var guardedWaypoints = new[]
            {
                "dungeon01_depths",
                "dungeon01_far_depths",
            };
            WaypointInteractable[] waypoints = GetCandidateComponents<WaypointInteractable>();
            Collider2D[] spawnAreas = GetAuthoredSpawnAreas();
            Assert.That(spawnAreas.Length, Is.GreaterThanOrEqualTo(MinimumEncounterZoneCount));
            Physics2D.SyncTransforms();

            foreach (string waypointId in guardedWaypoints)
            {
                WaypointInteractable waypoint = waypoints.SingleOrDefault(item =>
                    item.Waypoint != null && item.Waypoint.WaypointId == waypointId);
                Assert.That(waypoint, Is.Not.Null, $"Waypoint '{waypointId}' is missing.");
                AssertSpawnAreaSeparation(waypointId, "node", waypoint.transform.position,
                    spawnAreas);
                AssertSpawnAreaSeparation(waypointId, "ArrivalPoint", waypoint.ArrivalPosition,
                    spawnAreas);
            }
        }

        [Test]
        public void CandidateScene_FourfoldRoomsPreserveScaleAndGatewaysDivideTraversableBossRoute()
        {
            Transform expansion = FindSingleCandidateTransform("Expansion_Fourfold_24Rooms");
            Assert.That(expansion.Cast<Transform>().Count(t => t.name.StartsWith("Section_")), Is.EqualTo(24));
            Assert.That(expansion.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(GetCandidateComponents<EnemySpawner>(), Has.Length.EqualTo(56));
            Transform route = FindSingleCandidateTransform("Progression_MeasuredRoute");
            Vector2[] points = route.Cast<Transform>().Select(t => (Vector2)t.position).ToArray();
            Assert.That(points.Length, Is.GreaterThan(10));
            float length = 0f;
            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            int mask = LayerMask.GetMask("Obstacle");
            Physics2D.SyncTransforms();
            foreach (Transform room in expansion.Cast<Transform>().Where(t => t.name.StartsWith("Section_")))
                Assert.That(room.lossyScale, Is.EqualTo(Vector3.one), room.name);
            for (int i = 1; i < points.Length; i++)
            {
                float segment = Vector2.Distance(points[i - 1], points[i]);
                length += segment;
                int samples = Mathf.CeilToInt(segment / 0.2f);
                for (int sample = 0; sample <= samples; sample++)
                {
                    Vector2 point = Vector2.Lerp(points[i - 1], points[i], (float)sample / samples);
                    Assert.That(IsInsideAnyWalkableFloor(point, 0.15f, floors), Is.True, $"Route floor at {point}");
                    Assert.That(FindCandidateFootprintBlocker(point, PlayerTraversalFootprint, mask), Is.Null,
                        $"Route collision at {point}");
                }
            }
            Assert.That(length, Is.InRange(800f, 1050f), "The previous dungeon route measured 219.53u.");
            BossController boss = GetCandidateComponents<BossController>().Single();
            Assert.That(Vector2.Distance(points[points.Length - 1], boss.transform.position), Is.LessThan(0.01f));
            Assert.That(boss.transform.lossyScale, Is.EqualTo(new Vector3(2.2f, 2.2f, 1f)));
            var bossSettings = new SerializedObject(boss);
            Assert.That(bossSettings.FindProperty("restrictToArena").boolValue, Is.True);
            Rect arena = bossSettings.FindProperty("arenaBounds").rectValue;
            Assert.That(arena.Contains(boss.transform.position), Is.True);
            Assert.That(boss.transform.position.x, Is.GreaterThan(arena.xMax - 0.6f));
            WaypointInteractable[] nodes = GetCandidateComponents<WaypointInteractable>()
                .OrderBy(n => n.Waypoint.SortOrder).ToArray();
            for (int n = 1; n <= 2; n++)
            {
                float travelled = 0f, closest = float.PositiveInfinity, at = 0f;
                Vector2 node = nodes[n].transform.position;
                for (int i = 1; i < points.Length; i++)
                {
                    Vector2 delta = points[i] - points[i - 1];
                    float t = Mathf.Clamp01(Vector2.Dot(node - points[i - 1], delta) / delta.sqrMagnitude);
                    float error = Vector2.Distance(node, points[i - 1] + delta * t);
                    if (error < closest) { closest = error; at = travelled + delta.magnitude * t; }
                    travelled += delta.magnitude;
                }
                Assert.That(closest, Is.LessThan(0.05f));
                Assert.That(Mathf.Abs(at - length * n / 3f), Is.LessThanOrEqualTo(3.1f));
            }
        }

        [Test]
        public void CandidateScene_ExteriorRockFinishesEveryExpandedSectionAndCoversFloorEnvelope()
        {
            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            Assert.That(floors, Is.Not.Empty, "No clipped walkable floor underlays were found.");

            Transform exteriorRoot = FindSingleCandidateTransform("Exterior_ExpandedSolidRock");
            Transform underlayTransform = exteriorRoot.Find("ExteriorRock_ExpandedUnderlay");
            Assert.That(underlayTransform, Is.Not.Null,
                "The expanded dungeon needs a continuous rock underlay behind non-walkable voids.");

            SpriteRenderer rockUnderlay = underlayTransform.GetComponent<SpriteRenderer>();
            Assert.That(rockUnderlay, Is.Not.Null);
            Assert.That(rockUnderlay.sprite, Is.Not.Null,
                "The exterior underlay has no bedrock art assigned.");
            Assert.That(rockUnderlay.color.a, Is.GreaterThan(0.99f),
                "The exterior rock finish must be opaque behind the walkable route.");
            Assert.That(rockUnderlay.drawMode, Is.EqualTo(SpriteDrawMode.Tiled),
                "The exterior seam guard must tile across the expanded dungeon envelope.");
            Assert.That(AssetDatabase.GetAssetPath(rockUnderlay.sprite),
                Is.EqualTo(RockMassBackfillAsset),
                "The expanded exterior must use the approved opaque RockMass backfill.");
            Assert.That(rockUnderlay.color.r, Is.GreaterThanOrEqualTo(0.90f));
            Assert.That(rockUnderlay.color.g, Is.GreaterThanOrEqualTo(0.90f));
            Assert.That(rockUnderlay.color.b, Is.GreaterThanOrEqualTo(0.90f),
                "The delivered RockMass is already dark and must not be tinted back to black.");
            Assert.That(underlayTransform.GetComponentsInChildren<Collider2D>(true), Is.Empty,
                "The global rock underlay is visual-only; section boundaries own collision.");
            Assert.That(underlayTransform.GetComponentsInChildren<Rigidbody2D>(true), Is.Empty,
                "The global rock underlay must not add a Rigidbody2D.");
            Assert.That(CalculateSourceOpaqueCoverage(rockUnderlay.sprite),
                Is.GreaterThanOrEqualTo(0.70f),
                "The exterior seam guard source contains too much transparency and can expose "
                + "large black voids behind authored wall gaps.");

            Rect floorEnvelope = GetFloorClipEnvelope(floors);
            Bounds rockBounds = rockUnderlay.bounds;
            const float exteriorMargin = 2f;
            Assert.That(rockBounds.min.x, Is.LessThanOrEqualTo(floorEnvelope.xMin - exteriorMargin));
            Assert.That(rockBounds.max.x, Is.GreaterThanOrEqualTo(floorEnvelope.xMax + exteriorMargin));
            Assert.That(rockBounds.min.y, Is.LessThanOrEqualTo(floorEnvelope.yMin - exteriorMargin));
            Assert.That(rockBounds.max.y, Is.GreaterThanOrEqualTo(floorEnvelope.yMax + exteriorMargin));

            Transform[] expandedSections = GetCandidateTransforms()
                .Where(item => item.name.StartsWith("Section_"))
                .ToArray();
            Assert.That(expandedSections, Is.Not.Empty,
                "The expansion must contain authored section roots rather than one enlarged plate.");

            foreach (Transform section in expandedSections)
            {
                string suffix = section.name.Substring("Section_".Length);
                Transform exteriorMass = section.Find($"ExteriorMass_{suffix}");
                Assert.That(exteriorMass, Is.Not.Null,
                    $"{section.name} has no exterior rock wall finish.");

                SpriteRenderer[] renderers = exteriorMass.GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(renderers.Length, Is.GreaterThanOrEqualTo(2),
                    $"{section.name}'s exterior finish is too sparse to close visible voids.");
                Assert.That(renderers.All(renderer => renderer.sprite != null), Is.True,
                    $"{section.name}'s exterior finish contains an unwired SpriteRenderer.");
                Assert.That(renderers.All(renderer => renderer.enabled
                    && renderer.color.a >= 0.99f), Is.True,
                    $"{section.name}'s exterior finish contains hidden or translucent rock art.");

                SpriteRenderer floor = floors.SingleOrDefault(renderer =>
                    renderer.name == $"Floor_{suffix}_Underlay");
                Assert.That(floor, Is.Not.Null,
                    $"{section.name} has no matching clipped floor envelope.");
                Assert.That(TryGetFloorClip(floor, out Vector2 yLimits,
                    out Vector2 xTop, out _, out _), Is.True);

                float top = Mathf.Max(yLimits.x, yLimits.y);
                float largestGap = CalculateLargestHorizontalBoundsGap(renderers,
                    xTop.x - 1f, xTop.y + 1f, top + 1.15f, 181);
                Assert.That(largestGap, Is.LessThanOrEqualTo(15f),
                    $"{section.name}'s exterior rock row leaves a {largestGap:F2}u visual gap. "
                    + "Only authored stair/passages may interrupt the wall mass; larger gaps "
                    + "can reveal an unfinished black exterior.");
            }
        }

        [Test]
        public void CandidateScene_AllThirtyTwoSectionsUseApprovedOpaqueCliffBackings()
        {
            Sprite approvedFace = AssetDatabase.LoadAssetAtPath<Sprite>(CliffFaceFillAsset);
            Sprite approvedSide = AssetDatabase.LoadAssetAtPath<Sprite>(CliffLipTransitionAsset);
            Assert.That(approvedFace, Is.Not.Null);
            Assert.That(approvedSide, Is.Not.Null);

            Transform[] allBackings = GetCandidateTransforms()
                .Where(item => item.name.StartsWith("OpaqueCliffBacking_"))
                .ToArray();
            Assert.That(allBackings, Has.Length.EqualTo(32),
                "All original and copied rooms need an opaque cliff backing.");

            foreach (string sectionName in ExpectedCliffBackingSections)
            {
                Transform backing = FindSingleCandidateTransform(
                    $"OpaqueCliffBacking_{sectionName}");
                SpriteRenderer[] renderers = backing.GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(renderers, Is.Not.Empty,
                    $"{backing.name} contains no rendered cliff art.");
                Assert.That(backing.GetComponentsInChildren<Collider2D>(true), Is.Empty,
                    $"{backing.name} is visual-only; authored wall boundaries own collision.");
                Assert.That(backing.GetComponentsInChildren<Rigidbody2D>(true), Is.Empty,
                    $"{backing.name} must not add static Rigidbody2D components.");

                SpriteRenderer[] faces = renderers.Where(renderer =>
                    renderer.name.StartsWith($"CliffFaceBacking_{sectionName}_")).ToArray();
                SpriteRenderer[] leftSides = renderers.Where(renderer =>
                    renderer.name.StartsWith($"CliffSideBacking_{sectionName}_Left_")).ToArray();
                SpriteRenderer[] rightSides = renderers.Where(renderer =>
                    renderer.name.StartsWith($"CliffSideBacking_{sectionName}_Right_")).ToArray();

                Assert.That(faces, Is.Not.Empty,
                    $"{sectionName} needs an opaque rear cliff face behind its authored wall.");
                Assert.That(leftSides, Is.Not.Empty,
                    $"{sectionName}'s left non-walkable boundary has no opaque side backing.");
                Assert.That(rightSides, Is.Not.Empty,
                    $"{sectionName}'s right non-walkable boundary has no opaque side backing.");

                Assert.That(faces.All(renderer => renderer.sprite == approvedFace), Is.True,
                    $"{sectionName}'s rear backing must use CliffFace fill art.");
                Assert.That(leftSides.Concat(rightSides)
                    .All(renderer => renderer.sprite == approvedSide), Is.True,
                    $"{sectionName}'s side backing must use the opaque CliffLip upper mass.");
                Assert.That(faces.Concat(leftSides).Concat(rightSides)
                    .All(renderer => renderer.enabled && renderer.color.a >= 0.99f), Is.True,
                    $"{sectionName}'s cliff backing contains hidden or faded renderers.");
            }
        }

        [Test]
        public void CandidateScene_EveryRearWallUsesVisualOnlyIrregularFloorTransition()
        {
            Sprite approvedTransition = AssetDatabase.LoadAssetAtPath<Sprite>(CliffTopFillAsset);
            Sprite approvedOpeningPatch = AssetDatabase.LoadAssetAtPath<Sprite>(CliffGapPatchAsset);
            Assert.That(approvedTransition, Is.Not.Null);
            Assert.That(approvedOpeningPatch, Is.Not.Null);

            SpriteRenderer[] renderers = GetCandidateComponents<SpriteRenderer>();
            foreach (string sectionName in ExpectedCliffBackingSections)
            {
                SpriteRenderer[] transitions = renderers.Where(renderer =>
                    renderer.name.StartsWith($"CliffFloorTransition_{sectionName}_")
                    && !renderer.name.Contains("Opening")).ToArray();
                Assert.That(transitions, Is.Not.Empty,
                    $"{sectionName}'s rear wall still meets the floor as an unbroken straight cut.");
                Assert.That(transitions.All(renderer =>
                    renderer.sprite == approvedTransition), Is.True,
                    $"{sectionName}'s floor transition must use the approved transparent cliff lip.");
                Assert.That(transitions.All(renderer => renderer.enabled
                    && renderer.color.a >= 0.99f), Is.True,
                    $"{sectionName}'s floor transition contains hidden or faded pieces.");
                Assert.That(transitions.All(renderer => renderer.sortingOrder >= -59
                    && renderer.sortingOrder <= -31), Is.True,
                    $"{sectionName}'s floor transition must render in front of the opaque backing " +
                    "but behind the authored rear wall.");
                Assert.That(transitions.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Collider2D>(true)), Is.Empty,
                    $"{sectionName}'s floor transition is visual-only and must not change collision.");
                Assert.That(transitions.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Rigidbody2D>(true)), Is.Empty,
                    $"{sectionName}'s floor transition must not add a physics body.");

                SpriteRenderer[] openingPatches = renderers.Where(renderer =>
                    renderer.name.StartsWith($"CliffFloorTransition_{sectionName}_Opening"))
                    .ToArray();
                Assert.That(openingPatches.All(renderer =>
                    renderer.sprite == approvedOpeningPatch), Is.True,
                    $"{sectionName}'s opening ends must use the approved gap-patch art.");
                Assert.That(openingPatches.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Collider2D>(true)), Is.Empty,
                    $"{sectionName}'s opening patches must not block a passage.");
                Assert.That(openingPatches.SelectMany(renderer =>
                    renderer.GetComponentsInChildren<Rigidbody2D>(true)), Is.Empty,
                    $"{sectionName}'s opening patches must not add a physics body.");
            }
        }

        [Test]
        public void CandidateScene_AllSpawnerAreasStayInsideWalkableFloorAndRejectWalls()
        {
            EnemySpawner[] spawners = GetCandidateComponents<EnemySpawner>();
            Assert.That(spawners.Length, Is.GreaterThanOrEqualTo(MinimumEncounterZoneCount),
                "The expanded candidate must contain at least fourteen authored encounter zones.");
            Assert.That(spawners.Select(item => item.name).Distinct().Count(), Is.EqualTo(spawners.Length),
                "Encounter spawner names are ledger keys and must remain scene-unique.");
            Assert.That(spawners.Any(item => item.name == "EnemySpawner_R1"), Is.True,
                "The retained entrance encounter ledger key is missing.");

            SpriteRenderer[] floors = GetWalkableFloorUnderlays();
            int obstacleMask = LayerMask.GetMask("Obstacle");
            Assert.That(obstacleMask, Is.Not.Zero, "The Obstacle layer is required by spawn validation.");
            Physics2D.SyncTransforms();

            int totalInitialCount = 0;
            var firstClearIds = new HashSet<string>();
            foreach (EnemySpawner spawner in spawners)
            {
                var serialized = new SerializedObject(spawner);
                SerializedProperty countProperty = serialized.FindProperty("initialCount");
                SerializedProperty activationProperty = serialized.FindProperty("activationDistance");
                SerializedProperty firstClearIdProperty = serialized.FindProperty("firstClearRoomId");
                SerializedProperty firstClearXpProperty = serialized.FindProperty("firstClearXp");
                SerializedProperty areaProperty = serialized.FindProperty("spawnArea");
                SerializedProperty clearanceProperty = serialized.FindProperty("obstacleClearance");
                SerializedProperty blockersProperty = serialized.FindProperty("spawnBlockerLayers");

                Assert.That(countProperty, Is.Not.Null,
                    $"{spawner.name} no longer exposes the expected initialCount contract.");
                Assert.That(areaProperty, Is.Not.Null,
                    $"{spawner.name} no longer exposes the expected spawnArea contract.");
                Assert.That(activationProperty, Is.Not.Null);
                Assert.That(firstClearIdProperty, Is.Not.Null);
                Assert.That(firstClearXpProperty, Is.Not.Null);
                Assert.That(clearanceProperty, Is.Not.Null);
                Assert.That(blockersProperty, Is.Not.Null);

                Assert.That(activationProperty.floatValue, Is.GreaterThanOrEqualTo(10f),
                    $"{spawner.name} would instantiate too early for the expanded dungeon.");
                Assert.That(firstClearIdProperty.stringValue, Is.Not.Empty,
                    $"{spawner.name} is missing its stable first-clear ledger id.");
                Assert.That(firstClearIds.Add(firstClearIdProperty.stringValue), Is.True,
                    $"Duplicate first-clear id: {firstClearIdProperty.stringValue}");
                Assert.That(firstClearXpProperty.intValue, Is.GreaterThan(0));

                totalInitialCount += countProperty.intValue;
                Collider2D area = areaProperty.objectReferenceValue as Collider2D;
                Assert.That(area, Is.Not.Null,
                    $"{spawner.name} must reference an authored spawn-area Collider2D.");
                Assert.That(area.gameObject.scene.path, Is.EqualTo(CandidateScenePath),
                    $"{spawner.name}'s spawn area must belong to the candidate scene.");
                Assert.That(area.transform.IsChildOf(spawner.transform), Is.True,
                    $"{spawner.name}'s spawn area must remain scoped beneath that spawner.");
                Assert.That(area.isTrigger, Is.True,
                    $"{spawner.name}'s spawn area is a placement boundary, not a movement blocker.");
                Assert.That(clearanceProperty.floatValue,
                    Is.GreaterThanOrEqualTo(MinimumSpawnerObstacleClearance),
                    $"{spawner.name} does not keep enough clearance from authored walls.");
                Assert.That(blockersProperty.intValue & obstacleMask, Is.Not.Zero,
                    $"{spawner.name} does not reject the Obstacle layer.");

                int testedInteriorPoints = 0;
                int freeInteriorPoints = 0;
                Bounds bounds = area.bounds;
                for (int x = 0; x < 7; x++)
                {
                    for (int y = 0; y < 7; y++)
                    {
                        Vector2 point = new Vector2(
                            Mathf.Lerp(bounds.min.x, bounds.max.x, (x + 0.5f) / 7f),
                            Mathf.Lerp(bounds.min.y, bounds.max.y, (y + 0.5f) / 7f));
                        if (!area.OverlapPoint(point))
                        {
                            continue;
                        }

                        testedInteriorPoints++;
                        // The authored area itself must stay on visible floor. Points near a
                        // wall may still be part of that rectangle; EnemySpawner rejects them
                        // at runtime with obstacleClearance, verified by the mask/free-sample
                        // checks below.
                        Assert.That(IsInsideAnyWalkableFloor(point, 0.02f, floors), Is.True,
                            $"{spawner.name}'s Spawn Area extends outside valid floor near {point}.");

                        if (FindCandidateBlocker(
                                point, clearanceProperty.floatValue, obstacleMask) == null)
                        {
                            freeInteriorPoints++;
                        }
                    }
                }

                Assert.That(testedInteriorPoints, Is.GreaterThanOrEqualTo(20),
                    $"{spawner.name}'s Spawn Area is too small or malformed for reliable sampling.");
                Assert.That(freeInteriorPoints, Is.GreaterThanOrEqualTo(6),
                    $"{spawner.name} has too little obstacle-free floor to place its population.");
            }

            Assert.That(totalInitialCount, Is.GreaterThanOrEqualTo(MinimumInitialPopulation),
                "The expanded dungeon must contain at least the approved 130-enemy population.");
        }

        [Test]
        public void CandidateScene_SolidFloorPropsOwnCollisionAndSpawnerSamplesAvoidTheirFootprints()
        {
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            int obstacleMask = LayerMask.GetMask("Obstacle");
            Assert.That(obstacleLayer, Is.GreaterThanOrEqualTo(0));
            Assert.That(obstacleMask, Is.Not.Zero);
            Physics2D.SyncTransforms();

            var solidColliders = new HashSet<Collider2D>();
            foreach (string propName in ExpectedSolidFloorProps)
            {
                Transform prop = FindSingleCandidateTransform(propName);
                SpriteRenderer renderer = prop.GetComponent<SpriteRenderer>();
                Collider2D[] colliders = prop.GetComponents<Collider2D>()
                    .Where(collider => collider.enabled)
                    .ToArray();

                Assert.That(renderer, Is.Not.Null,
                    $"Solid floor prop '{propName}' needs a SpriteRenderer.");
                Assert.That(renderer.enabled, Is.True,
                    $"Solid floor prop '{propName}' has a disabled SpriteRenderer.");
                Assert.That(renderer.sprite, Is.Not.Null,
                    $"Solid floor prop '{propName}' has no sprite assigned.");
                Assert.That(prop.gameObject.layer, Is.EqualTo(obstacleLayer),
                    $"Solid floor prop '{propName}' must use the Obstacle layer.");
                Assert.That(colliders, Is.Not.Empty,
                    $"Solid floor prop '{propName}' has no enabled Collider2D.");

                foreach (Collider2D collider in colliders)
                {
                    Assert.That(collider.isTrigger, Is.False,
                        $"{propName}'s collider is a trigger and cannot block traversal/spawning.");
                    Assert.That(collider.bounds.size.x, Is.GreaterThanOrEqualTo(0.25f),
                        $"{propName}'s collider is too narrow to represent its visible base.");
                    Assert.That(collider.bounds.size.y, Is.GreaterThanOrEqualTo(0.25f),
                        $"{propName}'s collider is too short to represent its visible base.");
                    Assert.That(ContainsWithMargin(renderer.bounds,
                        collider.bounds.center, 0.25f), Is.True,
                        $"{propName}'s collider centre lies outside its rendered footprint.");
                    Rigidbody2D body = collider.attachedRigidbody;
                    Assert.That(body == null || body.bodyType == RigidbodyType2D.Static, Is.True,
                        $"{propName}'s authored obstacle collider must be static.");
                    solidColliders.Add(collider);
                }
            }

            Assert.That(solidColliders.Count, Is.GreaterThanOrEqualTo(ExpectedSolidFloorProps.Length),
                "Every designated solid floor prop needs its own collider footprint.");

            foreach (EnemySpawner spawner in GetCandidateComponents<EnemySpawner>())
            {
                var serialized = new SerializedObject(spawner);
                Collider2D spawnArea = serialized.FindProperty("spawnArea")?.objectReferenceValue
                    as Collider2D;
                Assert.That(spawnArea, Is.Not.Null,
                    $"{spawner.name} has no spawn area for solid-prop separation validation.");

                Bounds bounds = spawnArea.bounds;
                for (int x = 0; x < 9; x++)
                {
                    for (int y = 0; y < 9; y++)
                    {
                        Vector2 point = new Vector2(
                            Mathf.Lerp(bounds.min.x, bounds.max.x, (x + 0.5f) / 9f),
                            Mathf.Lerp(bounds.min.y, bounds.max.y, (y + 0.5f) / 9f));
                        if (!spawnArea.OverlapPoint(point))
                        {
                            continue;
                        }

                        Collider2D overlappedProp = Physics2D.OverlapBoxAll(
                                point, PlayerTraversalFootprint, 0f, obstacleMask)
                            .FirstOrDefault(collider => collider != null
                                && collider.enabled
                                && solidColliders.Contains(collider));
                        Assert.That(overlappedProp, Is.Null,
                            $"{spawner.name}'s Spawn Area sample at {point} overlaps solid prop "
                            + $"'{overlappedProp?.name}' for the approved player-sized footprint.");
                    }
                }
            }
        }

        private List<Transform> GetCandidateTransforms()
        {
            var result = new List<Transform>();
            foreach (GameObject root in candidateScene.GetRootGameObjects())
            {
                result.AddRange(root.GetComponentsInChildren<Transform>(includeInactive: true));
            }
            return result;
        }

        private Transform FindSingleCandidateTransform(string objectName)
        {
            Transform[] matches = GetCandidateTransforms()
                .Where(item => item.name == objectName)
                .ToArray();
            Assert.That(matches, Has.Length.EqualTo(1),
                $"Expected exactly one candidate object named '{objectName}'.");
            return matches[0];
        }

        private Collider2D FindCandidateBlocker(Vector2 point, float radius, int layerMask)
        {
            return Physics2D.OverlapCircleAll(point, radius, layerMask)
                .FirstOrDefault(collider => collider != null
                    && collider.enabled
                    && collider.gameObject.scene == candidateScene);
        }

        private Collider2D FindCandidateFootprintBlocker(Vector2 point, Vector2 footprint,
            int layerMask)
        {
            return Physics2D.OverlapBoxAll(point, footprint, 0f, layerMask)
                .FirstOrDefault(collider => collider != null
                    && collider.enabled
                    && collider.gameObject.scene == candidateScene);
        }

        private bool HasFootprintPath(Vector2 start, Vector2 goal, TraversalGrid grid,
            SpriteRenderer[] floors, int obstacleMask, out int exploredCells)
        {
            exploredCells = 0;
            if (!TryFindNearestWalkableCell(start, grid, floors, obstacleMask,
                    out Vector2Int startCell)
                || !TryFindNearestWalkableCell(goal, grid, floors, obstacleMask,
                    out Vector2Int goalCell))
            {
                return false;
            }

            var visited = new bool[grid.CellCount];
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(startCell);
            visited[grid.GetIndex(startCell)] = true;

            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                exploredCells++;
                if (current == goalCell)
                {
                    return true;
                }

                foreach (Vector2Int offset in TraversalNeighbourOffsets)
                {
                    Vector2Int next = current + offset;
                    if (!grid.Contains(next))
                    {
                        continue;
                    }

                    int nextIndex = grid.GetIndex(next);
                    if (visited[nextIndex]
                        || !IsTraversalCellWalkable(next, grid, floors, obstacleMask))
                    {
                        continue;
                    }

                    // A diagonal move may not cut between the corners of two blockers. Both
                    // orthogonal footprint samples must also be valid for the swept path.
                    if (offset.x != 0 && offset.y != 0
                        && (!IsTraversalCellWalkable(
                                current + new Vector2Int(offset.x, 0), grid, floors, obstacleMask)
                            || !IsTraversalCellWalkable(
                                current + new Vector2Int(0, offset.y), grid, floors, obstacleMask)))
                    {
                        continue;
                    }

                    visited[nextIndex] = true;
                    queue.Enqueue(next);
                }
            }

            return false;
        }

        private bool TryFindNearestWalkableCell(Vector2 point, TraversalGrid grid,
            SpriteRenderer[] floors, int obstacleMask, out Vector2Int cell)
        {
            Vector2Int center = grid.WorldToCell(point);
            const int searchRadius = 3;
            float nearestSqrDistance = float.PositiveInfinity;
            cell = default;
            bool found = false;

            for (int x = -searchRadius; x <= searchRadius; x++)
            {
                for (int y = -searchRadius; y <= searchRadius; y++)
                {
                    Vector2Int candidate = center + new Vector2Int(x, y);
                    if (!grid.Contains(candidate)
                        || !IsTraversalCellWalkable(candidate, grid, floors, obstacleMask))
                    {
                        continue;
                    }

                    float sqrDistance = (grid.CellToWorld(candidate) - point).sqrMagnitude;
                    if (sqrDistance >= nearestSqrDistance)
                    {
                        continue;
                    }

                    nearestSqrDistance = sqrDistance;
                    cell = candidate;
                    found = true;
                }
            }

            return found && nearestSqrDistance <= TraversalGridStep * TraversalGridStep * 2.1f;
        }

        private bool IsTraversalCellWalkable(Vector2Int cell, TraversalGrid grid,
            SpriteRenderer[] floors, int obstacleMask)
        {
            if (!grid.Contains(cell))
            {
                return false;
            }

            int index = grid.GetIndex(cell);
            if (grid.CellStates[index] != 0)
            {
                return grid.CellStates[index] > 0;
            }

            Vector2 point = grid.CellToWorld(cell);
            bool walkable = IsInsideAnyWalkableFloor(point,
                    PlayerTraversalFootprint.x * 0.5f, floors)
                && FindCandidateFootprintBlocker(
                    point, PlayerTraversalFootprint, obstacleMask) == null;
            grid.CellStates[index] = walkable ? (sbyte)1 : (sbyte)-1;
            return walkable;
        }

        private static float GetLowerVisualFace(IEnumerable<SpriteRenderer> renderers,
            Vector2 origin, Vector2 axis, float openingStart)
        {
            SpriteRenderer[] lower = renderers.Where(renderer =>
                Vector2.Dot((Vector2)renderer.bounds.center - origin, axis) < openingStart)
                .ToArray();
            Assert.That(lower, Is.Not.Empty,
                "No visible side-wall piece reaches the lower edge of this opening.");
            return lower.Max(renderer => GetSpriteProjectionInterval(renderer, origin, axis).y);
        }

        private static float GetUpperVisualFace(IEnumerable<SpriteRenderer> renderers,
            Vector2 origin, Vector2 axis, float openingEnd)
        {
            SpriteRenderer[] upper = renderers.Where(renderer =>
                Vector2.Dot((Vector2)renderer.bounds.center - origin, axis) > openingEnd)
                .ToArray();
            Assert.That(upper, Is.Not.Empty,
                "No visible side-wall piece reaches the upper edge of this opening.");
            return upper.Min(renderer => GetSpriteProjectionInterval(renderer, origin, axis).x);
        }

        private static float GetLowerColliderFace(IEnumerable<BoxCollider2D> colliders,
            Vector2 origin, Vector2 axis, float openingStart)
        {
            BoxCollider2D[] lower = colliders.Where(collider =>
                Vector2.Dot((Vector2)collider.bounds.center - origin, axis) < openingStart)
                .ToArray();
            Assert.That(lower, Is.Not.Empty,
                "No boundary collider owns the lower edge of this side opening.");
            return lower.Max(collider => GetColliderProjectionInterval(collider, origin, axis).y);
        }

        private static float GetUpperColliderFace(IEnumerable<BoxCollider2D> colliders,
            Vector2 origin, Vector2 axis, float openingEnd)
        {
            BoxCollider2D[] upper = colliders.Where(collider =>
                Vector2.Dot((Vector2)collider.bounds.center - origin, axis) > openingEnd)
                .ToArray();
            Assert.That(upper, Is.Not.Empty,
                "No boundary collider owns the upper edge of this side opening.");
            return upper.Min(collider => GetColliderProjectionInterval(collider, origin, axis).x);
        }

        private static Vector2 GetSpriteProjectionInterval(SpriteRenderer renderer,
            Vector2 origin, Vector2 axis)
        {
            Bounds local = renderer.localBounds;
            return GetProjectionInterval(renderer.transform, local.center, local.extents,
                origin, axis);
        }

        private static Vector2 GetColliderProjectionInterval(BoxCollider2D collider,
            Vector2 origin, Vector2 axis)
        {
            return GetProjectionInterval(collider.transform, collider.offset,
                collider.size * 0.5f, origin, axis);
        }

        private static Vector2 GetProjectionInterval(Transform transform, Vector2 localCenter,
            Vector2 localExtents, Vector2 origin, Vector2 axis)
        {
            float min = float.PositiveInfinity;
            float max = float.NegativeInfinity;
            for (int x = -1; x <= 1; x += 2)
            {
                for (int y = -1; y <= 1; y += 2)
                {
                    Vector2 local = localCenter + new Vector2(
                        localExtents.x * x, localExtents.y * y);
                    Vector2 world = transform.TransformPoint(local);
                    float projection = Vector2.Dot(world - origin, axis);
                    min = Mathf.Min(min, projection);
                    max = Mathf.Max(max, projection);
                }
            }

            return new Vector2(min, max);
        }

        private static bool ContainsWithMargin(Bounds bounds, Vector3 point, float margin)
        {
            bounds.Expand(margin * 2f);
            return bounds.Contains(point);
        }

        private Collider2D[] GetAuthoredSpawnAreas()
        {
            var result = new List<Collider2D>();
            foreach (EnemySpawner spawner in GetCandidateComponents<EnemySpawner>())
            {
                var serialized = new SerializedObject(spawner);
                Collider2D area = serialized.FindProperty("spawnArea")?.objectReferenceValue
                    as Collider2D;
                if (area != null && area.gameObject.scene == candidateScene)
                {
                    result.Add(area);
                }
            }
            return result.ToArray();
        }

        private static void AssertSpawnAreaSeparation(string waypointId, string sampleName,
            Vector2 point, IEnumerable<Collider2D> spawnAreas)
        {
            float nearestDistance = float.PositiveInfinity;
            Collider2D nearestArea = null;
            foreach (Collider2D area in spawnAreas)
            {
                Vector2 closestPoint = area.ClosestPoint(point);
                float distance = Vector2.Distance(point, closestPoint);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestArea = area;
                }
            }

            Assert.That(float.IsInfinity(nearestDistance), Is.False,
                "No authored Spawn Area was available for waypoint separation validation.");
            string ownerName = nearestArea != null && nearestArea.transform.parent != null
                ? nearestArea.transform.parent.name
                : nearestArea?.name;
            Assert.That(nearestDistance,
                Is.GreaterThanOrEqualTo(MinimumWaypointSpawnAreaDistance),
                $"Waypoint '{waypointId}' {sampleName} is only {nearestDistance:F2}u from "
                + $"'{ownerName}' Spawn Area; at least 9.5u is required.");
        }

        private SpriteRenderer[] GetWalkableFloorUnderlays()
        {
            return GetCandidateComponents<SpriteRenderer>()
                .Where(renderer => renderer.name.Contains("Underlay")
                    && TryGetFloorClip(renderer, out _, out _, out _, out _))
                .ToArray();
        }

        private static bool IsInsideAnyWalkableFloor(Vector2 point, float inset,
            IEnumerable<SpriteRenderer> floors)
        {
            foreach (SpriteRenderer floor in floors)
            {
                if (!TryGetFloorClip(floor, out Vector2 yLimits,
                        out Vector2 xTop, out Vector2 xBottom, out Rect rendererBounds))
                {
                    continue;
                }

                float top = Mathf.Max(yLimits.x, yLimits.y);
                float bottom = Mathf.Min(yLimits.x, yLimits.y);
                if (point.y < bottom + inset || point.y > top - inset
                    || point.x < rendererBounds.xMin || point.x > rendererBounds.xMax
                    || point.y < rendererBounds.yMin || point.y > rendererBounds.yMax)
                {
                    continue;
                }

                // Builder materials store X extents at the authored top and bottom edges.
                float verticalT = Mathf.InverseLerp(yLimits.x, yLimits.y, point.y);
                float left = Mathf.Lerp(xTop.x, xBottom.x, verticalT) + inset;
                float right = Mathf.Lerp(xTop.y, xBottom.y, verticalT) - inset;
                if (point.x >= left && point.x <= right)
                {
                    return true;
                }
            }

            return false;
        }

        private static Rect GetFloorClipEnvelope(IEnumerable<SpriteRenderer> floors)
        {
            float minX = float.PositiveInfinity;
            float minY = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxY = float.NegativeInfinity;

            foreach (SpriteRenderer floor in floors)
            {
                if (!TryGetFloorClip(floor, out Vector2 yLimits,
                        out Vector2 xTop, out Vector2 xBottom, out _))
                {
                    continue;
                }

                minX = Mathf.Min(minX, xTop.x, xBottom.x);
                maxX = Mathf.Max(maxX, xTop.y, xBottom.y);
                minY = Mathf.Min(minY, yLimits.x, yLimits.y);
                maxY = Mathf.Max(maxY, yLimits.x, yLimits.y);
            }

            Assert.That(float.IsInfinity(minX), Is.False,
                "No valid floor clip envelope could be calculated.");
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        private static bool TryGetFloorClip(SpriteRenderer renderer, out Vector2 yLimits,
            out Vector2 xTop, out Vector2 xBottom, out Rect rendererBounds)
        {
            yLimits = default;
            xTop = default;
            xBottom = default;
            rendererBounds = default;

            Material material = renderer != null ? renderer.sharedMaterial : null;
            if (material == null
                || !material.HasProperty("_ClipToRoom")
                || !material.HasProperty("_RoomYLimits")
                || !material.HasProperty("_RoomXTop")
                || !material.HasProperty("_RoomXBottom")
                || material.GetFloat("_ClipToRoom") < 0.5f)
            {
                return false;
            }

            Vector4 storedY = material.GetVector("_RoomYLimits");
            Vector4 storedTop = material.GetVector("_RoomXTop");
            Vector4 storedBottom = material.GetVector("_RoomXBottom");
            yLimits = new Vector2(storedY.x, storedY.y);
            xTop = new Vector2(storedTop.x, storedTop.y);
            xBottom = new Vector2(storedBottom.x, storedBottom.y);

            Bounds bounds = renderer.bounds;
            rendererBounds = Rect.MinMaxRect(bounds.min.x, bounds.min.y, bounds.max.x, bounds.max.y);
            return yLimits.x != yLimits.y && xTop.x < xTop.y && xBottom.x < xBottom.y;
        }

        private static float CalculateLargestHorizontalBoundsGap(
            IEnumerable<SpriteRenderer> renderers, float minX, float maxX,
            float sampleY, int sampleCount)
        {
            SpriteRenderer[] visible = renderers
                .Where(renderer => renderer != null
                    && renderer.enabled
                    && renderer.sprite != null
                    && renderer.color.a >= 0.99f)
                .ToArray();
            Assert.That(visible, Is.Not.Empty,
                "No opaque rock renderers were available for exterior-gap sampling.");
            Assert.That(maxX, Is.GreaterThan(minX));
            Assert.That(sampleCount, Is.GreaterThanOrEqualTo(2));

            float step = (maxX - minX) / (sampleCount - 1);
            int currentGapSamples = 0;
            int largestGapSamples = 0;
            for (int sample = 0; sample < sampleCount; sample++)
            {
                Vector2 point = new Vector2(minX + sample * step, sampleY);
                bool covered = visible.Any(renderer =>
                    point.x >= renderer.bounds.min.x && point.x <= renderer.bounds.max.x
                    && point.y >= renderer.bounds.min.y && point.y <= renderer.bounds.max.y);
                if (covered)
                {
                    currentGapSamples = 0;
                    continue;
                }

                currentGapSamples++;
                largestGapSamples = Mathf.Max(largestGapSamples, currentGapSamples);
            }

            return largestGapSamples * step;
        }

        private static float CalculateSourceOpaqueCoverage(Sprite sprite)
        {
            string assetPath = AssetDatabase.GetAssetPath(sprite != null ? sprite.texture : null);
            Assert.That(assetPath, Is.Not.Empty,
                "The sprite source texture is not a project asset.");

            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            Assert.That(projectRoot, Is.Not.Null.And.Not.Empty);
            string absolutePath = Path.Combine(projectRoot, assetPath);
            Assert.That(File.Exists(absolutePath), Is.True,
                $"The sprite source texture is missing at '{assetPath}'.");

            byte[] encodedTexture = File.ReadAllBytes(absolutePath);
            var readableTexture = new Texture2D(2, 2, TextureFormat.RGBA32,
                mipChain: false);
            try
            {
                Assert.That(ImageConversion.LoadImage(readableTexture, encodedTexture,
                    markNonReadable: false), Is.True,
                    $"The sprite source texture '{assetPath}' could not be decoded.");

                Rect spriteRect = sprite.rect;
                int xMin = Mathf.Clamp(Mathf.FloorToInt(spriteRect.xMin),
                    0, readableTexture.width - 1);
                int xMax = Mathf.Clamp(Mathf.CeilToInt(spriteRect.xMax),
                    xMin + 1, readableTexture.width);
                int yMin = Mathf.Clamp(Mathf.FloorToInt(spriteRect.yMin),
                    0, readableTexture.height - 1);
                int yMax = Mathf.Clamp(Mathf.CeilToInt(spriteRect.yMax),
                    yMin + 1, readableTexture.height);
                Color32[] pixels = readableTexture.GetPixels32();
                int stride = Mathf.Max(1, Mathf.Min(xMax - xMin, yMax - yMin) / 256);
                int sampledPixels = 0;
                int opaquePixels = 0;

                for (int y = yMin; y < yMax; y += stride)
                {
                    for (int x = xMin; x < xMax; x += stride)
                    {
                        sampledPixels++;
                        if (pixels[y * readableTexture.width + x].a >= 128)
                        {
                            opaquePixels++;
                        }
                    }
                }

                return sampledPixels > 0 ? opaquePixels / (float)sampledPixels : 0f;
            }
            finally
            {
                Object.DestroyImmediate(readableTexture);
            }
        }

        private sealed class TraversalGrid
        {
            private readonly Vector2 origin;

            public TraversalGrid(Rect envelope, float step)
            {
                origin = envelope.min;
                Step = step;
                Width = Mathf.CeilToInt(envelope.width / step) + 1;
                Height = Mathf.CeilToInt(envelope.height / step) + 1;
                CellStates = new sbyte[Width * Height];
            }

            public float Step { get; }
            public int Width { get; }
            public int Height { get; }
            public int CellCount => CellStates.Length;
            public sbyte[] CellStates { get; }

            public bool Contains(Vector2Int cell)
            {
                return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
            }

            public int GetIndex(Vector2Int cell)
            {
                return cell.y * Width + cell.x;
            }

            public Vector2 CellToWorld(Vector2Int cell)
            {
                return origin + new Vector2(cell.x * Step, cell.y * Step);
            }

            public Vector2Int WorldToCell(Vector2 point)
            {
                Vector2 local = (point - origin) / Step;
                return new Vector2Int(Mathf.RoundToInt(local.x), Mathf.RoundToInt(local.y));
            }
        }

        private T[] GetCandidateComponents<T>() where T : Component
        {
            var result = new List<T>();
            foreach (GameObject root in candidateScene.GetRootGameObjects())
            {
                result.AddRange(root.GetComponentsInChildren<T>(includeInactive: true));
            }
            return result.ToArray();
        }
    }
}
