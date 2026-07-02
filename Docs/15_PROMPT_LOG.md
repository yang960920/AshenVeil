# Prompt Log

Use this file to save important prompts given to Claude Code, Codex, or GPT.

## Format

```text
Date:
Tool:
Purpose:
Prompt summary:
Result:
Follow-up needed:
```

## Prompts

### 2026-05-21 — Class roadmap documentation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Add class roadmap documentation after the first commit
Prompt summary: Document the long-term 5-class roadmap (Ashbound Berserker, Dawnwarden, Veil Huntress, Ember Arcanist, Thornbinder) and the controlled Steam Next Fest demo class scope across Docs/02, Docs/03, Docs/08, Docs/10, CLAUDE.md, and AGENTS.md. Repository housekeeping: rename branch master to main and ignore .claude/.
Result: Documentation updated; branch renamed to main; .claude/ added to .gitignore; committed as "docs: add class roadmap and demo scope".
Follow-up needed: Reconcile Docs/00_MASTER_PLAN.md, which still states "one playable character" and lists "Multiple playable classes" under "Do Not Include in Demo".
```

### 2026-05-21 — Master plan reconciliation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Reconcile Docs/00_MASTER_PLAN.md with the approved class roadmap
Prompt summary: Update MVP Demo Scope to state 2 demo classes plus 1 stretch class (5 total are long-term roadmap, not a demo promise) and revise "Do Not Include in Demo" so it no longer contradicts the approved 2-class demo target.
Result: Docs/00 reconciled; changelog and prompt log updated; committed as "docs: reconcile master plan class scope".
Follow-up needed: None for class scope. Master plan is now consistent with Docs/02, Docs/03, and Docs/08.
```

### 2026-05-21 — Localization foundation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Define the localization foundation before gameplay implementation
Prompt summary: Document the AshenVeil localization policy (English source; Korean, Japanese, Simplified Chinese, Traditional Chinese as priority verified demo languages; broad language support as a long-term scalable goal, not a demo promise), a localization key naming convention, the 5-class localization key plan, an implementation plan, and future Unity Localization package setup notes. Strengthen the localization rules in CLAUDE.md and AGENTS.md. No packages installed and no Unity Localization tables created.
Result: Docs/10 expanded; CLAUDE.md and AGENTS.md localization rules strengthened; changelog and prompt log updated; committed as "docs: define localization foundation".
Follow-up needed: Installing the Unity Localization package and creating locales/string tables requires explicit user approval in a later task.
```

### 2026-05-21 — Korean reporting rule

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Enforce Korean-language AI reporting before gameplay implementation
Prompt summary: Add a Korean reporting policy so Claude Code and Codex deliver all user-facing reports in Korean while keeping code, file paths, commands, terminal output, error logs, and commit messages in English. Updated CLAUDE.md, AGENTS.md, Docs/04, and Docs/05.
Result: Korean reporting rules added; changelog and prompt log updated; committed as "docs: require Korean AI reports".
Follow-up needed: From this task onward, all final reports are written in Korean.
```

