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
        private bool committing;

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
        public event Action<ItemData> OnItemAdded;

        /// <summary>Adds the item if there is room. Returns false on null input or when full.</summary>
        public bool TryAdd(ItemData item)
        {
            if (committing || item == null || IsFull)
            {
                return false;
            }

            items.Add(item);
            OnItemAdded?.Invoke(item);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Removes the first occurrence of the item. Returns false when the item is not present.</summary>
        public bool Remove(ItemData item)
        {
            if (committing || item == null)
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
            if (committing || items.Count == 0)
            {
                return;
            }

            items.Clear();
            OnChanged?.Invoke();
        }

        /// <summary>Reserve one slot without publishing events, persist its complete snapshot,
        /// then notify acquisition. Failure restores the bag exactly, including duplicate items.</summary>
        public bool TryAddTransactional(ItemData item, Func<bool> persist)
        {
            if (committing || item == null || IsFull || persist == null) return false;
            int index = items.Count;
            bool committed = false;
            committing = true;
            items.Add(item);
            try { committed = persist(); }
            catch (Exception) { committed = false; }
            finally
            {
                if (!committed) items.RemoveAt(index);
                committing = false;
            }
            if (!committed) return false;
            OnItemAdded?.Invoke(item);
            OnChanged?.Invoke();
            return true;
        }
    }
}
