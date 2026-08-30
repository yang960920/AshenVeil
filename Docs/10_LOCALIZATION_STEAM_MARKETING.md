# Localization and Steam Marketing

## Localization Strategy

**English is the source language.** All original UI text, gameplay text, and localization keys are authored in English first. Every other language is translated from the English source, and the English strings remain the canonical reference whenever translations disagree.

Official localized display names (fixed 2026-08-13):

| Locale | Steam language | Official title |
|---|---|---|
| English | English | **ASHENVEIL** |
| 한국어 | Korean | **잿빛 장막** |
| 日本語 | Japanese | **灰の帳** |
| 简体中文 | Simplified Chinese | **灰烬帷幕** |
| 繁體中文 | Traditional Chinese | **灰燼帷幕** |

These are proper names, not translation drafts. Preserve the exact capitalization and characters in Steam localized app names, title UI, logo art, trailers, and marketing. `AshenVeil` remains the internal project/code/save identifier and must not be renamed as part of display-title localization.

Good localization traits:

- Short
- Concrete imagery
- No puns
- No idioms
- No deep culture-specific meaning
- Easy to pronounce
- Visually strong in capsule art

## Localization Policy

This is the authoritative localization policy for ASHENVEIL.

### Source Language

- **English is the source language.** All original strings and localization keys are authored in English first. English is the canonical reference whenever translations disagree.

### Priority Verified Demo Languages

The Steam Next Fest demo targets five priority languages, in this order:

1. English (source)
2. Korean
3. Japanese
4. Simplified Chinese
5. Traditional Chinese

These are the only languages that should be listed as officially supported for the demo.

### Long-Term Scalability

- The localization structure should be built so it can scale to many more languages later (a long-term goal sometimes described informally as "95-language ready").
- Broad multi-language support is a **long-term scalable structure goal, not a Next Fest demo promise.** Do not advertise dozens of languages for the demo.

### Steam Official Language Support

- The Steam store page must list **only verified languages** under officially supported languages.
- For the demo, verified languages are: English, Korean, Japanese, Simplified Chinese, Traditional Chinese.

### AI-Assisted Translation

- AI-assisted translation may be used to draft or expand languages.
- Important languages must be **reviewed manually or cross-checked** before release.
- AI-assisted languages that have not been reviewed must **not** be advertised as officially supported until they are reviewed.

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

## Localization Key Naming Convention

Use localization keys from the start. Keys are lowercase, dot-separated, and grouped by category.

### Key Categories

| Category | Used for |
|---|---|
| `ui.*` | General UI labels and buttons |
| `menu.*` | Main menu and navigation |
| `options.*` | Options / settings screen |
| `tutorial.*` | Tutorial and control hints |
| `class.*` | Playable class names and descriptions |
| `skill.*` | Skill names and descriptions |
| `item.*` | Item names, descriptions, rarity labels |
| `stat.*` | Stat labels |
| `enemy.*` | Enemy names |
| `boss.*` | Boss names and intro text |
| `demo.*` | Demo intro and demo-ending text |
| `steam.*` | Steam store copy surfaced in-game |

### Key Format Rules

- Lowercase only; words separated by underscores; segments separated by dots.
- Name/description pairs use `.name` and `.desc` suffixes.
- Keep keys stable: rename the string value, not the key, once translation work begins.

### Example Keys

```text
ui.start_game
ui.options
ui.quit
ui.language
menu.continue
options.audio
tutorial.move
tutorial.attack
class.ashbound_berserker.name
class.ashbound_berserker.desc
skill.ash_cleave.name
skill.ash_cleave.desc
item.rarity.common
item.rarity.magic
item.rarity.rare
item.rarity.relic
stat.attack_power
stat.defense
enemy.hollow_thrall.name
boss.veilwarden.name
demo.end.title
demo.end.wishlist
steam.short_description
```

## Class Name Localization

Class names are player-facing and follow these localization rules:

