using UnityEngine;
using AshenVeil.Inventory;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Walks the player into an <see cref="ItemDrop"/> trigger and collects the carried ItemData.
    /// TEMP behavior until the inventory UI exists (right-click equip per Docs/07): when an
    /// Equipment component is present and the item's slot is EMPTY, the pickup is auto-equipped
    /// directly (bypassing the bag) so equipment stats are reachable in Play Mode. Otherwise the
    /// item goes into <see cref="Inventory"/> via TryAdd as before.
    /// Attach to: Player.prefab. The Player must also have a trigger Collider2D so the physics
    /// engine fires OnTriggerEnter2D/OnTriggerStay2D against the ItemDrop's trigger collider.
    ///
    /// Intentionally does NOT read PlayerController.BaseStats in Awake/OnEnable/Start, because
    /// BaseStats is constructed during PlayerController.Start() and may not exist when those
    /// callbacks run on the pickup component.
    /// </summary>
    [RequireComponent(typeof(Inventory.Inventory))]
    public class PlayerPickup : MonoBehaviour
    {
        // Cached so each trigger event avoids a GetComponent.
        private Inventory.Inventory inventory;

        // Optional: only used by the TEMP auto-equip path. Null when the prefab has no Equipment.
        private Equipment equipment;

        private void Awake()
        {
            inventory = GetComponent<Inventory.Inventory>();
            equipment = GetComponent<Equipment>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryPickup(other);
        }

        // OnTriggerStay2D covers the case where the player spawns or is already overlapping a drop:
        // OnTriggerEnter2D would have already fired before this component subscribed, so Stay catches it.
        private void OnTriggerStay2D(Collider2D other)
        {
            TryPickup(other);
        }

        private void TryPickup(Collider2D other)
        {
            if (other == null || inventory == null)
            {
                return;
            }

            // GetComponentInParent so the trigger collider can live on a child of the ItemDrop root.
            ItemDrop drop = other.GetComponentInParent<ItemDrop>();
            if (drop == null || drop.Consumed || drop.Item == null)
            {
                return;
            }

            ItemData item = drop.Item;

            // TEMP until the inventory UI lands: auto-equip into an empty matching slot so the
            // Equip -> stat change -> stronger combat loop is testable. Remove together with the UI.
            if (equipment != null && equipment.Get(item.EquipmentSlot) == null)
            {
                equipment.Equip(item);
                drop.Consume();
                return;
            }

            if (inventory.TryAdd(item))
            {
                drop.Consume();
            }
            // If TryAdd fails (e.g. full inventory) the drop stays in the world and a later
            // trigger event will retry. No exception is thrown - matches the spec.
        }
    }
}
