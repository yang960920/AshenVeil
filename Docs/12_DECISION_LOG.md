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

### 2026-06-20 — Enemy aggro: camera-range detection replaces global auto-chase

Decision: regular enemies no longer chase from spawn. EnemyData gains detectionRadius (idle until the player is within it, then enter combat) and deaggroRadius (0 = chase to death once engaged). All 8 current EnemyData assets are set to detectionRadius 9 / deaggroRadius 0 — 9 world units ≈ the camera's horizontal half-width (orthographic size 5, ~8.9 units), so enemies wake roughly as they come on-screen. detectionRadius 0 keeps the legacy immediate-swarm behavior as a per-enemy fallback. Boss-summoned adds force combat on spawn; ranged/pulse behaviors are gated so idle enemies never harm the player. Implemented and human-verified in Play Mode on 2026-06-20.

Reason: the owner wants enemies to engage on approach rather than swarming the whole map at once, especially as maps get wider. The boss already had this exact aggroRange→fighting pattern, so it was ported to regular enemies.

Alternatives considered: literal camera-viewport detection (Renderer.isVisible / WorldToViewportPoint) — rejected as non-deterministic across zoom/aspect/DPI and prone to editor-camera false wakes; a detection radius tuned to screen half-width gives the same "wakes on camera" feel deterministically and is per-enemy tunable.

Impact: EnemyController gains an Idle/Combat state machine and ForceCombat()/ResetToIdle() (the latter pre-exposed for the future map-reset/town-respawn flow); EnemyData gains detectionRadius/deaggroRadius; EnemyRangedAttack/EnemyPulse gate on combat state; BossController forces combat on summoned adds. 5 scripts + 8 data assets. de-aggro is off (chase to death) for now; a positive deaggroRadius can be added later if enemy trains on wide maps become a problem.

Owner: Project owner (request + value tuning to 9), implemented by Claude Code.

### 2026-06-20 — Demo scope tightened to 2–3 maps; boss-gated progression with town-NPC farming reset

Decision: the Oct 2026 Next Fest demo targets 2–3 maps total (wider, more varied), not the 9-map full vision. Progression is linear and boss-gated: defeating a dungeon's boss once permanently unlocks the next dungeon. Trash + unique + boss monsters do NOT respawn on their own; they regenerate only when the player returns to town and presses a "regenerate" button on the healer NPC — a farming/re-fight loop. The unlock gate is permanent (non-volatile, saved); the map reset is volatile (runtime-only). Re-killing a regenerated boss never re-locks progression.

Reason: owner direction for a focused, finishable demo. The permanent-gate / volatile-reset split lets players farm bosses for gear without ever softlocking forward progress.

Alternatives considered: full town hub with multi-scene loading + vendor/quest NPCs (per the 2026-06-19 planning docs) — deferred to Early Access as a new-major-system risk; pure sequential corridor (current code) — kept as the spine. Working direction is a hybrid: same-scene sequential spine + a minimal town/sortie-camp area for healing and the regenerate button, with multi-scene/vendor/quest pushed to EA.

Impact: future slices — (1) boss lifecycle refactor (Destroy → SetActive(false) + ResetEncounter, add bossId), the shared foundation for the gate and the reset; (2) SaveData boss-clear flag + a runtime DungeonGate; (3) EnemySpawner.ResetField + a MapResetService, first behind a debug key, then promoted to a town healer-NPC button. This narrows the 2026-06-12 "no scene-transition system" stance only to allow a same-scene mini-hub; multi-scene stays out of demo scope.

Owner: Project owner (scope + mechanics), design/sequencing by Claude Code.

### 2026-06-20 — In-game character art: Diablo quarter-view sprites via ComfyUI; production spec fixed

Decision: in-game character sprites use a Diablo-style painted look at a high-angle 3/4 quarter-view (camera looking down ~40°), generated with ComfyUI/ChatGPT from the capsule key art (identity/palette anchor) and hand-cleaned. Confirmed production spec: 512×512 per frame for heroes (256² normal monsters, 512² bosses, up to 1024² for giants); transparent PNG; feet at bottom-center, same canvas every frame; baked ground shadows removed (separate blob shadow). Import at PPU ≈ 256, Bilinear filter (not Point — painted, not pixel art), pivot Bottom Center, giving a ~2-world-unit character (~216 px on screen at 1080p, headroom for 1440p/4K; camera orthographic size 5 → 10 world units tall). Directions: front/Down first, then Up/Right (Left = flipX mirror); 8-direction diagonals only for heroes if time allows. Frame counts ~12–16 for the hero. Death normalization anchors all frames to the standing foot point (the body falls), unlike Idle/Walk/Attack which re-center feet per frame. Full spec in Docs/Planning/ArtDelivery §3.0.

