using System.Collections.Generic;
using System.Linq;
using AshenVeil.Boss;
using AshenVeil.Enemy;
using AshenVeil.UI;
using AshenVeil.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Release-facing contract for the approved candidate after production promotion.</summary>
    public sealed class DungeonProductionIntegrationTests
    {
        private const string ProductionScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";

        private Scene productionScene;
        private Scene originalActiveScene;
        private bool openedForTest;

        [OneTimeSetUp]
        public void OpenProductionAdditively()
        {
            originalActiveScene = SceneManager.GetActiveScene();
            productionScene = SceneManager.GetSceneByPath(ProductionScenePath);
            if (!productionScene.IsValid() || !productionScene.isLoaded)
            {
                productionScene = EditorSceneManager.OpenScene(ProductionScenePath, OpenSceneMode.Additive);
                openedForTest = true;
            }
            if (originalActiveScene.IsValid() && originalActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(originalActiveScene);
            }
        }

        [OneTimeTearDown]
        public void RestoreSceneState()
        {
            if (openedForTest && productionScene.IsValid() && productionScene.isLoaded)
            {
                EditorSceneManager.CloseScene(productionScene, removeScene: true);
            }
            if (originalActiveScene.IsValid() && originalActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(originalActiveScene);
            }
        }

        [Test]
        public void ProductionScene_RemainsTheEnabledBuildTarget()
        {
            EditorBuildSettingsScene buildScene = EditorBuildSettings.scenes.SingleOrDefault(scene =>
                scene.path == ProductionScenePath);
            Assert.That(buildScene, Is.Not.Null,
                "The stable production dungeon path disappeared from Build Settings.");
            Assert.That(buildScene.enabled, Is.True);
        }

        [Test]
        public void ProductionScene_UsesApprovedExpandedDungeonAndStagedPopulation()
        {
            Assert.That(FindTransform("DungeonArt_RuinCaveVerticalSlice"), Is.Not.Null);
            Assert.That(FindTransform("DungeonGridField"), Is.Null,
                "The old grid bake must not return after approved-candidate promotion.");

            EnemySpawner[] spawners = GetComponents<EnemySpawner>();
            Assert.That(spawners, Has.Length.EqualTo(56));
            int totalPopulation = 0;
            foreach (EnemySpawner spawner in spawners)
            {
                var serialized = new SerializedObject(spawner);
                totalPopulation += serialized.FindProperty("initialCount").intValue;
                Assert.That(serialized.FindProperty("activationDistance").floatValue,
                    Is.GreaterThanOrEqualTo(10f));
                Assert.That(serialized.FindProperty("firstClearRoomId").stringValue, Is.Not.Empty);
            }
            Assert.That(totalPopulation, Is.GreaterThanOrEqualTo(130));
        }

        [Test]
        public void ProductionScene_HasBossPortalAndReturnRoute()
        {
            BossController[] bosses = GetComponents<BossController>();
            Assert.That(bosses, Has.Length.EqualTo(1));
            BossClearPortal[] portals = GetComponents<BossClearPortal>();
            Assert.That(portals, Has.Length.EqualTo(1));
            Assert.That(portals[0].RequiredBossId, Is.EqualTo(bosses[0].BossId));
            Assert.That(portals[0].transform.position.x,
                Is.GreaterThan(bosses[0].transform.position.x));

            ScenePortal returnPortal = FindTransform("Portal_To_Town")?.GetComponent<ScenePortal>();
            Assert.That(returnPortal, Is.Not.Null);
            Assert.That(returnPortal.TargetSceneName, Is.EqualTo("01_Town"));
        }

        [Test]
        public void BossEncounterBoundary_EnclosesFinalRoomFloorAndKeepsDeepSpawn()
        {
            BossController boss = GetComponents<BossController>().Single();
            var serialized = new SerializedObject(boss);
            Assert.IsTrue(serialized.FindProperty("restrictToArena").boolValue);
            Rect arena = serialized.FindProperty("arenaBounds").rectValue;
            Material floor = FindTransform("Floor_DepthWing3_Room08_Underlay")
                .GetComponent<SpriteRenderer>().sharedMaterial;
            Vector4 top = floor.GetVector("_RoomXTop"), bottom = floor.GetVector("_RoomXBottom");
            Vector4 y = floor.GetVector("_RoomYLimits");
            // Sample both sloped sides and all interior points, including the old reset strips.
            for (int row = 1; row < 30; row++)
            {
                float t = row / 30f;
                for (int column = 1; column < 90; column++)
                {
                    Vector2 point = new Vector2(Mathf.Lerp(Mathf.Lerp(bottom.x, top.x, t),
                        Mathf.Lerp(bottom.y, top.y, t), column / 90f), Mathf.Lerp(y.y, y.x, t));
                    Assert.IsTrue(arena.Contains(point), $"Walkable final-room floor must not reset combat: {point}");
                }
            }
            Assert.IsTrue(arena.Contains(new Vector2(428.34f, 290.60f)), "Reported in-room reset regression.");
            Assert.That(Vector2.Distance(boss.transform.position, new Vector2(435.6f, 289.8f)), Is.LessThan(.01f));
            Assert.That(arena.xMax - boss.transform.position.x, Is.GreaterThan(3f));
            Assert.That(arena.yMax - boss.transform.position.y, Is.GreaterThan(3f));
        }

        [Test]
        public void ProductionScene_HasIntegratedHudInventoryPassiveAndRuneWindows()
        {
            foreach (string requiredRoot in new[]
            {
                "HUD_Canvas",
                "ASHENVEIL_HUD_Rework",
                "CharacterPanel",
                "BossBar",
                "DemoEndPanel",
                "DeathOverlay",
                "PauseMenuPanel",
                "PassiveTree_Canvas",
                "Rune_Canvas",
            })
            {
                Assert.That(FindTransform(requiredRoot), Is.Not.Null,
                    $"Production UI root missing: {requiredRoot}");
            }

            Assert.That(GetComponents<InventoryPanelUI>(), Has.Length.EqualTo(1));
            Assert.That(GetComponents<EquipmentPanelUI>(), Has.Length.EqualTo(1));
            Assert.That(GetComponents<PassiveTreeUI>(), Has.Length.EqualTo(1));
            Assert.That(GetComponents<RunePanelUI>(), Has.Length.EqualTo(1));
        }

        private Transform FindTransform(string name)
        {
            foreach (GameObject root in productionScene.GetRootGameObjects())
            {
                Transform found = FindRecursive(root.transform, name);
                if (found != null) return found;
            }
            return null;
        }

        private T[] GetComponents<T>() where T : Component
        {
            var result = new List<T>();
            foreach (GameObject root in productionScene.GetRootGameObjects())
            {
                result.AddRange(root.GetComponentsInChildren<T>(includeInactive: true));
            }
            return result.ToArray();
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
