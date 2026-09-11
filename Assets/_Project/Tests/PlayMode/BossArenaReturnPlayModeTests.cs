using System.Collections;
using System.Reflection;
using AshenVeil.Boss;
using AshenVeil.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public sealed class BossArenaReturnPlayModeTests
    {
        private GameObject player, enemy;
        private BossController boss;
        private Health health;
        private Rigidbody2D body;
        private static readonly Vector2 Origin = new Vector2(11f, 7f);

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            player = new GameObject("BossArenaTestPlayer") { tag = "Player" };
            player.AddComponent<Health>();
            player.transform.position = new Vector2(25f, 7f);
            enemy = new GameObject("BossArenaTestBoss");
            enemy.SetActive(false);
            enemy.transform.position = Origin;
            body = enemy.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            health = enemy.AddComponent<Health>();
            boss = enemy.AddComponent<BossController>();
            Set("restrictToArena", true);
            Set("arenaBounds", new Rect(5f, 1f, 12f, 12f));
            Set("patternInterval", 100f);
            enemy.SetActive(true);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(enemy);
            Object.Destroy(player);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LeavingArena_ReturnsToSpawnAndCancelsPendingCast()
        {
            health.TakeDamage(40f);
            body.position = new Vector2(14f, 7f);
            Set("fighting", true);
            Set("casting", true);
            bool castFinished = false;
            boss.StartCoroutine(Delayed(() => castFinished = true));
            yield return null;
            yield return new WaitForSeconds(0.08f);
            Assert.That(Vector2.Distance(body.position, Origin), Is.LessThan(0.01f));
            Assert.That(health.CurrentHealth, Is.EqualTo(health.MaxHealth));
            Assert.That(Get<bool>("fighting"), Is.False);
            Assert.That(Get<bool>("casting"), Is.False);
            Assert.That(castFinished, Is.False, "An interrupted cast must never deliver a delayed hit.");
        }

        [UnityTest]
        public IEnumerator FullRoomBoundary_PreservesDamageAtTheReportedFloorPosition()
        {
            Set("arenaBounds", new Rect(397.95f, 278.25f, 45f, 15f));
            Set("encounterOrigin", new Vector2(435.6f, 289.8f));
            body.position = new Vector2(432.4f, 289.76f);
            player.transform.position = new Vector2(428.34f, 290.60f);
            health.TakeDamage(40f);
            Set("fighting", true);
            Set("casting", true);
            yield return null;
            yield return new WaitForSeconds(.08f);
            Assert.That(health.CurrentHealth, Is.EqualTo(health.MaxHealth - 40f));
            Assert.That(Get<bool>("fighting"), Is.True);
            Assert.That(Vector2.Distance(body.position, new Vector2(432.4f, 289.76f)), Is.LessThan(.01f));
            player.transform.position = new Vector2(395f, 285.75f);
            yield return null;
            Assert.That(Get<bool>("fighting"), Is.False, "Leaving the final room must still reset combat.");
            Assert.That(health.CurrentHealth, Is.EqualTo(health.MaxHealth));
        }

        [UnityTest]
        public IEnumerator ResetAfterDefeat_ReactivatesAtOriginalPosition()
        {
            body.position = new Vector2(15f, 9f);
            health.TakeDamage(health.MaxHealth);
            Assert.That(enemy.activeSelf, Is.False);
            boss.ResetEncounter();
            yield return null;
            Assert.That(enemy.activeSelf, Is.True);
            Assert.That(health.IsDead, Is.False);
            Assert.That(Vector2.Distance(body.position, Origin), Is.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator PlayerOutsideArena_CannotStartFightEvenWithinAggroRange()
        {
            player.transform.position = new Vector2(17.5f, 7f);
            yield return null;
            yield return null;
            Assert.That(Get<bool>("fighting"), Is.False);
            Assert.That(Vector2.Distance(body.position, Origin), Is.LessThan(0.01f));
        }

        private static IEnumerator Delayed(System.Action action)
        {
            yield return new WaitForSeconds(0.04f);
            action();
        }
        private void Set(string name, object value) => typeof(BossController)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(boss, value);
        private T Get<T>(string name) => (T)typeof(BossController)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(boss);
    }
}
