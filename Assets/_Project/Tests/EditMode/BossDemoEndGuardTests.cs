using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Boss;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the boss-progression guard refinements (Codex review follow-up): DemoEndUI ends the
    /// demo only for its finalBossId, and BossController recovers a blank/whitespace bossId so the
    /// gate-unlock and clear-save never silently no-op.
    ///
    /// EditMode note: Unity does not run MonoBehaviour lifecycle on AddComponent here, so the private
    /// handlers and OnValidate are invoked directly via reflection (mirroring the project's test style).
    /// </summary>
    public class BossDemoEndGuardTests
    {
        private readonly List<Object> created = new List<Object>();
        private float originalTimeScale;

        [SetUp]
        public void SetUp()
        {
            originalTimeScale = Time.timeScale;
        }

        [TearDown]
        public void TearDown()
        {
            // HandleBossDefeated pauses via Time.timeScale; never leak that into other tests.
            Time.timeScale = originalTimeScale;
            // The fallback-routing tests set the DungeonProgress singleton; never leak it either.
            SetDungeonProgressInstance(null);
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        // ---- DemoEndUI: only the final boss ends the demo ----

        private DemoEndUI NewDemoEnd(out GameObject panel, string finalBossId)
        {
            var go = new GameObject("DemoEndUI");
            created.Add(go);
            DemoEndUI demoEnd = go.AddComponent<DemoEndUI>();

            panel = new GameObject("DemoEndPanel");
            created.Add(panel);
            panel.SetActive(false);

            SetField(demoEnd, "finalBossId", finalBossId);
            SetField(demoEnd, "panelRoot", panel);
            return demoEnd;
        }

        [Test]
        public void DemoEnd_IgnoresNonFinalBoss()
        {
            DemoEndUI demoEnd = NewDemoEnd(out GameObject panel, "veilwarden");
            Time.timeScale = 1f;

            Invoke(demoEnd, "HandleBossDefeated", "some_progression_boss");

            Assert.IsFalse(panel.activeSelf, "A progression boss must not show the demo-ending screen.");
            Assert.AreEqual(1f, Time.timeScale, "A progression boss must not pause the game.");
        }

        [Test]
        public void DemoEnd_ShowsForFinalBoss()
        {
            DemoEndUI demoEnd = NewDemoEnd(out GameObject panel, "veilwarden");
            Time.timeScale = 1f;

            Invoke(demoEnd, "HandleBossDefeated", "veilwarden");

            Assert.IsTrue(panel.activeSelf, "The final boss must show the demo-ending screen.");
            Assert.AreEqual(0f, Time.timeScale, "The final boss must pause the game.");
        }

        [Test]
        public void DemoEnd_EveryKillFallback_ShowsWhenNoDungeonProgressExists()
        {
            DemoEndUI demoEnd = NewDemoEnd(out GameObject panel, "veilwarden");
            Time.timeScale = 1f;
            SetDungeonProgressInstance(null);

            Invoke(demoEnd, "HandleBossDefeatedEveryKill", "veilwarden");

            Assert.IsTrue(panel.activeSelf, "Without a DungeonProgress the legacy every-kill trigger must still end the demo.");
        }

        [Test]
        public void DemoEnd_EveryKillFallback_SkipsWhenDungeonProgressExists()
        {
            DemoEndUI demoEnd = NewDemoEnd(out GameObject panel, "veilwarden");
            Time.timeScale = 1f;

            var progressGo = new GameObject("DungeonProgress");
            created.Add(progressGo);
            SetDungeonProgressInstance(progressGo.AddComponent<DungeonProgress>());

            Invoke(demoEnd, "HandleBossDefeatedEveryKill", "veilwarden");

            Assert.IsFalse(panel.activeSelf, "With a DungeonProgress present, only OnBossFirstCleared may show the ending - a raw kill must not.");
            Assert.AreEqual(1f, Time.timeScale, "A skipped fallback must not pause the game.");
        }

        // ---- BossController: blank bossId defense ----

        private BossController NewBoss()
        {
            // RequireComponent pulls in Health + Rigidbody2D automatically.
            var go = new GameObject("Boss");
            created.Add(go);
            return go.AddComponent<BossController>();
        }

        [Test]
        public void OnValidate_RecoversBlankBossId()
        {
            BossController boss = NewBoss();
            SetField(boss, "bossId", "   ");

            Invoke(boss, "OnValidate");

            Assert.AreEqual("veilwarden", boss.BossId, "A blank bossId must fall back to the default.");
        }

        [Test]
        public void OnValidate_TrimsBossIdWhitespace()
        {
            BossController boss = NewBoss();
            SetField(boss, "bossId", "  veilwarden  ");

            Invoke(boss, "OnValidate");

            Assert.AreEqual("veilwarden", boss.BossId, "Stray whitespace must be trimmed so ids match exactly.");
        }

        [Test]
        public void OnValidate_KeepsCustomBossId()
        {
            BossController boss = NewBoss();
            SetField(boss, "bossId", "ashqueen");

            Invoke(boss, "OnValidate");

            Assert.AreEqual("ashqueen", boss.BossId, "A valid custom id must be preserved.");
        }

        // ---- reflection helpers (serialized fields and lifecycle hooks are intentionally private) ----

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        private static void Invoke(object target, string methodName, params object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, $"Method '{methodName}' not found on {target.GetType().Name}.");
            method.Invoke(target, args);
        }

        private static void SetDungeonProgressInstance(DungeonProgress value)
        {
            FieldInfo field = typeof(DungeonProgress).GetField("instance", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "DungeonProgress.instance static field not found.");
            field.SetValue(null, value);
        }
    }
}
