using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using AshenVeil.Enemy;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Save;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Mechanical stage-5 preflight. These fixed-seed checks validate the configured math and
    /// telemetry wiring; they deliberately do not replace the owner's final two-hour live run.
    /// </summary>
    public class Stage5BalanceValidationTests
    {
        [Test]
        public void EquipmentCatalog_HasSixItemsInEveryRarityTier()
        {
            SaveRegistry registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(
                "Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            Assert.NotNull(registry);
            foreach (ItemRarity rarity in Enum.GetValues(typeof(ItemRarity)))
            {
                Assert.AreEqual(6, registry.Items.Count(item => item != null && item.Rarity == rarity),
                    rarity.ToString());
            }
        }

        [TestCase("EarlyNormal", 0.010f, 0.001f, 800, 180, 18, 2, 1001)]
        [TestCase("MidNormal", 0.015f, 0.002f, 650, 300, 45, 5, 2002)]
        [TestCase("LateNormal", 0.025f, 0.004f, 500, 350, 130, 20, 3003)]
        [TestCase("Elite", 0.120f, 0.040f, 200, 420, 330, 50, 4004)]
        [TestCase("Boss", 1.000f, 0.200f, 0, 0, 850, 150, 5005)]
        public void FixedSeedDropDistributions_TrackEveryConfiguredProfile(string profileName,
            float equipmentChance, float runeChance, int common, int magic, int rare, int relic,
            int seed)
        {
            DropProfileData profile = AssetDatabase.LoadAssetAtPath<DropProfileData>(
                $"Assets/_Project/ScriptableObjects/Balance/DropProfiles/DropProfile_{profileName}.asset");
            Assert.NotNull(profile);

            const int rolls = 100000;
            var gateRng = new System.Random(seed);
            int equipmentWins = 0;
            int runeWins = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (DropResolver.RollEquipmentGate(profile, gateRng)) equipmentWins++;
                if (DropResolver.RollRuneGate(profile, gateRng)) runeWins++;
            }

            Assert.That(equipmentWins / (float)rolls,
                Is.EqualTo(equipmentChance).Within(GateTolerance(equipmentChance)),
                profileName + " equipment gate");
            Assert.That(runeWins / (float)rolls,
                Is.EqualTo(runeChance).Within(GateTolerance(runeChance)),
                profileName + " rune gate");

            int[] expectedWeights = { common, magic, rare, relic };
            int totalWeight = expectedWeights.Sum();
            int[] actual = new int[4];
            var rarityRng = new System.Random(seed + 77);
            for (int i = 0; i < rolls; i++)
            {
                Assert.IsTrue(DropResolver.TryRollRarity(profile, rarityRng, out ItemRarity rarity));
                actual[(int)rarity]++;
            }

            for (int tier = 0; tier < actual.Length; tier++)
            {
                float expectedRate = expectedWeights[tier] / (float)totalWeight;
                Assert.That(actual[tier] / (float)rolls,
                    Is.EqualTo(expectedRate).Within(0.008f),
                    profileName + " " + ((ItemRarity)tier));
            }
        }

        [Test]
        public void XpRewards_RiseAcrossEarlyMidLateEliteAndBossTiers()
        {
            float early = AverageXp("HollowThrall", "RotHound");
            float mid = AverageXp("EmberCrawler", "BoneArcher");
            float late = AverageXp("AshCaster", "GraveBrute");
            float elite = AverageXp("CursedCaptain", "BurningWarden");

            GameObject boss = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab");
            Assert.NotNull(boss);
            XpReward bossReward = boss.GetComponent<XpReward>();
            Assert.NotNull(bossReward);

            Assert.Less(early, mid);
            Assert.Less(mid, late);
            Assert.Less(late, elite);
            var serializedBossReward = new SerializedObject(bossReward);
            Assert.AreEqual(150, serializedBossReward.FindProperty("xpAmount").intValue);
        }

        [Test]
        public void PlayerPrefab_HasLiveRunTelemetryRecorder()
        {
            GameObject player = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Player/Player.prefab");
            Assert.NotNull(player);
            Assert.NotNull(player.GetComponent<RunTelemetryRecorder>());
        }

        [Test]
        public void Level50Curve_RequiresExactly8036XpAndGrants49Points()
        {
            var model = new ProgressionModel(50, 20, 6, 1);
            model.AddXp(8035);
            Assert.AreEqual(49, model.Level);
            model.AddXp(1);
            Assert.AreEqual(50, model.Level);
            Assert.AreEqual(49, model.SkillPoints);
        }

        private static float GateTolerance(float chance)
        {
            return Mathf.Max(0.0015f, chance * 0.08f);
        }

        private static float AverageXp(params string[] names)
        {
            return (float)names.Select(name => AssetDatabase.LoadAssetAtPath<EnemyData>(
                    $"Assets/_Project/ScriptableObjects/Enemies/EnemyData_{name}.asset"))
                .Select(data =>
                {
                    Assert.NotNull(data);
                    return data.XpReward;
                })
                .Average();
        }
    }
}
