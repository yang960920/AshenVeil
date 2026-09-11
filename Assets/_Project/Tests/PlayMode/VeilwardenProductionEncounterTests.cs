#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using AshenVeil.Boss;
using AshenVeil.Capture;
using AshenVeil.Combat;
using AshenVeil.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AshenVeil.Tests.PlayMode
{
    // Deliberately loads the shipped room and prefab overrides, not a synthetic arena.
    public sealed class VeilwardenProductionEncounterTests
    {
        private Scene dungeon;
        private float previousTimeScale;

        [UnityTest]
        public IEnumerator ActualDungeon_PreservesInRoomFightLocksRecoveryAndResetsOnlyOutside()
        {
            previousTimeScale = Time.timeScale;
            Assert.IsFalse(AIReferenceCaptureSession.IsActive);
            AIReferenceCaptureSession.PrepareBootRequest(ReferenceCaptureStartMode.CurrentSection,
                ReferenceCaptureSection.BossIntro);
            Assert.IsTrue(AIReferenceCaptureSession.EnsureBootRequestActivated(),
                "Never load production gameplay without isolating the real character saves.");
            yield return SceneManager.LoadSceneAsync("02_Dungeon01_RuinedOutskirts", LoadSceneMode.Additive);
            dungeon = SceneManager.GetSceneByName("02_Dungeon01_RuinedOutskirts");
            yield return null;
            if (Time.timeScale == 0f)
            {
                var button = Components<Button>().Single(b => b.name == "BerserkerButton");
                button.onClick.Invoke();
            }
            float loadingDeadline = Time.realtimeSinceStartup + 5f;
            while (Time.timeScale == 0f && Time.realtimeSinceStartup < loadingDeadline) yield return null;
            Assert.Greater(Time.timeScale, 0f, "Wait for the production class-selection loading overlay.");

            BossController boss = Components<BossController>().Single();
            PlayerController player = Components<PlayerController>().Single();
            var playerBody = player.GetComponent<Rigidbody2D>();
            var playerHealth = player.GetComponent<Health>();
            playerHealth.Configure(10000f);
            playerHealth.SetDefense(100000f);
            player.GetComponent<PlayerMovement>().enabled = false;
            var body = boss.GetComponent<Rigidbody2D>();
            var health = boss.GetComponent<Health>();
            var presentation = boss.GetComponent<BossAnimator>();
            var animator = boss.GetComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var sprite = boss.GetComponent<SpriteRenderer>();
            Vector2 origin = body.position;
            int instance = boss.GetInstanceID();
            Set(boss, "patternTimer", 100f);
            Move(playerBody, new Vector2(428.34f, 289.8f));
            yield return null;
            yield return null;
            Assert.IsTrue(Get<bool>(boss, "fighting"));
            health.TakeDamage(100f);
            Move(body, new Vector2(432.4f, 289.76f));
            foreach (Vector2 point in new[] { new Vector2(428.34f, 290.6f),
                new Vector2(435f, 292f), new Vector2(440f, 279.4f), new Vector2(405f, 279.4f) })
            {
                Move(playerBody, point);
                yield return new WaitForSeconds(.1f);
                Assert.AreEqual(instance, boss.GetInstanceID());
                Assert.IsTrue(Get<bool>(boss, "fighting"), $"Unexpected in-room reset at {point}");
                Assert.AreEqual(500f, health.CurrentHealth, .001f, $"Unexpected heal at {point}");
                Assert.That(Vector2.Distance(body.position, origin), Is.GreaterThan(1f));
            }

            Move(body, new Vector2(432f, 286f));
            Move(playerBody, new Vector2(428f, 286f));
            boss.StartCoroutine((IEnumerator)typeof(BossController).GetMethod("RunPattern",
                BindingFlags.Instance | BindingFlags.NonPublic).Invoke(boss, new object[] { 0 }));
            yield return new WaitForFixedUpdate();
            Vector2 attackPosition = body.position;
            float started = Time.time;
            bool sawRecovery = false;
            while (Time.time - started < 1.8f)
            {
                var state = animator.GetCurrentAnimatorStateInfo(0);
                sawRecovery |= state.IsName("Attack") && state.normalizedTime > .6f;
                if (presentation.IsAttackPresentationPlaying)
                {
                    Assert.That(body.linearVelocity.sqrMagnitude, Is.LessThan(.0001f));
                    Assert.That(Vector2.Distance(body.position, attackPosition), Is.LessThan(.01f));
                }
                Assert.That(sprite.sprite.name, Does.Not.StartWith("Veilwarden_Idle8_"));
                yield return null;
            }
            Assert.IsTrue(sawRecovery);
            Assert.Greater(body.linearVelocity.magnitude, .1f, "Chasing must resume after recovery.");
            health.TakeDamage(250f);
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(new Color(.85f, .15f, .3f, 1f), sprite.color);

            Move(playerBody, new Vector2(395f, 285.75f));
            yield return null;
            yield return null;
            Assert.IsFalse(Get<bool>(boss, "fighting"));
            Assert.AreEqual(600f, health.CurrentHealth);
            Assert.That(Vector2.Distance(body.position, origin), Is.LessThan(.01f));
            Assert.AreEqual(Color.white, sprite.color);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            if (dungeon.IsValid() && dungeon.isLoaded) yield return SceneManager.UnloadSceneAsync(dungeon);
            Time.timeScale = previousTimeScale;
            // The existing capture session intentionally keeps saves isolated until Play Mode exits.
        }

        private T[] Components<T>() where T : Component => dungeon.GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
        private static void Move(Rigidbody2D body, Vector2 point)
        {
            body.linearVelocity = Vector2.zero;
            body.position = point;
            body.transform.position = point;
            Physics2D.SyncTransforms();
        }
        private static void Set(object target, string field, object value) => target.GetType()
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static T Get<T>(object target, string field) => (T)target.GetType()
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    }
}
#endif
