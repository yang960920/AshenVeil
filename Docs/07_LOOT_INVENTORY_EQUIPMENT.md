# Loot, Inventory, and Equipment

## Goal

The demo must quickly prove ARPG loot satisfaction.

The player should see:

- Items drop from enemies
- Item rarity colors
- Item comparison
- Equip action
- Stat change
- Stronger combat after equipping

## Item Rarity

| Rarity | Color Concept | Options |
|---|---|---|
| Common | White/gray | Base stats only |
| Magic | Blue | 1 affix |
| Rare | Yellow | 2–3 affixes |
| Relic | Orange | Unique effect |

## Equipment Slots

MVP slots:

- Weapon
- Armor
- Gloves
- Boots
- Amulet
- Ring

## Core Item Data

Each item should have:

- ID
- Display name key
- Description key
- Icon
- Rarity
- Item type
- Base stats
- Affixes
- Required level
- Sell value

## Stats

Initial stat list:

| Stat | Purpose |
|---|---|
| Attack Power | Damage |
| Defense | Reduces damage |
| Max HP | Survival |
| Attack Speed | Faster attacks |
| Move Speed | Faster movement |
| Critical Chance | Burst |
| Critical Damage | Burst scaling |
| Life Steal | Sustain |
| Skill Cooldown Reduction | Build variety |

## Loot Drop Rules

Early demo should be generous.

Recommended first tuning:

- Common: 55%
- Magic: 30%
- Rare: 12%
- Relic: 3%

For boss:

- Guaranteed Rare
- Small chance Relic
- Several currency or material drops

## Inventory MVP

Required:

- Grid inventory
- Item hover tooltip
- Left-click pickup
- Right-click equip
- Compare equipped item

Not required for demo:

- Sorting
- Stash
- Vendor economy
- Crafting
- Complex item filters
