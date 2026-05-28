using System.Collections.Generic;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// Plain C# equipment model: at most one <see cref="ItemData"/> per <see cref="EquipmentSlot"/>.
    /// Equipping an item into an occupied slot returns the previous item so callers can decide
    /// whether to drop it back into the Inventory or destroy it.
    ///
    /// Use the Equipment MonoBehaviour to attach this to a Player GameObject; the set itself stays
    /// Unity-free so it can be exercised from EditMode tests or save data.
    /// </summary>
    public class EquipmentSet
    {
        private readonly Dictionary<EquipmentSlot, ItemData> equipped = new Dictionary<EquipmentSlot, ItemData>();

        /// <summary>Returns the item currently in the slot, or null when empty.</summary>
        public ItemData Get(EquipmentSlot slot)
        {
            return equipped.TryGetValue(slot, out var item) ? item : null;
        }

        /// <summary>
        /// Equips the item into its declared <see cref="ItemData.EquipmentSlot"/>.
        /// Returns the item previously in that slot (or null when the slot was empty).
        /// Equipping null is treated as a no-op and returns null.
        /// </summary>
        public ItemData Equip(ItemData item)
        {
            if (item == null)
            {
                return null;
            }

            var slot = item.EquipmentSlot;
            ItemData previous = Get(slot);
            equipped[slot] = item;
            return previous;
        }

        /// <summary>Unequips the slot. Returns the item that was there, or null when the slot was already empty.</summary>
        public ItemData Unequip(EquipmentSlot slot)
        {
            if (equipped.TryGetValue(slot, out var item))
            {
                equipped.Remove(slot);
                return item;
            }
            return null;
        }

        /// <summary>Currently equipped items in arbitrary order. Skips empty slots.</summary>
        public IEnumerable<ItemData> EquippedItems => equipped.Values;

        /// <summary>
        /// Builds effective combat stats: clones <paramref name="baseStats"/> and applies every
        /// equipped item's <see cref="ItemData.StatModifiers"/> on top.
        /// Passing null base stats is treated as starting from an empty stat set.
        /// </summary>
        public CombatStats BuildEffectiveStats(CombatStats baseStats)
        {
            var effective = baseStats != null ? baseStats.Clone() : new CombatStats();
            foreach (var item in equipped.Values)
            {
                if (item == null)
                {
                    continue;
                }
                effective.ApplyModifiers(item.StatModifiers);
            }
            return effective;
        }
    }
}
