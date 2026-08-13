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

### 2026-07-29 — Ember Arcanist는 8월 31일 등록 범위에서 제외하고 10월 5일 심사 제출 전까지 완성

Decision: 두 번째 데모 클래스 `Ember Arcanist`(한국어 공식 표시명 `원소술사`, 오너가 대화에서 지칭한 “소서리스”)는 2026-08-31 Steam Next Fest 등록 마감 시점의 필수 완료 항목으로 보지 않는다. 8월 31일까지의 등록·기술 빌드 테스트는 현재 완성도가 높은 `Ashbound Berserker` 중심으로 진행할 수 있다. 단, `Ember Arcanist`는 2026-10-05 “모든 필수 항목 심사 제출” 전까지 고유 아트, Animator, 전투 연출, 사운드, 로컬라이제이션, 저장/불러오기와 전체 Play Mode 검증을 완료해야 하며, 두 클래스를 약속하는 최종 심사 빌드와 Steam 원고에는 완성된 상태만 반영한다.

Reason: 오너가 2026-07-29 명시적으로 두 번째 클래스의 작업 일정을 8월 31일 이후로 배치하고 10월 5일까지 완성하겠다고 결정했다. 8월 31일은 Next Fest 등록 마감이고 10월 5일은 최종 심사 제출 마감이므로, 서로 다른 마일스톤을 하나의 콘텐츠 완료 마감처럼 취급하면 잘못된 차단 보고와 우선순위 오류가 반복된다.

Guardrails:

- 이후 모든 보고서는 `8/31 등록`, `9/21 Press Preview 심사 제출 권장일`, `10/05 최종 심사 제출 마감`을 별도 항목으로 구분한다.
- `Ember Arcanist` 미완성은 8월 31일 등록의 차단 사유로 보고하지 않는다.
- `Ember Arcanist` 미완성은 두 클래스를 포함하는 10월 5일 최종 심사 제출의 차단 사유로 보고한다.
- 8월 31일 이전 Steam 페이지 초안에서 두 클래스를 언급할 경우 “최종 데모에서 제공 예정”이라는 내부 계획과 실제 심사 빌드가 반드시 일치해야 한다. 완성되지 않은 플레이 화면을 스크린샷이나 트레일러처럼 제시하지 않는다.
- 영문 플레이어 노출 명칭은 `Ember Arcanist`, 한국어 공식 표시명은 `원소술사`를 유지한다. 영문 `Sorceress`는 내부 영감 용어일 뿐 Steam 원고와 게임 UI에 사용하지 않는다.
- Steam 기술 빌드 가능 여부와 콘텐츠 심사 준비 완료 여부를 별도 상태로 보고한다.

Impact: 8월 31일까지는 Steam 등록, 페이지 원고/영상 계획, Windows/SteamPipe 설치 경로 검증, AI 증빙 정리, Berserker 중심 빌드 안정화에 집중한다. `Ember Arcanist` 제작은 10월 5일 직전이 아니라 QA와 재심사 여유를 확보할 수 있도록 가능한 한 9월 21일~28일 사이 내부 완료를 목표로 한다. 상세 추적 문서는 `Docs/20_STEAM_NEXT_FEST_SUBMISSION_CHECKLIST_2026-07-29.md`이다.

Owner: Project owner (마감 및 범위 결정), 감사·기록·체크리스트 작성 by Codex.

### 2026-07-29 — Berserker Sprite Sheet의 AI 생성 원천은 GPT

Decision: 오너는 `Ashbound Berserker` Sprite Sheet의 AI 생성 원천이 GPT라고 확인했다. 이후 AI 자산 원장과 Steam Content Survey에서 Berserker Sprite Sheet의 생성 원천을 Blender 또는 Mixamo로만 기록하지 않는다. Blender, Mixamo, ComfyUI 등이 실제로 사용됐다면 리타게팅(retargeting), 렌더(render), 합성·후처리(post-processing) 단계로 분리해 기록한다.

Reason: 기존 `Docs/17_AI_GENERATED_ASSETS.md`의 일부 Berserker 항목은 최종 애니메이션 제작 과정의 Blender/Mixamo 정보를 먼저 적고, 기반 AI 생성 도구를 `TO FILL IN`으로 남겨 두었다. 이 상태를 그대로 읽으면 Blender/Mixamo가 AI 원천 생성 도구인 것처럼 오해할 수 있으므로 오너의 확인 내용을 명시적인 기준으로 고정한다.

Guardrails:

