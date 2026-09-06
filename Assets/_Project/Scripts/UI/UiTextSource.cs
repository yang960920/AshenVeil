using System.Collections.Generic;
using AshenVeil.Combat;
using AshenVeil.Items;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace AshenVeil.UI
{
    /// <summary>
    /// Single source of player-facing ENGLISH strings, keyed by localization key (Docs/10).
    /// Since the Phase 4 localization foundation, Get() first asks the Unity Localization
    /// string tables (built from this dictionary via AshenVeil > Setup > Build Localization
    /// Tables) for the selected locale, and falls back to the English text here whenever
    /// localization is not initialized or the entry is missing/untranslated.
    /// English is the source language per Docs/10. Never hardcode visible text anywhere else.
    /// </summary>
    public static class UiTextSource
    {
        private static readonly Dictionary<string, string> Texts = new Dictionary<string, string>
        {
            { "ui.imprint.heir.name", "Heir to the Ashen Roar" },
            { "ui.imprint.heir.condition", "Acquire all 6 different Ashen Roar pieces" },
            { "ui.imprint.heir.reward", "Vital Roar · Heir's Halo" },
            { "ui.imprint.heir.effect", "With all 6 pieces equipped: Blood Roar restores {0}% max health on application. Golden halo accent active." },
            { "ui.imprint.heir.unlocked", "Vital Roar and the Heir's Halo unlocked. Equip all 6 pieces to activate them." },
            { "ui.imprint.bonus_percent", "{0} +{1}%" },
            { "ui.rarity.set", "Set" },
            { "ui.set.ashen_roar.name", "Ashen Roar" },
            { "ui.set.title", "{0} ({1}/{2})" },
            { "ui.set.threshold", "({0}) {1}" },
            { "ui.set.ashen_roar.two", "Experience gained +{0}%" },
            { "ui.set.ashen_roar.four", "Blood Roar buff strength +{1}%" },
            { "ui.set.ashen_roar.six", "Blood Roar buff duration +{2}%" },
            { "item.ashen_roar_blade.name", "Ashen Roar Blade" },
            { "item.ashen_roar_armor.name", "Ashen Roar Armor" },
            { "item.ashen_roar_gauntlets.name", "Ashen Roar Gauntlets" },
            { "item.ashen_roar_boots.name", "Ashen Roar Boots" },
            { "item.ashen_roar_amulet.name", "Ashen Roar Amulet" },
            { "item.ashen_roar_ring.name", "Ashen Roar Ring" },
            { "item.ashen_roar_blade.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            { "item.ashen_roar_armor.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            { "item.ashen_roar_gauntlets.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            { "item.ashen_roar_boots.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            { "item.ashen_roar_amulet.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            { "item.ashen_roar_ring.desc", "Blackened iron binds a green ember. One piece of the Ashen Roar set." },
            // Ashen Imprints: English source; UI_Text provides all five supported locales.
            { "ui.imprint.title", "Ashen Imprints" },
            { "ui.imprint.close", "Close" },
            { "ui.imprint.normal.name", "First Ash" },
            { "ui.imprint.normal.condition", "Defeat normal enemies" },
            { "ui.imprint.skeleton.name", "Splintered Bone" },
            { "ui.imprint.skeleton.condition", "Defeat Bone Archers" },
            { "ui.imprint.elite.name", "Tempered Resolve" },
            { "ui.imprint.elite.condition", "Defeat elite enemies" },
            { "ui.imprint.equipment.name", "Ashen Collection" },
            { "ui.imprint.equipment.condition", "Acquire different equipment types" },
            { "ui.imprint.runes.name", "Rune Traces" },
            { "ui.imprint.runes.condition", "Acquire different rune types" },
            { "ui.imprint.boss.name", "Beyond the Veil" },
            { "ui.imprint.boss.condition", "Defeat the final boss for the first time" },
            { "ui.imprint.progress", "{0}/{1}" },
            { "ui.imprint.bonus", "{0} +{1}" },
            { "ui.imprint.complete", "Completed" },
            { "ui.imprint.incomplete", "Incomplete" },
            { "ui.imprint.milestone", "Complete 3 imprints" },
            { "ui.imprint.reward", "1 random legendary equipment" },
            { "ui.imprint.claim", "Claim reward" },
            { "ui.imprint.claimed", "Claimed" },
            { "ui.imprint.bag_full", "Your bag is full. Free a slot and try again." },
            { "ui.imprint.no_pool", "The reward is unavailable. Your claim has been preserved." },
            { "ui.imprint.save_failed", "Could not save. Your reward is preserved; please try again." },
            { "ui.imprint.received", "Received: {0}" },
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
            { "item.last_cinders_verdict.name", "Last Cinder's Verdict" },
            { "item.last_cinders_verdict.desc", "A headsman's axe that passes the final sentence of a dying pyre." },
            { "item.gravetithe_brigandine.name", "Gravetithe Brigandine" },
            { "item.gravetithe_brigandine.desc", "Each rivet marks a debt collected from the dead." },
            { "item.furnace_saints_carapace.name", "Furnace Saint's Carapace" },
            { "item.furnace_saints_carapace.desc", "The sealed furnace still burns behind its iron ribs." },
            { "item.sootbound_handwraps.name", "Sootbound Handwraps" },
            { "item.sootbound_handwraps.desc", "Plain wraps tightened by fighters who owned nothing but their fists." },
            { "item.gallowsmith_gauntlets.name", "Gallowsmith Gauntlets" },
            { "item.gallowsmith_gauntlets.desc", "Forged by a smith who measured every cuff against the condemned." },
            { "item.hands_of_the_dying_forge.name", "Hands of the Dying Forge" },
            { "item.hands_of_the_dying_forge.desc", "The forge died, but its heat still answers these gauntlets." },
            { "item.houndstep_greaves.name", "Houndstep Greaves" },
            { "item.houndstep_greaves.desc", "Greaves shaped for hunters who never let wounded prey rest." },
            { "item.march_of_the_unburied.name", "March of the Unburied" },
            { "item.march_of_the_unburied.desc", "Each step sounds like earth refusing another burial." },
            { "item.blackcord_talisman.name", "Blackcord Talisman" },
            { "item.blackcord_talisman.desc", "A crude iron tally worn by those with no crest to claim." },
            { "item.emberglass_pendant.name", "Emberglass Pendant" },
            { "item.emberglass_pendant.desc", "A sliver of fire cooled into glass without ever going dark." },
            { "item.gravenail_band.name", "Gravenail Band" },
            { "item.gravenail_band.desc", "A grave nail bent into a promise that outlived its maker." },
            { "item.wraithglass_loop.name", "Wraithglass Loop" },
            { "item.wraithglass_loop.desc", "Cold glass clouds whenever something unseen draws near." },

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
            { "ui.inventory.bag_heading", "Bag · 6×4" },
            { "ui.inventory.hints", "RMB Equip · Shift+RMB Drop · RMB on equipped Unequip" },
            { "ui.equipment.title", "Equipment" },
            { "ui.tooltip.equipped_heading", "Currently Equipped" },
            { "ui.tooltip.acquired_heading", "Acquired Equipment" },

            // Item rarity names (tooltip rarity tag - paired with the marker glyph, design 2026-08-08)
            { "ui.rarity.common", "Common" },
            { "ui.rarity.magic", "Magic" },
            { "ui.rarity.rare", "Rare" },
            { "ui.rarity.relic", "Relic" },

            // Skill tree screen / HUD
            { "ui.skilltree.title", "Skill Tree" },
            { "ui.skilltree.points_prefix", "Skill Points: " },
            { "ui.skilltree.unlock", "Unlock" },
            { "ui.skilltree.owned", "Owned" },
            { "ui.skilltree.cost_prefix", "Cost: " },
            { "ui.skilltree.state.owned", "Purchased" },
            { "ui.skilltree.state.available", "Available - click to learn" },
            { "ui.skilltree.state.insufficient", "Not enough skill points" },
            { "ui.skilltree.state.locked", "Locked - unlock the skill first" },
            { "ui.passive.title", "Berserker Passive Tree" },
            { "ui.passive.points", "Passive Points: {0}" },
            { "ui.passive.budget", "Level 50 Budget 49P / Purchasable 117P" },
            { "ui.passive.hints", "Drag to move · Mouse wheel to zoom · Click to purchase · K to close" },
            { "ui.passive.reset", "Reset All" },
            { "ui.passive.cost", "Cost: 1 Point" },
            { "ui.passive.entry", "Free region entry" },
            { "ui.passive.state.owned", "Purchased" },
            { "ui.passive.state.available", "Available" },
            { "ui.passive.state.insufficient", "Not enough passive points" },
            { "ui.passive.state.locked", "Not connected" },
            { "ui.rune.title", "Skill Runes" },
            { "ui.rune.inventory", "Acquired Runes" },
            { "ui.rune.owned", "Runes Owned: {0}" },
            { "ui.rune.hints", "Select a rune, then click a compatible slot · Right-click to unequip · U to close" },
            { "ui.rune.empty", "No runes acquired yet. Hidden runes can drop from enemies." },
            { "ui.rune.select", "Select an acquired rune to preview its effect." },
            { "ui.rune.family.transform", "Transform" },
            { "ui.rune.family.operation", "Operation" },
            { "ui.rune.family.amplify", "Amplify" },
            { "ui.rune.slot.empty", "Empty" },
            { "ui.rune.slot.locked", "Unlocks at Lv {0}" },
            { "ui.rune.status.equipped", "Rune equipped." },
            { "ui.rune.status.unequipped", "Rune unequipped." },
            { "ui.rune.reject.locked", "This slot is still level-locked." },
            { "ui.rune.reject.family", "This rune belongs to a different direction." },
            { "ui.rune.reject.skill", "This rune belongs to a different skill." },
            { "ui.rune.reject.not_owned", "This rune has not been acquired." },
            { "ui.rune.reject.duplicate", "This rune is already equipped." },
            { "ui.rune.compare", "Current → Preview" },
            { "ui.hud.level_prefix", "Lv. " },

            // Classes
            { "class.ashbound_berserker.name", "Ashbound Berserker" },
            { "class.ashbound_berserker.desc", "A relentless melee warrior fueled by fury." },
            { "class.ember_arcanist.name", "Ember Arcanist" },
            { "class.ember_arcanist.desc", "A ranged caster wielding ember and veilfire." },

            // Main menu (00_MainMenu). Language names stay in their native script by industry
            // convention (a player who can't read the current language must still find their own).
            // Exception: the two Chinese entries use English until the zh locales ship — NotoSansKR
            // lacks Simplified-only glyphs (简 U+7B80 rendered as tofu, observed 2026-07-17).
            { "ui.mainmenu.start", "Start Game" },
            { "ui.mainmenu.settings", "Settings" },
            { "ui.mainmenu.community", "Community" },
            { "ui.mainmenu.quit", "Quit Game" },
            { "ui.settings.title", "Settings" },
            { "ui.settings.volume", "Master Volume" },
            { "ui.settings.ui_scale", "UI / Font Size" },
            { "ui.settings.language", "Language" },
            { "ui.settings.close", "Close" },
            { "ui.settings.lang_en", "English" },
            { "ui.settings.lang_ko", "한국어" },
            { "ui.settings.lang_ja", "日本語" },
            { "ui.settings.lang_zh_hans", "Chinese (Simplified)" },
            { "ui.settings.lang_zh_hant", "Chinese (Traditional)" },

            // ESC pause menu (Settings/Quit reuse the ui.mainmenu.* keys above)
            { "ui.pause.title", "Paused" },
            { "ui.pause.main_menu", "Main Menu" },
            { "ui.pause.character_select", "Character Select" },

            // Demo intro (class select)
            { "ui.intro.title", "Choose Your Path" },
            { "ui.intro.controls", "Move: WASD   Aim: Mouse   Attack: Left Click\nSkills: Q / E / R   Inventory: I   Skill Tree: K\nDrop item: Shift + Right Click on a bag slot" },
            { "ui.intro.continue", "Continue" },

            // Demo ending
            { "ui.demoend.title", "The Veil Holds... For Now" },
            { "ui.demoend.body", "Thank you for playing the ASHENVEIL demo!\nThe Veilwarden has fallen, but the ash still whispers.\nWishlist ASHENVEIL to follow the journey to launch." },
            { "ui.demoend.wishlist", "Wishlist on Steam" },
            { "ui.demoend.continue", "Keep Playing" },

            // Town healer dialogue. The Emberkeeper is a dry, unshakable old wanderer; she calls
            // the player "wanderer" (owner 2026-07-14). Greetings are rolled at random on open;
            // the response lines answer the matching choice button.
            { "ui.healer.title", "The Emberkeeper" },
            { "ui.healer.heal", "Rest and Recover" },
            { "ui.healer.reset", "Reset the Dungeon" },
            { "ui.healer.close", "Leave" },
            { "ui.healer.greeting.1", "Back from the ash, wanderer? Sit. The fire asks no questions." },
            { "ui.healer.greeting.2", "You again, wanderer. Still in one piece - more or less." },
            { "ui.healer.greeting.3", "The Veil stirs tonight, wanderer. Warm your hands while you can." },
            { "ui.healer.response.heal", "There. The embers remember what whole feels like. Now go - the road will not shorten itself." },
            { "ui.healer.response.reset", "So the deep breathes again. The dead below will not thank you for it, wanderer." },

            // Waypoint fast travel (2026-07-29). Dungeon waypoint names = the map's display name
            // ("Ruined Outskirts", Map 1 per the content matrix) + a depth suffix, shallow -> deep.
            { "ui.waypoint.title", "Waypoint" },
            { "ui.waypoint.town", "Town" },
            { "ui.waypoint.locked", "Undiscovered" },
            { "ui.waypoint.close", "Close" },
            { "ui.waypoint.dungeon01.entrance", "Ruined Outskirts - Entrance" },
            { "ui.waypoint.dungeon01.depths", "Ruined Outskirts - Depths" },
            { "ui.waypoint.dungeon01.far_depths", "Ruined Outskirts - Far Depths" },

            // Character roster screen (2026-07-29; the create screen is a later slice)
            { "ui.character_roster.title", "Characters" },
            { "ui.character_roster.play", "Start Game" },
            { "ui.character_roster.back", "Back" },
            { "ui.character_roster.create", "Create Character" },
            { "ui.character_roster.delete", "Delete" },
            { "ui.character_roster.import", "Import Existing Save" },
            { "ui.character_roster.empty_slot", "Create Character" },
            { "ui.character_roster.level", "Level " },
            { "ui.character_roster.last_location", "Last location: " },
            { "ui.character_roster.corrupt_save", "Save data damaged" },
            { "ui.character_roster.delete_confirm", "Delete this character? This cannot be undone." },
            { "ui.character_roster.import_name", "Name the imported character" },
            { "ui.character_roster.confirm", "Confirm" },
            { "ui.character_roster.cancel", "Cancel" },
            { "ui.character_roster.location.dungeon01", "Ruined Outskirts" },
            { "ui.character_roster.location.unknown", "Not yet explored" },
            { "ui.character_roster.error.roster_full", "All character slots are full." },
            { "ui.character_roster.error.invalid_name", "Enter a character name." },
            { "ui.character_roster.error.invalid_class", "This class cannot be used." },
            { "ui.character_roster.error.unknown_character", "Character not found." },
            { "ui.character_roster.error.save_data_invalid", "The save data is damaged." },
            { "ui.character_roster.error.duplicate_import", "This save was already imported." },
            { "ui.character_roster.error.nothing_to_import", "No save to import." },
            { "ui.character_roster.error.io_error", "Could not write the save file." },
            { "ui.character_roster.error.activate_failed", "Could not start with this character." },

            // Character creation screen (2026-07-29, slice 3). The arrow labels are plain
            // ASCII glyphs on purpose (NotoSansKR SDF has no ◀/▶ glyphs) but stay localized
            // keys so a later font/locale can restyle them.
            { "ui.character_create.title", "Create Character" },
            { "ui.character_create.name", "Character Name" },
            { "ui.character_create.select_class", "Select Class" },
            { "ui.character_create.create", "Create" },
            { "ui.character_create.back", "Back" },
            { "ui.character_create.previous", "<" },
            { "ui.character_create.next", ">" },
            { "ui.character_create.preview_unavailable", "Class preview coming soon" },
            { "ui.character_create.error.roster_full", "All character slots are full." },
            { "ui.character_create.error.invalid_name", "Enter a character name." },
            { "ui.character_create.error.invalid_class", "This class cannot be used." },
            { "ui.character_create.error.io_error", "Could not write the save file." },
            { "ui.character_create.error.transition_failed", "Could not return to the character list. Press Create to retry." },
            { "ui.character_create.error.unknown", "Character creation failed." },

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

        // String tables for the selected locale, cached by table name so Get() does not hit the
        // string database every call. A missing table is cached as null to avoid re-requesting it.
        private static readonly Dictionary<string, StringTable> TableCache = new Dictionary<string, StringTable>();
        private static bool hooksInstalled;

        /// <summary>
        /// Raised when the text returned by Get() may have changed: once when Unity Localization
        /// finishes its async initialization (Start()-bound labels would otherwise keep the English
        /// fallback they got on the first frame), and on every selected-locale change. UI screens
        /// that bind static labels subscribe and re-apply their texts.
        /// </summary>
        public static event System.Action LocaleTextsChanged;

        /// <summary>
        /// All English source entries, exposed for the editor exporter
        /// (AshenVeil > Setup > Build Localization Tables). Runtime code should use Get().
        /// </summary>
        public static IReadOnlyDictionary<string, string> SourceEntries => Texts;

        /// <summary>
        /// Returns the text for the key in the selected locale when the Unity Localization
        /// tables provide it, otherwise the English source text. Unknown or null keys return
        /// the key itself as a visible fallback, so missing entries are easy to spot.
        /// </summary>
        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }
            if (TryGetLocalized(key, out string localized))
            {
                return localized;
            }
            return Texts.TryGetValue(key, out string text) ? text : key;
        }

        /// <summary>
        /// Docs/10 string table collection name for a localization key, by key prefix.
        /// Shared by the runtime lookup and the editor exporter so both always agree.
        /// </summary>
        public static string GetTableName(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return "UI_Text";
            }
            if (key.StartsWith("item.", System.StringComparison.Ordinal)) return "Item_Text";
            if (key.StartsWith("skill.", System.StringComparison.Ordinal)) return "Skill_Text";
            if (key.StartsWith("skilltree.", System.StringComparison.Ordinal)) return "Skill_Text";
            if (key.StartsWith("passive.", System.StringComparison.Ordinal)) return "Skill_Text";
            if (key.StartsWith("rune.", System.StringComparison.Ordinal)) return "Skill_Text";
            if (key.StartsWith("class.", System.StringComparison.Ordinal)) return "Class_Text";
            if (key.StartsWith("boss.", System.StringComparison.Ordinal)) return "Boss_Text";
            if (key.StartsWith("enemy.", System.StringComparison.Ordinal)) return "Enemy_Text";
            if (key.StartsWith("tutorial.", System.StringComparison.Ordinal)) return "Tutorial_Text";
            if (key.StartsWith("stat.", System.StringComparison.Ordinal)) return "Stat_Text";
            if (key.StartsWith("demo.", System.StringComparison.Ordinal)) return "Demo_Text";
            return "UI_Text";
        }

        private static bool TryGetLocalized(string key, out string value)
        {
            value = null;
            if (!LocalizationSettings.HasSettings)
            {
                return false;
            }
            // Installed before the IsDone check so the init-completed callback is registered on
            // the very first Get() call, even while initialization is still running.
            EnsureLocalizationHooks();
            // The getter kicks off initialization on first use; fall back to English until done
            // so Get() never blocks a frame waiting on table loads.
            if (!LocalizationSettings.InitializationOperation.IsDone)
            {
                return false;
            }
            if (LocalizationSettings.SelectedLocale == null)
            {
                return false;
            }

            string tableName = GetTableName(key);
            if (!TableCache.TryGetValue(tableName, out StringTable table))
            {
                table = LocalizationSettings.StringDatabase.GetTable(tableName);
                TableCache[tableName] = table;
            }

            StringTableEntry entry = table != null ? table.GetEntry(key) : null;
            if (entry == null || string.IsNullOrEmpty(entry.Value))
            {
                return false;
            }
            value = entry.Value;
            return true;
        }

        private static void EnsureLocalizationHooks()
        {
            if (hooksInstalled)
            {
                return;
            }
            hooksInstalled = true;
            LocalizationSettings.SelectedLocaleChanged += _ =>
            {
                TableCache.Clear();
                QueueLocaleTextsChanged();
            };
            var initOperation = LocalizationSettings.InitializationOperation;
            if (!initOperation.IsDone)
            {
                initOperation.Completed += _ => QueueLocaleTextsChanged();
            }
        }

        // Both hooks above can fire from inside the Addressables ResourceManager.Update pump,
        // where any synchronous table load (WaitForCompletion in TryGetLocalized) throws
        // "Reentering the Update method is not allowed". Posting to the main-thread
        // SynchronizationContext runs the subscribers on the next pump, outside that callback.
        private static bool localeTextsChangedQueued;

        private static void QueueLocaleTextsChanged()
        {
            if (localeTextsChangedQueued)
            {
                return;
            }
            System.Threading.SynchronizationContext context = System.Threading.SynchronizationContext.Current;
            if (context == null)
            {
                LocaleTextsChanged?.Invoke();
                return;
            }
            localeTextsChangedQueued = true;
            context.Post(_ =>
            {
                localeTextsChangedQueued = false;
                LocaleTextsChanged?.Invoke();
            }, null);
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
