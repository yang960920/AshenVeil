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
    00_MainMenu.unity                    (Build Index 0 — main menu: video background, logo, start/settings/community/quit)
    01_Town.unity                        (Build Index 1 — town hub scene)
    02_Dungeon01_RuinedOutskirts.unity   (Build Index 2 — demo combat scene, Map 1)
    99_Loading.unity                     (Build Index 3 — dedicated loading scene: async destination load + progress bar)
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

## Scene Plan (updated 2026-07-29)

The original five-scene plan (00_Boot / 01_MainMenu / 02_DemoIntro / 03_Dungeon_Demo / 04_Test_Combat) was superseded by the 2026-06-12 same-scene decision and the 2026-06-21 Town-start decision (Docs/12). The demo ships three self-contained gameplay scenes plus a lightweight dedicated loading scene: there is no boot scene and no DontDestroyOnLoad carrier — `SceneFlow.GoToScene` saves the run, rides `99_Loading` (async load + progress bar), and the destination scene restores from the save file.

### 00_MainMenu (Build Index 0)

Purpose:

- Launch screen (owner request 2026-07-16, built by `AshenVeil > Setup > Build Main Menu Scene`)
- Looping fullscreen background video (VideoPlayer → RenderTexture → RawImage; Camera Far Plane mode does not render under URP), AshenVeil logo top-center
- Bottom-right button stack: Start Game / Settings / Community / Quit Game (`MainMenuUI`)
- Settings overlay (`SettingsPanelUI` + static `GameSettings`): master volume (AudioListener), UI/font scale (CanvasScaler rescale on every scene load), language (en/ko selectable; ja/zh grayed out until translated) — persisted in PlayerPrefs
- Start Game travels to 01_Town through the loading screen (`LoadingTransition.BeginTransition` → 99_Loading), deliberately NOT `SceneFlow.GoToScene`, so `SceneFlow.EnteredViaPortal` stays false and the town's ClassSelectUI shows the character-select screen

### 01_Town (Build Index 1)

Purpose:

- Demo start scene; the class-select/continue overlay (`ClassSelectUI`) doubles as the demo intro
- Safe hub: `Emberkeeper` healer (heal, potion refill, dungeon field-regenerate request)
- `Waystone_To_Dungeon01` portal into the combat scene (direct progression portal — kept as-is; future dungeons get their own entrance portals)
- `Town_Waypoint` fast-travel node + `WaypointSelectPanel` (2026-07-29): E opens the destination list of discovered dungeon waypoints; a separate system from the direct portal, built by `AshenVeil > Setup > Build Waypoint System`

### 02_Dungeon01_RuinedOutskirts (Build Index 2)

Purpose:

- The actual demo combat scene — Map 1 "The Ashen Veil (Ruined Outskirts)" per the content matrix (originally the internal test scene `04_Test_Combat`, promoted by the Docs/12 2026-06-12/21 decisions and renamed 2026-07-16)
- Tutorial field + dungeon arena + walled boss room, connected by corridors; built by the `AshenVeil > Setup` editor menus
- Loot, elites, boss encounter, demo-end flow, `MapResetService` (field regenerate), `Portal_To_Town`
- Scheduled to grow ~10x as an editor-baked room grid with a corner boss room and in-map waypoints (Docs/12 2026-07-03)
- Three safe-room fast-travel nodes `Waypoint_Dungeon01_R8/R10/R13` (2026-07-29, replacing the Gateway_ToTown ScenePortal placeholders): named by actual entry depth — Entrance / Depths / Far Depths — unlocked on first arrival, listed in the shared `WaypointSelectPanel`; same-dungeon travel teleports without a scene reload

### 99_Loading (Build Index 3)

Purpose (added 2026-07-29, built by `AshenVeil > Setup > Build Loading Screen` / `LoadingSetupBuilder`):

- Dedicated transition scene between every scene change that goes through `LoadingTransition.BeginTransition` — the main menu Start Game and every `SceneFlow.GoToScene` portal/gateway ride it; the class-select confirm instead reuses the same `LoadingScreen` prefab as a short in-scene overlay (no scene change happens there)
- Contents: black camera, `Loading_Canvas` (Screen Space - Overlay, Scale With Screen Size 1920x1080), a `LoadingScreen.prefab` instance (fullscreen owner-provided background kept at source aspect via Envelope Parent + handle-less ember progress bar, CanvasGroup input shield), and `LoadingFlow` (`LoadingSceneController`: `LoadSceneAsync` with `allowSceneActivation=false`, progress normalized /0.9, bar rate-limited by a serialized minimum display time on unscaled time, 100% shown a full frame before activation)
- Contracts: `LoadingTransition` (static, reset on Play start) is the single transition guard — duplicate clicks/E presses cannot double-load; `SceneFlow.EnteredViaPortal` is never consumed here (only the destination's ClassSelectUI reads it); invalid destinations fail with an error and no leaked flag/guard; playing 99_Loading directly falls back to 00_MainMenu

Both gameplay scenes carry an ESC pause menu under HUD_Canvas (`PauseMenuUI`, built by `AshenVeil > Setup > Build Pause Menu`, 2026-07-17): Main Menu (saves the run, plain LoadScene back to 00_MainMenu — deliberately not SceneFlow.GoToScene, which would raise EnteredViaPortal and skip the next character select) / Character Select (non-interactable scaffold) / Settings (the shared SettingsPanelUI overlay) / Quit Game (saves, then exits).

The title/main-menu open item (Docs/02 Demo Structure steps 1–2) is covered by 00_MainMenu as of 2026-07-16.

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
- `LoadingTransition` (static class, Scripts/World/LoadingTransition.cs) — pending loading-screen destination + global transition guard, reset on Play start; consumed by `LoadingSceneController` in 99_Loading
- `WaypointProgress` / `WaypointTravel` (static classes, Scripts/World/) — waypoint fast-travel discovery set (saved via SaveData.unlockedWaypointIds) and the one-shot cross-scene arrival request (2026-07-29); reset on Play start like the other world statics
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
