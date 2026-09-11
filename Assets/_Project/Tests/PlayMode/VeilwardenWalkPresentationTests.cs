#if UNITY_EDITOR
using System.Collections;
using AshenVeil.Boss;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class VeilwardenWalkPresentationTests
    {
        private GameObject root;
        private Animator animator;
        private BossAnimator presentation;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private float originalTimeScale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            originalTimeScale = Time.timeScale;
            Time.timeScale = 1f;
            root = new GameObject("VeilwardenWalkPresentationTest");
            root.SetActive(false);
            spriteRenderer = root.AddComponent<SpriteRenderer>();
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
        public IEnumerator MovingInAllEightDirectionsSelectsTheCorrectWalkSprite()
        {
            var directions = new[] { Vector2.right, Vector2.up, Vector2.left, Vector2.down,
                new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) };
            var suffixes = new[] { "E", "N", "W", "S", "NE", "NW", "SW", "SE" };
            for (int i = 0; i < directions.Length; i++)
            {
                body.linearVelocity = directions[i].normalized * 1.6f;
                yield return new WaitForSeconds(.08f);
                Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"));
                Assert.IsTrue(animator.GetBool("IsMoving"));
                StringAssert.StartsWith("Veilwarden_Walk8_" + suffixes[i] + "_", spriteRenderer.sprite.name);
                Assert.AreEqual(directions[i].normalized.x, animator.GetFloat("DirX"), .001f);
                Assert.AreEqual(directions[i].normalized.y, animator.GetFloat("DirY"), .001f);
            }
        }

        [UnityTest]
        public IEnumerator StoppingOrSubThresholdVelocityReturnsToIdleAndKeepsFacing()
        {
            body.linearVelocity = Vector2.left;
            yield return new WaitForSeconds(.08f);
            body.linearVelocity = Vector2.up * .01f;
            yield return new WaitForSeconds(.08f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.IsFalse(animator.GetBool("IsMoving"));
            StringAssert.StartsWith("Veilwarden_Attack8_W_", spriteRenderer.sprite.name);
            body.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(.08f);
            StringAssert.StartsWith("Veilwarden_Attack8_W_", spriteRenderer.sprite.name);
        }

        [UnityTest]
        public IEnumerator WalkLoopsWithoutReturningToIdleOrChangingVelocity()
        {
            body.linearVelocity = Vector2.down * 1.6f;
            yield return new WaitForSeconds(BossAnimator.WalkDurationSeconds + .25f);
            var state = animator.GetCurrentAnimatorStateInfo(0);
            Assert.IsTrue(state.IsName("Walk"));
            Assert.IsTrue(state.loop);
            Assert.Greater(state.normalizedTime, 1f);
            Assert.AreEqual(Vector2.down * 1.6f, body.linearVelocity);
            StringAssert.StartsWith("Veilwarden_Walk8_S_", spriteRenderer.sprite.name);
        }

        [UnityTest]
        public IEnumerator TelegraphAndCleaveOverrideWalkThenMovementResumes()
        {
            body.linearVelocity = Vector2.right;
            yield return new WaitForSeconds(.08f);
            presentation.PlayCleave(Vector2.left, 1f);
            yield return new WaitForSeconds(.08f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.IsFalse(animator.GetBool("IsMoving"));
            yield return new WaitForSeconds(.3f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"));
            StringAssert.StartsWith("Veilwarden_Attack8_W_", spriteRenderer.sprite.name);
            Assert.IsFalse(animator.GetBool("IsMoving"));
            yield return new WaitForSeconds(BossAnimator.AttackDurationSeconds + .15f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"));
            StringAssert.StartsWith("Veilwarden_Walk8_E_", spriteRenderer.sprite.name);
            Assert.AreEqual(Vector2.right, body.linearVelocity);
        }

        [UnityTest]
        public IEnumerator CancelledCleaveCanReturnToWalkingWithoutDelayedAttack()
        {
            body.linearVelocity = Vector2.up;
            yield return new WaitForSeconds(.08f);
            presentation.PlayCleave(Vector2.left, 1f);
            presentation.CancelAttack();
            yield return new WaitForSeconds(.5f);
            Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"));
            StringAssert.StartsWith("Veilwarden_Walk8_N_", spriteRenderer.sprite.name);
        }
    }
}
#endif