### 2026-05-21 — First combat prototype

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Implement the first combat prototype (Move -> Fight -> Kill)
Prompt summary: Build a data-driven combat prototype for the Ashbound Berserker - top-down movement, melee attack, and one chaser enemy with health, damage, and death. Claude authored the C# scripts; the user built the data assets, prefabs, and the 04_Test_Combat scene in the Unity editor following Korean checklists. Implemented in three stages.
Result: Combat core, player, and chaser enemy implemented and verified in Play Mode. Enemy contact damage was fixed to use Collision2D detection. Committed across 8 commits (2cce91c..969a7c4).
Follow-up needed: Codex review of the combat scripts; add SkillLoadout and ClassSelectManager when a second class is introduced.
```

### 2026-05-21 — Combat prototype Codex review and bug fixes

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7 (fixes) + Codex (review)
Purpose: Address Codex review feedback and combat prototype bugs
Prompt summary: Codex reviewed the seven combat scripts. Claude fixed enemy contact damage, Health runtime serialization, and dead-player push, plus Codex's minimal patches (duplicate-hit prevention, on-death velocity stop, missing-Health error logging, OnValidate clamps). Bugs recorded in Docs/13_BUG_LOG.md as BUG-001..BUG-003.
Result: All fixes verified in Play Mode and committed (2956d23, 7908d5e, 472e5d9, 8bd43db). The combat prototype and the first Codex review cycle are complete.
Follow-up status:

Open follow-ups:
  1. Enemy_HollowThrall.prefab still carries dead serialized fields stopDistance/attackRange - harmless; optional cleanup by re-saving the prefab in Unity.
  2. EnemyController finds the player once in Start - partially resolved 2026-05-26: SetTarget(Transform, Health) was added for spawner injection while the FindGameObjectWithTag fallback is kept for the current test scene. Revisit fully when a dynamic enemy spawn system is added.
  3. Add SkillLoadout and ClassSelectManager when the second demo class (Ember Arcanist) is introduced.

Resolved follow-ups (historical context):
  - PlayerAttack uses Physics2D.OverlapCircleAll - RESOLVED 2026-05-26: PlayerAttack now uses Physics2D.OverlapBox with a ContactFilter2D, a reusable 16-slot Collider2D buffer, and a HashSet<Health> dedupe, so attacks no longer allocate per swing and a single target is damaged only once per hit. See Docs/14_CHANGELOG.md (2026-05-26) and Assets/_Project/Scripts/Player/PlayerAttack.cs.
```

### 2026-05-28 — Phase 2 foundation: item and equipment stat foundation

```text
Date: 2026-05-28
Tool: Claude Code Opus 4.7
Purpose: Implement the compile-safe C# foundation for the Phase 2 loot/equipment loop without wiring scenes or prefabs
Prompt summary: Add StatType/StatModifier/CombatStats/DamageCalculator under AshenVeil.Combat; ItemRarity/EquipmentSlot/ItemData under AshenVeil.Items; InventoryModel/Inventory/EquipmentSet/Equipment under AshenVeil.Inventory. Wire PlayerController to expose a base CombatStats via PlayerController.BaseStats built from PlayerClassData. Do not touch PlayerAttack damage path. Do not add Unity packages, scenes, prefabs, loot drops, or pickup behavior. Do not implement new playable classes. Skip EditMode test asset because no asmdef exists yet and creating one would refactor Assembly-CSharp; provide manual verification notes instead.
Result: 11 new C# files added across Combat/Items/Inventory; PlayerController.ApplyClassData builds base CombatStats. Assembly-CSharp compiles clean (Unity MCP refresh_unity + read_console - 0 errors, 0 warnings outside MCP's own client-handler messages). DamageCalculator and EquipmentSet were not exercised by automated tests because no test asmdef exists; manual verification notes provided in the final report. Docs/14_CHANGELOG.md and Docs/15_PROMPT_LOG.md updated. Intended commit: "feat: add item and equipment stat foundation".
Follow-up status:

Open follow-ups:
  1. Loot drop wiring: spawn an ItemDrop prefab on enemy death (EnemyController.HandleDeath currently calls Destroy(gameObject) directly).
  2. Pickup behavior: a PlayerPickup component or trigger-based collector to move ItemData from the world into Inventory.
  3. Wire Inventory and Equipment MonoBehaviours onto Player.prefab once a UI is ready.
  4. Refactor PlayerAttack to use DamageCalculator.Calculate once Defense has a real source on enemies and Equipment is wired.
  5. EditMode test infrastructure: when an asmdef refactor is acceptable, add AshenVeil.Runtime.asmdef for Scripts/ and AshenVeil.EditMode.Tests.asmdef for Tests/EditMode/ so DamageCalculator and EquipmentSet can be covered by NUnit tests.
  6. Add SkillLoadout and ClassSelectManager when the second demo class (Ember Arcanist) is introduced (carried over from the 2026-05-21 review).
```

