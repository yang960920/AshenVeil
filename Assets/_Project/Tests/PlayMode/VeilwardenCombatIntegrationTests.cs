#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using AshenVeil.Boss;
using AshenVeil.Combat;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public sealed class VeilwardenCombatIntegrationTests
    {
        private GameObject player, parent, root;
        private BossController boss;
        private BossAnimator presentation;
        private Animator animator;
        private Health health, playerHealth;
        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private float previousTimeScale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            player = new GameObject("BossCombatTestPlayer") { tag = "Player" };
            player.transform.position = Vector2.right * 4f;
            playerHealth = player.AddComponent<Health>();
            parent = new GameObject("BossCombatTestRoot");
            parent.SetActive(false);
            root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab"), parent.transform);
            root.transform.localPosition = Vector3.zero;
            boss = root.GetComponent<BossController>();
            presentation = root.GetComponent<BossAnimator>();
            animator = root.GetComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body = root.GetComponent<Rigidbody2D>();
            health = root.GetComponent<Health>();
            sprite = root.GetComponent<SpriteRenderer>();
            Set("patternInterval", 100f);
            parent.SetActive(true);
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(parent);
            Object.Destroy(player);
            Time.timeScale = previousTimeScale;
            yield return null;
        }

        [UnityTest]
        public IEnumerator CleaveKeepsDamageTimingButCannotSlideDuringRecovery()
        {
            int hits = 0;
            float started = Time.time, hitTime = -1f;
            playerHealth.OnDamaged += (_, __) => { hits++; hitTime = Time.time - started; };
            boss.StartCoroutine((IEnumerator)typeof(BossController).GetMethod("RunPattern",
                BindingFlags.NonPublic | BindingFlags.Instance).Invoke(boss, new object[] { 0 }));
            yield return new WaitForFixedUpdate();
            Vector2 castPosition = body.position;
            bool sawRecovery = false, sawAttack = false;
            while (Time.time - started < 1.8f)
            {
                bool attacking = animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");
                sawAttack |= attacking;
                sawRecovery |= attacking && hits == 1;
                if (presentation.IsAttackPresentationPlaying)
                {
                    Assert.That(body.linearVelocity.sqrMagnitude, Is.LessThan(.0001f));
                    Assert.That(Vector2.Distance(body.position, castPosition), Is.LessThan(.01f));
                }
                Assert.That(sprite.sprite.name, Does.Not.StartWith("Veilwarden_Idle8_"));
                yield return null;
            }
            Assert.IsTrue(sawAttack);
            Assert.IsTrue(sawRecovery, "Exercise the post-hit frames that previously resumed movement.");
            Assert.AreEqual(1, hits);
            Assert.That(hitTime, Is.InRange(.85f, 1.15f), "The existing 0.9 second damage schedule stays intact.");
            Assert.AreEqual(80f, playerHealth.CurrentHealth, .001f);
            Assert.IsFalse(presentation.IsAttackPresentationPlaying);
            Assert.That(body.linearVelocity.magnitude, Is.EqualTo(1.6f).Within(.01f));
        }

        [UnityTest]
        public IEnumerator PhaseTwoTintSurvivesTheThresholdHitAndLaterFlashes()
        {
            health.TakeDamage(health.MaxHealth * .55f);
            yield return new WaitForSeconds(.15f);
            Color phaseColor = new Color(.85f, .15f, .3f, 1f);
            Assert.AreEqual(phaseColor, sprite.color);
            health.TakeDamage(1f);
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(phaseColor, sprite.color);
        }

        [UnityTest]
        public IEnumerator ResetDuringFlashCannotRestoreThePreviousPhaseTint()
        {
            health.TakeDamage(health.MaxHealth * .55f);
            yield return new WaitForSeconds(.15f);
            health.TakeDamage(1f);
            player.transform.position = Vector2.right * 100f;
            boss.ResetEncounter();
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(Color.white, sprite.color);
            Assert.AreEqual(health.MaxHealth, health.CurrentHealth);
            Assert.IsFalse(presentation.IsAttackPresentationPlaying);
            Assert.That(sprite.sprite.name, Does.StartWith("Veilwarden_Attack8_"));
        }

        private void Set(string name, object value) => typeof(BossController)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(boss, value);
    }
}
#endif
