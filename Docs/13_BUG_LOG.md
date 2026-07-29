# Bug Log

## Format

```text
Bug ID:
Date:
Build:
Severity: P0 / P1 / P2 / P3
Area:
Symptom:
Reproduction Steps:
Expected:
Actual:
Suspected Cause:
Fixed By:
Test Result:
```

## Bugs

### BUG-001 — Enemy contact attack never lands

```text
Bug ID: BUG-001
Date: 2026-05-21
Build: Combat prototype (pre-fix, commit 415b88b)
Severity: P1
Area: Combat / Enemy
Symptom: Enemies touch the player but deal no damage; the player never loses health.
Reproduction Steps: Play 04_Test_Combat and let an enemy reach the player.
Expected: The player takes contact damage while touching an enemy.
Actual: Player health stays full.
Suspected Cause: EnemyController used a fixed-distance check (attackRange = 1.0) between transform centers; with the prefab sizes the centers never came within range.
Fixed By: commit 2956d23 - replaced the distance check with Collision2D-based contact detection.
Test Result: Pass - player takes damage and dies while touching enemies.
```

### BUG-002 — Health runtime state serialized into scene

```text
Bug ID: BUG-002
Date: 2026-05-21
Build: Combat prototype (commit 2956d23)
Severity: P2
Area: Combat / Serialization
Symptom: 04_Test_Combat.unity showed an unexpected modification (isDead) after script changes.
Reproduction Steps: Open the test scene after Health.cs marked currentHealth/isDead as [SerializeField].
Expected: Runtime health state is never written into scene or prefab files.
Actual: The scene recorded an isDead prefab modification.
Suspected Cause: currentHealth and isDead were [SerializeField] for debugging, so Unity serialized runtime state.
Fixed By: commit 7908d5e - made them plain private fields (use Inspector Debug mode to view them at runtime).
Test Result: Pass - the scene no longer records runtime health state.
```

### BUG-003 — Dead player shoved off-screen by enemies

```text
Bug ID: BUG-003
Date: 2026-05-21
Build: Combat prototype (commit 472e5d9)
Severity: P2
Area: Player / Physics
Symptom: After the player dies, enemies keep pushing the body until it leaves the screen.
Reproduction Steps: Play 04_Test_Combat and let enemies kill the player; observe the corpse.
Expected: The dead player stays in place.
Actual: The dead player is continuously pushed away by enemy collisions.
Suspected Cause: The player Rigidbody2D stayed Dynamic after death; zeroing velocity once did not stop repeated collision pushes.
Fixed By: commit 8bd43db - HandleDeath switches the Rigidbody2D to Kinematic; EnemyController stops chasing a dead player.
Test Result: Pass - the dead player stays in place.
```

### BUG-004 — E key triple-bound: interacting also casts the E-slot skill

```text
Bug ID: BUG-004
Date: 2026-07-06
Build: post-healer-dialogue (commit c18ee5f)
Severity: P1
Area: Player / Input / Town
Symptom: Pressing E at the Emberkeeper opens the dialogue AND casts the E-slot skill; on a portal, E can fire skill + travel together.
Reproduction Steps: Stand in the healer trigger with the E-slot skill unlocked and press E.
Expected: E inside an interaction zone belongs to the interaction only.
Actual: SkillCaster, TownHealer, and ScenePortal each polled Keyboard.current.eKey independently; nothing consumed the key.
Suspected Cause: Three independent eKey.wasPressedThisFrame polls with no shared ownership.
Fixed By: commit 6026e09 - new static InteractionZones counter; healer/portal register the player in-zone (released on trigger exit AND OnDisable so scene changes cannot leak it); SkillCaster skips the E cast while PlayerInside. Same commit adds Time.timeScale == 0 and dead-player guards to TownHealer/ScenePortal.
Test Result: Pending owner Play Mode pass (compile + town E-interaction checklist).
```

### BUG-005 — Demo ending re-appears on every regenerated boss re-kill

```text
Bug ID: BUG-005
Date: 2026-07-06
Build: post-town-reset-loop (commit a07caf2)
Severity: P1
Area: UI / Boss / Progression
Symptom: Re-killing Veilwarden after a town dungeon reset pauses the game and shows the demo-ending screen again on every farming loop.
Reproduction Steps: Kill the boss, rest at the healer with Reset the Dungeon, re-enter, kill the boss again.
Expected: The ending shows once per save (first-ever clear); farming re-kills only give loot.
Actual: DemoEndUI listened to the raw BossController.OnBossDefeatedId, which fires on every kill.
Suspected Cause: No first-clear distinction existed on the boss-death event path.
Fixed By: commit e5c464e - DungeonProgress raises a new OnBossFirstCleared only when a boss id enters the cleared set (never on load; ResetAll re-arms it for a new run); DemoEndUI listens to that, with the raw every-kill event kept only as a fallback for scenes without DungeonProgress. EditMode tests pin the contract.
Test Result: EditMode tests added (first-clear once / not-on-load / reset re-arms / fallback routing); Play Mode farming-loop pass pending.
```