Reason: the capsule art established the look; the owner is producing the first Berserker set (Idle/Walk/Attack/Death) this way. The old ArtBible pixel-art numbers (≈80 px character, 96 px canvas, PPU 32, Point filter) were for the pixel-art path and do not apply to this painted approach.

Alternatives considered: strict pixel art (rejected — owner chose the painted Diablo look); 1024² masters (rejected — native detail is ~290 px, so 1024 is empty upscale; 512 is the honest target).

Impact: supersedes the ArtBible §1 pixel numbers for characters (documented in ArtDelivery §3.0). First delivery: Berserker Idle/Walk/Attack/Death as normalized transparent frames → Claude Code imports at PPU 256 / Bottom Center and builds clips + Animator. AI provenance to be logged in Docs/17 when frames enter the build.

Owner: Project owner (art direction + generation), spec by Claude Code.

### 2026-06-21 — Demo start moves to a minimal Town scene

Decision: the demo will start in a dedicated minimal Town scene, not directly in the current combat scene and not in a same-scene town/sortie-camp area. The Town scene is approved as the new first playable scene and should contain only the foundation needed for the loop: player spawn, healer/regenerate interaction, and a dungeon entry portal/waystone into the current combat map. This supersedes the 2026-06-20 working direction of a same-scene mini-hub, but it does not approve the full 9-map town hub, vendor economy, quest system, or large multi-NPC town slice.

Reason: owner direction on 2026-06-21. The owner wants the player to start from town and wants the healer/regenerate loop placed in its long-term home now, avoiding throwaway same-scene camp work before the map loop expands.

Alternatives considered: (1) keep the 2026-06-20 same-scene mini-hub and move it later — lowest short-term risk but creates planned rework; (2) implement the full planning-doc town hub now — too broad for the immediate slice; (3) minimal Town scene first — chosen as the narrowest architecture change that matches the confirmed start flow.

Impact: next implementation order changes. Before EnemySpawner.ResetField is promoted to a healer button, the project needs a minimal scene-flow slice: create a Town scene, make it the build/start scene, add a small SceneFlow/portal route between Town and the current combat scene, preserve player class/progression/inventory/equipment/skill state across scene changes using the existing save/runtime state patterns, and keep boss-clear/DungeonGate progress permanent. Town healer can then call heal + PotionFlask.RefillAll + request/regenerate dungeon field without resetting DungeonProgress. Full vendor/quest/map-select systems remain out of this immediate slice.

Owner: Project owner (explicit confirmation), sequencing by Codex/Claude Code.

### 2026-06-21 — Town-to-dungeon farming loop implemented as the current demo spine

Decision: the minimal Town scene, dungeon portal route, healer rest/regenerate interaction, boss-gated DungeonGate unlock, and runtime-only field reset loop are now the accepted current demo spine. The player starts in `01_Town`, uses `Waystone_To_Dungeon01` to enter `04_Test_Combat`, can return through `Portal_To_Town`, and can use `Emberkeeper` to heal, refill potions, and queue a one-shot regeneration request for Dungeon01. This keeps permanent progression and volatile field reset separate: `DungeonProgress` / `clearedBossIds` / `DungeonGate_Demo01` remain saved and permanent, while enemy and boss regeneration is runtime-only.

Reason: the owner completed Play Mode measurement on 2026-06-21 and reported the result as satisfactory. The implemented loop now matches the 2026-06-20 boss-gated/farming-reset decision and the 2026-06-21 Town-start decision without expanding into full town, vendor, quest, or map-select scope.

Alternatives considered: (1) defer healer regeneration until after another map - rejected because the healer's long-term home is already the Town scene; (2) reset progression together with the field - rejected because it can re-lock gates and violates the permanent unlock rule; (3) direct cross-scene object references from Town to Combat - rejected in favor of a runtime-only one-shot request consumed by `MapResetService`.

