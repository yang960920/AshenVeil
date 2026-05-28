# Changelog

## Format

```text
Date:
Commit:
Type: feat / fix / docs / refactor / chore / art / balance
Summary:
Files:
Test:
```

## Changes

### 2026-05-21

- Project planning documents initialized.
- AshenVeil title confirmed.
- Unity + VSCode + Claude Code + Codex + GPT workflow established.
- Documentation: added the long-term five-class roadmap (Ashbound Berserker, Dawnwarden, Veil Huntress, Ember Arcanist, Thornbinder) and the controlled Steam Next Fest demo class scope (2 demo classes, 1 stretch goal, 2 Early Access). Updated Docs/02, Docs/03, Docs/08, Docs/10, CLAUDE.md, and AGENTS.md. Committed as "docs: add class roadmap and demo scope".
- Documentation: reconciled Docs/00_MASTER_PLAN.md with the approved class roadmap. MVP Demo Scope now states 2 demo classes plus 1 stretch class (5 total are long-term roadmap, not a demo promise), and "Do Not Include in Demo" no longer contradicts the approved 2-class demo target. Committed as "docs: reconcile master plan class scope".
- Documentation: defined the localization foundation in Docs/10_LOCALIZATION_STEAM_MARKETING.md (localization policy, key naming convention, class localization key plan, implementation plan, and future Unity Localization setup notes). Strengthened the localization rules in CLAUDE.md and AGENTS.md. No packages installed and no Unity Localization tables created. Committed as "docs: define localization foundation".
- Documentation: required Korean-language AI reporting. Added a Korean Reporting Rule to CLAUDE.md and a Korean Review Reporting Rule to AGENTS.md; updated Docs/04 (reporting language) and Docs/05 (Korean Git safety explanations). Code, commands, logs, and commit messages remain in English. Committed as "docs: require Korean AI reports".
- Feature: implemented the first combat prototype proving the Move -> Fight -> Kill loop. Added data-driven combat scripts (Health, SkillData, PlayerClassData, PlayerMovement, PlayerAttack, PlayerController, EnemyController), the Ashbound Berserker class and Ash Cleave skill data assets, Player and Enemy_HollowThrall prefabs, and the 04_Test_Combat test scene. Enemy contact damage uses Collision2D detection. Verified in Play Mode. Committed across 8 commits (2cce91c..969a7c4).
- Fix: completed the first Codex review cycle for the combat prototype. Fixed BUG-001 (enemy contact damage), BUG-002 (Health runtime serialization), BUG-003 (dead-player physics push); applied Codex minimal patches (duplicate-hit prevention, on-death velocity stop, missing-Health error logging, OnValidate clamps on SkillData/PlayerClassData). Verified in Play Mode. Commits 2956d23, 7908d5e, 472e5d9, 8bd43db. See Docs/13_BUG_LOG.md.

### 2026-05-26

- Feature: Phase 1 closure - directional attack (Commit A+B from the agreed plan). Added PlayerAim for mouse-facing direction, switched PlayerAttack from a 360-degree OverlapCircleAll to Physics2D.OverlapBox with a ContactFilter2D wrapping the serialized enemyLayers LayerMask and a reusable 16-slot buffer (no per-swing allocations). The new OverlapBox(point, size, angle, ContactFilter2D, results[]) overload replaces the Unity-6-deprecated OverlapBoxNonAlloc. Extended SkillData with attackWidth (box width perpendicular to the aim direction) while range now means forward length along the aim direction; SkillData.OnValidate clamps range and attackWidth, and AttackWidth getter falls back to 1 for older assets. Set attackWidth = 1.2 on Skill_AshCleave.asset directly in YAML so the existing asset does not load as zero.
- Fix: applied the rest of the Codex 2026-05-26 review patches. PlayerController.ApplyClassData now logs an explicit error when classData.PrimarySkill is null. EnemyController gained SetTarget(Transform, Health) for spawner injection while keeping the FindGameObjectWithTag fallback for the current test scene. PlayerAim guards Camera.main and Mouse.current null cases and preserves the last aim direction so the first frame and edge-case frames stay safe.