- 확인된 사실은 `Berserker Sprite Sheet AI source = GPT`이다.
- 정확한 GPT 제품/서비스명, 모델·버전, 생성 계정 요금제, 생성일, 프롬프트, Seed/Workflow와 당시 상업 이용 약관은 증빙을 연결하기 전까지 미완료로 둔다.
- Blender/Mixamo/ComfyUI 사용 여부와 역할은 각 자산별 실제 증빙에 따라 별도 기록하며 추정하지 않는다.
- Tripo 사용은 자산별 Job ID 또는 원본-최종본 매핑이 확인된 경우에만 Berserker 기록에 추가한다.
- `Current`, `Superseded`, `Not Shipped` 상태를 구분해 Steam 설문에는 실제 제출 빌드에 포함된 자산만 정확히 반영한다.

Impact: `Docs/17_AI_GENERATED_ASSETS.md`의 Berserker Sprite Sheet 9개 `TO FILL IN` 기록은 GPT 원천 확인을 공통 전제로 보완한다. 다만 오너 진술만으로 제품·모델·날짜·프롬프트·상업 이용 증빙까지 완료된 것으로 처리하지 않는다. 상세 추적은 `Docs/20_STEAM_NEXT_FEST_SUBMISSION_CHECKLIST_2026-07-29.md`를 따른다.

Owner: Project owner (생성 원천 확인), 기록 by Codex.

### 2026-07-29 — 다중 캐릭터 저장 기반 구조 채택 (1차: 저장 계층만)

Decision: 캐릭터 생성/목록 시스템의 1차 기반으로 캐릭터별 분리 저장 구조를 채택한다. `Application.persistentDataPath/AshenVeil/character_index.json`(목록 메타데이터) + `AshenVeil/characters/character_<32-hex-id>.json`(캐릭터별 SaveData) 구조이며, 기존 단일 저장 `ashenveil_save.json`은 이번 단계에서 삭제·이동하지 않고 그대로 보존한다. 캐릭터 선택 씬/UI, 배경 영상, 애니메이션, Main Menu 흐름 변경은 후속 단계다.

Reason: 현재 SaveSystem은 단일 파일을 덮어쓰는 구조라 캐릭터를 여러 개 만들 수 없다. UI보다 저장 안전성이 먼저다 — 파일 손상, 경로 탐색, 캐릭터 간 덮어쓰기를 저장 계층에서 원천 차단한 뒤 UI를 올린다.

Guardrails:

- 데모 캐릭터 최대 3개, 승인 클래스는 `class.ashbound_berserker.name` / `class.ember_arcanist.name` 2종뿐이며 SaveRegistry 등록 기준으로 검증한다.
- 파일명은 내부 생성 32자 hex id로만 만들고 사용자 입력 이름은 절대 파일명에 쓰지 않는다. 외부 전달 id는 전부 재검증한다(경로 탐색 차단).
- 모든 쓰기는 임시 파일 → 교체 방식이며 직전 정상본을 `.bak`으로 보존한다. 인덱스가 손상돼도 캐릭터 파일은 삭제하지 않고 파일 스캔으로 목록을 복구한다.
- 활성 캐릭터가 없으면 기존 단일 저장 흐름이 완전히 동일하게 유지된다(현재 QA 흐름 불변). 해석 불가능한 활성 id는 어떤 파일도 읽고 쓰지 않는 안전 실패다.
- 레거시 가져오기는 복사 방식이며 원본을 절대 삭제하지 않고, 내용 SHA-256 서명으로 동일 원본의 중복 가져오기를 막는다. 자동 마이그레이션 팝업은 만들지 않는다.
- SaveData는 additive 필드(characterId/characterName)만 추가하고 버전 1을 유지한다. 기존 버전 1 저장은 계속 읽힌다.

Impact: 후속 캐릭터 목록 UI는 CharacterRoster의 공개 API(목록/생성/선택/삭제/이름 변경/슬롯 확인/유효성/가져오기 후보/가져오기/마지막 플레이 갱신)만 사용하면 된다. EditMode 테스트 20종이 계약을 고정한다(총 199 EditMode / 2 PlayMode 녹색, 2026-07-29).

Owner: Project owner (범위·순서 결정), 구현 by Claude Code.

### 2026-07-29 — 캐릭터 목록 화면을 별도 2차 슬라이스로 구축하되 Main Menu 연결은 보류