Impact: `01_Town` is now a real start scene, `04_Test_Combat` owns combat-only reset service objects, scene transitions preserve live HP and potion charges, `Health` and `PotionFlask` changes mark the save dirty, and `EnemySpawner.ResetField()` / `MapResetService.RegenerateField()` support re-fighting the current field without undoing boss-clear progress. The next implementation should build on this loop rather than returning to the old direct-combat-start flow.

Owner: Project owner (Play Mode acceptance), implemented by Claude Code, reviewed/documented by Codex.

### 2026-06-29 — Korean class names fixed to standard genre terms; roster expands to six with a new Ashen Shade (어쌔신)

Decision: the Korean class display names are fixed as 광전사 (Ashbound Berserker), 원소술사 (Ember Arcanist), 드루이드 (Thornbinder), 발키리 (Veil Huntress), 성기사 (Dawnwarden), and 어쌔신 (Ashen Shade). The long-term roster grows from five to six archetypes: a new sixth class — English source name **Ashen Shade**, Korean 어쌔신, an assassin-style rogue — is added as Early Access roadmap content. English source names are unchanged; only the Korean locale changes. Demo scope is untouched: Ashbound Berserker and Ember Arcanist remain the only demo classes, Veil Huntress the lone stretch goal, and Dawnwarden/Thornbinder/Ashen Shade stay Early Access.

Reason: the owner — a Korean speaker — wants clean, instantly recognizable Korean class names instead of the longer evocative phrases (e.g. 잿빛에 묶인 광전사 → 광전사). The owner judged 드루이드/성기사/어쌔신 acceptable because they are standard, widely used genre vocabulary in Korean rather than Diablo-specific. This relaxes the Docs/10 "evocative, not literal" rule and the design-inspiration-word ban for the Korean locale only.

Alternatives considered: (1) keep the evocative Korean phrases — rejected, the owner wants short recognizable names; (2) also rename the English source names — rejected, the owner explicitly keeps English as-is ("영어소스는 그대로 유지하고 한글만 바꿀게요"); (3) coin custom Korean names to avoid 드루이드/어쌔신 and preserve anti-Diablo branding in Korean — rejected by the owner as unnecessary.

Impact: runtime data change is limited to the two demo classes' Korean entries (`Class_Text_ko.asset` + the `KoreanDraft` source in `LocalizationSetupBuilder.cs`). 드루이드/발키리/성기사/어쌔신 exist only in docs because Veil Huntress/Dawnwarden/Thornbinder/Ashen Shade have no runtime class assets yet (only Ashbound Berserker and Ember Arcanist ship as `PlayerClassData`). Localization keys are unchanged (`class.*.name` stays stable), so saves and EditMode tests are unaffected; ja/zh tables keep English fallback. The English-side rule still bans Barbarian/Paladin/Amazon/Sorceress/Assassin/Druid in English player-facing text, with Korean as the documented exception. `Docs/02`, `Docs/10`, `Docs/18`, and `CLAUDE.md` updated to match; the new class uses reserved keys `class.ashen_shade.name` / `class.ashen_shade.desc`.

Owner: Project owner (naming decision + Ashen Shade English-name choice), implemented by Claude Code.

### 2026-07-03 — Dungeon volume expands ~10x as an editor-baked room grid; in-map waypoint network approved

Decision: the demo dungeon inside `04_Test_Combat` grows to roughly 10x its current playable area as a grid of square rooms stamped from a room template, generated by a **seeded editor tool and baked into the scene** — every player ships the same fixed layout; nothing is generated at runtime. The boss room sits in one corner of the grid. An **in-map waypoint network** is approved: waypoints unlock on touch and allow travel between unlocked waypoints plus the town round trip. For the in-dungeon layer this reverses the `Docs/Planning/Town_NPC_QuestFlow.md` choice of "single Waystone + MapSelectUI, no individual waypoints" (town entry stays a Waystone). The expansion stays inside the existing `04_Test_Combat` scene; a dedicated dungeon scene is deferred unless scene-YAML size becomes unmanageable.

Reason: owner direction on 2026-07-03 (four explicit scope answers: editor bake / in-map waypoint network / expand the existing scene / commit the pending town slice first). Base logic is complete and the demo needs volume for October. Editor-baked generation keeps saves, `MapResetService`, `DungeonProgress`/`DungeonGate`, and the Play Mode QA workflow untouched, and the Docs/00 exclusion is clarified to mean **runtime** procedural generation.

