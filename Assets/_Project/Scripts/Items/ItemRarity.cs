namespace AshenVeil.Items
{
    /// <summary>
    /// Item rarity tiers per Docs/07_LOOT_INVENTORY_EQUIPMENT.md.
    /// Drives drop color, affix count, and loot table weights.
    /// Do not reorder existing entries (the integer value is used by serialized ItemData assets);
    /// only append new entries to the end.
    /// </summary>
    public enum ItemRarity
    {
        Common = 0,
        Magic = 1,
        Rare = 2,
        Relic = 3
    }
}