### 2026-05-28 — Phase 2 loot drop and pickup wiring

```text
Date: 2026-05-28
Tool: Claude Code Opus 4.7
Purpose: Implement the first usable loot loop slice end-to-end: enemy death -> spawn item drop -> player touches/picks it up -> item enters Inventory
Prompt summary: Add ItemDrop/LootTableData/LootRoller/LootDropper/PlayerPickup under AshenVeil.Loot; create test ItemData (Item_AshPracticeBlade), test LootTableData (100% drop), and ItemDrop prefab via Unity MCP tooling (not hand-written YAML); wire Enemy_HollowThrall.prefab with LootDropper, wire Player.prefab with a trigger CircleCollider2D, Inventory, and PlayerPickup; leave Equipment unconnected; do not refactor PlayerAttack or add Defense/affixes/UI/save. Validate compile via refresh_unity, Play Mode verify loot loop, single commit "feat: add loot drop and pickup wiring", push to origin main.
Result:
  - 5 new C# files under Assets/_Project/Scripts/Loot/ compile clean (Unity MCP refresh_unity + read_console clean, 0 AshenVeil errors/warnings).
  - 3 new Unity assets created via manage_scriptable_object + manage_prefabs (no hand-written YAML): Item_AshPracticeBlade.asset, LootTable_HollowThrall_Test.asset, ItemDrop.prefab.
  - Enemy_HollowThrall.prefab + Player.prefab modified via manage_prefabs.modify_contents (LootDropper added to enemy; CircleCollider2D trigger + Inventory + PlayerPickup added to player). 04_Test_Combat.unity was NOT dirtied.
  - Play Mode verification via Unity MCP execute_code:
      * Enemy.Health.TakeDamage(9999) -> ItemDrops in scene went 0->1, drop carried correct ItemData (item.ash_practice_blade).
      * Killing all 5 enemies spawned 5 drops total.
      * PlayerPickup.OnTriggerEnter2D path verified via SendMessage proxy (Physics2D.Simulate is a no-op in this project because simulationMode=FixedUpdate, and rb.position teleports do not naturally fire OnTriggerEnter in MCP-driven Play Mode); after SendMessage, Inventory.Count went 0->1 with the correct item id, and ItemDrop.Consumed flag was set.
      * Full inventory case: filled to capacity 24, TryAdd returned false without exception, Count stayed at 24.
  - Natural keyboard-driven OnTriggerEnter not exercised; receiver code path is the same one Unity invokes from physics, so keyboard pickup is expected to work without changes.
  - Committed and pushed - see Docs/14_CHANGELOG.md 2026-05-28 entry.

Follow-up status:

Open follow-ups:
  1. Drive the natural Unity OnTriggerEnter flow with a human keyboard playtest in 04_Test_Combat to confirm the keyboard-driven pickup matches the SendMessage-verified behavior.
  2. Inventory UI / tooltip / right-click equip - not implemented yet (out of scope for this slice).
  3. Equipment stat application: connect PlayerController.BaseStats + Equipment.BuildEffectiveStats to a single live "effective stats" source that PlayerAttack can read.
  4. Refactor PlayerAttack to use DamageCalculator.Calculate once enemies have a Defense source and Equipment is connected.
  5. Real loot table tuning: replace the 100%-drop test table with Docs/07's recommended Common 55 / Magic 30 / Rare 12 / Relic 3 distribution; add per-enemy and boss tables.
  6. Affixes for Magic/Rare/Relic items.
  7. EditMode test infrastructure (carried over): asmdef + DamageCalculator + EquipmentSet + LootRoller (weighted distribution invariants) tests.
  8. Add SkillLoadout and ClassSelectManager when the second demo class is introduced (carried over from 2026-05-21).

Resolved follow-ups (historical context):
  - "Loot drop wiring" and "Pickup behavior" and "Wire Inventory onto Player.prefab" from the 2026-05-28 foundation entry are all RESOLVED by this slice. Equipment MonoBehaviour wiring is still pending and remains an open follow-up (#3 above).
```

