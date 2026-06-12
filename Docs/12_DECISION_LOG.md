# Decision Log

Use this file to record major project decisions.

## Format

```text
Date:
Decision:
Reason:
Alternatives considered:
Impact:
Owner:
```

## Decisions

### 2026-05-21 — Project title fixed as AshenVeil

Decision: Use AshenVeil as the project title.

Reason: English-first, dark fantasy tone, localization-friendly, suitable for Steam.

Impact: All project docs, prompts, and Steam planning should use AshenVeil.

### 2026-06-10 — Demo progression: level-up system with a 12-node mini skill tree

Decision: Add a level-up system to the demo (XP from kills, level cap 8, +1 skill point and small flat stat growth per level) with a skill-point mini skill tree per class: one unlock node per active skill plus two enhancement nodes per skill (12 nodes for the Ashbound Berserker; the basic attack is unlocked by default). Total purchasable cost (11 points) intentionally exceeds the obtainable points (7), so builds involve choices.

Reason: Docs/00 promises "Basic stat growth" and Docs/02's demo structure lists "Skill unlock" (step 6); the project owner explicitly wants level-ups to grant skill-learning goals with some granularity. Docs/08's "no complex build guide" principle caps the depth at one enhancement layer.

Alternatives considered: (1) linear unlock track without points - lowest risk but no granularity; (2) hybrid with one rank-up per skill - middle ground. The owner chose the point + enhancement-node tree.

Impact: New Progression and Skills runtime systems, a K-key skill tree screen, Q/W/E skill slots, and a level/XP HUD. The full branching multi-tier tree remains Early Access roadmap content, not demo scope.

Owner: Project owner (선택), implemented by Claude Code.

### 2026-06-11 — Phase 2 (Core Loop Alpha) officially closed; demo QoL additions approved; vendor selling deferred

Decision: Phase 2 is officially closed, ahead of the June 15 - July 12 schedule. All four exit criteria are met and were verified by a human 10-minute Play Mode pass on 2026-06-11: monsters drop equipment (rarity-weighted table, 40% drop chance), the player can equip items, stats visibly change, and the player can complete a 10-minute loop (enemy spawner keeps the field populated; death/respawn flow keeps the loop running). Two small QoL additions are approved inside demo scope before Phase 3 content work: (1) draggable UI windows (character window, skill tree window) and (2) bag item discard via Shift+Right-click, implemented as a drop back to the ground (recoverable ItemDrop, no confirmation popup needed) rather than destruction. Vendor selling stays OUT of the demo.

Reason: The owner requested inventory mobility and an item disposal path after live verification. Discard is needed before long sessions because the 24-slot bag fills up with a 40% drop rate and previously could not be emptied. Selling is explicitly listed as not required for the demo in Docs/07 ("Vendor economy") and would pull in shop NPC, currency, and shop UI systems.

Alternatives considered: (1) item destruction with a confirmation popup - more UI work and accidental-loss risk; (2) selling from the bag without a shop - violates the Docs/07 demo scope line. Drop-to-ground was chosen as the smallest reversible mechanic.

Impact: New UiWindowDrag and PlayerItemDropper components, Shift+Right-click support on ItemSlotUI, and a Player.prefab wiring change. Every item already stores sellValue, so an Early Access vendor can attach without data migration. Phase 3 (Content Alpha) planning starts now; the second demo class (Ember Arcanist, projectile combat) is the first Phase 3 work item as the largest remaining technical risk.

Owner: Project owner (decision), implemented by Claude Code.

### 2026-06-11 — Phase 3 (Content Alpha) officially closed, one month ahead of schedule

Decision: Phase 3 is officially closed on 2026-06-11, ahead of the July 13 - August 9 schedule. Delivered and human-verified in Play Mode: the full Docs/08 enemy roster (6 normal + 2 elite variants on a data-driven Enemy_Base prefab), the Veilwarden boss (3 telegraphed patterns, phase 2 at 50%, boss bar, guaranteed Rare+ drop, demo-ending trigger), the combat feel pass (hit flash, camera shake, audio hook manager), the demo intro (class select for both approved demo classes + controls reference) and demo ending (wishlist CTA + keep playing), the tutorial field tilemap arena with wall-aware dash and projectile blocking, and camera follow. Two bugs found in verification were fixed the same day: a missing using directive (25be6e1) and skill tree rows not rebuilding on the new runtime class switch (8a2f866).

Carve-outs (explicitly deferred, not forgotten): (1) the second combat map (dungeon) - the Build Tutorial Field pipeline makes this a layout-constants variation; (2) actual audio files - all six AudioManager clip slots stay intentionally empty until licensed audio is sourced and recorded in Docs/16. Both move to the Phase 4 window alongside store-page work.

Reason: All other Phase 3 exit criteria are met (start-to-boss completable, no blocker bugs); the owner chose to close the phase and bank the month of schedule margin.

