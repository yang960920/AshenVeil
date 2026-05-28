namespace AshenVeil.Items
{
    /// <summary>
    /// Equipment slots per Docs/07_LOOT_INVENTORY_EQUIPMENT.md.
    /// Each EquipmentSet holds at most one ItemData per slot.
    /// Do not reorder existing entries (the integer value is used by serialized ItemData assets);
    /// only append new entries to the end.
    /// </summary>
    public enum EquipmentSlot
    {
        Weapon = 0,
        Armor = 1,
        Gloves = 2,
        Boots = 3,
        Amulet = 4,
        Ring = 5
    }
}