Alternatives considered: (1) runtime per-run generation — rejected for the demo: needs seed persistence in `SaveData` (version-sensitive), rework of the first-frame `MapResetService` consume and Start-order assumptions, and QA of non-deterministic layouts; (2) a dedicated `05_Dungeon` scene — deferred: requires fixing `TownSceneBuilder.SetBuildSettings` (hard-overwrites Build Settings to two scenes) and portal rewiring first; (3) single-Waystone-only travel — rejected: walking friction across a 10x map.

Impact: `Docs/00` MVP scope + exclusion list and the `Docs/02` demo structure/maps rows updated to match; `Docs/03` scene plan/managers/prefab tables refreshed to shipped reality. Planned slices, each independently shippable: (1) RoomTemplate/DungeonLayoutConfig ScriptableObject + a pure C# seeded GridLayoutModel + EditMode tests (`System.Random`, not `UnityEngine.Random`, to leave the gameplay RNG stream alone); (2) a DungeonGridBuilder editor menu that stamps the room grid, corner boss room, per-room spawners, and gate reusing the MapSetupBuilder primitives; (3) spawner scale safety — proximity activation, wall-safe spawn positions, staggered initial bursts, loot-drop cap; (4) waypoint component + live teleport + camera snap + respawn-at-last-waypoint (session-only unlocks); (5) `SaveData.unlockedWaypointIds` additive persistence (format version stays 1, `clearedBossIds` recipe) + camera bounds clamp + boss-room aggro tuning.

Owner: Project owner (scope answers 2026-07-03), assessment and sequencing by Claude Code.

### 2026-07-03 — Enemy respawn removed; rooms carry a full 10/12/14 one-shot population; line-of-sight aggro

Decision: `EnemySpawner` loses over-time respawn entirely (`SpawnScheduler` and its tests deleted). Each room spawner spawns its whole population once on scene entry — depth-tiered **10/12/14 enemies per room** (2/2/15 rooms → 254 total) — and a cleared room stays cleared for the rest of that visit. Every dungeon entry reloads the scene, so rooms always repopulate on entry; the town rest (`TownHealer` → `DungeonResetRequest` → `MapResetService`) is what re-arms bosses for a re-fight. The legacy tutorial-field spawner (plain `EnemySpawner`, 6-alive/4s-respawn at the dungeon approach) is removed from `04_Test_Combat`, making the entry area a true safe zone. `EnemyController` idle detection now additionally requires line of sight (`Physics2D.Linecast` against the Obstacle layer): the previous distance-only check aggroed enemies through room walls and dragged them through door openings into the entry room, where the 12-unit de-aggro left them parked — the "5 mobs in the no-mob entry room" report.

Reason: owner report plus three explicit answers on 2026-07-03: remove the entry-area spawner completely, use depth tiers 10/12/14, include the line-of-sight fix. Respawn is redundant now that the town rest regenerates the field, and rooms need real density for the 10x grid.

Alternatives considered: (1) keep respawn behind a toggle — rejected, dead option against a decisive owner direction; (2) widen the spawn ring beyond 4-8 to scatter bigger packs — rejected, it would break the `SpawnRingMax = 8` pillar-clearance contract in `GridLayoutModel` and force a layout re-bake; (3) line-of-sight on de-aggro too — rejected, hysteresis stays distance-based so an engaged enemy does not give up behind a pillar.

Impact: `EnemySpawner` API shrinks (`spawnInterval`/`maxAlive` gone; `initialCount` IS the room population), `DungeonGridBuilder` tiers rewritten, legacy `DungeonSetupBuilder` updated to the new fields, `MapResetTests` counter test replaced by a tracking-list test. `MapResetService`'s scene-entry consume now only re-arms bosses: destroying and re-bursting right after the Start bursts would have doubled the heaviest scene-entry frame (~508 Instantiates for 254 enemies; caught by adversarial review) — `RegenerateField` keeps the full clear+re-burst behavior for mid-play callers like the debug key. Post-measurement addition (owner Play Mode report, same day): door-pulled packs squatted the entry area and left their room empty, so de-aggroed enemies now WALK BACK to their spawn point (new Returning state, re-engage on sight) and a home leash (deaggroRadius from the spawn point) ends chases a slow-kited player could otherwise stretch across the map. The 19 baked spawners were re-tiered by hand-editing the scene YAML (grep-verified: 10×2 / 12×2 / 14×15, zero `spawnInterval`/`maxAlive` left) instead of a full re-bake, so the layout signature is untouched. ~254 enemies now spawn in one burst on scene load — Play Mode frame/load measurement needed; the already-planned spawner-scale-safety slice (proximity activation, staggered bursts, loot-drop cap) is the follow-up lever if measurement shows problems.

