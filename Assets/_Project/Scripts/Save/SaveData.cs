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

        /// <summary>
        /// Owning character id in the multi-character store (additive 2026-07-29, version
        /// stays 1 like the other additive fields). Empty on the legacy single save and on
        /// pre-feature files; used by CharacterRoster to rebuild a lost index.
        /// </summary>
        public string characterId = "";

        /// <summary>
        /// Display-name duplicate of the character index entry (additive 2026-07-29): the
        /// index stays the authority, this copy only makes index recovery lossless. Empty on
        /// legacy/pre-feature files.
        /// </summary>
        public string characterName = "";

        public int level = 1;
        public int xpIntoLevel;
        public double experienceBonusRemainder;
        public int skillPoints;

        /// <summary>Purchased skill tree node ids (includes default-unlocked nodes; harmless on restore).</summary>
        public List<string> purchasedNodes = new List<string>();

        /// <summary>Bag contents as ItemData.ItemId values, in bag order.</summary>
        public List<string> bagItemIds = new List<string>();

        /// <summary>Worn items, one entry per occupied slot.</summary>
        public List<EquippedEntry> equipped = new List<EquippedEntry>();

        /// <summary>
        /// BossController.BossId of every boss cleared at least once (permanent dungeon-gate unlocks,
        /// Docs/12 2026-06-20). Additive and back-compatible: this field is absent from pre-gate save
        /// files, where JsonUtility leaves it as this empty list (no clears) instead of failing - so
        /// the format version stays 1 and old saves still load. Volatile field/monster regeneration is
        /// runtime-only and deliberately NOT saved here.
        /// </summary>
        public List<string> clearedBossIds = new List<string>();

        /// <summary>
        /// WaypointData.WaypointId of every fast-travel waypoint the run has discovered (owner
        /// request 2026-07-29). Additive and back-compatible exactly like clearedBossIds: absent
        /// from older files -> JsonUtility leaves this empty list -> only default-unlocked
        /// waypoints (the town) are usable, so the format version stays 1 and old saves keep
        /// loading. Default unlocks are never stored here.
        /// </summary>
        public List<string> unlockedWaypointIds = new List<string>();

        /// <summary>
        /// Current health at snapshot time, so HP persists across scene changes / continues instead of
        /// free-healing on every transition (the town healer is the intended restore). -1 = unsaved
        /// (pre-feature/old files) -> restored to full for back-compatibility.
        /// </summary>
        public float currentHealth = -1f;

        /// <summary>Potion-flask charges at snapshot time (same persistence rationale as currentHealth).
        /// -1 = unsaved -> restored to full.</summary>
        public int potionCharges = -1;

        /// <summary>
        /// PassiveNodeData.NodeId of every PURCHASED passive node (free start nodes are never
        /// stored). Additive 2026-08-30, version stays 1 like the other additive fields: absent
        /// from older files -> JsonUtility leaves this empty list -> no passives owned, and the
        /// unspent passive points are safely re-derived as (level - 1) - purchased cost sum
        /// instead of being trusted from any stored counter.
        /// </summary>
        public List<string> purchasedPassiveIds = new List<string>();

        /// <summary>Owned skill runes (hidden drops) as id + copy count. Additive like purchasedPassiveIds.</summary>
        public List<RuneOwnedEntry> ownedRunes = new List<RuneOwnedEntry>();

        /// <summary>
        /// Occupied rune loadout slots (Q/E/R rows x Transform/Operation/Amplify families).
        /// Restore re-runs the full equip rules, so unknown ids, locked slots (level downgrade)
        /// and mismatches are skipped without exceptions and the rune stays in the inventory.
        /// </summary>
        public List<RuneSlotEntry> equippedRunes = new List<RuneSlotEntry>();

        /// <summary>
        /// Room ids whose one-time first-clear XP bonus has been paid (FirstClearProgress).
        /// Additive; absent from older files -> empty -> no bonuses paid yet.
        /// </summary>
        public List<string> firstClearRoomIds = new List<string>();
        public AshenVeil.Progression.AshenImprintState ashenImprints;
    }

    /// <summary>One worn item: the EquipmentSlot enum value and the item's stable id.</summary>
    [Serializable]
    public class EquippedEntry
    {
        public int slot;
        public string itemId = "";
    }

    /// <summary>One owned rune: SkillRuneData.RuneId plus how many copies are held.</summary>
    [Serializable]
    public class RuneOwnedEntry
    {
        public string runeId = "";
        public int count;
    }

    /// <summary>One occupied rune slot: skill row (0=Q 1=E 2=R), family (0=Transform 1=Operation 2=Amplify), rune id.</summary>
    [Serializable]
    public class RuneSlotEntry
    {
        public int skillSlot;
        public int family;
        public string runeId = "";
    }
}