Decision: `00_CharacterRoster`를 Build Index 4의 별도 씬으로 추가하고, 최대 3개 캐릭터 목록·선택·삭제 확인·레거시 저장 가져오기·선택 캐릭터 플레이를 구현한다. 슬롯 클릭은 선택만 수행하며 `ActiveCharacter` 활성화는 Play 확인 직전에 저장 유효성을 다시 검증한 뒤에만 허용한다. 빈 슬롯/Create는 후속 생성 화면이 구독할 `CreateRequested` 이벤트만 발생시키며 가짜 생성 UI를 만들지 않는다. Main Menu의 Start Game 경로는 생성 화면이 완성될 때까지 기존 `ClassSelectUI` 흐름을 유지한다.

Reason: 저장 기반은 완성됐지만 생성 화면이 없는 상태에서 목록 씬을 즉시 기본 진입점으로 바꾸면 신규 플레이어가 진행할 수 없다. 목록·저장 안전성·영상/UI 배치를 먼저 독립 검증하고, 생성/캐릭터 프리뷰 애니메이션을 다음 슬라이스에서 연결해야 회귀 범위를 제한할 수 있다.

Guardrails:

- 데모 슬롯은 정확히 3개이며 승인된 두 클래스 범위를 확장하지 않는다.
- 손상 캐릭터는 목록에서 숨기지 않고 삭제할 수 있게 표시하되 Play는 금지한다.
- 목록 진입과 잘못된 Play 시도는 이전 `ActiveCharacter` 세션을 해제한다. 정상 Play만 세션을 유지해 Town으로 이동한다.
- 캐릭터 파일 저장 성공 전에 인덱스의 최근 플레이 메타데이터를 먼저 갱신하지 않는다.
- 배경 영상은 두 플레이어 1초 교차 페이드로 반복하며 16:10 실측과 16:9 기준 앵커에서 늘어짐/검은 프레임이 없어야 한다.
- 소유자 제공 원본 영상은 Downloads에 보존하고, 프로젝트 사본만 Windows 호환 Constrained Baseline H.264 / 24fps CFR / BT.709로 정규화한다.

Impact: `CharacterRosterUI`, `CharacterRosterSceneBuilder`, `00_CharacterRoster`, 캐릭터 목록 로컬라이제이션 키, 영상/RenderTexture/LFS 규칙이 추가됐다. 저장 계층은 내용 검증형 `.bak` 복구와 삭제·이름 변경·가져오기·메타데이터 갱신의 트랜잭션 실패 롤백을 강화했다. 생성 화면, 캐릭터 중앙 프리뷰, Idle/선택 1회 애니메이션, Main Menu 연결은 후속 작업이다.

Owner: Project owner (2차 목록 화면 범위 및 자료 제공), 1차 구현 by Claude Code, 중단 지점 검토·보강·실측 by Codex.

### 2026-07-29 — 캐릭터 생성 화면(3차 슬라이스) 완성과 동시에 Main Menu 진입점을 캐릭터 목록으로 전환

Decision: `00_CharacterCreate`를 Build Index 5의 별도 씬으로 추가하고(기존 인덱스 0~4 불변, 마지막에만 추가), 이름 입력 + 데이터 기반 클래스 캐러셀(승인된 2클래스만 등록된 `CharacterCreateCatalog.asset`) + 전용 PreviewCamera/투명 RenderTexture 프리뷰로 캐릭터 생성을 구현한다. 생성 성공 시 `CharacterRosterNavigation.PendingSelectionId`(32자 hex 검증, Play 시작 시 초기화, 정확히 1회 소비)로 신규 id를 목록 씬에 전달해 자동 선택만 수행하고, `ActiveCharacter` 활성화는 여전히 목록의 Play 확인에서만 일어난다. 생성 화면이 완성된 이 시점에서만 Main Menu Start Game의 목적지를 `01_Town`에서 `00_CharacterRoster`로 전환한다(99_Loading 경유, `SceneFlow.EnteredViaPortal`은 켜지 않음).

Reason: 목록 화면(2차)의 보류 조건이 "생성 화면 완성"이었다. 신규 플레이어가 빈 로스터에서 캐릭터를 만들 수 있게 된 지금에서야 목록을 기본 진입점으로 바꿔도 진행 불가 상태가 생기지 않는다. 클래스 목록을 코드 분기 대신 ScriptableObject 데이터로 두면 데모 범위(2클래스)가 자산으로 고정되고, 이후 클래스 추가가 승인 절차를 거치는 데이터 변경으로 남는다.

Guardrails:

