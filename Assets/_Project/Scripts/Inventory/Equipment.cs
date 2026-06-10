using System;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="EquipmentSet"/>.
    /// Attach to: Player.prefab (wired up once equipment UI is implemented).
    /// The runtime equipped dictionary lives in plain C# so it stays out of scene/prefab serialization,
    /// matching the approach used for Health runtime fields.
    /// </summary>
    public class Equipment : MonoBehaviour
    {
        private EquipmentSet set;

        /// <summary>Underlying equipment set. Created lazily on first access.</summary>
        public EquipmentSet Set
        {
            get
            {
                if (set == null)
                {
                    set = new EquipmentSet();
                }
                return set;
            }
        }

        /// <summary>Raised after the equipped set actually changes (successful equip or unequip).</summary>
        public event Action OnChanged;

        /// <summary>Equips the item into its declared slot and raises OnChanged. Returns the replaced item (or null).</summary>
        public ItemData Equip(ItemData item)
        {
            if (item == null)
            {
                return null;
            }

            ItemData previous = Set.Equip(item);
            OnChanged?.Invoke();
            return previous;
        }

        /// <summary>Unequips the slot. Raises OnChanged only when the slot was occupied. Returns the removed item (or null).</summary>
        public ItemData Unequip(EquipmentSlot slot)
        {
            ItemData removed = Set.Unequip(slot);
            if (removed != null)
            {
                OnChanged?.Invoke();
            }
            return removed;
        }

        public ItemData Get(EquipmentSlot slot) => Set.Get(slot);

        /// <summary>Returns effective stats: a clone of <paramref name="baseStats"/> with every equipped item's modifiers applied.</summary>
        public CombatStats BuildEffectiveStats(CombatStats baseStats) => Set.BuildEffectiveStats(baseStats);
    }
}
