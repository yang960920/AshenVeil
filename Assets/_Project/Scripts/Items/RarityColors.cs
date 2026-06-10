using UnityEngine;

namespace AshenVeil.Items
{
    /// <summary>
    /// ItemRarity -> color mapping per Docs/07_LOOT_INVENTORY_EQUIPMENT.md
    /// (Common white/gray, Magic blue, Rare yellow, Relic orange).
    /// Shared by inventory slot tinting, tooltip name coloring, and world drop tinting,
    /// so the rarity language stays identical everywhere the player sees an item.
    /// </summary>
    public static class RarityColors
    {
        private static readonly Color Common = new Color(0.85f, 0.85f, 0.85f, 1f);
        private static readonly Color Magic = new Color(0.35f, 0.55f, 1f, 1f);
        private static readonly Color Rare = new Color(1f, 0.85f, 0.2f, 1f);
        private static readonly Color Relic = new Color(1f, 0.55f, 0.15f, 1f);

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
    }
}
