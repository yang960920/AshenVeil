using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the loading-transition contracts (owner request 2026-07-29): BeginTransition
    /// validation never leaks the transition guard or a pending target, SceneFlow.GoToScene
    /// keeps its existing empty-name contract and never leaks EnteredViaPortal on an invalid
    /// destination, the progress math is normalized/terminating, and Build Settings hold the
    /// six project scenes in their fixed order with valid GUIDs. Actual scene loading and the
    /// visual overlay are Play-Mode concerns left to the manual checklist.
    /// </summary>
    public class LoadingFlowTests
    {
        [SetUp]
        public void SetUp()
        {
            LoadingTransition.ResetState();
            SceneFlow.EnteredViaPortal = false;
        }

        [TearDown]
        public void TearDown()
        {
            LoadingTransition.ResetState();
            SceneFlow.EnteredViaPortal = false;
        }

        // ---- LoadingTransition validation ----

        [Test]
        public void BeginTransition_EmptyName_FailsWithoutState()
        {
            LogAssert.Expect(LogType.Error, "LoadingTransition.BeginTransition called with an empty scene name; ignoring.");

            bool started = LoadingTransition.BeginTransition("   ");

            Assert.IsFalse(started);
            Assert.IsFalse(LoadingTransition.IsTransitioning, "A rejected request must not raise the transition guard.");
            Assert.IsNull(LoadingTransition.PendingTargetScene, "A rejected request must not store a pending target.");
        }

        [Test]
        public void BeginTransition_LoadingSceneItself_FailsWithoutState()
        {
            LogAssert.Expect(LogType.Error, "LoadingTransition.BeginTransition: the loading scene cannot be its own destination; ignoring.");

            bool started = LoadingTransition.BeginTransition(LoadingTransition.LoadingSceneName);

            Assert.IsFalse(started);
            Assert.IsFalse(LoadingTransition.IsTransitioning);
            Assert.IsNull(LoadingTransition.PendingTargetScene);
        }

        [Test]
        public void BeginTransition_UnknownScene_FailsWithoutState()
        {
            LogAssert.Expect(LogType.Error, "LoadingTransition.BeginTransition: scene 'NoSuchScene' is not in Build Settings; ignoring.");

            bool started = LoadingTransition.BeginTransition("NoSuchScene");

            Assert.IsFalse(started);
            Assert.IsFalse(LoadingTransition.IsTransitioning, "An unknown destination must not leak the transition guard.");
            Assert.IsNull(LoadingTransition.PendingTargetScene);
        }

        [Test]
        public void IsSceneLoadable_EmptyOrUnknown_IsFalse()
        {
            Assert.IsFalse(LoadingTransition.IsSceneLoadable("   "));
            Assert.IsFalse(LoadingTransition.IsSceneLoadable(null));
            Assert.IsFalse(LoadingTransition.IsSceneLoadable("NoSuchScene"));
        }

        [Test]
        public void ResetState_ClearsGuardAndPendingTarget()
        {
            // The play-start hook and error recovery both route through ResetState; it must
            // always leave a clean slate no matter what came before.
            LoadingTransition.ResetState();

            Assert.IsFalse(LoadingTransition.IsTransitioning);
            Assert.IsNull(LoadingTransition.PendingTargetScene);
        }

        // ---- SceneFlow contracts ----

        [Test]
        public void SceneFlow_GoToScene_EmptyName_KeepsExistingContract()
        {
            LogAssert.Expect(LogType.Error, "SceneFlow.GoToScene called with an empty scene name; ignoring.");

            SceneFlow.GoToScene("   ");

            Assert.IsFalse(SceneFlow.EnteredViaPortal, "An empty scene name must not flag a transition or load anything.");
            Assert.IsFalse(LoadingTransition.IsTransitioning);
        }

        [Test]
        public void SceneFlow_GoToScene_UnknownScene_LeaksNeitherFlagNorGuard()
        {
            LogAssert.Expect(LogType.Error, "SceneFlow.GoToScene: scene 'NoSuchScene' is not in Build Settings; ignoring.");

            SceneFlow.GoToScene("NoSuchScene");

            Assert.IsFalse(SceneFlow.EnteredViaPortal,
                "A failed transition must not leave EnteredViaPortal armed - it would skip the next class select.");
            Assert.IsFalse(LoadingTransition.IsTransitioning,
                "A failed transition must not leave the guard raised - it would block every later portal.");
            Assert.IsNull(LoadingTransition.PendingTargetScene);
        }

        // ---- Progress math ----

        [Test]
        public void NormalizeAsyncProgress_MapsHeldActivationRange()
        {
            // AsyncOperation.progress parks at 0.9 while allowSceneActivation is false; the
            // bar must treat that as 100%.
            Assert.AreEqual(0f, LoadingSceneController.NormalizeAsyncProgress(0f), 1e-5f);
            Assert.AreEqual(0.5f, LoadingSceneController.NormalizeAsyncProgress(0.45f), 1e-5f);
            Assert.AreEqual(1f, LoadingSceneController.NormalizeAsyncProgress(0.9f), 1e-5f);
            Assert.AreEqual(1f, LoadingSceneController.NormalizeAsyncProgress(1f), 1e-5f);
        }

        [Test]
        public void StepDisplayedProgress_ReachesExactlyOne()
        {
            // MoveTowards semantics: unlike a Lerp, the displayed value must terminate at 1.
            float displayed = 0f;
            const float minDisplay = 0.6f;
            const float dt = 1f / 60f;
            int frames = 0;
            while (displayed < 1f && frames < 1000)
            {
                displayed = LoadingSceneController.StepDisplayedProgress(displayed, 1f, minDisplay, dt);
                frames++;
            }
            Assert.AreEqual(1f, displayed, "The bar must reach exactly 100%.");
            // Rate limit: crossing the whole bar takes at least minDisplay seconds.
            Assert.GreaterOrEqual(frames * dt, minDisplay - dt,
                "The bar must not cross the track faster than the minimum display time.");
        }

        [Test]
        public void StepDisplayedProgress_NeverOvershootsTarget()
        {
            float displayed = LoadingSceneController.StepDisplayedProgress(0.2f, 0.3f, 0.6f, 10f);
            Assert.AreEqual(0.3f, displayed, 1e-5f, "A huge step must clamp at the real progress, not overshoot it.");
        }

        // ---- Build Settings ----

        [Test]
        public void BuildSettings_HoldScenesInFixedOrder_WithValidGuids()
        {
            // The first four indices are a fixed contract; 00_CharacterRoster and
            // 00_CharacterCreate (both 2026-07-29) may only ever be APPENDED after them,
            // in that order - existing indices never shift.
            string[] expected =
            {
                "Assets/_Project/Scenes/00_MainMenu.unity",
                "Assets/_Project/Scenes/01_Town.unity",
                "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity",
                "Assets/_Project/Scenes/99_Loading.unity",
                "Assets/_Project/Scenes/00_CharacterRoster.unity",
                "Assets/_Project/Scenes/00_CharacterCreate.unity",
            };

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            Assert.AreEqual(expected.Length, scenes.Length,
                "Build Settings must hold exactly the six project scenes (indices 0-5).");
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], scenes[i].path, $"Build Index {i} must stay fixed.");
                Assert.IsTrue(scenes[i].enabled, $"Scene at Build Index {i} must be enabled.");
                Assert.AreNotEqual(default(GUID).ToString(), scenes[i].guid.ToString(),
                    $"Scene at Build Index {i} must have a valid (non-zero) GUID.");
                Assert.IsFalse(string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(scenes[i].guid.ToString())),
                    $"Scene GUID at Build Index {i} must resolve to an existing asset.");
            }
        }
    }
}
