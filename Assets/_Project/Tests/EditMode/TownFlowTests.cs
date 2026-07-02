using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the Town slice contracts (Docs/12 2026-06-21): TownHealer fully heals and refills the
    /// flask without touching permanent DungeonProgress, and SceneFlow's portal flag stays a safe
    /// one-shot. Scene loading itself (SceneFlow.GoToScene with a real scene, ScenePortal triggers)
    /// is a Play-Mode concern and is left to the manual checklist.
    ///
    /// EditMode note: Unity does not run MonoBehaviour lifecycle on AddComponent, so private wiring is
    /// set via reflection and the public Rest()/flag are driven directly.
    /// </summary>
    public class TownFlowTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            SceneFlow.EnteredViaPortal = false;
            DungeonResetRequest.Clear(); // TownHealer.Rest() queues a request; don't leak it into other tests
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        // ---- TownHealer ----

        [Test]
        public void TownHealer_Rest_FullyHealsAndRefills_WithoutResettingProgress()
        {
            var playerGo = new GameObject("Player");
            created.Add(playerGo);
            Health health = playerGo.AddComponent<Health>();
            health.Configure(100f);   // max + current = 100, alive (Awake does not run in EditMode)
            health.TakeDamage(60f);   // current = 40
            PotionFlask flask = playerGo.AddComponent<PotionFlask>();
            SetField(flask, "charges", 1); // simulate a nearly-empty flask

            var progressGo = new GameObject("DungeonProgress");
            created.Add(progressGo);
            DungeonProgress progress = progressGo.AddComponent<DungeonProgress>();
            progress.MarkBossCleared("veilwarden");

            var healerGo = new GameObject("Emberkeeper");
            created.Add(healerGo);
            healerGo.AddComponent<BoxCollider2D>(); // satisfy RequireComponent(Collider2D) before the script
            TownHealer healer = healerGo.AddComponent<TownHealer>();
            SetField(healer, "playerHealth", health);
            SetField(healer, "playerFlask", flask);

            healer.Rest();

            Assert.AreEqual(100f, health.CurrentHealth, "Resting must fully restore health.");
            Assert.AreEqual(flask.MaxCharges, flask.Charges, "Resting must refill every potion charge.");
            Assert.IsTrue(progress.IsBossCleared("veilwarden"), "Resting must NOT reset permanent boss-clear progress.");
        }

        [Test]
        public void TownHealer_Rest_NoPlayerWired_DoesNotThrow()
        {
            var healerGo = new GameObject("Emberkeeper");
            created.Add(healerGo);
            healerGo.AddComponent<BoxCollider2D>();
            TownHealer healer = healerGo.AddComponent<TownHealer>();

            Assert.DoesNotThrow(() => healer.Rest(), "Resting with no player in range must be a safe no-op.");
        }

        // ---- SceneFlow ----

        [Test]
        public void SceneFlow_EnteredViaPortal_IsSettableFlag()
        {
            SceneFlow.EnteredViaPortal = false;
            Assert.IsFalse(SceneFlow.EnteredViaPortal);

            SceneFlow.EnteredViaPortal = true;
            Assert.IsTrue(SceneFlow.EnteredViaPortal);
        }

        [Test]
        public void SceneFlow_GoToScene_EmptyName_IsNoOpAndDoesNotFlag()
        {
            SceneFlow.EnteredViaPortal = false;
            LogAssert.Expect(LogType.Error, "SceneFlow.GoToScene called with an empty scene name; ignoring.");

            SceneFlow.GoToScene("   ");

            Assert.IsFalse(SceneFlow.EnteredViaPortal, "An empty scene name must not flag a transition or load anything.");
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }
    }
}
