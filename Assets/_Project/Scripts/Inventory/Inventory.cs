using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="InventoryModel"/>.
    /// Attach to: Player.prefab (wired up once loot pickup is implemented).
    /// The runtime item list is held in plain C# so it stays out of scene/prefab serialization,
    /// matching the approach used for Health runtime fields.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [Tooltip("Maximum number of items this inventory can hold. Grid UI and sorting come later; the foundation is a flat capped list.")]
        [SerializeField] private int capacity = InventoryModel.DefaultCapacity;

        private InventoryModel model;

        /// <summary>Underlying inventory model. Created lazily so the inspector-edited capacity is honored.</summary>
        public InventoryModel Model
        {
            get
            {
                if (model == null)
                {
                    model = new InventoryModel(capacity);
                }
                return model;
            }
        }

        public int Capacity => Model.Capacity;
        public int Count => Model.Count;
        public bool IsFull => Model.IsFull;
        public IReadOnlyList<ItemData> Items => Model.Items;

        /// <summary>Raised after the bag contents change. Forwarded to the lazily-created model.</summary>
        public event Action OnChanged
        {
            add { Model.OnChanged += value; }
            remove { Model.OnChanged -= value; }
        }

        public bool TryAdd(ItemData item) => Model.TryAdd(item);
        public event Action<ItemData> OnItemAdded
        {
            add { Model.OnItemAdded += value; }
            remove { Model.OnItemAdded -= value; }
        }
        public bool Remove(ItemData item) => Model.Remove(item);
        public bool Contains(ItemData item) => Model.Contains(item);

        private void OnValidate()
        {
            if (capacity < 0) capacity = 0;
        }
    }
}
