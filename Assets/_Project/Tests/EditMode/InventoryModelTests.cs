using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.Inventory;
using AshenVeil.Items;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the capped bag model and its OnChanged notification contract (consumed by the inventory UI).</summary>
    public class InventoryModelTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            TestAssetFactory.DestroyAll(created);
        }

        private ItemData NewItem()
        {
            return TestAssetFactory.CreateItem(created, EquipmentSlot.Weapon);
        }

        [Test]
        public void TryAdd_Null_ReturnsFalse()
        {
            var model = new InventoryModel(4);
            Assert.IsFalse(model.TryAdd(null));
            Assert.AreEqual(0, model.Count);
        }

        [Test]
        public void TryAdd_WhenFull_ReturnsFalse()
        {
            var model = new InventoryModel(1);
            Assert.IsTrue(model.TryAdd(NewItem()));
            Assert.IsFalse(model.TryAdd(NewItem()));
            Assert.AreEqual(1, model.Count);
        }

        [Test]
        public void Remove_NotPresent_ReturnsFalse()
        {
            var model = new InventoryModel(4);
            Assert.IsFalse(model.Remove(NewItem()));
        }

        [Test]
        public void OnChanged_FiresOnSuccessfulAddAndRemove()
        {
            var model = new InventoryModel(4);
            int changeCount = 0;
            model.OnChanged += () => changeCount++;

            ItemData item = NewItem();
            model.TryAdd(item);
            model.Remove(item);

            Assert.AreEqual(2, changeCount);
        }

        [Test]
        public void OnChanged_DoesNotFireOnFailedOperations()
        {
            var model = new InventoryModel(1);
            model.TryAdd(NewItem());

            int changeCount = 0;
            model.OnChanged += () => changeCount++;

            model.TryAdd(null);          // null input
            model.TryAdd(NewItem());     // full bag
            model.Remove(NewItem());     // not present

            Assert.AreEqual(0, changeCount);
        }

        [Test]
        public void Clear_FiresOnlyWhenSomethingWasRemoved()
        {
            var model = new InventoryModel(4);
            int changeCount = 0;
            model.OnChanged += () => changeCount++;

            model.Clear();
            Assert.AreEqual(0, changeCount);

            model.TryAdd(NewItem());
            model.Clear();
            Assert.AreEqual(2, changeCount); // one for the add, one for the clear
            Assert.AreEqual(0, model.Count);
        }
    }
}
