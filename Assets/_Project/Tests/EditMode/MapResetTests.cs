using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Player;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the town-NPC field-regenerate slice (Docs/12 2026-06-20/06-21): the one-shot
    /// DungeonResetRequest hand-off, MapResetService leaving permanent progression alone,
    /// EnemySpawner.ResetField counter hygiene, and the new Health/PotionFlask change events that feed
    /// the save-dirty path. Full destroy/respawn and scene-entry consume are Play-Mode concerns.
    /// </summary>
    public class MapResetTests
    {
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            DungeonResetRequest.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            DungeonResetRequest.Clear();
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        // ---- DungeonResetRequest (one-shot, runtime-only) ----

        [Test]
        public void DungeonResetRequest_Consume_IsOneShotAndMatchesFieldId()
        {
            Assert.IsFalse(DungeonResetRequest.HasPending);

            DungeonResetRequest.Request("dungeon01");
            Assert.IsTrue(DungeonResetRequest.HasPending);

            Assert.IsFalse(DungeonResetRequest.Consume("other"), "A non-matching field id must not consume.");
            Assert.IsTrue(DungeonResetRequest.HasPending, "A non-matching consume leaves the request pending.");

            Assert.IsTrue(DungeonResetRequest.Consume("dungeon01"), "A matching field id consumes the request.");
            Assert.IsFalse(DungeonResetRequest.Consume("dungeon01"), "A second consume returns false (one-shot).");
            Assert.IsFalse(DungeonResetRequest.HasPending);
        }

        [Test]
        public void DungeonResetRequest_IgnoresEmptyId()
        {
            DungeonResetRequest.Request("");
            DungeonResetRequest.Request("   ");
            Assert.IsFalse(DungeonResetRequest.HasPending);
        }

        // ---- MapResetService must not touch permanent progression ----

        [Test]
        public void MapResetService_RegenerateField_DoesNotResetDungeonProgress()
        {
            var progressGo = new GameObject("DungeonProgress");
            created.Add(progressGo);
            DungeonProgress progress = progressGo.AddComponent<DungeonProgress>();
            progress.MarkBossCleared("veilwarden");

            var svcGo = new GameObject("MapResetService");
            created.Add(svcGo);
            MapResetService service = svcGo.AddComponent<MapResetService>();

            service.RegenerateField();

            Assert.IsTrue(progress.IsBossCleared("veilwarden"),
                "Regenerating the field must never clear permanent boss-clear progress.");
        }

        // ---- EnemySpawner.ResetField counter hygiene ----

        [Test]
        public void EnemySpawner_ResetField_WithoutPrefab_ZeroesAliveCount()
        {
            var go = new GameObject("EnemySpawner");
            created.Add(go);
            EnemySpawner spawner = go.AddComponent<EnemySpawner>();
            SetField(spawner, "aliveCount", 4); // simulate a stale live count

            spawner.ResetField(); // no enemyPrefab assigned -> clears counters, no respawn

            Assert.AreEqual(0, GetIntField(spawner, "aliveCount"),
                "ResetField must zero aliveCount (no leftover, never negative).");
        }

        // ---- Health / PotionFlask change events feed SaveSystem.MarkDirty ----

        [Test]
        public void Health_OnChanged_FiresOnDamageHealAndRestore()
        {
            var go = new GameObject("Health");
            created.Add(go);
            Health health = go.AddComponent<Health>();
            health.Configure(100f);

            int changes = 0;
            health.OnChanged += () => changes++;

            health.TakeDamage(20f);
            health.Heal(5f);
            health.SetCurrentHealth(50f);

            Assert.GreaterOrEqual(changes, 3, "Damage, heal and restore must each raise OnChanged.");
        }

        [Test]
        public void PotionFlask_OnChargesChanged_FiresOnRestoreAndRefill()
        {
            var go = new GameObject("Flask");
            created.Add(go);
            PotionFlask flask = go.AddComponent<PotionFlask>();

            int changes = 0;
            flask.OnChargesChanged += () => changes++;

            flask.SetCharges(1);
            flask.RefillAll();

            Assert.AreEqual(2, changes, "SetCharges and RefillAll must each raise OnChargesChanged.");
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{name}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        private static int GetIntField(object target, string name)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{name}' not found on {target.GetType().Name}.");
            return (int)field.GetValue(target);
        }
    }
}