Owner: Project owner (three scope answers 2026-07-03), implemented by Claude Code.

### 2026-07-03 — Healer becomes a choice dialogue; cleared rooms persist across town round trips

Decision: the Emberkeeper's all-in-one E-key rest is replaced by a three-choice dialogue (`HealerDialogueUI`, baked into `01_Town` by TownSceneBuilder): **Rest and Recover** (full heal + potion refill only), **Reset the Dungeon** (queues the one-shot `DungeonResetRequest`), and **Leave** (nothing changes). To make "leave" meaningful, cleared rooms now persist across town round trips: a runtime-only `DungeonFieldState` kill ledger records each spawner kill, `EnemySpawner.Start` spawns only `initialCount - killed`, and the reset choice wipes the ledger (consumed by `MapResetService.Awake` BEFORE spawner Starts, so the scene's own bursts are the refill and the entry frame never double-spawns) plus re-arms bosses on the first Update. The ledger is deliberately NOT saved - quitting the game refills the dungeon - while boss-clear/gate state stays permanent, matching the volatile-field / permanent-progression split.

Reason: owner direction on 2026-07-03 ("회복 / 던전 초기화 / 그대로 유지" 선택지); with respawn removed the same day, an implicit always-refill re-entry would make "leave it as it is" a lie, so the cleared state must survive the round trip.

Alternatives considered: (1) persist cleared state in SaveData — rejected, field state is volatile by the standing 2026-06-20/21 decision and a save format change is not warranted; (2) keep consume-on-first-Update and destroy/re-burst on reset entries — rejected, it reintroduces the double-spawn the earlier review caught; (3) NPC portrait/dialogue-line UI — deferred, a plain 3-button panel ships the loop with one Play Mode pass.

Impact: new `DungeonFieldState` (+ tests) and `HealerDialogueUI`; `TownHealer.Rest()` split into `RestoreVitals()` / `RequestDungeonReset()` with a dialogue toggle on E (falls back to instant heal when no dialogue exists); `MapResetService` consumes the request in Awake (ledger wipe) and re-arms bosses on the first frame; `EnemySpawner` records kills and spawns the remainder; `UiSetupBuilder` panel helpers opened to other builders; `ui.healer.*` keys added to `UiTextSource` (en) and the `LocalizationSetupBuilder` Korean draft (잿불지기 / 휴식 / 던전 초기화 / 그대로 두기). Owner must re-run **Build Town Scene** (rebuilds the clone with the dialogue) and **Build Localization Tables** (new keys) — 04_Test_Combat needs no new bake for this slice.

Owner: Project owner (dialogue direction + "cleared rooms persist" choice), implemented by Claude Code.

### 2026-07-03 — Waypoint safe rooms stay visibly empty until slice 4 (owner-accepted, documented against future confusion)

Decision: the three waypoint rooms of the baked grid — **R8, R10, R13** under the shipped seed 20261003, recognizable as the only rooms with exactly 3 pillars — deliberately have NO spawner and stay empty until the slice-4 waypoint network places its waypoint objects there. The owner saw the empty pillared rooms in Play Mode measurement, asked, and accepted them as-is. This entry exists so the empty rooms are never mistaken for a spawner bug later.

Reason: the layout contract (GridLayoutModel: waypoint rooms are safe rooms) — a slice-4 waypoint teleport or death-respawn must never drop the player inside an active spawn ring, so `PlaceSpawners` skips waypoint rooms at generation time. The 3-pillar tell is a side effect: normal rooms reject most pillar attempts inside the 10-cell spawner clearance, while safe rooms accept all 3 attempts.

Alternatives considered: temporary placeholder markers in those rooms (deferred — slice 4 lands the real waypoint objects soon anyway); adding spawners and dropping the safe-room rule (rejected — violates the respawn-safety contract).

Impact: documentation only; no code or scene change. When slice 4 is built, stamp the waypoint objects at the recorded local cells — R8 w(54,30), R10 w(102,30), R13 w(30,54) — matching the GridLayoutModelTests golden signature.

Owner: Project owner (2026-07-03), documented by Claude Code.