### 2026-06-10 — Phase 2 slice 3: equipment stats affect live combat

```text
Date: 2026-06-10
Tool: Claude Code (Fable 5)
Purpose: Close the Equip -> stat change -> stronger combat gap (Phase 2 exit criteria "Player can equip item" / "Stats visibly change")
Prompt summary: Review Docs/ against the implemented code, propose next implementation steps, then execute the approved top-priority slice: wire Equipment onto the player, build a single live effective-stats source, route damage through DamageCalculator, give Defense a real source, and add a TEMP auto-equip path until the inventory UI exists.
Result:
  - New: PlayerStats.cs (effective stats = base + equipment, OnStatsChanged event; hand-authored meta GUID 30073ac6193440ae8748635100be6f87).
  - Modified: Equipment.cs (OnChanged event on successful Equip/Unequip), Health.cs (defense field + Defense property, SetMaxHealth preserving current HP, SetDefense, OnValidate clamps), PlayerController.cs (PlayerStats.Initialize in ApplyClassData + HandleStatsChanged pushing effective values into Health/PlayerMovement/PlayerAttack), PlayerAttack.cs (DamageCalculator.Calculate(skill.Damage + attackPower, 1, target.Defense); damage text shows post-defense outgoing value, still not HP-clamped per C-1), EnemyController.cs (contact damage through DamageCalculator vs player Defense), PlayerPickup.cs (TEMP auto-equip into an empty matching slot, otherwise Inventory.TryAdd as before).
  - Assets via direct YAML edit (no Unity MCP connection this session): Item_AshPracticeBlade +5 AttackPower (statType 0); Enemy_HollowThrall Health defense 2; Player.prefab wired with Equipment + PlayerStats components.
  - Expected numbers: swing 25 pre-pickup (15 + 12 - 2), 30 post-pickup (+5 AttackPower); Hollow Thrall (40 HP) dies in two swings either way; contact damage on player stays 8 (player defense 0).
  - NOT compiled or Play Mode verified this session; pending in the Unity editor.

Follow-up status:

Open follow-ups:
  1. Human Play Mode regression in 04_Test_Combat: confirm compile is clean, swing reads 25 -> kill -> drop -> walk over it (auto-equip) -> swing reads 30; player HP loss per contact hit stays 8.
  2. Keyboard-driven natural OnTriggerEnter pickup playtest (carried over from 2026-05-28; the #1 playtest covers it).
  3. Inventory UI / tooltip / right-click equip per Docs/07 - replaces the TEMP auto-equip in PlayerPickup (remove the TEMP block together with the UI work).
  4. Real loot table tuning: Common 55 / Magic 30 / Rare 12 / Relic 3 distribution, per-slot test items, affixes for Magic+ rarities (carried over).
  5. Add a per-skill damage multiplier to SkillData when the four-skill loadout lands, replacing the fixed SkillMultiplier=1 in PlayerAttack.
  6. EditMode test infrastructure (carried over): asmdef + NUnit coverage for DamageCalculator, EquipmentSet, CombatStats, LootRoller.
  7. Add SkillLoadout and ClassSelectManager when the second demo class is introduced (carried over from 2026-05-21).

Resolved follow-ups (historical context):
  - "Equipment stat application" (#3) and "Refactor PlayerAttack to use DamageCalculator" (#4) from the 2026-05-28 loot slice entry are RESOLVED by this slice: Equipment is wired on Player.prefab and consumed through PlayerStats, and both player swings and enemy contact damage run through DamageCalculator with a real Defense source.
```

### 2026-06-10 — Phase 2 slice 4: HUD + inventory UI, asmdef split, first EditMode tests