- **All class names must use localization keys.** Do not hardcode class names in UI, menus, character select, or store copy.
- **English class names are the source names:** Ashbound Berserker, Dawnwarden, Veil Huntress, Ember Arcanist, Thornbinder, Ashen Shade.
- Japanese, Simplified Chinese, and Traditional Chinese versions should **preserve the intended meaning and mood** rather than being literal word-for-word translations. A natural, evocative name in each language is preferred over a mechanical translation.
- **Korean class names (fixed 2026-06-29):** the owner fixed Korean to standard, widely-used genre terms — 광전사 / 원소술사 / 드루이드 / 발키리 / 성기사 / 어쌔신 — overriding the "evocative, not literal" preference for the Korean locale only. The owner judged these common genre vocabulary, not Diablo-specific in Korean. See `Docs/12_DECISION_LOG.md` (2026-06-29).
- The internal design-inspiration English words (Barbarian, Paladin, Amazon, Sorceress, Assassin, Druid) must never appear in **English** player-facing text. They are not the source names — the evocative English names above are. Korean is the documented exception (it uses the standard terms above by the owner's 2026-06-29 decision).

Example class name keys:

```text
class.ashbound_berserker.name
class.dawnwarden.name
class.veil_huntress.name
class.ember_arcanist.name
class.thornbinder.name
class.ashen_shade.name
```

## Class Localization Key Plan

Initial localization keys for the six long-term classes. Each class uses a `.name` key and a `.desc` key. English is the source name; the Korean column records the fixed Korean display names (owner decision 2026-06-29), not an evocative or word-for-word translation.

| Class | `.name` key | `.desc` key | English source name | Korean name (fixed 2026-06-29) |
|---|---|---|---|---|
| Ashbound Berserker | `class.ashbound_berserker.name` | `class.ashbound_berserker.desc` | Ashbound Berserker | 광전사 |
| Ember Arcanist | `class.ember_arcanist.name` | `class.ember_arcanist.desc` | Ember Arcanist | 원소술사 |
| Veil Huntress | `class.veil_huntress.name` | `class.veil_huntress.desc` | Veil Huntress | 발키리 |
| Dawnwarden | `class.dawnwarden.name` | `class.dawnwarden.desc` | Dawnwarden | 성기사 |
| Thornbinder | `class.thornbinder.name` | `class.thornbinder.desc` | Thornbinder | 드루이드 |
| Ashen Shade | `class.ashen_shade.name` | `class.ashen_shade.desc` | Ashen Shade | 어쌔신 |

**Translation rule:** Japanese, Simplified Chinese, and Traditional Chinese class names must preserve the intended meaning and fantasy tone (do not translate word-for-word; choose a natural, evocative name in each language). Korean is the exception — the owner fixed Korean to standard genre terms on 2026-06-29 (see the table's Korean column and `Docs/12_DECISION_LOG.md`).

Demo scope reminder: only Ashbound Berserker and Ember Arcanist are demo classes, with Veil Huntress as a stretch goal. Dawnwarden, Thornbinder, and Ashen Shade keys are reserved for Early Access. See `Docs/02_GAME_CONCEPT_AND_SCOPE.md`.

## Localization Implementation Plan

- Use the **Unity Localization package** for runtime localization (installed 2026-06-12, version 1.5.11).
- After the localization foundation is implemented, **do not hardcode player-facing text.** Use localization keys.
- Localization keys must be used for UI, tutorial, class names, skill names, item names, stat labels, boss names, and demo-ending text.
- Use **English as the source string table.**
- Add **Korean, Japanese, Simplified Chinese, and Traditional Chinese** tables first.
- Expand to additional languages only after the demo text is stable.

## Unity Localization Setup (Implemented 2026-06-12)

Implemented as Phase 4 slice 1 with explicit owner approval (see `Docs/12_DECISION_LOG.md`).
The setup below is automated by the editor menu **AshenVeil > Setup > Build Localization Tables**
(`LocalizationSetupBuilder`), which is idempotent and never overwrites manually edited entries:

1. `com.unity.localization` 1.5.11 is in `Packages/manifest.json`.
2. The builder creates and activates `LocalizationSettings`
   (`Assets/_Project/ScriptableObjects/Localization/`).
3. Locales created by the builder:
   - English (`en`, source + startup fallback)
   - Korean (`ko`, AI-drafted first pass, requires human review before being advertised)
   - Japanese (`ja`, empty — falls back to English)
   - Simplified Chinese (`zh-Hans`, empty — falls back to English)
   - Traditional Chinese (`zh-Hant`, empty — falls back to English)
4. String Table Collections created by the builder:
   - `UI_Text`
   - `Tutorial_Text`
   - `Class_Text`
   - `Skill_Text`
   - `Item_Text`
   - `Stat_Text`
   - `Enemy_Text`
   - `Boss_Text`
   - `Demo_Text`
5. UI text flows through `UiTextSource.Get(key)`, which reads the selected locale's string
   table first (key routed to its collection by `UiTextSource.GetTableName`) and falls back
   to the English source dictionary. English source strings live in `UiTextSource` and are
   exported into the `en` tables by the builder; do not edit the `en` tables by hand.

## Steam Page Positioning

Short description draft:

> Cut through cursed hordes, collect randomized gear, and challenge the guardian beyond the AshenVeil in a fast-paced 2D dark fantasy hack-and-slash ARPG.

### Long Description Draft (English source, 2026-06-12)

> **The Veil that guarded the living world has burned to ash.**
>
> From its embers crawl the Hollow — shambling thralls, bone archers, burning
> wardens — and something far older keeps the gate. Choose your path, carve
> through the swarm, grow stronger with every kill, and face the Veilwarden.
>
> **Two ways to fight**
> Play the Ashbound Berserker, a relentless melee warrior fueled by fury, or
> the Ember Arcanist, a ranged caster wielding ember and veilfire. Each class
> has four active skills and its own skill tree.
>
> **Loot that matters**
> Every enemy can drop randomized gear across four rarities, from Common
> scraps to Relics with real build-changing power. Equip, compare, and grow.
>
> **Fast, readable 2D combat**
> Telegraphed boss patterns, a wall-aware dash, elites that change how a
> fight flows — combat is quick to read and hard to put down.
>
> **An honest demo**
> The Next Fest demo is a focused 15–25 minute run: learn the fight, clear
> the dungeon, defeat the Veilwarden. If you enjoy it, wishlist ASHENVEIL to
> follow the road to launch.

### Long Description Draft (Korean, AI draft - review with Docs/18 batch)

> **산 자들의 세계를 지키던 장막이 재가 되어 타버렸다.**
>
> 그 잔불 속에서 공허한 것들이 기어 나온다 — 휘청이는 노예들, 뼈 궁수,
> 불타는 파수병. 그리고 그 문을 지키는, 훨씬 더 오래된 무언가. 그대의 길을
> 선택하고, 무리를 가르고, 처치할 때마다 강해져 장막의 파수꾼과 맞서라.
>
> **두 가지 전투 방식**
> 분노를 연료 삼는 근접 전사 '광전사', 또는 잿불과 장막불을 다루는
> 원거리 시전자 '원소술사'. 각 클래스는 4개의 액티브 스킬과
> 전용 스킬 트리를 가집니다.
>
> **의미 있는 전리품**
> 모든 적이 4단계 희귀도의 무작위 장비를 떨어뜨립니다. 흔한 고철부터
> 빌드를 바꾸는 유물까지 — 장착하고, 비교하고, 성장하세요.
>
> **빠르고 읽기 쉬운 2D 전투**
> 예고되는 보스 패턴, 벽을 인식하는 대시, 전투의 흐름을 바꾸는 엘리트 —
> 빠르게 파악하고 쉽게 멈출 수 없는 전투.
>
> **정직한 데모**
> Next Fest 데모는 15–25분의 집중된 한 판입니다: 전투를 익히고, 던전을
> 돌파하고, 장막의 파수꾼을 쓰러뜨리세요. 재미있었다면 출시까지의 여정을
> 함께할 수 있도록 잿빛 장막을 찜해 주세요.

Store copy rules: the long description must only promise what the demo/EA
roadmap actually contains (no six-class promise for the demo, no multiplayer,
no procedural worlds). When store copy is surfaced in-game, it must move to
`steam.*` localization keys.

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