- 생성은 `CharacterRoster.CreateCharacter()`만 사용하며 UI는 저장 형식/경로를 만지지 않는다. 이름 검증도 로스터 결과 코드를 그대로 사용한다.
- 생성 확인은 화면 방문당 정확히 1회만 실행된다(생성 성공 후 create-lock: 더블 클릭·전환 실패 재시도는 씬 전환만 반복, 중복 캐릭터 생성 불가).
- 화면 진입 시 `ActiveCharacter`를 해제하고, 생성 성공/자동 선택 어느 쪽도 활성화를 수행하지 않는다.
- Ember Arcanist는 프리뷰 아트가 없으므로 다른 클래스 아트를 빌리지 않고 로컬라이즈된 "미리보기 준비 중" 임시 표시를 쓴다. 아트 도착 시 카탈로그의 previewAnimator 한 칸만 채우면 된다.
- 프리뷰 인스턴스/렌더러 목록은 초기화 시 1회 생성 후 캐시하며, 밝기 변경은 SpriteRenderer.color만 사용한다(Renderer.material 접근 금지). 선택 연출(BuffSkill 배틀크라이)은 트리거 1회 재생 후 컨트롤러의 exit-time 전환으로 Idle 복귀, 트리거가 없으면 오류 없이 Idle 유지.
- 카메라 출력 RenderTexture는 URP 렌더 그래프 요구대로 24-bit 깊이 버퍼를 갖는다(영상용 RT는 깊이 0 유지).
- 기존 `ClassSelectUI`는 삭제하지 않는다(포탈 자동 복원·레거시 저장·QA 폴백 담당).
- 배경 영상은 목록 화면과 동일 규격으로 프로젝트 사본만 정규화(Constrained Baseline H.264 / yuv420p / CFR 24 / BT.709 / fast-start / 무음)하고 원본은 Downloads에 보존, SHA-256 쌍을 Docs/17에 기록한다.

Impact: `CharacterCreateUI`/`CharacterCreatePreview`/`CharacterCreateClassCatalog`/`CharacterRosterNavigation`/`CharacterCreateSceneBuilder`/`00_CharacterCreate`/`CharacterCreateCatalog.asset`/RenderTexture 3종/`ui.character_create.*` 키(en/ko)가 추가됐고, `CharacterRosterUI`(Create→씬 이동+자동 선택), `MainMenuUI`+`00_MainMenu`(Start Game 목적지), `MainMenuSceneBuilder`, `LoadingSetupBuilder`(정식 Build Settings 6씬), Build Settings 계약 테스트가 갱신됐다. EditMode 241/241, PlayMode 2/2 통과. 자동 스모크 실측(AshenVeil > QA > Run Character Flow Smoke Test)은 전체 흐름 12개 항목 통과, 배경 영상 재생 항목은 프리뷰 RT 깊이 버퍼 수정 후 재실측 필요(에디터 포커스 점유로 보류).

Owner: Project owner (3차 생성 화면 범위 및 영상 제공), 구현 by Claude Code.

### 2026-08-10 — 잿빛술사(AshCaster) 잔여 아트는 8월 31일 이후 제작

Decision: 잿빛술사(`AshCaster`)의 현재 승인 범위인 8방향 Idle, 8방향 Attack, 전용 투사체, 실제 원거리 발사 연동, 공격 중 이동 잠금은 구현과 오너 Play Mode 실측을 완료했다. 아직 없는 Walk, Death, 독립 마법 VFX는 오너가 2026-08-31 이후 제작하기로 결정한 **승인된 보류(Approved Deferred)** 항목이다.

Reason: 완료된 전투 표현과 이후 제작할 잔여 아트를 한 개의 “최종 아트” 체크 항목으로 묶으면, 자동 전수조사나 후속 AI가 8월 31일 이전에 Walk/Death/VFX 부재를 현재 결함 또는 Steam 등록 차단 사유로 반복 보고하게 된다. 제작 일정과 결함 상태를 분리해 실제 우선순위를 보존한다.

Guardrails:

- 2026-08-31 이전 조사에서 AshCaster Walk/Death/독립 마법 VFX 부재를 버그, 회귀, 현재 릴리스 차단 사유로 판정하지 않는다. 상태는 `Approved Deferred — scheduled after 2026-08-31`로 보고한다.
- 이미 완료된 Idle/Attack/전용 투사체/발사 이벤트/2.2초 이동 잠금은 다시 만들거나 임시 Walk·Death로 복제하지 않는다.
- 이동 중 Idle이 재생되는 현재 임시 표현은 승인된 상태다. Walk 아트가 도착할 때만 기존 GUID와 Controller 연결을 보존하며 Walk 상태를 추가한다.
- Death는 현재 공용 `EnemyDeathPresentation` 폴백을 유지하고, 독립 마법 VFX가 없더라도 기존 `AshCaster_Projectile` 발사와 피해 판정은 변경하지 않는다.
- 2026-08-31 이후에도 자산이 자동으로 결함 상태가 되는 것은 아니다. 오너가 새 제작 작업을 시작하거나 다음 빌드 동결 일정을 정했을 때 별도 작업으로 재개한다.

