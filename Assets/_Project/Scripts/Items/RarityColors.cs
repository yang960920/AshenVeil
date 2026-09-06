using UnityEngine;

namespace AshenVeil.Items
{
    /// <summary>
    /// ItemRarity -> color mapping per Docs/07_LOOT_INVENTORY_EQUIPMENT.md
    /// (Common white/gray, Magic blue, Rare yellow/gold, Relic orange), retuned 2026-08-08 to the
    /// unified design system palette (Claude Design R1): rarity is communicated by a text/icon
    /// color AND a slot border color, never by color alone - slots pair the border with a corner
    /// marker glyph. Shared by inventory slot borders, tooltip name coloring, and world drop
    /// tinting, so the rarity language stays identical everywhere the player sees an item.
    /// </summary>
    public static class RarityColors
    {
        public static readonly Color SetColor = new Color32(103, 209, 126, 255);
        public static Color Get(ItemData item) => item != null && item.ItemSet != null ? SetColor : Get(item != null ? item.Rarity : ItemRarity.Common);
        public static Color GetBorder(ItemData item) => item != null && item.ItemSet != null
            ? new Color32(66, 141, 79, 255) : GetBorder(item != null ? item.Rarity : ItemRarity.Common);
        // Text / icon colors.
        private static readonly Color Common = new Color32(0x9A, 0x94, 0x8C, 0xFF);
        private static readonly Color Magic = new Color32(0x7C, 0x90, 0xBE, 0xFF);
        private static readonly Color Rare = new Color32(0xE0, 0xA0, 0x4B, 0xFF);
        private static readonly Color Relic = new Color32(0xD0, 0x80, 0x40, 0xFF);

        // Slot border colors (slightly quieter than the text so the icon stays the hero).
        private static readonly Color CommonBorder = new Color32(0x6E, 0x69, 0x61, 0xFF);
        private static readonly Color MagicBorder = new Color32(0x5B, 0x6E, 0x91, 0xFF);
        private static readonly Color RareBorder = new Color32(0xA8, 0x7B, 0x3C, 0xFF);
        private static readonly Color RelicBorder = new Color32(0xC9, 0x72, 0x2F, 0xFF);

        /// <summary>Returns the display color for the rarity. Unknown values fall back to Common.</summary>
        public static Color Get(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return Magic;
                case ItemRarity.Rare: return Rare;
                case ItemRarity.Relic: return Relic;
                default: return Common;
            }
        }

        /// <summary>Returns the slot border color for the rarity. Unknown values fall back to Common.</summary>
        public static Color GetBorder(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return MagicBorder;
                case ItemRarity.Rare: return RareBorder;
                case ItemRarity.Relic: return RelicBorder;
                default: return CommonBorder;
            }
        }

        /// <summary>
        /// Corner marker glyph paired with the border so rarity never relies on color alone
        /// (design rule). Common deliberately has no marker.
        /// </summary>
        public static string GetMarker(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return "•";
                case ItemRarity.Rare: return "◆";
                case ItemRarity.Relic: return "▲";
                default: return string.Empty;
            }
        }
    }
}