```text
Date: 2026-06-10
Tool: Claude Code (Fable 5)
Purpose: Deliver the Docs/07 inventory MVP UI (grid, tooltip, right-click equip, compare equipped, rarity colors) plus a HUD HP bar, and stand up the asmdef + EditMode test infrastructure
Prompt summary: User verified the equipment-stats slice in Play Mode (25 -> 30 numbers confirmed), asked to commit it (bd5ba78), proceed with the HUD/inventory-UI slice, and also take over the asmdef split + test work.
Result:
  - New UI scripts (AshenVeil.UI): PlayerHealthBarUI, ItemSlotUI, ItemTooltipUI, InventoryPanelUI (I-key window toggle, right-click equip), EquipmentPanelUI (right-click unequip), UiTextSource (TEMP localization-key -> English source table; the single place to extract when Docs/10 localization lands).
  - RarityColors (AshenVeil.Items) shared by slots, tooltip, and ItemDrop world tint. EquipmentService (on Player.prefab via YAML edit, GUID 01f485733551499e9132794a51100b70) owns bag<->equipment swap rules. InventoryModel/Inventory gained OnChanged + Items. PlayerPickup TEMP auto-equip removed. PlayerAttack ignores clicks over UI.
  - Editor tool: AshenVeil > Setup > Build Gameplay HUD (UiSetupBuilder) creates and wires the whole HUD (canvas, EventSystem with InputSystemUIInputModule, health bar from DefaultControls.CreateSlider, character window with 6 equipment slots + 6x4 bag grid, tooltip) and ItemSlot.prefab. Aborts when HUD_Canvas exists.
  - asmdef split: AshenVeil.Runtime (Scripts/), AshenVeil.Editor (Scripts/Editor/), AshenVeil.EditMode.Tests (Tests/EditMode/). All hand-authored YAML m_EditorClassIdentifier strings updated Assembly-CSharp:: -> AshenVeil.Runtime::.
  - Tests (31 cases: 5+7+7+6+6): DamageCalculator, CombatStats, EquipmentSet, InventoryModel (OnChanged contract), LootRoller (seeded weighted-roll invariants) + TestAssetFactory (reflection-based private-field setup, DestroyImmediate teardown). The task report initially miscounted these as 33; 31 is correct.
  - Verified by the user in the editor on 2026-06-10: compile clean, Test Runner 31/31 green, HUD builder succeeded, full Play Mode regression passed (HP bar, pickup-to-bag, tooltip, equip 25 -> 30, unequip, UI click guard).

Follow-up status:

Open follow-ups:
  1. Real loot table tuning + per-slot test items + affixes (carried over).
  2. Per-skill damage multiplier on SkillData when the four-skill loadout lands (carried over).
  3. SkillLoadout and ClassSelectManager when the second demo class is introduced (carried over).
  4. PlayMode test assembly for Tests/PlayMode/ when scene-dependent tests become worth it.

Resolved follow-ups (historical context):
  - "Human Play Mode regression" and "keyboard pickup playtest" from the slice-3 entry: RESOLVED by the user's 2026-06-10 playtest.
  - "Inventory UI / tooltip / right-click equip" (open since 2026-05-28) and "EditMode test infrastructure" (open since 2026-05-28): RESOLVED by this slice, verified by the user in the editor.
  - The TEMP auto-equip in PlayerPickup was removed together with the UI work, as planned.
```

### 2026-06-10 — Demo progression: level-ups, skill points, 12-node mini skill tree

