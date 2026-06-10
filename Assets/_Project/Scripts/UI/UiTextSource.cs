using System.Collections.Generic;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.UI
{
    /// <summary>
    /// TEMPORARY single source of player-facing English strings, keyed by localization key,
    /// until the Unity Localization foundation from Docs/10 lands. Keeping every UI string here
    /// (and only here) keeps the future migration a mechanical key-table export, not a refactor.
    /// English is the source language per Docs/10. Never hardcode visible text anywhere else.
    /// </summary>
    public static class UiTextSource
    {
        private static readonly Dictionary<string, string> Texts = new Dictionary<string, string>
        {
            // Items
            { "item.ash_practice_blade.name", "Ash Practice Blade" },
            { "item.ash_practice_blade.desc", "A worn training blade dusted with ash." },

            // Inventory / equipment screens
            { "ui.inventory.title", "Inventory" },
            { "ui.equipment.title", "Equipment" },
            { "ui.tooltip.equipped_heading", "Currently equipped:" },

            // Equipment slot names
            { "ui.slot.weapon", "Weapon" },
            { "ui.slot.armor", "Armor" },
            { "ui.slot.gloves", "Gloves" },
            { "ui.slot.boots", "Boots" },
            { "ui.slot.amulet", "Amulet" },
            { "ui.slot.ring", "Ring" },

            // Stat names
            { "ui.stat.attack_power", "Attack Power" },
            { "ui.stat.defense", "Defense" },
            { "ui.stat.max_hp", "Max HP" },
            { "ui.stat.attack_speed", "Attack Speed" },
            { "ui.stat.move_speed", "Move Speed" },
            { "ui.stat.critical_chance", "Critical Chance" },
            { "ui.stat.critical_damage", "Critical Damage" },
            { "ui.stat.life_steal", "Life Steal" },
            { "ui.stat.skill_cooldown_reduction", "Cooldown Reduction" },
        };

        /// <summary>
        /// Returns the English source text for the key. Unknown or null keys return the key itself
        /// as a visible fallback, so missing entries are easy to spot during playtests.
        /// </summary>
        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }
            return Texts.TryGetValue(key, out string text) ? text : key;
        }

        /// <summary>Display name for an equipment slot.</summary>
        public static string GetSlotName(EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.Weapon: return Get("ui.slot.weapon");
                case EquipmentSlot.Armor: return Get("ui.slot.armor");
                case EquipmentSlot.Gloves: return Get("ui.slot.gloves");
                case EquipmentSlot.Boots: return Get("ui.slot.boots");
                case EquipmentSlot.Amulet: return Get("ui.slot.amulet");
                case EquipmentSlot.Ring: return Get("ui.slot.ring");
                default: return slot.ToString();
            }
        }

        /// <summary>Display name for a combat stat.</summary>
        public static string GetStatName(StatType stat)
        {
            switch (stat)
            {
                case StatType.AttackPower: return Get("ui.stat.attack_power");
                case StatType.Defense: return Get("ui.stat.defense");
                case StatType.MaxHP: return Get("ui.stat.max_hp");
                case StatType.AttackSpeed: return Get("ui.stat.attack_speed");
                case StatType.MoveSpeed: return Get("ui.stat.move_speed");
                case StatType.CriticalChance: return Get("ui.stat.critical_chance");
                case StatType.CriticalDamage: return Get("ui.stat.critical_damage");
                case StatType.LifeSteal: return Get("ui.stat.life_steal");
                case StatType.SkillCooldownReduction: return Get("ui.stat.skill_cooldown_reduction");
                default: return stat.ToString();
            }
        }
    }
}
