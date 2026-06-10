using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Loot;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the weighted roll invariants. UnityEngine.Random is seeded per test via
    /// Random.InitState so the assertions are deterministic.
    /// </summary>
    public class LootRollerTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [SetUp]
        public void SetUp()
        {
            Random.InitState(12345);
        }

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        [Test]
        public void RollOne_NullTable_ReturnsNull()
        {
            Assert.IsNull(LootRoller.RollOne(null));
        }

        [Test]
        public void RollOne_EmptyTable_ReturnsNull()
        {
            LootTableData table = TestAssetFactory.CreateLootTable(created);
            Assert.IsNull(LootRoller.RollOne(table));
        }

        [Test]
        public void RollOne_AllZeroWeights_ReturnsNull()
        {
            ItemData item = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
            LootTableData table = TestAssetFactory.CreateLootTable(created,
                new LootTableData.Entry(item, 0));

            Assert.IsNull(LootRoller.RollOne(table));
        }

        [Test]
        public void RollOne_SingleEntry_AlwaysReturnsThatItem()
        {
            ItemData item = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
            LootTableData table = TestAssetFactory.CreateLootTable(created,
                new LootTableData.Entry(item, 100));

            for (int i = 0; i < 20; i++)
            {
                Assert.AreSame(item, LootRoller.RollOne(table));
            }
        }

        [Test]
        public void RollOne_SkipsNullItemEntries()
        {
            ItemData item = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
            LootTableData table = TestAssetFactory.CreateLootTable(created,
                new LootTableData.Entry(null, 100),
                new LootTableData.Entry(item, 1));

            for (int i = 0; i < 50; i++)
            {
                Assert.AreSame(item, LootRoller.RollOne(table));
            }
        }

        [Test]
        public void RollOne_ValidEntries_NeverReturnsNullAndHitsEveryItem()
        {
            ItemData a = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
            ItemData b = TestAssetFactory.CreateItem(created, EquipmentSlot.Armor);
            LootTableData table = TestAssetFactory.CreateLootTable(created,
                new LootTableData.Entry(a, 1),
                new LootTableData.Entry(b, 3));

            var seen = new HashSet<ItemData>();
            for (int i = 0; i < 200; i++)
            {
                ItemData rolled = LootRoller.RollOne(table);
                Assert.IsNotNull(rolled);
                seen.Add(rolled);
            }

            Assert.IsTrue(seen.Contains(a), "Weight-1 entry was never rolled in 200 tries.");
            Assert.IsTrue(seen.Contains(b), "Weight-3 entry was never rolled in 200 tries.");
        }
    }
}
