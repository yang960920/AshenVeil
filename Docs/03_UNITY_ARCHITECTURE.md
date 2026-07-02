# Unity Architecture

## Engine Direction

AshenVeil uses Unity with the normal editor workflow:

- Scenes
- Prefabs
- Inspector references
- ScriptableObjects
- Animator
- Tilemap
- 2D Physics
- Canvas UI

AI tools are allowed to generate code, but they must always provide Unity Editor setup checklists.

## Unity Folder Structure

```text
Assets/
  _Project/
    Art/
    Audio/
    Prefabs/
    Scenes/
    Scripts/
    ScriptableObjects/
    Tests/
Docs/
```

## Recommended Detailed Structure

```text
Assets/_Project/
  Art/
    Characters/
    Enemies/
    Bosses/
    Tilesets/
    UI/
    Icons/
    Effects/
  Audio/
    BGM/
    SFX/
  Prefabs/
    Player/
    Enemies/
    Bosses/
    Items/
    Projectiles/
    UI/
    Systems/        (scene-local system prefabs: AudioManager, ProjectilePool, DamageTextPool)
    Managers/       (reserved, currently empty)
  Scenes/
    01_Town.unity          (Build Index 0 — demo start scene)
    04_Test_Combat.unity   (Build Index 1 — demo combat scene)
  Scripts/
    Core/
    Camera/         (CameraFollow, CameraShake)
    Managers/       (reserved, currently empty)
    Player/
    Enemy/
    Boss/
    Combat/
    Skills/
    Items/
    Loot/
    Inventory/
    Progression/
    World/          (SceneFlow, ScenePortal, DungeonProgress, DungeonGate, MapResetService, DungeonResetRequest, TownHealer)
    UI/
    Save/
    Steam/          (reserved, currently empty)
    Utilities/      (reserved, currently empty)
    Editor/
  ScriptableObjects/
    Characters/
    Enemies/
    Skills/
    Items/
    LootTables/
    Balance/
    Localization/   (Unity Localization locales + string tables; see Docs/10)
    SaveRegistry.asset  (root-level id-to-asset lookup for save restore)
  Tests/
    EditMode/
    PlayMode/
```

## Scene Plan (updated 2026-07-03)

The original five-scene plan (00_Boot / 01_MainMenu / 02_DemoIntro / 03_Dungeon_Demo / 04_Test_Combat) was superseded by the 2026-06-12 same-scene decision and the 2026-06-21 Town-start decision (Docs/12). The demo ships two self-contained scenes: there is no boot scene and no DontDestroyOnLoad carrier — `SceneFlow.GoToScene` saves the run and the destination scene restores it from the save file.

### 01_Town (Build Index 0)

Purpose:

- Demo start scene; the class-select/continue overlay (`ClassSelectUI`) doubles as the demo intro
- Safe hub: `Emberkeeper` healer (heal, potion refill, dungeon field-regenerate request)
- `Waystone_To_Dungeon01` portal into the combat scene

### 04_Test_Combat (Build Index 1)

Purpose:

- The actual demo combat scene (originally an internal test scene, promoted by the Docs/12 2026-06-12/21 decisions)
- Tutorial field + dungeon arena + walled boss room, connected by corridors; built by the `AshenVeil > Setup` editor menus
- Loot, elites, boss encounter, demo-end flow, `MapResetService` (field regenerate), `Portal_To_Town`
- Scheduled to grow ~10x as an editor-baked room grid with a corner boss room and in-map waypoints (Docs/12 2026-07-03)

A title/main-menu screen is still an open item for the polish phase (Docs/02 Demo Structure steps 1–2).

## Core Prefabs (updated 2026-07-03 to shipped names)

| Prefab | Purpose |
|---|---|
| Player/Player.prefab | Main player object |
| Enemies/Enemy_Base.prefab | Base enemy; variants come from EnemyData ScriptableObjects applied at spawn (`EnemyController.ApplyDefinition`), not per-variant prefabs |
| Enemies/Enemy_HollowThrall.prefab | Legacy hand-placed enemy |
| Bosses/Boss_Veilwarden.prefab | Demo boss |
| Bosses/AreaTelegraph.prefab | Boss attack telegraph |
| Items/ItemDrop.prefab | Dropped loot |
| UI/DamageText.prefab | Floating damage |
| Projectiles/Projectile.prefab | Skill/enemy projectile |
| UI/ItemSlot.prefab | Inventory/equipment slot UI |
| UI/SkillNodeButton.prefab | Skill tree node button |
| Systems/AudioManager.prefab | Scene-local audio manager |
| Systems/ProjectilePool.prefab | Projectile pool |
| Systems/DamageTextPool.prefab | Damage text pool |

The item tooltip is a scene-canvas object driven by `ItemTooltipUI` (built by `UiSetupBuilder`), not a prefab. No SkillEffect prefab exists yet.

## Allowed Managers (updated 2026-07-03 to shipped reality)

Manager-style objects that exist today:

- `AudioManager` (Scripts/Core/, Systems/AudioManager.prefab) — scene-local, duplicate self-destroys
- `SaveSystem` (Scripts/Save/SaveSystem.cs) — attached to the `SaveManager` scene GameObject
- `SceneFlow` (static class, Scripts/World/SceneFlow.cs) — scene transitions; fills the planned SceneLoader role
- `DungeonProgress` (Scripts/World/) — permanent boss-clear store, one per scene, restored from the save on load
- `MapResetService` (Scripts/World/) — combat-scene volatile field-regenerate service
- Pools: `ProjectilePool`, `DamageTextPool` (scene-local static-instance pools)

GameManager, InputManager, LootManager, and UIManager were never created and are not needed: input is Unity Input System read per component, loot is component-driven (`LootDropper`/`LootRoller`/`PlayerPickup`), and UI is per-panel components with static entry points. Do not create new managers without documenting why.

## Inspector Discipline

Every new MonoBehaviour must include:

- What prefab/object it attaches to
- What serialized fields must be assigned
- What can be left empty
- What default values to use
- What scene dependencies exist

## Player Class Architecture

Player classes must be **data-driven**. The six-class roadmap (see `Docs/02_GAME_CONCEPT_AND_SCOPE.md`) is too large to support one hand-written controller per class.

Shipped structure (updated 2026-07-03):

- `PlayerClassData` (ScriptableObject) — per-class identity, base stats, starting loadout, and localization key references.
- `SkillData` (ScriptableObject) — per-skill data: cost, cooldown, damage, VFX/prefab references, and localization keys.
- Skill assignment — the planned `SkillLoadout` type was not needed: `PlayerClassData.PrimarySkill` plus the per-class `SkillTreeData` asset resolved through `PlayerSkillTree` slot indices fills that role.
- Class selection — implemented as `ClassSelectUI` (a UI panel component, Scripts/UI/ClassSelectUI.cs) rather than a separate `ClassSelectManager`; it applies the chosen `PlayerClassData`, doubles as the demo intro, and auto-restores mid-run scene transitions via the `SceneFlow.EnteredViaPortal` flag.

A single shared player controller should read `PlayerClassData` and `SkillLoadout` at runtime instead of branching on class type.

Avoid creating separate per-class controller scripts such as:

- `BerserkerController`
- `ArcanistController`
- `HuntressController`
- `DawnwardenController`
- `ThornbinderController`

Per-class controllers duplicate logic, fragment combat behavior, and make balancing and localization harder.

Class selection shipped as `ClassSelectUI` without a dedicated manager, so no Allowed Managers entry was needed (see the updated list above).
