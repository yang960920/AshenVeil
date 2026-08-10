using UnityEngine;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Single-use world drop. Holds an <see cref="ItemData"/> reference and waits for a
    /// PlayerPickup trigger to consume it.
    /// Attach to: ItemDrop.prefab under Assets/_Project/Prefabs/Items/.
    /// The prefab must carry a Collider2D with isTrigger = true; Awake logs an error otherwise.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ItemDrop : MonoBehaviour
    {
        [Tooltip("Item this drop represents. Usually assigned at runtime by LootDropper, but can be pre-assigned for scene-placed drops used in tests.")]
        [SerializeField] private ItemData item;

        [Tooltip("The drop's art sprite (the unified loot pouch, owner 2026-08-10). Shown at its natural color; rarity is signalled by rarityGlow instead. Falls back to GetComponent when empty; optional.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Soft glow sprite under the pouch, tinted with the item's rarity color so the ground still hints rarity while the item itself stays a mystery until pickup. When empty (legacy prefab), the art sprite is tinted directly as before.")]
        [SerializeField] private SpriteRenderer rarityGlow;

        // Runtime-only consumption flag. Intentionally NOT serialized so the value never survives
        // domain reload, scene reload, or prefab editing - matches the approach used in Health.
        private bool consumed;

        /// <summary>The item this drop will hand to a picker. May be null until Initialize is called.</summary>
        public ItemData Item => item;

        /// <summary>True after Consume has been called. Used by PlayerPickup to avoid double-consume races.</summary>
        public bool Consumed => consumed;

        /// <summary>Assigns the item to drop. Called by LootDropper right after Instantiate.</summary>
        public void Initialize(ItemData newItem)
        {
            item = newItem;
            consumed = false;
            ApplyRarityTint();
        }

        /// <summary>Marks the drop as consumed and destroys the GameObject. Safe to call more than once.</summary>
        public void Consume()
        {
            if (consumed)
            {
                return;
            }
            consumed = true;
            Destroy(gameObject);
        }

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null && !col.isTrigger)
            {
                Debug.LogError("ItemDrop requires a trigger Collider2D; current collider has isTrigger = false. Pickup will not trigger.", this);
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            // Covers scene-placed drops with a pre-assigned item; LootDropper drops are tinted again in Initialize.
            ApplyRarityTint();
        }

        private void ApplyRarityTint()
        {
            if (item == null)
            {
                return;
            }
            if (rarityGlow != null)
            {
                // Unified-art mode: the pouch keeps its natural color, the glow carries the
                // rarity read (owner decision 2026-08-10, option B).
                rarityGlow.color = RarityColors.Get(item.Rarity);
            }
            else if (spriteRenderer != null)
            {
                // Legacy fallback: tint the art directly (pre-unified prefabs, test scenes).
                spriteRenderer.color = RarityColors.Get(item.Rarity);
            }
        }
    }
}