### 2026-05-27

- Feature: Phase 1 closure C-1 - floating damage numbers. Added DamageText (lazy-cached TMP_Text floater that rises and fades over a configurable lifetime) and DamageTextPool (scene-singleton pool with pre-warm and on-demand growth, exposing a static Spawn(worldPosition, amount) API). PlayerAttack now calls DamageTextPool.Spawn(target.transform.position, totalDamage) after Health.TakeDamage on each unique target per swing, where totalDamage is the full outgoing attack value (skill.Damage + class attackPower). The on-screen damage text therefore displays the outgoing attack damage, not the HP-clamped value: a 27-damage swing on an enemy with 5 HP still reads "27" on the killing blow. This is intentional ARPG feedback. Extended Health.OnDamaged from Action<float remaining> to Action<float damage, float remaining> so future subscribers (achievements, on-hit effects, overkill stats) can read the applied (clamped-against-current-HP) damage and remaining HP independently; DamageText itself does not consume the clamped value. Imported TMP Essential Resources (LiberationSans SDF) from com.unity.ugui's PackageCache so TMP renders the number cleanly. The 04_Test_Combat scene now contains a single DamageTextPool instance at the origin. Verified in Play Mode against the 5-enemy ring.
- Fix: an Editor-only cyan box-with-T overlay was visible on every hit. Codex diagnosed it as the Game View Gizmos overlay drawing the TextMeshPro component icon at the runtime text's position, not a real render. Resolved by toggling off the TextMeshPro / TextMeshProUGUI gizmo icons in the Game View Gizmos dropdown. No runtime code or prefab changes were required for this fix.

### 2026-05-28

- Docs: polished the deprecation notes for 00_ALL_IN_ONE_COMBINED.md and split the combat prototype follow-up section in Docs/15_PROMPT_LOG.md into Open follow-ups and Resolved follow-ups (historical context) per Codex review. Committed as "docs: polish combined snapshot deprecation notes" (daa0428).
- Feature: Phase 2 foundation - item and equipment stat foundation. Added compile-safe data-driven C# foundation for the loot/equipment loop without wiring scenes, prefabs, or pickup behavior. New runtime types: AshenVeil.Combat.StatType (enum: AttackPower/Defense/MaxHP/AttackSpeed/MoveSpeed/CriticalChance/CriticalDamage/LifeSteal/SkillCooldownReduction), AshenVeil.Combat.StatModifier (serializable flat additive modifier), AshenVeil.Combat.CombatStats (plain C# dictionary-backed stat container with Clone, Add, ApplyModifiers, and FromBase factory), AshenVeil.Combat.DamageCalculator (static helper implementing FinalDamage = Max(1, AttackPower * SkillMultiplier - Defense) per Docs/06), AshenVeil.Items.ItemRarity (Common/Magic/Rare/Relic), AshenVeil.Items.EquipmentSlot (Weapon/Armor/Gloves/Boots/Amulet/Ring), AshenVeil.Items.ItemData (ScriptableObject with itemId, localization keys, icon, rarity, equipmentSlot, requiredLevel, sellValue, and a List<StatModifier>; CreateAssetMenu "AshenVeil/Item Data"), AshenVeil.Inventory.InventoryModel + Inventory (capped bag-style inventory), AshenVeil.Inventory.EquipmentSet + Equipment (one item per slot; BuildEffectiveStats clones base stats and applies every equipped item's modifiers). PlayerController.ApplyClassData now also builds a base CombatStats via CombatStats.FromBase and exposes it through PlayerController.BaseStats. PlayerAttack is intentionally unchanged so the working damage path stays untouched; DamageCalculator will replace it later when enemy Defense has a real source. No new playable classes, no balance changes, no Unity package changes, no scene/prefab wiring, no loot drops, no pickup behavior. Verified Assembly-CSharp compiles clean against the new types via Unity MCP (refresh_unity + read_console). EditMode test assembly was not added because the project has no asmdef yet and creating one would refactor the existing Assembly-CSharp build; manual verification notes were provided in the task report instead.
