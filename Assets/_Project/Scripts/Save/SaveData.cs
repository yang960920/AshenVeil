using System;
using System.Collections.Generic;

namespace AshenVeil.Save
{
    /// <summary>
    /// JSON-serializable snapshot of one demo run (JsonUtility-friendly: public fields,
    /// no dictionaries). Items and classes are referenced by their stable string ids
    /// (ItemData.ItemId, PlayerClassData.ClassNameKey) and resolved through SaveRegistry
    /// on load. Plain C# so EditMode tests can round-trip it.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Format version for forward compatibility. Bump on breaking layout changes.</summary>
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        /// <summary>PlayerClassData.ClassNameKey of the chosen class.</summary>
        public string classKey = "";

        public int level = 1;
        public int xpIntoLevel;
        public int skillPoints;

        /// <summary>Purchased skill tree node ids (includes default-unlocked nodes; harmless on restore).</summary>
        public List<string> purchasedNodes = new List<string>();

        /// <summary>Bag contents as ItemData.ItemId values, in bag order.</summary>
        public List<string> bagItemIds = new List<string>();

        /// <summary>Worn items, one entry per occupied slot.</summary>
        public List<EquippedEntry> equipped = new List<EquippedEntry>();
    }

    /// <summary>One worn item: the EquipmentSlot enum value and the item's stable id.</summary>
    [Serializable]
    public class EquippedEntry
    {
        public int slot;
        public string itemId = "";
    }
}
