#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using AshenVeil.Boss;
using AshenVeil.Combat;
using AshenVeil.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class VeilwardenDeathPresentationTests
    {
        private GameObject root;
        private Animator animator;
        private BossAnimator presentation;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private float originalTimeScale;
        internal const string Controller = "Assets/_Project/Animation/Bosses/Veilwarden/Veilwarden_Idle.controller";

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            originalTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            root = new GameObject("VeilwardenDeathPresentationTest");
            root.SetActive(false);
            spriteRenderer = root.AddComponent<SpriteRenderer>();
            body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            animator = root.AddComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Controller);
            Assert.IsNotNull(animator.runtimeAnimatorController);
            presentation = root.AddComponent<BossAnimator>();
            root.SetActive(true);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(root);
            Time.timeScale = originalTimeScale;
            yield return null;
        }

        [UnityTest]
        public IEnumerator DeathSelectsAllEightDirectionsAndRejectsMovementOrAttack()
        {
            var directions = new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down,
                new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) };
            var suffixes = new[] { "E", "N", "W", "S", "NE", "NW", "SW", "SE" };
            for (int i = 0; i < directions.Length; i++)
            {
                presentation.ResetPresentation();
                body.linearVelocity = directions[i].normalized;
                yield return new WaitForSeconds(.08f);
                Assert.IsTrue(presentation.TryPlayDeath());
                body.linearVelocity = -directions[i].normalized;
                presentation.PlayCleave(-directions[i], .01f);
                presentation.CancelAttack();
                yield return new WaitForSeconds(.08f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Death"));
                StringAssert.StartsWith("Veilwarden_Death8_" + suffixes[i] + "_", spriteRenderer.sprite.name);
                Assert.IsFalse(animator.GetBool("IsMoving"));
                Assert.AreEqual(directions[i].normalized.x, animator.GetFloat("DirX"), .001f);
                Assert.AreEqual(directions[i].normalized.y, animator.GetFloat("DirY"), .001f);
            }
        }

        [UnityTest]
        public IEnumerator DeathHoldsLastFrameWithoutLoopingAndResetReturnsToIdle()
        {
            presentation.PlayCleave(Vector2.down, 1f);
            Assert.IsTrue(presentation.TryPlayDeath());
            yield return new WaitForSeconds(BossAnimator.DeathDurationSeconds + .15f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Death"));
            Assert.IsFalse(animator.GetCurrentAnimatorStateInfo(0).loop);
            Assert.AreEqual("Veilwarden_Death8_S_117", spriteRenderer.sprite.name);
            Assert.IsTrue(presentation.TryPlayDeath());
            yield return new WaitForSeconds(.08f);
            Assert.AreEqual("Veilwarden_Death8_S_117", spriteRenderer.sprite.name, "Repeated requests must not restart death.");
            presentation.ResetPresentation();
            yield return new WaitForSeconds(.08f);
            Assert.IsFalse(animator.GetBool("Dead"));
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
        }
    }

    public class VeilwardenDeathLifecycleTests
    {
        private GameObject player, root, uiRoot, panel;
        private BossController boss;
        private Health health;
        private Rigidbody2D body;
        private BoxCollider2D collider;
        private CircleCollider2D disabledCollider;
        private BossAnimator presentation;
        private Animator animator;
        private DemoEndUI ending;
        private int defeatEvents;
        private float originalTimeScale;
        private static readonly Vector2 Origin = new Vector2(30f, 30f);
        private const string TestBossId = "death_presentation_test";

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            originalTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            player = new GameObject("DeathTestPlayer") { tag = "Player" };
            player.AddComponent<Health>();
            player.transform.position = new Vector2(100, 100);
            root = new GameObject("DeathLifecycleBoss");
            root.SetActive(false);
            root.transform.position = Origin;
            root.AddComponent<SpriteRenderer>();
            body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            collider = root.AddComponent<BoxCollider2D>();
            disabledCollider = root.AddComponent<CircleCollider2D>();
            disabledCollider.enabled = false;
            health = root.AddComponent<Health>();
            animator = root.AddComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                VeilwardenDeathPresentationTests.Controller);
            presentation = root.AddComponent<BossAnimator>();
            boss = root.AddComponent<BossController>();
            Set(boss, "bossId", TestBossId);
            Set(boss, "patternInterval", 100f);
            root.SetActive(true);
            BossController.OnBossDefeatedId += CountDefeat;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            BossController.OnBossDefeatedId -= CountDefeat;
            Object.Destroy(uiRoot);
            Object.Destroy(root);
            Object.Destroy(player);
            Time.timeScale = originalTimeScale;
            defeatEvents = 0;
            yield return null;
        }

        [UnityTest]
        public IEnumerator DefeatIsImmediateButVisualAndEndingWaitThenResetRestoresPhysics()
        {
            CreateEnding();
            yield return null;
            presentation.PlayCleave(Vector2.left, 1f);
            health.TakeDamage(health.MaxHealth);
            NotifyEnding();
            Assert.AreEqual(1, defeatEvents);
            Assert.IsTrue(root.activeSelf);
            Assert.IsTrue(boss.IsDeathPresentationPlaying);
            Assert.IsFalse(body.simulated);
            Assert.IsFalse(collider.enabled);
            Assert.IsFalse(disabledCollider.enabled);
            Assert.IsFalse(panel.activeSelf);
            Assert.AreEqual(1f, Time.timeScale);
            health.TakeDamage(health.MaxHealth);
            Assert.AreEqual(1, defeatEvents, "Repeated damage must not duplicate rewards/progression events.");
            yield return new WaitForSeconds(.1f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Death"));
            // Realtime wait can complete after the ending intentionally pauses gameplay.
            yield return new WaitForSecondsRealtime(BossAnimator.DeathDurationSeconds + .5f);
            Assert.IsFalse(root.activeSelf);
            Assert.IsFalse(boss.IsDeathPresentationPlaying);
            Assert.IsTrue(panel.activeSelf);
            Assert.AreEqual(0f, Time.timeScale);
            Time.timeScale = 1f;
            boss.ResetEncounter();
            yield return null;
            AssertRestored();
        }

        [UnityTest]
        public IEnumerator ResetDuringDeathCancelsOldHideEndingAndPendingAttack()
        {
            CreateEnding();
            yield return null;
            bool delayedHit = false;
            boss.StartCoroutine(Delayed(() => delayedHit = true));
            presentation.PlayCleave(Vector2.right, 1f);
            health.TakeDamage(health.MaxHealth);
            NotifyEnding();
            yield return new WaitForSeconds(.08f);
            boss.ResetEncounter();
            yield return new WaitForSeconds(BossAnimator.DeathDurationSeconds + .5f);
            AssertRestored();
            Assert.IsFalse(delayedHit);
            Assert.IsFalse(panel.activeSelf);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
        }

        private void AssertRestored()
        {
            Assert.IsTrue(root.activeSelf);
            Assert.IsFalse(health.IsDead);
            Assert.AreEqual(health.MaxHealth, health.CurrentHealth);
            Assert.IsTrue(body.simulated);
            Assert.IsTrue(collider.enabled);
            Assert.IsFalse(disabledCollider.enabled);
            Assert.IsFalse(animator.GetBool("Dead"));
            Assert.Less(Vector2.Distance(body.position, Origin), .01f);
        }
        private void CreateEnding()
        {
            uiRoot = new GameObject("DeathTestEnding");
            uiRoot.SetActive(false);
            panel = new GameObject("Panel");
            panel.transform.SetParent(uiRoot.transform);
            ending = uiRoot.AddComponent<DemoEndUI>();
            Set(ending, "finalBossId", TestBossId);
            Set(ending, "panelRoot", panel);
            uiRoot.SetActive(true);
        }
        private void NotifyEnding() => typeof(DemoEndUI).GetMethod("HandleBossDefeated",
            BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ending, new object[] { TestBossId });
        private void CountDefeat(string id) { if (id == TestBossId) defeatEvents++; }
        private static void Set(object target, string name, object value) => target.GetType()
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static IEnumerator Delayed(System.Action action)
        {
            yield return new WaitForSeconds(.2f);
            action();
        }
    }
}
#endif