### BUG-006 — Respawn countdown freezes forever if the game pauses during death

```text
Bug ID: BUG-006
Date: 2026-07-06
Build: post-town-reset-loop (commit a07caf2)
Severity: P1
Area: Player / UI
Symptom: If Time.timeScale hits 0 during the 3s death countdown (e.g. final boss and player die on the same frame and DemoEndUI pauses), the player never respawns and is stuck under the death overlay.
Reproduction Steps: Kill the final boss with a killing blow that also kills the player (boss contact/circle on the same frame).
Expected: The respawn countdown always completes.
Actual: PlayerRespawner counted down with Time.deltaTime, which is 0 while paused.
Suspected Cause: Scaled time used for a flow that must survive pauses.
Fixed By: commit f004764 - countdown uses Time.unscaledDeltaTime.
Test Result: Pending owner Play Mode pass.
```

### BUG-007 — Healer dialogue and portals respond to E while the game is paused

```text
Bug ID: BUG-007
Date: 2026-07-06
Build: post-healer-dialogue (commit c18ee5f)
Severity: P2
Area: Town / Input
Symptom: With a modal screen up (class select / demo end pause), E could still toggle the healer dialogue or trigger a scene load underneath it.
Reproduction Steps: Overlap the healer/portal trigger while a pausing screen is open, press E.
Expected: Paused means no world interaction, matching SkillCaster/PlayerAttack/PotionFlask.
Actual: TownHealer.Update and ScenePortal.Update had no Time.timeScale gate (and no dead-player gate).
Suspected Cause: The pause convention was applied to combat inputs only.
Fixed By: commit 6026e09 (together with BUG-004) - timeScale == 0 and IsDead guards in both Updates; walk-in portals also refuse a dead player.
Test Result: Pending owner Play Mode pass.
```

### BUG-008 — Call the Hollow adds outlive the boss and chase forever

```text
Bug ID: BUG-008
Date: 2026-07-06
Build: post-return-home AI (commit 6d76323)
Severity: P2
Area: Boss / Enemy
Symptom: Adds summoned during the fight keep chasing the player after the boss dies; being leash-exempt (ForceCombat) they never de-aggro or return home, surviving until a scene reload or field reset.
Reproduction Steps: Let the boss cast Call the Hollow, kill the boss without killing the adds.
Expected: The summons die with their summoner.
Actual: BossController.HandleDeath deactivated the boss but never cleaned up its adds.
Suspected Cause: No tracking list for summoned instances.
Fixed By: commit 6ffad28 - summonedAdds list; destroyed in HandleDeath and ResetEncounter. Destroy skips Health.OnDied, so the cleanup grants no XP and drops no loot.
Test Result: Pending owner Play Mode pass.
```

### BUG-009 — Autosave during the death window writes the transient 0-HP state

```text
Bug ID: BUG-009
Date: 2026-07-06
Build: post-town-reset-loop (commit a07caf2)
Severity: P3
Area: Save
Symptom: Dying marks the save dirty (Health.OnChanged); the debounced autosave or a quit during the 3s countdown could write currentHealth = 0. On continue the <= 0 branch silently HealFulls, so die -> quit -> continue = full heal.
Reproduction Steps: Die, quit during the countdown, relaunch, Continue.
Expected: Saves never record a transient dead state; a continue after dying matches the respawn the quit interrupted (full HP - no death penalty in the demo).
Actual: The 0-HP snapshot reached disk and was papered over by the sentinel fallback.
Suspected Cause: No dead-state gate on the autosave/capture path.
Fixed By: commit f004764 (together with BUG-006) - Update skips autosaves while the player is dead (dirty persists, written right after revive); Capture writes the explicit -1 restore-full sentinel when dead so quit-saves stay consistent.
Test Result: Pending owner Play Mode pass (die -> quit -> continue check).
```

### BUG-010 — Dungeon camera bounds cover only the entry area; the player walks out of view

