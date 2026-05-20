# Localization and Steam Marketing

## Localization Strategy

**English is the source language.** All original UI text, gameplay text, and localization keys are authored in English first. Every other language is translated from the English source, and the English strings remain the canonical reference whenever translations disagree.

The title is English-first, but meaning should survive translation.

Title:

- English: AshenVeil
- Korean meaning: 잿빛 장막

Good localization traits:

- Short
- Concrete imagery
- No puns
- No idioms
- No deep culture-specific meaning
- Easy to pronounce
- Visually strong in capsule art

## Initial Languages

For demo, prioritize:

1. English
2. Korean
3. Japanese
4. Simplified Chinese
5. Traditional Chinese

Optional after demo:

- Spanish
- German
- French
- Portuguese-Brazil
- Russian

## Localization Scope for Demo

Localize only essential text:

- Menu
- Options
- Controls
- Skill names
- Item stat labels
- Tutorial text
- Boss name
- Demo ending CTA
- Steam store short description

## String Key Rule

Use localization keys from the start.

Example:

```text
ui.start_demo
ui.options
skill.ash_slash.name
skill.ash_slash.desc
item.stat.attack_power
boss.veilwarden.name
demo.end.wishlist
```

## Class Name Localization

Class names are player-facing and follow these localization rules:

- **All class names must use localization keys.** Do not hardcode class names in UI, menus, character select, or store copy.
- **English class names are the source names:** Ashbound Berserker, Dawnwarden, Veil Huntress, Ember Arcanist, Thornbinder.
- Korean, Japanese, Simplified Chinese, and Traditional Chinese versions must **preserve the intended meaning and mood** rather than being literal word-for-word translations. A natural, evocative name in each language is preferred over a mechanical translation.
- The internal design-inspiration words (Barbarian, Paladin, Amazon, Sorceress, Druid) must never appear in any localized class name or other player-facing text.

Example class name keys:

```text
class.ashbound_berserker.name
class.dawnwarden.name
class.veil_huntress.name
class.ember_arcanist.name
class.thornbinder.name
```

## Steam Page Positioning

Short description draft:

> Cut through cursed hordes, collect randomized gear, and challenge the guardian beyond the AshenVeil in a fast-paced 2D dark fantasy hack-and-slash ARPG.

## Steam Tags

Potential tags:

- Action RPG
- Hack and Slash
- Dungeon Crawler
- Loot
- 2D
- Dark Fantasy
- Singleplayer
- Isometric or Top-Down
- Action
- RPG
- Fantasy
- Atmospheric

Final tags should match the actual demo.
