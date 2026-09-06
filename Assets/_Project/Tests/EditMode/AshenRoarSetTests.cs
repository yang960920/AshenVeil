using System;
using System.Linq;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Passives;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace AshenVeil.Tests.EditMode
{
    public sealed class AshenRoarSetTests
    {
        private ItemSetData SetData => Resources.Load<ItemSetData>("Set_AshenRoar");

        [Test]
        public void Catalog_ThirtyRegisteredItems_SixSetSlots_AndUnchangedRelicRewardPool()
        {
            var registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>("Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            Assert.That(registry.Items.Count, Is.EqualTo(30));
            Assert.That(registry.Items.Select(i => i.ItemId).Distinct().Count(), Is.EqualTo(30));
            Assert.That(registry.Items.Count(i => i.Rarity == ItemRarity.Relic), Is.EqualTo(6));
            Assert.That(SetData.Members.Count, Is.EqualTo(6));
            Assert.That(SetData.Members.Select(i => i.EquipmentSlot).Distinct().Count(), Is.EqualTo(6));
            Assert.That(SetData.Thresholds.Select(t => t.pieces), Is.EqualTo(new[] {2, 4, 6}));
            Assert.That(SetData.ShoutSkill.BuffAttackPower, Is.EqualTo(10));
            Assert.That(SetData.ShoutSkill.BuffDuration, Is.EqualTo(6));
            foreach (var item in SetData.Members)
            {
                Assert.That(registry.FindItem(item.ItemId), Is.SameAs(item));
                Assert.That(item.ItemSet, Is.SameAs(SetData));
                Assert.That(item.Rarity, Is.EqualTo(ItemRarity.Rare));
                Assert.That(item.Icon, Is.Not.Null, "Existing icon is an explicit temporary placeholder.");
                Assert.That(item.Icon.rect.width, Is.EqualTo(64));
                Assert.That(RarityColors.Get(item), Is.EqualTo(RarityColors.SetColor));
            }
        }

        [Test]
        public void ThresholdsAreCumulative_AndUnequipAndDuplicateIdsRemoveOnlyTheirBenefits()
        {
            var worn = new EquipmentSet();
            for (int i = 0; i < 6; i++)
            {
                worn.Equip(SetData.Members[i]);
                worn.Equip(SetData.Members[i]); // same slot must never count twice
                int count = i + 1;
                Assert.That(worn.CountSetPieces(SetData), Is.EqualTo(count));
                Assert.That(worn.ExperienceBonusPercent, Is.EqualTo(count >= 2 ? 5 : 0));
                var shout = worn.GetShoutBonus(SetData.ShoutSkill);
                Assert.That(shout.PowerPercent, Is.EqualTo(count >= 4 ? 25 : 0));
                Assert.That(shout.DurationPercent, Is.EqualTo(count >= 6 ? 50 : 0));
            }
            var other = AssetDatabase.LoadAssetAtPath<AshenVeil.Skills.SkillData>("Assets/_Project/ScriptableObjects/Skills/Skill_RuinLeap.asset");
            Assert.That(worn.GetShoutBonus(other).PowerPercent, Is.Zero);
            Assert.That(worn.GetShoutBonus(other).DurationPercent, Is.Zero);
            var duplicateId = UnityEngine.Object.Instantiate(SetData.Members[5]);
            try
            {
                typeof(ItemData).GetField("itemId", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(duplicateId, SetData.Members[0].ItemId);
                worn.Equip(duplicateId);
                Assert.That(worn.CountSetPieces(SetData), Is.EqualTo(5));
                Assert.That(worn.GetShoutBonus(SetData.ShoutSkill).DurationPercent, Is.Zero);
                worn.Unequip(EquipmentSlot.Ring);
                worn.Unequip(EquipmentSlot.Amulet);
                worn.Unequip(EquipmentSlot.Boots);
                Assert.That(worn.ExperienceBonusPercent, Is.EqualTo(5));
                Assert.That(worn.GetShoutBonus(SetData.ShoutSkill).PowerPercent, Is.Zero);
            }
            finally { UnityEngine.Object.DestroyImmediate(duplicateId); }
        }

        [Test]
        public void PercentImprints_SumWithPassives_AfterAllFlatBonuses_WithoutCompounding()
        {
            var catalog = Resources.Load<AshenImprintCatalog>("AshenImprints");
            var model = new AshenImprintModel(catalog.Definitions, new AshenImprintState {
                normalKills = 100, runeIds = new System.Collections.Generic.List<string> { "a", "b", "c" }
            });
            var passives = PassiveEffectSet.FromModifiers(new[] {
                new PassiveStatModifier(StatType.AttackPower, PassiveModifierOperation.Flat, 5),
                new PassiveStatModifier(StatType.AttackPower, PassiveModifierOperation.PercentAdd, 20)
            });
            for (int i = 0; i < 10; i++)
            {
                var stats = CombatStats.FromBase(140, 5, 120);
                passives.ApplyTo(stats, null, 0, model.Bonuses());
                Assert.That(stats.Get(StatType.AttackPower), Is.EqualTo(157.5f).Within(.001f)); // (120 + 5) * (1 + .20 + .06)
            }
        }

        [Test]
        public void FractionalExperience_SmallKillsAndSaveRoundTripStillAwardExactlyFivePercent()
        {
            double fraction = 0;
            int xp = 0;
            for (int i = 0; i < 10; i++) xp += ExperienceBonus.Apply(1, 5, ref fraction);
            Assert.That(xp, Is.EqualTo(10));
            var save = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(new SaveData { experienceBonusRemainder = fraction }));
            fraction = save.experienceBonusRemainder;
            for (int i = 0; i < 10; i++) xp += ExperienceBonus.Apply(1, 5, ref fraction);
            Assert.That(xp, Is.EqualTo(21));
            Assert.That(fraction, Is.EqualTo(0).Within(1e-8));
            Assert.That(ExperienceBonus.Apply(100, 0, ref fraction), Is.EqualTo(100));
            Assert.That(ExperienceBonus.Apply(100, 5, ref fraction), Is.EqualTo(105));
        }

        [Test]
        public void SetTooltip_ReportsAllMembersAndThreeThresholds_AndEveryKeyHasFiveLocales()
        {
            var worn = new EquipmentSet();
            foreach (var item in SetData.Members) worn.Equip(item);
            string text = ItemSetTooltip.Build(SetData, worn);
            Assert.That(text, Does.Contain("(6/6)"));
            foreach (var item in SetData.Members) Assert.That(text, Does.Contain(UiTextSource.Get(item.DisplayNameKey)));
            Assert.That(text, Does.Contain("25%"));
            Assert.That(text, Does.Contain("50%"));
            string[] keys = UiTextSource.SourceEntries.Keys.Where(k => k.StartsWith("ui.set.") || k == "ui.rarity.set"
                || k.StartsWith("item.ashen_roar_") || k == "ui.imprint.bonus_percent").ToArray();
            Assert.That(keys.Length, Is.EqualTo(20));
            foreach (string locale in new[] { "en", "ko", "ja", "zh-Hans", "zh-Hant" })
                foreach (string key in keys)
                {
                    var table = AssetDatabase.LoadAssetAtPath<StringTable>("Assets/_Project/ScriptableObjects/Localization/Tables/"
                        + UiTextSource.GetTableName(key) + "_" + locale + ".asset");
                    Assert.That(table.GetEntry(key), Is.Not.Null, locale + ":" + key);
                    Assert.DoesNotThrow(() => string.Format(table.GetEntry(key).LocalizedValue, 1, 2, 3));
                }
        }
    }
}