```text
Date: 2026-06-10
Tool: Claude Code (Fable 5)
Purpose: Add the level-up system the owner requested (level-up goals = learning skills) ahead of the loot tuning slice
Prompt summary: Owner asked whether a level-up system with a somewhat granular skill tree fits the docs. Findings: no such system documented, but Docs/00 "Basic stat growth", Docs/02 demo structure step 6 "Skill unlock", and ItemData.requiredLevel all point toward one; Docs/08 "no complex build guide" caps the depth. Owner chose the "skill points + enhancement nodes" option (4 skill unlocks + 2 enhancement nodes each = 12 nodes) over linear unlocks and hybrid. Decision recorded in Docs/12; spec added to Docs/08.
Result:
  - AshenVeil.Progression: ProgressionModel (plain C#), ProgressionData SO + Progression_Default.asset (cap 8, 20+10x curve, 1 point + 1 AP + 8 MaxHP per level, full heal on level-up), PlayerProgression (Player.prefab), XpReward (Enemy_HollowThrall.prefab, 10 XP).
  - AshenVeil.Skills: SkillKind, SkillTreeData SO + SkillTree_AshboundBerserker.asset (11 purchasable points vs 7 obtainable - forced choices), SkillTreeModel (plain C# rules + Resolve), ResolvedSkill; SkillData behavior fields with backward-compatible fallbacks; new assets Skill_RuinLeap / Skill_BloodRoar / Skill_ExecutionSpin; Skill_AshCleave + Class_AshboundBerserker updated in YAML.
  - Player: PlayerSkillTree, SkillCaster (Q/E/R; dash = instant reposition v1), PlayerStats timed modifiers (buffs), PlayerController level-growth base stats + level-up heal + caster configuration, PlayerAttack resolves through the tree.
  - UI: LevelXpUI, SkillBarUI, SkillTreeUI (K window) + AshenVeil > Setup > Build Progression UI (extends existing HUD_Canvas; creates SkillNodeButton.prefab).
  - Tests: ProgressionModelTests (8) + SkillTreeModelTests (8); Test Runner total 47.
  - Skill keys are Q/E/R (W belongs to WASD movement; the Q/W/E conflict was caught and fixed during implementation).
  - Verified by the user in the editor on 2026-06-10: compile clean, Test Runner 47/47, Build Progression UI succeeded, full Play Mode regression passed (XP/level-up/full heal, K-window purchases, Q dash, locked states, equip flow).

Follow-up status:

Open follow-ups:
  1. Loot tuning slice (carried over): Common 55 / Magic 30 / Rare 12 / Relic 3, per-slot items, affixes.
  2. Dash collision sweep when real level geometry arrives (v1 teleports).
  3. Skill bar icon art + cooldown radial in the art pass (v1 is text).
  4. Balance pass on the XP curve and skill numbers (first-draft values) during Phase 3.
  5. ClassSelectManager when the second demo class is introduced (carried over; SkillCaster + SkillTreeData fill the planned "SkillLoadout" role).
  6. PlayMode test assembly (carried over).

Resolved follow-ups (historical context):
  - "Per-skill damage multiplier on SkillData" (carried since the equipment slice): RESOLVED - damageMultiplier now exists and PlayerAttack/SkillCaster pass it to DamageCalculator.
```

### 2026-06-21 — Town start, boss gate, and healer regenerate loop