Impact: Phase 4 (Vertical Slice / Store Page Prep) can start early. The localization foundation (UiTextSource -> Unity Localization export) and the mini save scope discussion are the first Phase 4 technical items, next to the dungeon map and audio sourcing.

Owner: Project owner (decision), implemented by Claude Code.

### 2026-06-12 — Phase 4 opened with the localization foundation; Unity Localization package install approved

Decision: Phase 4 (Vertical Slice / Store Page Prep) starts on 2026-06-12, about two months ahead of its August 10 window, with the localization foundation as slice 1 (as planned in the Phase 3 closure decision). The owner explicitly approved (1) installing the Unity Localization package — the "later task requiring explicit user approval" from Docs/10 — pinned to 1.5.11 (includes the Unity 6.3 GetInstanceId fix; current editor is 6000.3.5f2), and (2) including an AI-drafted Korean first pass in the export alongside the English source.

Reason: All player-facing strings were already isolated in UiTextSource under final Docs/10 keys, so the foundation is the planned mechanical key-table export. Drafting Korean now lets the owner — a Korean speaker — verify locale switching end to end in Play Mode instead of validating against empty tables; per the Docs/10 AI-translation rule the draft must be human-reviewed before Korean is advertised as a supported language.

Alternatives considered: (1) a custom lightweight table system without the package — rejected, Docs/10 prescribes the Unity Localization package and the demo needs its proven locale plumbing; (2) English-only export with all translation deferred — rejected by the owner in favor of a verifiable Korean draft.

Impact: com.unity.localization 1.5.11 and its Addressables dependency enter the manifest (future demo builds must keep "Build Addressables on Player Build" enabled — flagged for the Phase 5 build checklist). UiTextSource.Get consults the string tables first with English fallback, so no UI call sites change. ja/zh-Hans/zh-Hant tables exist but are empty (English fallback) until translation passes. Remaining Phase 4 queue: dungeon map (carve-out), audio sourcing (carve-out), mini save scope discussion, store page draft/capsule/trailer/screenshots.

Owner: Project owner (decision), implemented by Claude Code.

### 2026-06-12 — Dungeon map stays in the same scene, connected by a corridor

Decision: the second combat map (dungeon, the Phase 3 carve-out) is built in the same scene as the tutorial field — east of it, connected by a walled corridor through a gap cut in the tutorial field's east border wall — via the new idempotent menu AshenVeil > Setup > Build Dungeon Map. There is no scene-transition system in the demo.

Reason: a separate dungeon scene would require a player-persistence system (stats, inventory, equipment, skill tree state across scene loads) that nothing else in the demo needs — a new major system outside MVP scope. The corridor approach reuses every shipped system unchanged: camera follow, wall-aware dash, projectile blocking, the spawner, and the boss fight all work without new runtime code.

Alternatives considered: (1) separate scene + DontDestroyOnLoad player — adds the persistence system and scene-flow risk; (2) same-scene teleporter — smaller, but still needs a new gameplay component and breaks spatial continuity; the corridor needs zero runtime code.

Impact: the demo flow becomes tutorial field -> corridor -> dungeon (elite-heavy EnemySpawner_Dungeon) -> partitioned boss room (Boss_Veilwarden moved from (14,0) to (60,0)). Death inside the dungeon respawns the player at the tutorial-field start — an acceptable walk-back for a 15–25 minute demo, to be revisited if playtests complain. Straight-line enemy pathing snags more often on corridor walls (existing known limitation; pathfinding stays out of demo scope).

Owner: scope per MVP rules; design defaults chosen by Claude Code under the owner's "proceed with all" instruction (2026-06-12).

### 2026-06-12 — Demo save scope: full progression save, single slot

Decision: the demo gets a progression save, not just settings. Saved data: chosen class, level, XP, unspent skill points, purchased skill tree nodes, bag inventory, and equipped items. Single implicit slot (no slot UI), JSON file in Application.persistentDataPath. The class select screen gains a Continue option when a save exists. On load the player starts at the tutorial-field spawn (no mid-map position restore). Out of scope: multiple slots, cloud save, settings beyond the selected language (language persistence comes free with the same slice via PlayerPrefs or the save file).

Reason: owner decision (2026-06-12) — a 15-25 minute demo still loses meaningful progress on a crash or quit, and Next Fest players frequently play in more than one sitting; losing a Relic drop to a closed window is wishlist-hostile.

Alternatives considered: settings-only save (recommended as the smaller slice) and no save — both rejected by the owner in favor of progress continuity.

Impact: needs stable item identity for serialization (ItemData assets currently have no ID field - serialize by asset name or add an explicit id), save triggers (class select, level up, equip/unequip, pickup/discard, boss kill, quit), versioned JSON for forward compatibility, and a Continue button on the class select screen. Implemented as the next code slice after the dungeon map verification passes; design details go through the standard Before Coding plan.

Owner: Project owner (decision), implementation planned by Claude Code.
