using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Items;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the plain C# equipment model: one item per slot, swap semantics, effective stats.</summary>
    public class EquipmentSetTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        [Test]
        public void Equip_IntoEmptySlot_ReturnsNullAndStoresItem()
        {
            var set = new EquipmentSet();
            ItemData blade = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);

            Assert.IsNull(set.Equip(blade));
            Assert.AreSame(blade, set.Get(EquipmentSlot.Weapon));
        }

        [Test]
        public void Equip_OccupiedSlot_ReturnsPreviousItem()
        {
            var set = new EquipmentSet();
            ItemData first = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
            ItemData second = TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);

            set.Equip(first);
            ItemData previous = set.Equip(second);

            Assert.AreSame(first, previous);
            Assert.AreSame(second, set.Get(EquipmentSlot.Weapon));
        }

        [Test]
        public void Equip_Null_IsNoOp()
        {
            var set = new EquipmentSet();
            Assert.IsNull(set.Equip(null));
            Assert.IsNull(set.Get(EquipmentSlot.Weapon));
        }

        [Test]
        public void Unequip_EmptySlot_ReturnsNull()
        {
            var set = new EquipmentSet();
            Assert.IsNull(set.Unequip(EquipmentSlot.Ring));
        }

        [Test]
        public void Unequip_OccupiedSlot_ReturnsItemAndEmptiesSlot()
        {
            var set = new EquipmentSet();
            ItemData armor = TestAssetFactory.CreateItem(created, EquipmentSlot.Armor);
            set.Equip(armor);

            Assert.AreSame(armor, set.Unequip(EquipmentSlot.Armor));
            Assert.IsNull(set.Get(EquipmentSlot.Armor));
        }

        [Test]
        public void BuildEffectiveStats_AppliesEveryEquippedItemOnAClone()
        {
            var set = new EquipmentSet();
            set.Equip(TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon,
                new StatModifier(StatType.AttackPower, 5f)));
            set.Equip(TestAssetFactory.CreateItem(created, EquipmentSlot.Armor,
                new StatModifier(StatType.Defense, 3f),
                new StatModifier(StatType.MaxHP, 20f)));

            CombatStats baseStats = CombatStats.FromBase(140f, 5f, 12f);
            CombatStats effective = set.BuildEffectiveStats(baseStats);

            Assert.AreEqual(17f, effective.Get(StatType.AttackPower));
            Assert.AreEqual(3f, effective.Get(StatType.Defense));
            Assert.AreEqual(160f, effective.Get(StatType.MaxHP));
            // The base container must stay untouched (clone semantics).
            Assert.AreEqual(12f, baseStats.Get(StatType.AttackPower));
            Assert.AreEqual(0f, baseStats.Get(StatType.Defense));
        }

        [Test]
        public void BuildEffectiveStats_NullBase_StartsFromEmptyStats()
        {
            var set = new EquipmentSet();
            set.Equip(TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon,
                new StatModifier(StatType.AttackPower, 5f)));

            CombatStats effective = set.BuildEffectiveStats(null);

            Assert.AreEqual(5f, effective.Get(StatType.AttackPower));
        }
    }
}
