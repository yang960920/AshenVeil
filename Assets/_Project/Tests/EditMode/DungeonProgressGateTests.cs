using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the boss-gated progression contracts (Docs/12 2026-06-20): DungeonProgress records
    /// boss clears permanently and idempotently and round-trips through its save list, and DungeonGate
    /// opens/closes its collider and visual from that progression.
    ///
    /// EditMode note: Unity does not run Awake/OnEnable for components added via AddComponent here, so
    /// the boss-event auto-record and the OnEnable auto-refresh are validated in Play Mode instead.
    /// These tests drive the public methods directly; the static instance read by DungeonGate.Refresh
    /// is set via reflection (the serialized fields are intentionally private).
    /// </summary>
    public class DungeonProgressGateTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            SetStaticInstance(null);
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        private DungeonProgress NewProgress()
        {
            var go = new GameObject("DungeonProgress");
            created.Add(go);
            return go.AddComponent<DungeonProgress>();
        }

        // ---- DungeonProgress ----

        [Test]
        public void MarkBossCleared_RecordsClear()
        {
            DungeonProgress progress = NewProgress();
            Assert.IsFalse(progress.IsBossCleared("veilwarden"));

            progress.MarkBossCleared("veilwarden");

            Assert.IsTrue(progress.IsBossCleared("veilwarden"));
        }

        [Test]
        public void MarkBossCleared_IsIdempotent_RaisesOnChangedOnlyOnFirstClear()
        {
            DungeonProgress progress = NewProgress();
            int changes = 0;
            void Handler() => changes++;

            DungeonProgress.OnChanged += Handler;
            try
            {
                progress.MarkBossCleared("veilwarden");
                progress.MarkBossCleared("veilwarden");
                Assert.AreEqual(1, changes, "Re-killing an already-cleared boss must not change state.");
            }
            finally
            {
                DungeonProgress.OnChanged -= Handler;
            }
        }

        [Test]
        public void MarkBossCleared_IgnoresEmptyOrNullId()
        {
            DungeonProgress progress = NewProgress();
            int changes = 0;
            void Handler() => changes++;

            DungeonProgress.OnChanged += Handler;
            try
            {
                progress.MarkBossCleared("");
                progress.MarkBossCleared(null);
                Assert.AreEqual(0, changes);
            }
            finally
            {
                DungeonProgress.OnChanged -= Handler;
            }
        }

        [Test]
        public void MarkBossCleared_RaisesFirstClearedOnlyOnFirstClear()
        {
            DungeonProgress progress = NewProgress();
            var firstCleared = new List<string>();
            void Handler(string bossId) => firstCleared.Add(bossId);

            DungeonProgress.OnBossFirstCleared += Handler;
            try
            {
                progress.MarkBossCleared("veilwarden");
                progress.MarkBossCleared("veilwarden");
                Assert.AreEqual(1, firstCleared.Count, "A regenerated-boss re-kill must not re-raise the first-clear event.");
                Assert.AreEqual("veilwarden", firstCleared[0]);
            }
            finally
            {
                DungeonProgress.OnBossFirstCleared -= Handler;
            }
        }

        [Test]
        public void LoadClearedBosses_DoesNotRaiseFirstCleared()
        {
            DungeonProgress progress = NewProgress();
            int firstClears = 0;
            void Handler(string bossId) => firstClears++;

            DungeonProgress.OnBossFirstCleared += Handler;
            try
            {
                progress.LoadClearedBosses(new[] { "veilwarden" });
                Assert.AreEqual(0, firstClears, "Loading a save must never replay first-clear celebrations.");
            }
            finally
            {
                DungeonProgress.OnBossFirstCleared -= Handler;
            }
        }

        [Test]
        public void ResetAll_AllowsFirstClearedToFireAgain()
        {
            DungeonProgress progress = NewProgress();
            int firstClears = 0;
            void Handler(string bossId) => firstClears++;

            DungeonProgress.OnBossFirstCleared += Handler;
            try
            {
                progress.MarkBossCleared("veilwarden");
                progress.ResetAll();
                progress.MarkBossCleared("veilwarden");
                Assert.AreEqual(2, firstClears, "A fresh run's first kill must trigger the celebration again.");
            }
            finally
            {
                DungeonProgress.OnBossFirstCleared -= Handler;
            }
        }

        [Test]
        public void IsBossCleared_FalseForEmptyNullOrUnknown()
        {
            DungeonProgress progress = NewProgress();
            progress.MarkBossCleared("veilwarden");

            Assert.IsFalse(progress.IsBossCleared(""));
            Assert.IsFalse(progress.IsBossCleared(null));
            Assert.IsFalse(progress.IsBossCleared("unknown"));
        }

        [Test]
        public void LoadClearedBosses_ReplacesExistingSet()
        {
            DungeonProgress progress = NewProgress();
            progress.MarkBossCleared("old_boss");

            progress.LoadClearedBosses(new[] { "veilwarden", "ashqueen" });

            Assert.IsFalse(progress.IsBossCleared("old_boss"), "Load must replace, not merge.");
            Assert.IsTrue(progress.IsBossCleared("veilwarden"));
            Assert.IsTrue(progress.IsBossCleared("ashqueen"));
        }

        [Test]
        public void ClearedBossIds_RoundTripsThroughLoadClearedBosses()
        {
            DungeonProgress source = NewProgress();
            source.MarkBossCleared("veilwarden");

            DungeonProgress restored = NewProgress();
            restored.LoadClearedBosses(new List<string>(source.ClearedBossIds));

            Assert.IsTrue(restored.IsBossCleared("veilwarden"));
        }

        [Test]
        public void ResetAll_ClearsEverything()
        {
            DungeonProgress progress = NewProgress();
            progress.MarkBossCleared("veilwarden");

            progress.ResetAll();

            Assert.IsFalse(progress.IsBossCleared("veilwarden"));
        }

        // ---- DungeonGate ----

        private DungeonGate NewGate(out BoxCollider2D blocker, out SpriteRenderer visual, string requiredBossId)
        {
            var go = new GameObject("DungeonGate");
            created.Add(go);
            blocker = go.AddComponent<BoxCollider2D>();
            visual = go.AddComponent<SpriteRenderer>();
            DungeonGate gate = go.AddComponent<DungeonGate>();
            SetField(gate, "requiredBossId", requiredBossId);
            SetField(gate, "blockingCollider", blocker);
            SetField(gate, "barrierVisual", visual);
            return gate;
        }

        [Test]
        public void SetOpen_TogglesColliderAndVisual()
        {
            DungeonGate gate = NewGate(out BoxCollider2D blocker, out SpriteRenderer visual, "veilwarden");

            gate.SetOpen(true);
            Assert.IsTrue(gate.IsOpen);
            Assert.IsFalse(blocker.enabled, "An open gate must not block passage.");
            Assert.IsFalse(visual.enabled, "An open gate hides its barrier.");

            gate.SetOpen(false);
            Assert.IsFalse(gate.IsOpen);
            Assert.IsTrue(blocker.enabled, "A closed gate blocks passage.");
            Assert.IsTrue(visual.enabled, "A closed gate shows its barrier.");
        }

        [Test]
        public void Refresh_OpensOnlyOnceRequiredBossIsCleared()
        {
            DungeonProgress progress = NewProgress();
            SetStaticInstance(progress);

            DungeonGate gate = NewGate(out BoxCollider2D blocker, out _, "veilwarden");

            gate.Refresh();
            Assert.IsFalse(gate.IsOpen, "Closed before the boss is cleared.");
            Assert.IsTrue(blocker.enabled);

            progress.MarkBossCleared("veilwarden");
            gate.Refresh();
            Assert.IsTrue(gate.IsOpen, "Open once the required boss is cleared.");
            Assert.IsFalse(blocker.enabled);
        }

        [Test]
        public void Refresh_StaysClosedWhenADifferentBossIsCleared()
        {
            DungeonProgress progress = NewProgress();
            SetStaticInstance(progress);
            progress.MarkBossCleared("some_other_boss");

            DungeonGate gate = NewGate(out _, out _, "veilwarden");
            gate.Refresh();

            Assert.IsFalse(gate.IsOpen);
        }

        // ---- BossClearPortal ----

        private BossClearPortal NewBossPortal(out GameObject visual, out BoxCollider2D trigger,
            out ScenePortal scenePortal, string targetSceneName = "")
        {
            var root = new GameObject("Portal_NextRegion");
            created.Add(root);
            trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            scenePortal = root.AddComponent<ScenePortal>();
            SetField(scenePortal, "targetSceneName", targetSceneName);
            BossClearPortal portal = root.AddComponent<BossClearPortal>();

            visual = new GameObject("PortalVisual");
            visual.transform.SetParent(root.transform, false);
            SetField(portal, "requiredBossId", "veilwarden");
            SetField(portal, "portalVisualRoot", visual);
            SetField(portal, "portalTrigger", trigger);
            SetField(portal, "scenePortal", scenePortal);
            return portal;
        }

        [Test]
        public void BossClearPortal_HidesBeforeClearAndRevealsAfterClear()
        {
            DungeonProgress progress = NewProgress();
            SetStaticInstance(progress);
            BossClearPortal portal = NewBossPortal(out GameObject visual,
                out BoxCollider2D trigger, out ScenePortal scenePortal);

            portal.Refresh();
            Assert.IsFalse(portal.IsUnlocked);
            Assert.IsFalse(visual.activeSelf);
            Assert.IsFalse(trigger.enabled);
            Assert.IsFalse(scenePortal.enabled);

            progress.MarkBossCleared("veilwarden");
            portal.Refresh();
            Assert.IsTrue(portal.IsUnlocked);
            Assert.IsTrue(visual.activeSelf,
                "The future-region portal art should be reviewable after the boss clear.");
            Assert.IsFalse(portal.CanTravel,
                "A placeholder portal without a destination must never attempt a scene load.");
            Assert.IsFalse(trigger.enabled);
            Assert.IsFalse(scenePortal.enabled);
        }

        [Test]
        public void BossClearPortal_EnablesTravelOnlyForAnExistingBuildScene()
        {
            DungeonProgress progress = NewProgress();
            SetStaticInstance(progress);
            progress.MarkBossCleared("veilwarden");
            BossClearPortal portal = NewBossPortal(out GameObject visual,
                out BoxCollider2D trigger, out ScenePortal scenePortal, "01_Town");

            portal.Refresh();

            Assert.IsTrue(portal.IsUnlocked);
            Assert.IsTrue(visual.activeSelf);
            Assert.IsTrue(portal.CanTravel);
            Assert.IsTrue(trigger.enabled);
            Assert.IsTrue(scenePortal.enabled);
        }

        // ---- reflection helpers (serialized fields and the singleton are intentionally private) ----

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        private static void SetStaticInstance(DungeonProgress value)
        {
            FieldInfo field = typeof(DungeonProgress).GetField("instance", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "DungeonProgress.instance static field not found.");
            field.SetValue(null, value);
        }
    }
}