Impact: `Docs/20_STEAM_NEXT_FEST_SUBMISSION_CHECKLIST_2026-07-29.md`에서 완료된 AshCaster 범위와 승인된 잔여 범위를 분리한다. 향후 AI 전수조사는 이 결정 로그를 우선 적용하며, 잔여 아트는 일정 추적 항목으로만 보고한다.

Owner: Project owner (제작 일정·결함 분류 결정), 기록 by Codex.

### 2026-08-13 — Official localized game titles fixed for five demo languages

Decision: Use the following exact player-facing titles: English `ASHENVEIL`, Korean `잿빛 장막`, Japanese `灰の帳`, Simplified Chinese `灰烬帷幕`, and Traditional Chinese `灰燼帷幕`.

Reason: The project owner finalized one official display name for each supported Steam Next Fest demo language.

Alternatives considered: Keeping `AshenVeil` unchanged in every locale or treating the non-English names as meaning references only. The owner instead approved locale-specific official titles.

Impact: Steam localized app names, localized logo/capsule variants, trailers, marketing copy, and player-facing title text must use the exact approved form for their locale. The internal identifier `AshenVeil` remains unchanged in namespaces, assembly names, Unity editor menus, filenames, application identifiers, and save paths to avoid compatibility regressions. Unity `productName` uses the official English display form `ASHENVEIL`.

Owner: Project owner.

### 2026-08-13 — AshCaster Walk 조기 재개 및 8방향 결과물 승인 (Death/VFX 보류 유지)

Decision: 오너가 2026-08-13에 AshCaster Walk 제작을 명시적으로 재개하고 8방향 결과물을 승인했다. 2026-08-10 결정의 `Approved Deferred — scheduled after 2026-08-31` 상태는 **Walk에 한해** 이번 지시로 해제된다. Death와 독립 마법 VFX는 계속 Approved Deferred 상태이며 이번 작업에서 제작·변경하지 않는다.

Reason: 이동 중 Idle이 재생되는 임시 표현을 승인된 Walk 아트로 교체할 준비(8방향 시트 + 메타데이터)가 완료되어 오너가 일정을 앞당겼다. 보류 해제는 오너의 명시 지시로만 이루어진다는 기존 가드레일과 일치한다.

Guardrails:

- 입력 모션은 `Crouch Walk Forward.fbx`이다. FBX 내부가 Mixamo 형식임은 확인됐지만 정확한 라이선스·다운로드 계정/플랜은 추정하지 않고 Pending으로 기록한다(`Docs/17`).
- 기존 Tripo 네크로맨서 리그에 리타깃했고, 전방 루트 이동은 제거하되 좌우 체중 이동과 상하 웅크림/흔들림은 보존했다.
- 34개 고유 30fps 소스 프레임을 32개로 균등 재샘플링, 재생 28.235294fps(약 1.133초 루프), Idle과 동일한 카메라 직교 배율(ortho_scale 1.4310696) 사용.
- E 방향은 원본 팔 실루엣이 우측 경계 1px까지 접근해 캔버스 내용을 32px 왼쪽으로 이동했고, 피벗 X도 동일하게 32/512 이동한 0.4375를 사용한다(다른 7방향은 0.5). E에 0.5 피벗을 쓰면 방향 전환 때 수평 튐이 발생하므로 금지.
- 기존 GUID(시트/클립/컨트롤러)와 Idle/Attack 규격, 게임플레이 값(scale 1.05, 이동 잠금 2.2초, 발사 시점 등)은 변경하지 않는다.
- Death는 공용 `EnemyDeathPresentation` 폴백 유지, 독립 마법 VFX 부재도 결함으로 판정하지 않는다(2026-08-10 가드레일 유지).

Impact: `AshCaster_Locomotion.controller`에 Walk 상태(SimpleDirectional2D, DIRECT 매핑, LocomotionPlayback 속도 스케일)와 Speed 0.1 임계 Idle↔Walk 전환, Walk→Attack 트리거 전환이 추가된다. `Docs/20`의 잔여 아트 체크 항목은 Walk 완료와 Death/VFX 보류로 분리한다.

Owner: Project owner (조기 재개·결과물 승인), 구현 by Claude Code.