```text
Date: 2026-06-21
Tool: Claude Code + Codex review prompts
Purpose: Move the current demo spine to a minimal Town start and implement the permanent boss-gate / volatile field-regenerate loop.
Prompt summary:
  - First implement "boss defeated -> DungeonGate unlock -> save/load persistence" without expanding into full town, vendor, quest, or map-select scope.
  - Then confirm the demo now starts in a dedicated minimal `01_Town.unity` scene, not the old combat-start flow.
  - Add `Emberkeeper` in Town, scene portals between Town and Combat, HP/potion preservation across scene loads, and a runtime-only healer regenerate request.
  - Finally implement `EnemySpawner.ResetField()`, `DungeonResetRequest`, and `MapResetService` so Town healer use regenerates the combat field without resetting `DungeonProgress`.
Result:
  - `01_Town.unity` is Build Index 0; `04_Test_Combat.unity` is Build Index 1.
  - Town contains `PlayerSpawn`, `TownField`, `Emberkeeper`, and `Waystone_To_Dungeon01`; Combat contains `Portal_To_Town`, `DungeonGate_Demo01`, and `MapResetService`.
  - `BossController` has `bossId`, boss-id defeat events, and `ResetEncounter()`.
  - `SaveData` / `SaveSystem` persist cleared boss ids, current HP, and potion charges.
  - `Health` and `PotionFlask` expose change events so HP/potion changes mark the save dirty.
  - `TownHealer.Rest()` heals/refills and queues a runtime-only Dungeon01 reset request.
  - `MapResetService.RegenerateField()` clears live enemies, resets spawners, and re-arms bosses without touching permanent progress.
  - `TownSceneBuilder` strips combat objects by component and can rebuild the Town scene.
Verification:
  - Owner Play Mode measurement completed on 2026-06-21 and was reported satisfactory.
  - Current source contains 111 EditMode `[Test]` cases, including the new boss gate, town flow, save HP/potion, and map reset contracts.
Follow-up needed:
  1. Next session should start with a Codex review pass over the current diff, especially scene wiring, reset lifecycle, save/load edge cases, and git safety.
  2. Before committing, keep unrelated/generated-looking changes out of the gameplay commit unless intentionally accepted (`NotoSansKR-Regular SDF.asset`, URP/global settings, UnityConnect settings were already dirty in this workspace).
  3. Next feature slice should build on the Town spine rather than returning to the old direct-combat-start flow.
```

### 2026-07-03 — 10x map scope decision, doc consistency pass, and layout-model slice

```text
Date: 2026-07-03
Tool: Claude Code (Fable 5) + multi-agent audit/review workflows
Purpose: Owner asked whether the demo map can grow ~10x for October (one square room template repeated randomly, boss room in a corner, waypoints) and requested a full code/doc consistency audit before any implementation.
Prompt summary:
  - Audit every script and doc for consistency (45-agent parallel survey; 32 mismatch claims, 30 confirmed after adversarial verification).
  - Owner answered four scope questions: editor-baked seeded generation (not runtime), in-map waypoint network (reverses the single-Waystone planning choice), expand inside 04_Test_Combat, and commit the pending town slice first.
  - Commit the town/reset slice, log the decision (Docs/12 2026-07-03), refresh Docs/00/02/03, fix four stale code comments.
  - Implement expansion slice 1: pure C# seeded GridLayoutModel + DungeonLayoutConfig ScriptableObject + EditMode tests.
Result:
  - Commits: a07caf2 (town/reset slice), d6d35b2 (slice docs), ac76e16 (editor churn), 093e9f5 (scope decision + doc refresh), fe22852 (stale comments), plus the slice-1 feature commit.
  - GridLayoutModel produces the default 6x4 grid of 23-cell rooms (~10.6x the old arena) with guaranteed connectivity, a single-door corner boss room, per-room spawners, farthest-spread waypoints, and clearance-checked pillars; DungeonLayout.Signature() enables grep-verification of bakes.
  - Verified outside Unity with a standalone .NET harness: 300 default seeds + 7 setting variants x 50 seeds, zero invariant violations; Unity-facing files compile-checked; adversarial multi-lens review workflow run on the new files.
Verification:
  - Unity Test Runner run and the owner Play Mode pass are pending (this slice changes no scenes, so the game plays identically until slice 2 bakes the grid).
Follow-up needed:
  1. Slice 2: DungeonGridBuilder editor menu stamps the layout into 04_Test_Combat (reuse MapSetupBuilder primitives; add new root names to TownSceneBuilder.CombatOnlyObjects; keep existing bossId/gate wiring).
  2. Slice 3: spawner proximity activation, wall-safe spawn positions, staggered initial bursts, loot-drop cap.
  3. Slice 4: waypoint component + live teleport + CameraFollow snap + respawn-at-last-waypoint (session-only).
  4. Slice 5: SaveData.unlockedWaypointIds additive persistence + camera bounds clamp + boss-room aggro tuning.
```