```text
Bug ID: BUG-010
Date: 2026-07-17
Build: post-main-menu slice (commit 1c0b265)
Severity: P1
Area: Camera / Dungeon
Symptom: Deep in the 10x room grid the camera stops following and the player leaves the
    screen entirely (owner screenshot 2026-07-17: player far outside the lit view).
Reproduction Steps: Enter the dungeon, walk east/north past roughly x 68 / y 15.
Expected: The camera follows across the whole baked map, still never showing the void
    beyond the outer walls (the owner's 2026-07-15 view-lock decision).
Actual: 02_Dungeon01 CameraFollow.worldBounds was Rect(-20, -15, 88, 30) = x -20..68 /
    y -15..15 - the tutorial field plus the first grid rooms only, while the grid runs
    x 28..173 / y -12..85.
Suspected Cause: Bounds were hand-tuned while looking at the entry area; the grid's full
    footprint (145x97 cells) was never folded in.
Fixed By: scene YAML edit - worldBounds now Rect(-20, -15, 193, 100) = x -20..173 /
    y -15..85, west/south edges kept as tuned, east/north extended to the grid's outer
    walls. Note: a rebake via Build Dungeon Grid does not touch camera bounds, so the
    value persists; if the grid footprint ever changes, update the rect with it.
Test Result: Pending owner Play Mode pass (walk the far grid edges; check the outer-wall
    edges still hide the void).
```

### BUG-011 — Only one enemy in a surrounding pack attacks; melee hits show no damage number

```text
Bug ID: BUG-011
Date: 2026-07-19
Build: post-HollowThrall-attack slice (commit e959861)
Severity: P1
Area: Enemy / Combat
Symptom: With three HollowThralls visually pressed against the player (top and both
    sides), only ONE dealt damage and played its swing; killing it made the next single
    enemy start attacking, and so on (owner report 2026-07-19). Melee hits on the player
    also never showed damage numbers, while projectile hits did.
Reproduction Steps: Aggro 3+ thralls in one room, let them surround the player, hold still.
Expected: Every enemy whose body visually reaches the player attacks on its own cooldown,
    and every hit on the player shows a damage number.
Actual: Contact damage ran off OnCollisionEnter/Stay2D. After the feet-pivot art landed,
    the visual body (~1.13 units tall ABOVE the pivot) no longer matches the 1x1 collider
    CENTERED on the pivot, so visually-touching enemies often had no real collider
    contact with the player - only the one enemy with actual collider contact received
    collision callbacks at all. Separately, only Projectile ever called
    DamageTextPool.Spawn; enemy melee, pulse (Burning Warden), death explosion
    (Ember Crawler) and boss patterns applied damage with no number.
Suspected Cause: Collision-callback-gated melee combined with the collider/visual
    mismatch introduced by the feet-pivot art; DamageTextPool.Spawn missing outside the
    projectile path.
Fixed By: EnemyController melee is proximity-based now: TryMeleeAttack (Update) lands the
    hit when the player is within the new meleeRange (EnemyData field, default 1.5;
    damage formula, cooldown and the attack-swing event unchanged; combat-gated so idle
    or wall-separated enemies never hit; timeScale-0 guarded). The
    OnCollisionEnter/Stay2D contact path was removed - colliders still block movement
    physically. DamageTextPool.Spawn added to enemy melee, EnemyPulse,
    EnemyDeathExplosion and BossController.DamagePlayer (owner 2026-07-19: all damage
    numbers visible for now; a Settings toggle separating dealt/received numbers is a
    planned later feature).
Test Result: Pending owner Play Mode pass (surround with 3+ thralls: all front-ring
    enemies swing and stack damage; numbers appear for melee/pulse/explosion/boss hits).
```

### BUG-012 — Town outer walls are visible but the player walks through them

