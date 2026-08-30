# Game Concept and Scope

## Title

Official localized display names (fixed 2026-08-13):

| Locale | Official title |
|---|---|
| English | **ASHENVEIL** |
| 한국어 | **잿빛 장막** |
| 日本語 | **灰の帳** |
| 简体中文 | **灰烬帷幕** |
| 繁體中文 | **灰燼帷幕** |

Use these exact forms in Steam localized app names, localized title text, capsule logos, trailers, and marketing. `AshenVeil` remains the internal project, namespace, tool-menu, filename, and save-folder identifier for compatibility.

## One-Line Pitch

A fast 2D dark fantasy hack-and-slash ARPG where players cut through cursed hordes, collect randomized gear, and descend into ruined lands hidden behind the Ashen Veil.

## Player Fantasy

The player should feel like:

- A lone cursed warrior
- Surrounded but not helpless
- Constantly finding stronger gear
- Becoming visibly more powerful
- Pulled deeper into a ruined dark fantasy world

## Core Pillars

### 1. Immediate Combat

The first enemy encounter must be understandable within 10 seconds.

### 2. Loot Excitement

The player should see item drops frequently and understand rarity quickly.

### 3. Build Growth

Equipment and skills should change how the player fights.

### 4. Dark Fantasy Mood

Use bleak environments, cursed enemies, ash/fire/ruin imagery, and heavy sound design.

### 5. Short Demo Loop

The demo should reach its strongest moment within 15–25 minutes.

## Demo Structure

1. Title screen
2. Short intro text or visual
3. Player starts in the Town hub (Emberkeeper healer + dungeon waystone; Docs/12 2026-06-21)
4. Tutorial fight
5. First loot drop
6. Skill unlock or equipment upgrade
7. Dungeon/ruins entry
8. Elite fight
9. Boss fight
10. Demo ending screen
11. Wishlist CTA

## Demo Content

| Category | Scope |
|---|---|
| Playable classes | 2 demo target, +1 stretch goal (see Class Roadmap) |
| Active skills | 4 per playable class |
| Maps | Town hub + tutorial field + 1 large boss-gated dungeon (editor-baked room grid ~10x the original arena, corner boss room, in-map waypoints; Docs/12 2026-07-03) |
| Normal enemies | 6 |
| Elite enemies | 2 |
| Bosses | 1 main boss, optional mini-boss |
| Item rarities | Common, Magic, Rare, Relic |
| Equipment slots | Weapon, Armor, Gloves, Boots, Amulet, Ring |
| Demo duration | 15–25 minutes |

## Class Roadmap

AshenVeil is planned around six long-term playable class archetypes. The Steam Next Fest demo intentionally ships only a subset of them; the full roster is Early Access roadmap content. Store copy, trailers, and marketing must not promise all six classes for the demo.

### Long-Term Class Archetypes

| # | Class (English source) | Korean Name (fixed 2026-06-29) | Role | Design Inspiration (internal only) |
|---|---|---|---|---|
| 1 | Ashbound Berserker | 광전사 | Melee bruiser; beginner-friendly; hit-feel showcase | barbarian-style melee warrior |
| 2 | Dawnwarden | 성기사 | Holy knight; defense, aura, shield, support-like melee | paladin-style guardian |
| 3 | Veil Huntress | 발키리 | Ranged physical attacker; traps; mobility | amazon-style ranged hunter |
| 4 | Ember Arcanist | 원소술사 | Ranged magic; AoE; trailer-friendly visual skills | sorceress-style caster |
| 5 | Thornbinder | 드루이드 | Nature magic; poison; thorns; later summon/transformation | druid-style nature caster |
| 6 | Ashen Shade | 어쌔신 | Melee/stealth burst; daggers; evasion and mobility | assassin-style rogue |

The "Design Inspiration" column is internal direction only. The English words **Barbarian, Paladin, Amazon, Sorceress, Assassin, and Druid must never appear in English player-facing text**, UI, store copy, or marketing. The English source names above are the only English class names that ship. See the Forbidden section of `CLAUDE.md`.

**Korean naming exception (2026-06-29):** the owner fixed the Korean class display names to standard, widely-used genre terms — 광전사 / 원소술사 / 드루이드 / 발키리 / 성기사 / 어쌔신 — judging them common genre vocabulary rather than Diablo-specific in Korean. This relaxes the "evocative, not literal" localization preference for the Korean locale only; the English-side rule above is unchanged. See `Docs/12_DECISION_LOG.md` (2026-06-29) and `Docs/10_LOCALIZATION_STEAM_MARKETING.md`.

### Steam Next Fest Demo Class Scope

- **Demo playable target (2 classes):** Ashbound Berserker, Ember Arcanist
- **Stretch goal (1 class, only if time allows):** Veil Huntress
- **Early Access roadmap (post-demo):** Dawnwarden, Thornbinder, Ashen Shade

Scope control:

- The Next Fest demo target is **2 playable classes**.
- The 3rd class, Veil Huntress, is a **stretch goal only** and must not be presented as guaranteed demo content.
- Dawnwarden, Thornbinder, and Ashen Shade are **Early Access roadmap content**, not demo content.
- Do not overpromise all 6 classes for the demo in any store page, trailer, or marketing copy.

## Avoid

- Direct Diablo UI imitation
- Direct Diablo class names
- Direct Diablo item naming style
- Overly generic AI art mixture
- Too many unrelated asset styles
