using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.Skills;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the skill tree purchase rules and the enhancement resolve math.</summary>
    public class SkillTreeModelTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        // Builds the demo shape: a default-unlocked basic skill and a purchasable skill
        // with one damage and one cooldown enhancement.
        private SkillTreeModel NewModel(out SkillData basic, out SkillData leap)
        {
            basic = TestAssetFactory.CreateSkillData(created, damage: 10f, cooldown: 0.5f);
            leap = TestAssetFactory.CreateSkillData(created, damage: 20f, cooldown: 4f);

            SkillTreeData tree = TestAssetFactory.CreateSkillTree(created,
                TestAssetFactory.CreateSkillNode("basic", basic, 0, unlockedByDefault: true,
                    TestAssetFactory.CreateEnhancement("basic.damage", SkillEnhancementEffect.DamagePercent, 25f)),
                TestAssetFactory.CreateSkillNode("leap", leap, 1, unlockedByDefault: false,
                    TestAssetFactory.CreateEnhancement("leap.damage", SkillEnhancementEffect.DamagePercent, 25f),
                    TestAssetFactory.CreateEnhancement("leap.cooldown", SkillEnhancementEffect.CooldownReductionPercent, 25f)));

            return new SkillTreeModel(tree);
        }

        [Test]
        public void DefaultUnlockedSkill_IsUnlockedWithoutPurchase()
        {
            SkillTreeModel model = NewModel(out SkillData basic, out SkillData leap);
            Assert.IsTrue(model.IsSkillUnlocked(basic));
            Assert.IsFalse(model.IsSkillUnlocked(leap));
        }

        [Test]
        public void Enhancement_RequiresParentSkillUnlockedFirst()
        {
            SkillTreeModel model = NewModel(out _, out SkillData leap);

            Assert.IsFalse(model.CanPurchase("leap.damage", 99));

            Assert.IsTrue(model.Purchase("leap"));
            Assert.IsTrue(model.IsSkillUnlocked(leap));
            Assert.IsTrue(model.CanPurchase("leap.damage", 99));
        }

        [Test]
        public void Purchase_Twice_Fails()
        {
            SkillTreeModel model = NewModel(out _, out _);
            Assert.IsTrue(model.Purchase("leap"));
            Assert.IsFalse(model.Purchase("leap"));
        }

        [Test]
        public void CanPurchase_RespectsAvailablePoints()
        {
            SkillTreeModel model = NewModel(out _, out _);
            Assert.IsFalse(model.CanPurchase("leap", 0));
            Assert.IsTrue(model.CanPurchase("leap", 1));
        }

        [Test]
        public void GetCost_ReturnsCosts_AndMinusOneForUnknownNodes()
        {
            SkillTreeModel model = NewModel(out _, out _);
            Assert.AreEqual(0, model.GetCost("basic"));
            Assert.AreEqual(1, model.GetCost("leap"));
            Assert.AreEqual(1, model.GetCost("leap.cooldown"));
            Assert.AreEqual(-1, model.GetCost("does.not.exist"));
        }

        [Test]
        public void Resolve_AppliesPurchasedEnhancements()
        {
            SkillTreeModel model = NewModel(out _, out SkillData leap);
            model.Purchase("leap");
            model.Purchase("leap.damage");
            model.Purchase("leap.cooldown");

            ResolvedSkill resolved = model.Resolve(leap);
            Assert.AreEqual(25f, resolved.Damage, 0.001f);   // 20 * 1.25
            Assert.AreEqual(3f, resolved.Cooldown, 0.001f);  // 4 * 0.75
        }

        [Test]
        public void Resolve_IgnoresUnpurchasedEnhancements()
        {
            SkillTreeModel model = NewModel(out _, out SkillData leap);
            model.Purchase("leap");

            ResolvedSkill resolved = model.Resolve(leap);
            Assert.AreEqual(20f, resolved.Damage, 0.001f);
            Assert.AreEqual(4f, resolved.Cooldown, 0.001f);
        }

        [Test]
        public void Resolve_SkillOutsideTheTree_ReturnsRawValues()
        {
            SkillTreeModel model = NewModel(out _, out _);
            SkillData stranger = TestAssetFactory.CreateSkillData(created, damage: 7f, cooldown: 2f);

            ResolvedSkill resolved = model.Resolve(stranger);
            Assert.AreEqual(7f, resolved.Damage, 0.001f);
            Assert.AreEqual(2f, resolved.Cooldown, 0.001f);
        }
    }
}
