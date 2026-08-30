using System.Collections;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenVeil.Tests.PlayMode
{
    public class EnemyVisibilityAggroPlayModeTests
    {
        [UnityTest]
        public IEnumerator Enemy_WaitsOffscreen_ThenAggrosVisible_AndAttacksOnlyWhileVisible()
        {
            var cameraObject = new GameObject("VisibilityAggroTestCamera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            var targetObject = new GameObject("VisibilityAggroTestTarget");
            Health targetHealth = targetObject.AddComponent<Health>();
            targetHealth.Configure(100f);

            var enemyObject = new GameObject("VisibilityAggroTestEnemy");
            enemyObject.SetActive(false);
            Rigidbody2D body = enemyObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            enemyObject.AddComponent<Health>().Configure(40f);
            EnemyController controller = enemyObject.AddComponent<EnemyController>();
            enemyObject.transform.position = new Vector3(0f, 7f, 0f);
            enemyObject.SetActive(true);

            EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
            SetField(data, "detectionRadius", 9f);
            SetField(data, "deaggroRadius", 12f);
            SetField(controller, "firstAttackDelay", 0.1f);
            controller.SetTarget(targetObject.transform, targetHealth);
            controller.ApplyDefinition(data);

            try
            {
                yield return null;
                yield return null;

                Assert.IsFalse(controller.IsInCombat,
                    "An enemy inside detection radius but outside the camera must remain idle.");

                enemyObject.transform.position = new Vector3(0f, 4f, 0f);
                Physics2D.SyncTransforms();
                yield return null;

                Assert.IsTrue(controller.IsInCombat,
                    "The enemy must engage once it enters the gameplay viewport with line of sight.");
                Assert.IsFalse(controller.CanStartAttack,
                    "The first attack must wait for the configured reaction delay.");

                yield return new WaitForSeconds(0.12f);
                Assert.IsTrue(controller.CanStartAttack,
                    "A visible engaged enemy may attack after its reaction delay.");

                enemyObject.transform.position = new Vector3(0f, 7f, 0f);
                Physics2D.SyncTransforms();
                yield return null;

                Assert.IsTrue(controller.IsInCombat,
                    "Leaving the viewport must not instantly erase an established chase.");
                Assert.IsFalse(controller.CanStartAttack,
                    "An engaged enemy outside the gameplay viewport must not begin an attack.");
            }
            finally
            {
                Object.Destroy(enemyObject);
                Object.Destroy(targetObject);
                Object.Destroy(cameraObject);
                Object.Destroy(data);
            }
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }
    }
}
