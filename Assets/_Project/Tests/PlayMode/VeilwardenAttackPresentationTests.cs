#if UNITY_EDITOR
using System.Collections;
using AshenVeil.Boss;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class VeilwardenAttackPresentationTests
    {
        private GameObject root;
        private Animator animator;
        private BossAnimator presentation;
        private Rigidbody2D body;
        private SpriteRenderer renderer;
        private float originalTimeScale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            originalTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            root = new GameObject("VeilwardenAttackPresentationTest");
            root.SetActive(false);
            renderer = root.AddComponent<SpriteRenderer>();
            body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            animator = root.AddComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/_Project/Animation/Bosses/Veilwarden/Veilwarden_Idle.controller");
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
        public IEnumerator CleavePlaysTheRequestedDirectionAndLocksFacing()
        {
            var directions = new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down,
                new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) };
            var suffixes = new[] { "E", "N", "W", "S", "NE", "NW", "SW", "SE" };
            for (int i = 0; i < directions.Length; i++)
            {
                presentation.PlayCleave(directions[i], BossAnimator.AttackImpactSeconds);
                body.linearVelocity = -directions[i];
                yield return new WaitForSeconds(.06f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"));
                Assert.IsNotNull(renderer.sprite);
                StringAssert.StartsWith("Veilwarden_Attack8_" + suffixes[i] + "_", renderer.sprite.name);
                Assert.AreEqual(directions[i].normalized.x, animator.GetFloat("DirX"), .001f);
                Assert.AreEqual(directions[i].normalized.y, animator.GetFloat("DirY"), .001f);
                presentation.CancelAttack();
                body.linearVelocity = Vector2.zero;
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AttackFinishesOnceAndReturnsToIdle()
        {
            presentation.PlayCleave(Vector2.down, BossAnimator.AttackImpactSeconds);
            yield return new WaitForSeconds(BossAnimator.AttackDurationSeconds + .15f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            StringAssert.StartsWith("Veilwarden_Attack8_S_", renderer.sprite.name);
        }

        [UnityTest]
        public IEnumerator CancelDuringTelegraphDoesNotFireDelayedAttack()
        {
            presentation.PlayCleave(Vector2.left, 1f);
            presentation.CancelAttack();
            yield return new WaitForSeconds(.45f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            StringAssert.StartsWith("Veilwarden_Attack8_", renderer.sprite.name);
        }
    }
}
#endif
