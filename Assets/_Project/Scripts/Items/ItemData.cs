using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Items
{
    /// <summary>
    /// ScriptableObject describing a single equippable item.
    /// All player-facing strings are stored as localization keys per CLAUDE.md and Docs/10;
    /// never store visible text on the asset itself.
    ///
    /// Create instances via:
    ///   Create > AshenVeil > Item Data
    /// and save them under Assets/_Project/ScriptableObjects/Items/.
    /// </summary>
    [CreateAssetMenu(fileName = "Item_", menuName = "AshenVeil/Item Data", order = 1)]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Stable string identifier used by save/load, loot tables, and analytics. Not shown to the player.")]
        [SerializeField] private string itemId;

        [Header("Localization Keys")]
        [Tooltip("Localization key for the item display name, e.g. item.frost_blade.name. Store a key here, never visible text.")]
        [SerializeField] private string displayNameKey;

        [Tooltip("Localization key for the item description, e.g. item.frost_blade.desc.")]
        [SerializeField] private string descriptionKey;

        [Header("Presentation")]
        [Tooltip("Icon shown in the inventory grid and tooltip. May be left null until art is ready.")]
        [SerializeField] private Sprite icon;

        [Header("Classification")]
        [Tooltip("Rarity tier. Drives drop color, affix count, and loot-table weights.")]
        [SerializeField] private ItemRarity rarity = ItemRarity.Common;

        [Tooltip("Equipment slot occupied when this item is equipped.")]
        [SerializeField] private EquipmentSlot equipmentSlot = EquipmentSlot.Weapon;
        [SerializeField] private ItemSetData itemSet;
        public ItemSetData ItemSet => itemSet;

        [Header("Requirements")]
        [Tooltip("Minimum player level required to equip. Clamped to 0 by OnValidate.")]
        [SerializeField] private int requiredLevel = 1;

        [Tooltip("Vendor sell value in currency. Vendor system is post-demo; field is stored for future use.")]
        [SerializeField] private int sellValue = 0;

        [Header("Stats")]
        [Tooltip("Flat additive stat modifiers applied while the item is equipped. An empty list means the item gives no stats.")]
        [SerializeField] private List<StatModifier> statModifiers = new List<StatModifier>();

        /// <summary>Stable string identifier (not shown to the player).</summary>
        public string ItemId => itemId;

        /// <summary>Localization key for the item display name.</summary>
        public string DisplayNameKey => displayNameKey;

        /// <summary>Localization key for the item description.</summary>
        public string DescriptionKey => descriptionKey;

        /// <summary>Inventory icon. May be null until art is ready.</summary>
        public Sprite Icon => icon;

        /// <summary>Rarity tier.</summary>
        public ItemRarity Rarity => rarity;

        /// <summary>Equipment slot occupied while equipped.</summary>
        public EquipmentSlot EquipmentSlot => equipmentSlot;

        /// <summary>Minimum player level required to equip.</summary>
        public int RequiredLevel => requiredLevel;

        /// <summary>Vendor sell value (future use).</summary>
        public int SellValue => sellValue;

        /// <summary>Flat additive stat modifiers applied while the item is equipped.</summary>
        public IReadOnlyList<StatModifier> StatModifiers => statModifiers;

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (requiredLevel < 0) requiredLevel = 0;
            if (sellValue < 0) sellValue = 0;
            if (statModifiers == null) statModifiers = new List<StatModifier>();
        }
    }
}
