namespace AshenVeil.Combat
{
    /// <summary>
    /// Combat stats tracked by AshenVeil's stat aggregation pipeline.
    /// The order matches the initial stat list in Docs/07_LOOT_INVENTORY_EQUIPMENT.md.
    /// Do not reorder existing entries (the integer value is used by serialized StatModifier
    /// instances on ItemData assets); only append new entries to the end.
    /// </summary>
    public enum StatType
    {
        AttackPower = 0,
        Defense = 1,
        MaxHP = 2,
        AttackSpeed = 3,
        MoveSpeed = 4,
        CriticalChance = 5,
        CriticalDamage = 6,
        LifeSteal = 7,
        SkillCooldownReduction = 8
    }
}
