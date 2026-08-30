using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.Skills;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the save-restore contracts: ProgressionModel.LoadState clamping,
    /// SkillTreeModel.LoadPurchased ordering rules, and the SaveData JSON round trip.
    /// </summary>
    public class SaveModelTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        [Test]
        public void LoadState_RestoresValues_RaisesOnChangedButNoLevelUp()
        {
            var model = new ProgressionModel(8, 20, 10, 1);
            bool changed = false;
            int levelUps = 0;
            model.OnChanged += () => changed = true;
            model.OnLevelUp += _ => levelUps++;

            model.LoadState(3, 15, 2);

            Assert.AreEqual(3, model.Level);
            Assert.AreEqual(15, model.XpIntoLevel);
            Assert.AreEqual(2, model.SkillPoints);
            Assert.IsTrue(changed);
            Assert.AreEqual(0, levelUps);
        }

        [Test]
        public void LoadState_ClampsLevelXpAndPointsIntoValidRanges()
        {
            var model = new ProgressionModel(8, 20, 10, 1);

            model.LoadState(99, 9999, -5);
            Assert.AreEqual(8, model.Level);
            Assert.AreEqual(0, model.XpIntoLevel, "XP must read 0 at max level.");
            Assert.AreEqual(0, model.SkillPoints);

            model.LoadState(0, -10, 1);
            Assert.AreEqual(1, model.Level);
            Assert.AreEqual(0, model.XpIntoLevel);
            Assert.AreEqual(1, model.SkillPoints);
        }

        [Test]
        public void LoadState_ClampsXpBelowTheLevelThreshold()
        {
            var model = new ProgressionModel(8, 20, 10, 1);
            // XpToNext(2) = 30, so a corrupt/stale value must clamp to 29, never auto-level.
            model.LoadState(2, 9999, 0);
            Assert.AreEqual(2, model.Level);
            Assert.AreEqual(29, model.XpIntoLevel);
        }

        // The demo tree shape: a default-unlocked basic skill and one purchasable skill
        // with a single enhancement, mirroring SkillTreeModelTests.
        private SkillTreeModel NewTreeModel()
        {
            SkillData basic = TestAssetFactory.CreateSkillData(created, damage: 10f, cooldown: 0.5f);
            SkillData leap = TestAssetFactory.CreateSkillData(created, damage: 20f, cooldown: 4f);
            SkillTreeData tree = TestAssetFactory.CreateSkillTree(created,
                TestAssetFactory.CreateSkillNode("basic", basic, 0, unlockedByDefault: true,
                    TestAssetFactory.CreateEnhancement("basic.damage", SkillEnhancementEffect.DamagePercent, 25f)),
                TestAssetFactory.CreateSkillNode("leap", leap, 1, unlockedByDefault: false,
                    TestAssetFactory.CreateEnhancement("leap.damage", SkillEnhancementEffect.DamagePercent, 25f)));
            return new SkillTreeModel(tree);
        }

        [Test]
        public void LoadPurchased_RestoresEnhancementListedBeforeItsParent()
        {
            SkillTreeModel model = NewTreeModel();
            int restored = model.LoadPurchased(new[] { "leap.damage", "leap" });
            Assert.AreEqual(2, restored);
            Assert.IsTrue(model.IsPurchased("leap"));
            Assert.IsTrue(model.IsPurchased("leap.damage"));
        }

        [Test]
        public void LoadPurchased_SkipsUnknownAndAlreadyPurchasedIds()
        {
            SkillTreeModel model = NewTreeModel();
            int restored = model.LoadPurchased(new[] { "basic", "ghost.node", "leap" });
            Assert.AreEqual(1, restored, "basic is default-unlocked and ghost.node is unknown.");
            Assert.IsFalse(model.IsPurchased("ghost.node"));
        }

        [Test]
        public void PurchasedNodeIds_RoundTripThroughLoadPurchased()
        {
            SkillTreeModel source = NewTreeModel();
            Assert.IsTrue(source.Purchase("leap"));
            Assert.IsTrue(source.Purchase("leap.damage"));

            SkillTreeModel copy = NewTreeModel();
            copy.LoadPurchased(new List<string>(source.PurchasedNodeIds));

            foreach (string nodeId in source.PurchasedNodeIds)
            {
                Assert.IsTrue(copy.IsPurchased(nodeId), $"'{nodeId}' did not survive the round trip.");
            }
        }

        [Test]
        public void SaveData_JsonRoundTrip_PreservesAllFields()
        {
            var data = new SaveData
            {
                classKey = "class.ember_arcanist.name",
                level = 4,
                xpIntoLevel = 12,
                skillPoints = 3,
            };
            data.purchasedNodes.Add("leap");
            data.bagItemIds.Add("item.emberforged_blade");
            data.bagItemIds.Add("item.charred_seal_ring");
            data.equipped.Add(new EquippedEntry { slot = 2, itemId = "item.cinderhide_vest" });

            var parsed = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));

            Assert.AreEqual(SaveData.CurrentVersion, parsed.version);
            Assert.AreEqual("class.ember_arcanist.name", parsed.classKey);
            Assert.AreEqual(4, parsed.level);
            Assert.AreEqual(12, parsed.xpIntoLevel);
            Assert.AreEqual(3, parsed.skillPoints);
            CollectionAssert.AreEqual(new[] { "leap" }, parsed.purchasedNodes);
            CollectionAssert.AreEqual(new[] { "item.emberforged_blade", "item.charred_seal_ring" }, parsed.bagItemIds);
            Assert.AreEqual(1, parsed.equipped.Count);
            Assert.AreEqual(2, parsed.equipped[0].slot);
            Assert.AreEqual("item.cinderhide_vest", parsed.equipped[0].itemId);
        }

        [Test]
        public void SaveData_JsonRoundTrip_PreservesClearedBossIds()
        {
            var data = new SaveData { classKey = "class.ashbound_berserker.name" };
            data.clearedBossIds.Add("veilwarden");
            data.clearedBossIds.Add("ashqueen");

            var parsed = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));

            CollectionAssert.AreEqual(new[] { "veilwarden", "ashqueen" }, parsed.clearedBossIds);
        }

        [Test]
        public void SaveData_OldJsonWithoutClearedBossIds_LoadsAsEmptyList()
        {
            // A pre-gate save file (version 1) has no clearedBossIds field; it must still load,
            // leaving the new list empty rather than null, and must not bump/reject the version.
            const string legacyJson =
                "{\"version\":1,\"classKey\":\"class.ashbound_berserker.name\",\"level\":3," +
                "\"xpIntoLevel\":7,\"skillPoints\":2,\"purchasedNodes\":[],\"bagItemIds\":[],\"equipped\":[]}";

            var parsed = JsonUtility.FromJson<SaveData>(legacyJson);

            Assert.AreEqual(SaveData.CurrentVersion, parsed.version);
            Assert.AreEqual(3, parsed.level);
            Assert.IsNotNull(parsed.clearedBossIds, "Missing field must deserialize to an empty list, not null.");
            Assert.AreEqual(0, parsed.clearedBossIds.Count);
            Assert.AreEqual(-1f, parsed.currentHealth, "Old saves carry the -1 sentinel so restore falls back to full HP.");
            Assert.AreEqual(-1, parsed.potionCharges, "Old saves carry the -1 sentinel so restore falls back to full charges.");
        }

        [Test]
        public void SaveData_JsonRoundTrip_PreservesHealthAndCharges()
        {
            var data = new SaveData { currentHealth = 42.5f, potionCharges = 3 };

            var parsed = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));

            Assert.AreEqual(42.5f, parsed.currentHealth);
            Assert.AreEqual(3, parsed.potionCharges);
        }

        [Test]
        public void SetCurrentHealth_RestoresExactValueWithoutFullHealing()
        {
            var go = new GameObject("HealthHolder");
            created.Add(go);
            Health health = go.AddComponent<Health>();
            health.Configure(100f); // current = max = 100

            health.SetCurrentHealth(30f);
            Assert.AreEqual(30f, health.CurrentHealth, "Restore must keep the saved HP, not heal to full.");
            Assert.IsFalse(health.IsDead);

            health.SetCurrentHealth(999f);
            Assert.AreEqual(100f, health.CurrentHealth, "Restore must clamp to max HP.");
        }

        [Test]
        public void SetCharges_RestoresExactValueClampedToRange()
        {
            var go = new GameObject("FlaskHolder");
            created.Add(go);
            PotionFlask flask = go.AddComponent<PotionFlask>(); // RequireComponent adds Health

            flask.SetCharges(2);
            Assert.AreEqual(2, flask.Charges, "Restore must keep the saved charge count, not refill.");

            flask.SetCharges(999);
            Assert.AreEqual(flask.MaxCharges, flask.Charges, "Restore must clamp to MaxCharges.");

            flask.SetCharges(-5);
            Assert.AreEqual(0, flask.Charges, "Restore must clamp negatives to 0.");
        }

        [TestCase(5, 1f)]
        [TestCase(4, 0.8f)]
        [TestCase(3, 0.6f)]
        [TestCase(2, 0.4f)]
        [TestCase(1, 0.2f)]
        [TestCase(0, 0f)]
        public void PotionFlask_TotalFillNormalized_UsesOneFifthPerCharge(int charges, float expected)
        {
            var go = new GameObject("FlaskFillHolder");
            created.Add(go);
            PotionFlask flask = go.AddComponent<PotionFlask>();

            flask.SetCharges(charges);

            Assert.AreEqual(expected, flask.TotalFillNormalized, 0.0001f);
        }
    }
}
