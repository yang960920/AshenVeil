using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Enemy;

namespace AshenVeil.Tests.EditMode
{
    public class EliteAuraVfxTests
    {
        private const string BurningWardenPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BurningWarden.asset";
        private const string CursedCaptainPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_CursedCaptain.asset";
        private const string EmberCrawlerPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_EmberCrawler.asset";

        [Test]
        public void ApplyDefinition_AddsVisualsOnlyToEliteInstances()
        {
            EnemyData burningWarden = AssetDatabase.LoadAssetAtPath<EnemyData>(BurningWardenPath);
            EnemyData normalEnemy = AssetDatabase.LoadAssetAtPath<EnemyData>(EmberCrawlerPath);
            Assert.IsNotNull(burningWarden);
            Assert.IsNotNull(normalEnemy);

            GameObject elite = CreateEnemy("Elite");
            GameObject normal = CreateEnemy("Normal");
            try
            {
                elite.GetComponent<EnemyController>().ApplyDefinition(burningWarden);
                normal.GetComponent<EnemyController>().ApplyDefinition(normalEnemy);

                var vfx = elite.GetComponent<EliteAuraVfx>();
                Assert.IsNotNull(vfx, "An elite definition must add the reusable aura presentation.");
                Assert.IsTrue(vfx.enabled);
                Transform root = elite.transform.Find("EliteAuraVFX");
                Assert.IsNotNull(root);
                Assert.IsNotNull(root.Find("GroundAura"));
                Assert.IsNotNull(root.Find("RotatingSigil"));
                Assert.IsNotNull(root.Find("PulseRing"));
                Assert.AreEqual(8, root.childCount,
                    "The VFX root must contain three shared layers and five motes.");
                Assert.IsNull(normal.GetComponent<EliteAuraVfx>(),
                    "Normal enemies must not receive an Update-driven elite component.");
            }
            finally
            {
                Object.DestroyImmediate(elite);
                Object.DestroyImmediate(normal);
            }
        }

        [Test]
        public void EliteProfiles_ReuseSpritesButKeepDistinctAbilityPalettes()
        {
            EnemyData burningWarden = AssetDatabase.LoadAssetAtPath<EnemyData>(BurningWardenPath);
            EnemyData cursedCaptain = AssetDatabase.LoadAssetAtPath<EnemyData>(CursedCaptainPath);
            Assert.IsNotNull(burningWarden);
            Assert.IsNotNull(cursedCaptain);

            GameObject ember = CreateEnemy("EmberElite");
            GameObject cursed = CreateEnemy("CursedElite");
            try
            {
                ember.GetComponent<EnemyController>().ApplyDefinition(burningWarden);
                cursed.GetComponent<EnemyController>().ApplyDefinition(cursedCaptain);

                SpriteRenderer emberGround = ember.transform
                    .Find("EliteAuraVFX/GroundAura").GetComponent<SpriteRenderer>();
                SpriteRenderer cursedGround = cursed.transform
                    .Find("EliteAuraVFX/GroundAura").GetComponent<SpriteRenderer>();
                Assert.AreSame(emberGround.sprite, cursedGround.sprite,
                    "Procedural textures must be cached and shared across elite instances.");
                Assert.Greater(emberGround.color.r, cursedGround.color.r,
                    "BurningWarden must use the warmer ember palette.");
                Assert.Greater(cursedGround.color.b, emberGround.color.b,
                    "CursedCaptain must use the violet support-aura palette.");

                foreach (Collider2D collider in ember.GetComponentsInChildren<Collider2D>())
                {
                    Assert.AreEqual(ember, collider.gameObject,
                        "Elite presentation children must never add gameplay colliders.");
                }
            }
            finally
            {
                Object.DestroyImmediate(ember);
                Object.DestroyImmediate(cursed);
            }
        }

        [Test]
        public void EliteAura_KeepsGroundIndicatorWithoutSchedulingPassivePulse()
        {
            EnemyData burningWarden = AssetDatabase.LoadAssetAtPath<EnemyData>(BurningWardenPath);
            Assert.IsNotNull(burningWarden);

            GameObject elite = CreateEnemy("EliteWithoutPassivePulse");
            try
            {
                elite.GetComponent<EnemyController>().ApplyDefinition(burningWarden);

                var vfx = elite.GetComponent<EliteAuraVfx>();
                Transform root = elite.transform.Find("EliteAuraVFX");
                SpriteRenderer groundAura = root.Find("GroundAura").GetComponent<SpriteRenderer>();
                SpriteRenderer pulseRing = root.Find("PulseRing").GetComponent<SpriteRenderer>();

                Assert.IsTrue(groundAura.enabled,
                    "The persistent elite ground indicator must remain visible.");
                Assert.IsFalse(pulseRing.enabled,
                    "Configuring an elite must not start or schedule a spreading pulse ring.");
                Assert.IsNull(typeof(EliteAuraVfx).GetField("passivePulseTimer",
                        BindingFlags.Instance | BindingFlags.NonPublic),
                    "EliteAuraVfx must not keep a periodic passive-pulse timer.");
            }
            finally
            {
                Object.DestroyImmediate(elite);
            }
        }

        [Test]
        public void AbilityPulse_StillDrivesAndCompletesPulseRing()
        {
            EnemyData burningWarden = AssetDatabase.LoadAssetAtPath<EnemyData>(BurningWardenPath);
            Assert.IsNotNull(burningWarden);

            GameObject elite = CreateEnemy("EliteAbilityPulse");
            try
            {
                elite.GetComponent<EnemyController>().ApplyDefinition(burningWarden);

                var vfx = elite.GetComponent<EliteAuraVfx>();
                SpriteRenderer pulseRing = elite.transform.Find("EliteAuraVFX/PulseRing")
                    .GetComponent<SpriteRenderer>();
                MethodInfo handleAbilityPulse = typeof(EliteAuraVfx).GetMethod(
                    "HandleAbilityPulse", BindingFlags.Instance | BindingFlags.NonPublic);
                MethodInfo updatePulse = typeof(EliteAuraVfx).GetMethod(
                    "UpdatePulse", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(handleAbilityPulse);
                Assert.IsNotNull(updatePulse);

                handleAbilityPulse.Invoke(vfx, null);
                Assert.IsTrue(pulseRing.enabled,
                    "A real EnemyPulse ability event must still start the large pulse ring.");

                updatePulse.Invoke(vfx, new object[] { 0.61f, 1f });
                Assert.IsFalse(pulseRing.enabled,
                    "The ability pulse ring must still turn itself off after its animation.");
            }
            finally
            {
                Object.DestroyImmediate(elite);
            }
        }

        private static GameObject CreateEnemy(string name)
        {
            var root = new GameObject(name);
            root.AddComponent<SpriteRenderer>();
            root.AddComponent<Rigidbody2D>().gravityScale = 0f;
            root.AddComponent<BoxCollider2D>();
            root.AddComponent<Health>();
            root.AddComponent<EnemyController>();
            root.AddComponent<EnemyPulse>();
            return root;
        }
    }
}
