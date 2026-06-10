using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Inventory
{
    /// <summary>
    /// Orchestrates item movement between the bag (Inventory) and the worn set (Equipment).
    /// Attach to: Player.prefab (same GameObject as Inventory and Equipment).
    /// UI panels call these methods; they never mutate the Inventory or EquipmentSet directly,
    /// so the swap rules live in exactly one place.
    /// </summary>
    [RequireComponent(typeof(Inventory))]
    [RequireComponent(typeof(Equipment))]
    public class EquipmentService : MonoBehaviour
    {
        private Inventory inventory;
        private Equipment equipment;

        private void Awake()
        {
            inventory = GetComponent<Inventory>();
            equipment = GetComponent<Equipment>();
        }

        /// <summary>
        /// Equips a bag item into its declared slot. The previously worn item (if any) goes back
        /// into the bag; the swap can never overflow because removing the bag item frees a space
        /// first. Returns false when the item is null or not in the bag.
        /// </summary>
        public bool EquipFromInventory(ItemData item)
        {
            if (item == null || !inventory.Remove(item))
            {
                return false;
            }

            ItemData previous = equipment.Equip(item);
            if (previous != null)
            {
                inventory.TryAdd(previous);
            }
            return true;
        }

        /// <summary>
        /// Moves the worn item in the slot back into the bag.
        /// Returns false when the slot is empty or the bag is full (the item stays equipped).
        /// </summary>
        public bool UnequipToInventory(EquipmentSlot slot)
        {
            if (inventory.IsFull || equipment.Get(slot) == null)
            {
                return false;
            }

            ItemData removed = equipment.Unequip(slot);
            return inventory.TryAdd(removed);
        }
    }
}
