using System.Collections;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class AshCasterRangedAttackPlayModeTests
    {
        [UnityTest]
        public IEnumerator VolleyEvent_FiresOnceAfterSpawn_InTargetDirection_AndCooldownBlocksDuplicates()
        {
            GameObject projectileTemplateObject = CreateProjectileTemplate();
            Projectile projectileTemplate = projectileTemplateObject.GetComponent<Projectile>();

            var poolObject = new GameObject("AshCasterTestProjectilePool");
            poolObject.SetActive(false);
            ProjectilePool pool = poolObject.AddComponent<ProjectilePool>();
            SetField(pool, "projectilePrefab", projectileTemplate);
            SetField(pool, "prewarmCount", 0);
            poolObject.SetActive(true);

            var targetObject = new GameObject("AshCasterTestTarget") { layer = 8 };
            targetObject.transform.position = new Vector3(9f, 0f, 0f);
            Health targetHealth = targetObject.AddComponent<Health>();
            targetHealth.Configure(100f);

            var enemyObject = new GameObject("AshCasterTestEnemy");
            enemyObject.SetActive(false);
            Rigidbody2D enemyBody = enemyObject.AddComponent<Rigidbody2D>();
            enemyBody.gravityScale = 0f;
            enemyBody.constraints = RigidbodyConstraints2D.FreezeRotation;
            enemyObject.AddComponent<Health>().Configure(35f);
            EnemyController controller = enemyObject.AddComponent<EnemyController>();
            EnemyRangedAttack rangedAttack = enemyObject.AddComponent<EnemyRangedAttack>();
            enemyObject.SetActive(true);

            EnemyData data = NewRangedDefinition();
            controller.SetTarget(targetObject.transform, targetHealth);
            controller.ForceCombat();
            controller.ApplyDefinition(data);

            int eventCount = 0;
            int projectilesAtEvent = 0;
            Vector2 eventDirection = Vector2.zero;
            Vector2 expectedDirectionAtEvent = Vector2.zero;
            Vector2 velocityAtEvent = Vector2.one;
            rangedAttack.OnProjectileFired += direction =>
            {
                eventCount++;
                eventDirection = direction;
                expectedDirectionAtEvent = ((Vector2)targetObject.transform.position
                    - enemyBody.position).normalized;
                velocityAtEvent = enemyBody.linearVelocity;
                projectilesAtEvent = poolObject.GetComponentsInChildren<Projectile>(false).Length;
            };

            try
            {
                // Outside FireRange: neither a projectile nor a presentation event may occur.
                yield return null;
                Assert.AreEqual(0, eventCount);
                Assert.AreEqual(0, poolObject.GetComponentsInChildren<Projectile>(false).Length);

                targetObject.transform.position = new Vector3(3f, 4f, 0f);
                enemyBody.linearVelocity = Vector2.right * 3f;
                Physics2D.SyncTransforms();
                yield return null;

                Assert.AreEqual(1, eventCount, "One valid volley must raise exactly one event.");
                Assert.AreEqual(expectedDirectionAtEvent.x, eventDirection.x, 0.001f);
                Assert.AreEqual(expectedDirectionAtEvent.y, eventDirection.y, 0.001f);
                Assert.AreEqual(1, projectilesAtEvent,
                    "The presentation event must run after the projectile has been spawned.");
                Assert.AreEqual(Vector2.zero, velocityAtEvent,
                    "The ranged attack must stop movement before the Attack event is delivered.");
                Assert.IsTrue(controller.IsRangedAttackMovementLocked,
                    "The movement lock must be active for the authored attack motion.");
                Assert.AreEqual(1, poolObject.GetComponentsInChildren<Projectile>(false).Length,
                    "One volley must still create exactly one projectile.");

                enemyBody.linearVelocity = Vector2.left * 3f;
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(Vector2.zero, enemyBody.linearVelocity,
                    "FixedUpdate must suppress chase velocity while the attack motion is locked.");

                yield return null;
                Assert.AreEqual(1, eventCount, "Cooldown must block duplicate events.");
                Assert.AreEqual(1, poolObject.GetComponentsInChildren<Projectile>(false).Length,
                    "The event hook must not add another projectile.");

                yield return new WaitForSeconds(0.12f);
                Assert.IsFalse(controller.IsRangedAttackMovementLocked,
                    "Movement must unlock when the configured attack-motion duration ends, not at projectile cooldown.");
            }
            finally
            {
                Object.Destroy(enemyObject);
                Object.Destroy(targetObject);
                Object.Destroy(poolObject);
                Object.Destroy(projectileTemplateObject);
                Object.Destroy(data);
            }
        }

        private static GameObject CreateProjectileTemplate()
        {
            var gameObject = new GameObject("AshCasterTestProjectileTemplate");
            gameObject.transform.position = new Vector3(1000f, 1000f, 0f);
            gameObject.AddComponent<SpriteRenderer>();
            Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            gameObject.AddComponent<Projectile>();
            return gameObject;
        }

        private static EnemyData NewRangedDefinition()
        {
            EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
            SetField(data, "maxHealth", 35f);
            SetField(data, "moveSpeed", 1.6f);
            SetField(data, "keepDistance", 6f);
            SetField(data, "fireRange", 8f);
            SetField(data, "projectileDamage", 16f);
            SetField(data, "projectileSpeed", 5f);
            SetField(data, "projectileCooldown", 3.2f);
            SetField(data, "rangedAttackMoveLockDuration", 0.1f);
            return data;
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }
    }
}
