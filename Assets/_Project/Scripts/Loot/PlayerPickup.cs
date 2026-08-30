using UnityEngine;
using AshenVeil.Core;
using AshenVeil.Inventory;
using AshenVeil.Player;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Walks the player into an <see cref="ItemDrop"/> trigger and adds the carried ItemData to the
    /// player's <see cref="Inventory"/>. When TryAdd succeeds, the drop is consumed (destroyed).
    /// Equipping happens through the inventory UI (right-click), never on pickup.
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
        private PlayerRunes runes;

        private void Awake()
        {
            inventory = GetComponent<Inventory.Inventory>();
            runes = GetComponent<PlayerRunes>();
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

            RuneDrop runeDrop = other.GetComponentInParent<RuneDrop>();
            if (runeDrop != null && !runeDrop.Consumed && runeDrop.Rune != null)
            {
                if (runes == null)
                {
                    Debug.LogError("PlayerPickup found a RuneDrop but the player has no PlayerRunes component.", this);
                    return;
                }
                runes.AddRune(runeDrop.Rune);
                runeDrop.Consume();
                AudioManager.Play(AudioCue.ItemPickup);
                return;
            }

            // GetComponentInParent so the trigger collider can live on a child of the ItemDrop root.
            ItemDrop drop = other.GetComponentInParent<ItemDrop>();
            if (drop == null || drop.Consumed || drop.Item == null)
            {
                return;
            }

            if (inventory.TryAdd(drop.Item))
            {
                drop.Consume();
                AudioManager.Play(AudioCue.ItemPickup);
            }
            // If TryAdd fails (e.g. full inventory) the drop stays in the world and a later
            // trigger event will retry. No exception is thrown - matches the spec.
        }
    }
}
