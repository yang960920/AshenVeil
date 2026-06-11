using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Player;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Drops a bag item back onto the ground as a recoverable <see cref="ItemDrop"/>.
    /// Called by InventoryPanelUI on Shift+Right-click. The drop lands ahead of the player
    /// (aim direction), far enough outside the PlayerPickup trigger radius that it is not
    /// re-collected on the same frame; walking onto it picks it up again as usual.
    /// Attach to: Player.prefab (next to Inventory and PlayerPickup).
    /// </summary>
    [RequireComponent(typeof(Inventory.Inventory))]
    public class PlayerItemDropper : MonoBehaviour
    {
        [Tooltip("World drop prefab spawned for the discarded item. Assign ItemDrop.prefab.")]
        [SerializeField] private ItemDrop dropPrefab;

        [Tooltip("Distance ahead of the player where the drop lands. Keep above 1 so it clears the PlayerPickup trigger radius (0.8).")]
        [SerializeField] private float dropDistance = 1.5f;

        private Inventory.Inventory inventory;
        private PlayerAim aim;

        private void Awake()
        {
            inventory = GetComponent<Inventory.Inventory>();
            aim = GetComponent<PlayerAim>();
        }

        /// <summary>
        /// Removes the item from the bag and spawns a world drop for it.
        /// Returns false (and changes nothing) when the item is null, not in the bag,
        /// or no drop prefab is assigned.
        /// </summary>
        public bool DropFromBag(ItemData item)
        {
            if (item == null)
            {
                return false;
            }

            if (dropPrefab == null)
            {
                Debug.LogError("PlayerItemDropper has no drop prefab assigned; cannot drop items.", this);
                return false;
            }

            if (!inventory.Remove(item))
            {
                return false;
            }

            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            if (direction == Vector2.zero)
            {
                direction = Vector2.right;
            }

            Vector3 spawnPosition = transform.position + (Vector3)(direction.normalized * dropDistance);
            ItemDrop drop = Instantiate(dropPrefab, spawnPosition, Quaternion.identity);
            drop.Initialize(item);
            return true;
        }

        // Clamps inspector input so the drop always lands outside the pickup trigger.
        private void OnValidate()
        {
            if (dropDistance < 1f) dropDistance = 1f;
        }
    }
}
