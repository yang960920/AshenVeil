using System;
using System.Collections.Generic;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// Plain C# bag-style inventory: a capped list of ItemData references.
    /// Grid layout, sorting, and stacking are intentionally out of scope for the foundation.
    ///
    /// Use the Inventory MonoBehaviour to attach this to a Player GameObject; the model itself
    /// stays Unity-free so it can be exercised from EditMode tests or save data.
    /// </summary>
    public class InventoryModel
    {
        /// <summary>Default capacity used when no explicit capacity is provided.</summary>
        public const int DefaultCapacity = 24;

        private readonly List<ItemData> items;
        private readonly int capacity;

        public InventoryModel(int capacity = DefaultCapacity)
        {
            this.capacity = capacity < 0 ? 0 : capacity;
            items = new List<ItemData>(this.capacity);
        }

        public int Capacity => capacity;
        public int Count => items.Count;
        public bool IsFull => items.Count >= capacity;
        public IReadOnlyList<ItemData> Items => items;

        /// <summary>Raised after the item list actually changes (successful TryAdd, Remove, or non-empty Clear).</summary>
        public event Action OnChanged;

        /// <summary>Adds the item if there is room. Returns false on null input or when full.</summary>
        public bool TryAdd(ItemData item)
        {
            if (item == null || IsFull)
            {
                return false;
            }

            items.Add(item);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Removes the first occurrence of the item. Returns false when the item is not present.</summary>
        public bool Remove(ItemData item)
        {
            if (item == null)
            {
                return false;
            }

            bool removed = items.Remove(item);
            if (removed)
            {
                OnChanged?.Invoke();
            }
            return removed;
        }

        public bool Contains(ItemData item)
        {
            return item != null && items.Contains(item);
        }

        public void Clear()
        {
            if (items.Count == 0)
            {
                return;
            }

            items.Clear();
            OnChanged?.Invoke();
        }
    }
}
