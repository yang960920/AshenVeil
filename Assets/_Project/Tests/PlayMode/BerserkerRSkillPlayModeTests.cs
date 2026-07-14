using System.Collections;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class BerserkerRSkillPlayModeTests
    {
        [UnityTest]
        public IEnumerator RadialCast_HitsAtF14OnceAndUnlocksAtClipEndWithoutRootMotion()
        {
            CreateCastPair(out GameObject casterObject, out SkillCaster caster,
                out GameObject enemyObject, out Health enemyHealth);
            try
            {
                int started = 0;
                caster.OnRadialCastStarted += () => started++;
                Vector3 startPosition = casterObject.transform.position;
                Quaternion startRotation = casterObject.transform.rotation;

                Invoke(caster, "ExecuteRadialMelee", NewResolvedSpin());
                Assert.AreEqual(1, started);
                Assert.IsTrue(caster.IsBusy);

                yield return new WaitForSeconds(0.45f);
                Assert.AreEqual(100f, enemyHealth.CurrentHealth, 0.001f,
                    "The radial hit must not land before f14 at 2x playback (14/24s).");

                yield return new WaitForSeconds(0.25f);
                Assert.AreEqual(90f, enemyHealth.CurrentHealth, 0.001f);

                yield return new WaitForSeconds(0.3f);
                Assert.AreEqual(90f, enemyHealth.CurrentHealth, 0.001f,
                    "The same cast must not repeat radial damage in Update.");

                yield return new WaitForSeconds(0.5f);
                Assert.IsFalse(caster.IsBusy);
                Assert.AreEqual(startPosition, casterObject.transform.position);
                Assert.AreEqual(startRotation, casterObject.transform.rotation);
            }
            finally
            {
                Object.Destroy(casterObject);
                Object.Destroy(enemyObject);
            }
        }

        [UnityTest]
        public IEnumerator DeathBeforeF14_CancelsPendingRadialHitAndLock()
        {
            CreateCastPair(out GameObject casterObject, out SkillCaster caster,
                out GameObject enemyObject, out Health enemyHealth);
            try
            {
                Health ownHealth = casterObject.GetComponent<Health>();
                Invoke(caster, "ExecuteRadialMelee", NewResolvedSpin());
                yield return new WaitForSeconds(0.2f);

                ownHealth.TakeDamage(999f);
                yield return null;

                Assert.IsFalse(caster.IsBusy);
                yield return new WaitForSeconds(0.6f);
                Assert.AreEqual(100f, enemyHealth.CurrentHealth, 0.001f);
            }
            finally
            {
                Object.Destroy(casterObject);
                Object.Destroy(enemyObject);
            }
        }

        private static void CreateCastPair(out GameObject casterObject, out SkillCaster caster,
            out GameObject enemyObject, out Health enemyHealth)
        {
            casterObject = new GameObject("RSkillPlayModeCaster");
            Health ownHealth = casterObject.AddComponent<Health>();
            ownHealth.Configure(100f);
            Rigidbody2D body = casterObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            caster = casterObject.AddComponent<SkillCaster>();
            SetField(caster, "enemyLayers", (LayerMask)(1 << 8));
            caster.Configure(0f);

            enemyObject = new GameObject("RSkillPlayModeEnemy") { layer = 8 };
            enemyObject.AddComponent<CircleCollider2D>().radius = 0.5f;
            enemyHealth = enemyObject.AddComponent<Health>();
            enemyHealth.Configure(100f);
            Physics2D.SyncTransforms();
        }

        private static ResolvedSkill NewResolvedSpin()
        {
            return new ResolvedSkill(null, 10f, 1f, 8f, 0f, 0f, 2.2f, 0f, 0f, 0f);
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }

        private static void Invoke(object target, string name, params object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(method, name);
            method.Invoke(target, args);
        }
    }
}
