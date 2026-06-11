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
            { "item.cinderhide_vest.name", "Cinderhide Vest" },
            { "item.cinderhide_vest.desc", "A toughened hide vest cured over cinder pits." },
            { "item.wanderers_boots.name", "Wanderer's Boots" },
            { "item.wanderers_boots.desc", "Worn boots that have outlasted many roads." },
            { "item.emberforged_blade.name", "Emberforged Blade" },
            { "item.emberforged_blade.desc", "A blade quenched in living embers." },
            { "item.veilstitched_cloak.name", "Veilstitched Cloak" },
            { "item.veilstitched_cloak.desc", "A cloak threaded with strands of the Veil." },
            { "item.gravewalker_boots.name", "Gravewalker Boots" },
            { "item.gravewalker_boots.desc", "They make no sound on ash or bone." },
            { "item.ashen_knuckles.name", "Ashen Knuckles" },
            { "item.ashen_knuckles.desc", "Gauntlets caked in the ash of old battles." },
            { "item.pyrewarden_edge.name", "Pyrewarden Edge" },
            { "item.pyrewarden_edge.desc", "Carried by the wardens who tend the great pyres." },
            { "item.hollowbone_amulet.name", "Hollowbone Amulet" },
            { "item.hollowbone_amulet.desc", "An amulet carved from a hollowed, whispering bone." },
            { "item.charred_seal_ring.name", "Charred Seal Ring" },
            { "item.charred_seal_ring.desc", "Its seal has been burned beyond recognition." },
            { "item.heart_of_the_veil.name", "Heart of the Veil" },
            { "item.heart_of_the_veil.desc", "A shard of the Veil itself. It is still beating." },
            { "item.kingsbane_ember.name", "Kingsbane Ember" },
            { "item.kingsbane_ember.desc", "An ember said to have unmade a king." },

            // Skills
            { "skill.ash_cleave.name", "Ash Cleave" },
            { "skill.ash_cleave.desc", "A heavy cleave through the ash in front of you." },
            { "skill.ruin_leap.name", "Ruin Leap" },
            { "skill.ruin_leap.desc", "Leap toward the cursor and smash the landing ground." },
            { "skill.blood_roar.name", "Blood Roar" },
            { "skill.blood_roar.desc", "A furious roar that sharpens your attacks for a short time." },
            { "skill.execution_spin.name", "Execution Spin" },
            { "skill.execution_spin.desc", "Spin with full force, cutting everything around you." },
            { "skill.ember_bolt.name", "Ember Bolt" },
            { "skill.ember_bolt.desc", "Hurl a searing bolt of ember toward the cursor." },
            { "skill.ashfall_circle.name", "Ashfall Circle" },
            { "skill.ashfall_circle.desc", "Call down a circle of burning ash at the cursor." },
            { "skill.veil_nova.name", "Veil Nova" },
            { "skill.veil_nova.desc", "Unleash a nova of veilfire around you." },
            { "skill.cinder_storm.name", "Cinder Storm" },
            { "skill.cinder_storm.desc", "Loose a fan of cinders that tear through the horde." },

            // Skill tree nodes
            { "skilltree.ash_cleave.damage", "Sharpened Edge (+25% damage)" },
            { "skilltree.ash_cleave.width", "Wide Arc (+30% width)" },
            { "skilltree.ruin_leap.distance", "Far Ruin (+30% leap distance)" },
            { "skilltree.ruin_leap.cooldown", "Restless Legs (-25% cooldown)" },
            { "skilltree.blood_roar.power", "Deeper Fury (+50% buff power)" },
            { "skilltree.blood_roar.duration", "Lasting Rage (+50% duration)" },
            { "skilltree.execution_spin.damage", "Executioner (+25% damage)" },
            { "skilltree.execution_spin.radius", "Reaping Circle (+30% radius)" },
            { "skilltree.ember_bolt.damage", "Searing Bolt (+25% damage)" },
            { "skilltree.ember_bolt.cooldown", "Quick Casting (-20% cooldown)" },
            { "skilltree.ashfall_circle.radius", "Widening Ash (+30% radius)" },
            { "skilltree.ashfall_circle.damage", "Heavy Ashfall (+25% damage)" },
            { "skilltree.veil_nova.radius", "Expanding Veil (+30% radius)" },
            { "skilltree.veil_nova.cooldown", "Returning Veil (-25% cooldown)" },
            { "skilltree.cinder_storm.damage", "Roaring Cinders (+25% damage)" },
            { "skilltree.cinder_storm.cooldown", "Endless Storm (-25% cooldown)" },

            // Inventory / equipment screens
            { "ui.inventory.title", "Inventory" },
            { "ui.equipment.title", "Equipment" },
            { "ui.tooltip.equipped_heading", "Currently equipped:" },

            // Skill tree screen / HUD
            { "ui.skilltree.title", "Skill Tree" },
            { "ui.skilltree.points_prefix", "Skill Points: " },
            { "ui.skilltree.unlock", "Unlock" },
            { "ui.skilltree.owned", "Owned" },
            { "ui.hud.level_prefix", "Lv. " },

            // Classes
            { "class.ashbound_berserker.name", "Ashbound Berserker" },
            { "class.ashbound_berserker.desc", "A relentless melee warrior fueled by fury." },
            { "class.ember_arcanist.name", "Ember Arcanist" },
            { "class.ember_arcanist.desc", "A ranged caster wielding ember and veilfire." },

            // Demo intro (class select)
            { "ui.intro.title", "Choose Your Path" },
            { "ui.intro.controls", "Move: WASD   Aim: Mouse   Attack: Left Click\nSkills: Q / E / R   Inventory: I   Skill Tree: K\nDrop item: Shift + Right Click on a bag slot" },

            // Demo ending
            { "ui.demoend.title", "The Veil Holds... For Now" },
            { "ui.demoend.body", "Thank you for playing the AshenVeil demo!\nThe Veilwarden has fallen, but the ash still whispers.\nWishlist AshenVeil to follow the journey to launch." },
            { "ui.demoend.wishlist", "Wishlist on Steam" },
            { "ui.demoend.continue", "Keep Playing" },

            // Boss
            { "boss.veilwarden.name", "The Veilwarden" },

            // Death / respawn overlay
            { "ui.death.title", "You Died" },
            { "ui.death.respawn_prefix", "Rising from the ash in " },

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
