using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace AshenVeil.Tests.EditMode
{
    public sealed class AshenImprintTests
    {
        private AshenImprintCatalog catalog;
        private SaveRegistry registry;
        private string root;
        private ItemData[] relics;
        private EnemyData normal, elite;
        private IReadOnlyList<AshenImprintDefinition> Definitions => catalog.Definitions;
        private AshenImprintModel Model(AshenImprintState state = null) => new AshenImprintModel(Definitions, state);
        private AshenImprintModel Eligible() => Model(new AshenImprintState {
            migrationVersion = 1, normalKills = 100, specificEnemyKills = 30, eliteKills = 20
        });

        [SetUp]
        public void Setup()
        {
            catalog = Resources.Load<AshenImprintCatalog>("AshenImprints");
            Assert.NotNull(catalog);
            registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>("Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            relics = registry.Items.Where(i => i != null && i.Rarity == ItemRarity.Relic).ToArray();
            normal = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/_Project/ScriptableObjects/Enemies/EnemyData_HollowThrall.asset");
            elite = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/_Project/ScriptableObjects/Enemies/EnemyData_BurningWarden.asset");
            root = Path.Combine(Path.GetTempPath(), "AshenVeilImprintTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }

        [Test]
        public void Catalog_HasSevenUniqueConditions_SmallBonuses_AndSixValidRelics()
        {
            Assert.That(Definitions.Count, Is.EqualTo(7));
            Assert.That(Definitions.Select(d => d.id).Distinct().Count(), Is.EqualTo(7));
            Assert.That(Definitions.Select(d => d.condition).Distinct().Count(), Is.EqualTo(7));
            Assert.That(Definitions.Select(d => d.target), Is.EqualTo(new[] {100, 30, 20, 8, 3, 1, 6}));
            Assert.NotNull(Definitions[1].enemy);
            Assert.That(Definitions[5].bossId, Is.EqualTo("veilwarden"));
            Assert.That(relics.Length, Is.EqualTo(6));
            Assert.That(relics.Select(i => i.ItemId).Distinct().Count(), Is.EqualTo(6));
            Assert.That(relics.All(i => i.Icon != null && registry.FindItem(i.ItemId) == i), Is.True);
            Assert.That(Definitions.Where(d => d.bonus.StatType == StatType.AttackPower).Sum(d => d.bonus.Value), Is.EqualTo(6));
            Assert.That(Definitions.Where(d => d.bonus.StatType == StatType.AttackPower).All(d => d.bonusOperation == AshenVeil.Passives.PassiveModifierOperation.PercentAdd), Is.True);
            Assert.That(Definitions.Where(d => d.bonus.StatType == StatType.MaxHP).Sum(d => d.bonus.Value), Is.EqualTo(10));
            Assert.That(Definitions.Where(d => d.bonus.StatType == StatType.Defense).Sum(d => d.bonus.Value), Is.EqualTo(2));
        }

        [Test]
        public void NinetyNineToOneHundred_DuplicateReceiptAndLaterKills_DoNotStack()
        {
            var model = Model(new AshenImprintState { normalKills = 99 });
            int bonusChanges = 0;
            model.OnBonusesChanged += () => bonusChanges++;
            Assert.That(model.Progress(Definitions[0]), Is.EqualTo(99));
            Assert.That(model.Bonuses(), Is.Empty);
            model.RecordKill(normal, 1);
            model.RecordKill(normal, 1);
            for (ulong i = 2; i < 500; i++) model.RecordKill(normal, i);
            Assert.That(model.Progress(Definitions[0]), Is.EqualTo(100));
            Assert.That(bonusChanges, Is.EqualTo(1));
            Assert.That(model.Bonuses().Sum(b => b.Value), Is.EqualTo(3));
            var restored = Model(JsonUtility.FromJson<AshenImprintState>(JsonUtility.ToJson(model.Snapshot())));
            restored.RecordKill(normal, 1);
            Assert.That(restored.Bonuses().Sum(b => b.Value), Is.EqualTo(3));
        }

        [Test]
        public void EnemyClassification_UsesAssetReferenceAndEliteFlag()
        {
            var model = Model();
            model.RecordKill(normal, 1);
            model.RecordKill(Definitions[1].enemy, 2);
            model.RecordKill(elite, 3);
            model.RecordKill(elite, 3);
            model.RecordKill(null, 4);
            var state = model.Snapshot();
            Assert.That(state.normalKills, Is.EqualTo(2));
            Assert.That(state.specificEnemyKills, Is.EqualTo(1));
            Assert.That(state.eliteKills, Is.EqualTo(1));
        }

        [Test]
        public void CollectionIds_RemainDistinct_AcrossDiscardRestoreAndMigration()
        {
            var model = Model();
            model.Migrate(new[] { "sword", "sword", "armor" }, new[] { "r1", "r1" }, new[] { "veilwarden" });
            model.Migrate(new[] { "untrusted.later" }, new[] { "untrusted.later" }, null);
            model.RecordEquipment("sword"); model.RecordEquipment("armor"); model.RecordEquipment("ring");
            model.RecordRune("r1"); model.RecordRune("r2");
            model.RecordEquipment(""); model.RecordRune(null);
            var restored = Model(JsonUtility.FromJson<AshenImprintState>(JsonUtility.ToJson(model.Snapshot())));
            restored.Migrate(Array.Empty<string>(), Array.Empty<string>(), null);
            restored.RecordEquipment("sword"); restored.RecordRune("r1");
            Assert.That(restored.Snapshot().equipmentIds, Is.EquivalentTo(new[] { "sword", "armor", "ring" }));
            Assert.That(restored.Snapshot().runeIds, Is.EquivalentTo(new[] { "r1", "r2" }));
            Assert.That(restored.Snapshot().normalKills, Is.Zero);
            Assert.That(restored.IsComplete(Definitions[5].id), Is.True);
            Assert.That(Model().Snapshot().equipmentIds, Is.Empty, "Another character owns a separate ledger.");
        }

        [Test]
        public void Milestone_RequiresThreeDifferentCompletedImprints()
        {
            var model = Model(new AshenImprintState { normalKills = 100, specificEnemyKills = 30 });
            var bag = new InventoryModel();
            Assert.That(model.TryClaim(bag, relics, "scope", () => true, out _), Is.EqualTo(ImprintClaimResult.Locked));
            model.RecordBoss("veilwarden");
            model.RecordBoss("veilwarden");
            Assert.That(model.CompletedCount, Is.EqualTo(3));
            Assert.That(model.CanClaim, Is.True);
        }

        [Test]
        public void Claim_AtomicSnapshot_ReentrantClicks_NewCollection_AndReloadAgree()
        {
            var model = Eligible();
            var bag = new InventoryModel();
            string path = Path.Combine(root, "character.json");
            int writes = 0, acquisitions = 0;
            Func<bool> save = null;
            save = () => {
                writes++;
                Assert.That(model.TryClaim(bag, relics, "scope", save, out _), Is.EqualTo(ImprintClaimResult.Busy));
                var data = new SaveData { ashenImprints = model.Snapshot(), bagItemIds = bag.Items.Select(i => i.ItemId).ToList() };
                Assert.That(data.ashenImprints.rewardClaimed, Is.EqualTo(writes == 2));
                Assert.That(data.bagItemIds.Count, Is.EqualTo(writes == 2 ? 1 : 0));
                return AtomicJsonFile.Write(path, JsonUtility.ToJson(data));
            };
            bag.OnItemAdded += item => {
                acquisitions++;
                Assert.That(model.Claimed, Is.True);
                model.RecordEquipment(item.ItemId);
                Assert.That(model.TryClaim(bag, relics, "scope", save, out _), Is.EqualTo(ImprintClaimResult.Busy));
            };
            Assert.That(model.TryClaim(bag, relics, "scope", save, out ItemData received), Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(model.TryClaim(bag, relics, "scope", save, out _), Is.EqualTo(ImprintClaimResult.AlreadyClaimed));
            Assert.That(writes, Is.EqualTo(2)); Assert.That(acquisitions, Is.EqualTo(1));
            Assert.That(bag.Count, Is.EqualTo(1));
            Assert.That(model.Snapshot().equipmentIds, Does.Contain(received.ItemId));
            var disk = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            var reload = Model(disk.ashenImprints);
            Assert.That(reload.Claimed, Is.True);
            Assert.That(disk.bagItemIds, Is.EqualTo(new[] { reload.RewardItemId }));
            Assert.That(reload.RewardItemId, Is.EqualTo(received.ItemId));
        }

        [Test]
        public void RewardCanFinishEquipmentImprint_BonusAndCollectionCommitTogether()
        {
            var model = Eligible();
            // Force the one remaining kind to be the awarded Relic.
            for (int i = 0; i < 7; i++) model.RecordEquipment("owned." + i);
            int bonuses = 0;
            model.OnBonusesChanged += () => bonuses++;
            AshenImprintState disk = null;
            Assert.That(model.TryClaim(new InventoryModel(), relics, "collection", () => { disk = model.Snapshot(); return true; }, out _),
                Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(model.CompletedCount, Is.EqualTo(4));
            Assert.That(bonuses, Is.EqualTo(1));
            Assert.That(disk.completedIds, Does.Contain(Definitions[3].id));
            Assert.That(disk.equipmentIds.Count, Is.EqualTo(8));
        }

        [Test]
        public void FullBagAndEmptyPool_DoNotConsumeOrDraw()
        {
            var model = Eligible();
            int writes = 0;
            Assert.That(model.TryClaim(new InventoryModel(0), relics, "scope", () => { writes++; return true; }, out _),
                Is.EqualTo(ImprintClaimResult.BagFull));
            Assert.That(model.TryClaim(new InventoryModel(), Array.Empty<ItemData>(), "scope", () => { writes++; return true; }, out _),
                Is.EqualTo(ImprintClaimResult.NoPool));
            Assert.That(model.Claimed, Is.False);
            Assert.That(model.RewardItemId, Is.Empty);
            Assert.That(writes, Is.Zero);
            Assert.That(model.TryClaim(new InventoryModel(), relics, "scope", () => true, out _), Is.EqualTo(ImprintClaimResult.Success));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void SaveFailure_PreservesExactTicket_RollsBackOnlyStagedAward_AndCanRestart(int failedWrite)
        {
            var model = Eligible();
            var bag = new InventoryModel();
            bag.TryAdd(relics[0]); // existing identical items must not be removed by rollback
            int writes = 0, events = 0;
            bag.OnItemAdded += _ => events++;
            string path = Path.Combine(root, "character.json");
            SaveData initial = new SaveData { ashenImprints = model.Snapshot(), bagItemIds = new List<string> { relics[0].ItemId } };
            Assert.That(AtomicJsonFile.Write(path, JsonUtility.ToJson(initial)), Is.True);
            // An actual filesystem failure: a regular file cannot serve as a directory.
            string blocker = Path.Combine(root, "blocker");
            File.WriteAllText(blocker, "occupied");
            Assert.That(model.TryClaim(bag, relics, "stable-character", () => {
                writes++;
                return AtomicJsonFile.Write(writes == failedWrite ? Path.Combine(blocker, "bad.json") : path,
                    JsonUtility.ToJson(new SaveData { ashenImprints = model.Snapshot(), bagItemIds = bag.Items.Select(i => i.ItemId).ToList() }));
            }, out _), Is.EqualTo(ImprintClaimResult.SaveFailed));
            string ticket = model.RewardItemId;
            Assert.That(ticket, Is.Not.Empty);
            Assert.That(model.Claimed, Is.False);
            Assert.That(bag.Items, Is.EqualTo(new[] { relics[0] }));
            Assert.That(events, Is.Zero);
            Assert.That(model.Snapshot().equipmentIds, Is.Empty);
            var disk = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            Assert.That(disk.ashenImprints.rewardClaimed, Is.False);
            Assert.That(disk.bagItemIds, Is.EqualTo(initial.bagItemIds));
            var restarted = Model(disk.ashenImprints);
            Assert.That(restarted.TryClaim(bag, relics.Reverse(), "stable-character", () => true, out ItemData received),
                Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(received.ItemId, Is.EqualTo(ticket), "Even a failed first reservation cannot reroll on restart.");
            Assert.That(bag.Count, Is.EqualTo(2));
        }

        [Test]
        public void RemovedReservedItemAndThrowingSave_NeverRerollOrConsume()
        {
            var model = Eligible();
            var bag = new InventoryModel();
            Assert.That(model.TryClaim(bag, relics, "scope", () => throw new IOException(), out _), Is.EqualTo(ImprintClaimResult.SaveFailed));
            string ticket = model.RewardItemId;
            Assert.That(model.TryClaim(bag, relics.Where(i => i.ItemId != ticket), "scope", () => true, out _), Is.EqualTo(ImprintClaimResult.NoPool));
            Assert.That(model.RewardItemId, Is.EqualTo(ticket));
            Assert.That(model.Claimed, Is.False); Assert.That(bag.Count, Is.Zero);
        }

        [Test]
        public void StableDraw_UsesEntireUniformPool_AndIgnoresDuplicateRegistryEntries()
        {
            int[] counts = new int[6];
            for (int i = 0; i < 6000; i++) counts[AshenImprintModel.StableUniformIndex(i.ToString("x32"), 6)]++;
            Assert.That(counts.All(n => n > 850 && n < 1150), Is.True, string.Join(",", counts));
            var a = Eligible(); var b = Eligible();
            a.TryClaim(new InventoryModel(), relics, "same", () => true, out ItemData first);
            b.TryClaim(new InventoryModel(), relics.Concat(relics).Reverse(), "same", () => true, out ItemData second);
            Assert.That(second, Is.SameAs(first));
        }

        [Test]
        public void OldSave_MissingField_ZeroKillsAndIdempotentMigration()
        {
            var save = JsonUtility.FromJson<SaveData>("{\"version\":1,\"level\":40,\"bagItemIds\":[\"a\",\"a\"]}");
            // JsonUtility may materialize an empty serializable object for an absent field.
            Assert.That(save.ashenImprints == null || save.ashenImprints.migrationVersion == 0, Is.True);
            var model = Model(save.ashenImprints);
            model.Migrate(save.bagItemIds, null, new[] { "veilwarden" });
            var snapshot = model.Snapshot();
            Assert.That(snapshot.normalKills + snapshot.specificEnemyKills + snapshot.eliteKills, Is.Zero);
            Assert.That(snapshot.equipmentIds, Is.EqualTo(new[] { "a" }));
            Assert.That(snapshot.migrationVersion, Is.EqualTo(1));
            Assert.That(snapshot.rewardClaimed, Is.False);
        }

        [Test]
        public void EveryUiString_HasFiveLocalesAndValidFormatPlaceholders()
        {
            string[] keys = UiTextSource.SourceEntries.Keys.Where(k => k.StartsWith("ui.imprint.", StringComparison.Ordinal)).ToArray();
            Assert.That(keys.Length, Is.EqualTo(32));
            foreach (string locale in new[] { "en", "ko", "ja", "zh-Hans", "zh-Hant" })
            {
                var table = AssetDatabase.LoadAssetAtPath<StringTable>("Assets/_Project/ScriptableObjects/Localization/Tables/UI_Text_" + locale + ".asset");
                foreach (string key in keys)
                {
                    var entry = table.GetEntry(key);
                    Assert.NotNull(entry, locale + ":" + key);
                    Assert.That(entry.LocalizedValue, Is.Not.Empty);
                    Assert.DoesNotThrow(() => string.Format(entry.LocalizedValue, 1, 3));
                }
                Assert.That(string.Format(table.GetEntry("ui.imprint.progress").LocalizedValue, 0, 3), Is.EqualTo("0/3"));
            }
        }
    }
}