```text
Bug ID: BUG-012
Date: 2026-07-29
Build: main @ 6f12e5d (art: replace berserker q-skill sheets with v9 motion)
Severity: P1
Area: World / Town
Symptom: In 01_Town the TownField/Walls palisade renders correctly, but the player passes
    through the north, south, east and west walls in every direction (owner report).
Reproduction Steps: Open 01_Town, enter as Berserker, walk into any outer wall.
Expected: The outer walls block movement, exactly like the dungeon walls.
Actual: Owner measurement, identical in Edit Mode and Play Mode:
    TilemapCollider2D.shapeCount = 0, TilemapCollider2D.bounds.size = (0,0,0),
    CompositeCollider2D.pathCount = 0, CompositeCollider2D.pointCount = 0,
    Rigidbody2D.attachedColliderCount = 0.
Suspected Cause: NOT the tile data. Scene YAML verification showed the 108 wall cells are
    serialized with m_AllTileFlags 2147483651 (0x80000003 = ColliderType.Grid +
    LockColor|LockTransform), matching the dungeon walls exactly, and Tile_TownWall.asset
    already carries colliderType 2 (Grid). The Grid cell size, the Obstacle layer 9, the
    static Rigidbody2D and the TilemapCollider2D composite operation (Merge) are all
    identical to the dungeon field. The difference is the BAKED GEOMETRY: the dungeon
    walls serialize real path data under CompositeCollider2D.m_ColliderPaths, while
    01_Town serializes `m_ColliderPaths: []` and `m_CompositePaths.m_Paths: []`.
    CompositeCollider2D persists its generated paths in the scene, so a field saved before
    the geometry was ever generated loads back empty and nothing re-triggers generation.
    Root cause: TownSceneBuilder.BuildTownRoom attaches TilemapCollider2D +
    Rigidbody2D + CompositeCollider2D BEFORE placing any tile, then never calls
    RefreshAllTiles / ProcessTilemapChanges / GenerateGeometry and never verifies the
    result. The dungeon field only works because later editor sessions happened to
    regenerate and re-save it. Secondary risk: LoadOrCreateTownWallTile rewrote sprites and
    grid sizes but never pinned colliderType, so the asset could silently drift to None.
Fixed By: TownSceneBuilder.cs only (no scene rebuild - re-running Build Town Scene would
    overwrite the healer, waystone, UI and hand placements).
    1. LoadOrCreateTownWallTile now pins the WallFaceTile `colliderType` serialized field to
       Tile.ColliderType.Grid via SerializedObject on every create/update.
    2. New BakeWallCollision helper runs walls.RefreshAllTiles() ->
       TilemapCollider2D.ProcessTilemapChanges() -> CompositeCollider2D.GenerateGeometry(),
       marks the three components dirty, then VERIFIES and logs shapeCount, bounds.size,
       pathCount, pointCount and attachedColliderCount, erroring out when the geometry is
       still empty. BuildTownRoom calls it after tile placement so a fresh bake can never
       ship empty collision again.
    3. New menu AshenVeil > Setup > Repair Town Wall Collision repairs the EXISTING
       01_Town scene in place: Edit Mode only, refuses to run unless 01_Town is the active
       scene, re-pins the tile collider type, rebakes, verifies, marks the scene dirty.
    All three APIs verified present and parameterless in Unity 6000.3.5f2 XML docs
    (Tilemap.RefreshAllTiles, TilemapCollider2D.ProcessTilemapChanges,
    CompositeCollider2D.GenerateGeometry). Nothing runs per frame - Editor-only.
    Note: shapeCount is logged but NOT used as a pass condition; a TilemapCollider2D merged
    into a composite legitimately reports 0 because the composite owns the simulated shapes.
    The pass condition is pathCount > 0 && pointCount > 0 (attachedColliderCount is logged
    only - edit-mode physics can attach lazily).
    4. Follow-up 2026-07-29: the owner's first Repair run still measured all zeros even
       though the pin step confirmed the in-memory tile asset was already Grid - so the
       tile data is healthy and the refresh chain alone cannot revive this collider.
       BakeWallCollision now escalates through four stages, logging which one succeeds:
       (1) RefreshAllTiles -> ProcessTilemapChanges -> GenerateGeometry;
       (2) TilemapCollider2D enabled-toggle (discards the collider's deserialized
           "up to date, zero shapes" state and forces a full shape rebuild);
       (3) composite bisect - compositeOperation None to measure the collider's
           STANDALONE shapeCount (the decisive number: 0 = collider side broken,
           >0 = only the merge failing), then re-merge and regenerate;
       (4) DestroyImmediate + re-add of the CompositeCollider2D (fresh defaults match
           the dungeon: Outlines/Synchronous), then a final bake.
       Diagnostics before staging log cellBounds, tile count, per-cell GetColliderType
       (gridColliderCells), component enabled states and hasTilemapChanges.
Test Result: Pending owner Editor + Play Mode pass. Required: open 01_Town, run
    AshenVeil > Setup > Repair Town Wall Collision, confirm the Console reports non-zero
    pathCount/pointCount/attachedColliderCount, Ctrl+S, reopen Unity and confirm the values
    persist; then Berserker walks into N/S/E/W walls and all four corners diagonally, plus
    Q leap / dash into a wall, with no pass-through; healer, prop footprints and the
    02_Dungeon01_RuinedOutskirts walls unchanged.
```

### Recurrence prevention — tilemap collision

Any editor builder that stamps a collider-bearing tilemap must, after placing the tiles,
call `RefreshAllTiles()` -> `ProcessTilemapChanges()` -> `GenerateGeometry()` and then assert
the resulting `pathCount` / `pointCount` / `attachedColliderCount` are non-zero. Component
setup and correct tile data are NOT sufficient evidence of collision: `CompositeCollider2D`
serializes its baked paths into the scene, so an unverified bake ships walls that render but
never collide. `MapSetupBuilder.BuildTutorialField` and `DungeonGridBuilder` still lack this
bake+verify step and rely on incidental editor regeneration - fold `BakeWallCollision` (or an
equivalent) into them the next time either field is rebaked.
