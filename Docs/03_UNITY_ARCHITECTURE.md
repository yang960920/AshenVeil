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
    Managers/
  Scenes/
    00_Boot.unity
    01_MainMenu.unity
    02_DemoIntro.unity
    03_Dungeon_Demo.unity
    04_Test_Combat.unity
  Scripts/
    Core/
    Managers/
    Player/
    Enemy/
    Boss/
    Combat/
    Skills/
    Items/
    Loot/
    Inventory/
    Progression/
    UI/
    Save/
    Steam/
    Utilities/
    Editor/
  ScriptableObjects/
    Characters/
    Enemies/
    Skills/
    Items/
    LootTables/
    Balance/
  Tests/
    EditMode/
    PlayMode/
```

## Scene Plan

### 00_Boot

Purpose:

- Initialize global managers
- Load player profile
- Load main menu or demo scene

### 01_MainMenu

Purpose:

- Start demo
- Options
- Quit

### 02_DemoIntro

Purpose:

- Short intro and control tutorial
- Optional hub/camp

### 03_Dungeon_Demo

Purpose:

- Main demo combat loop
- Loot
- Elite fights
- Boss entry

### 04_Test_Combat

Purpose:

- Internal testing scene
- Not for Steam demo

## Core Prefabs

| Prefab | Purpose |
|---|---|
| Player.prefab | Main player object |
| Enemy_Base.prefab | Base enemy setup |
| Enemy_Chaser.prefab | Simple melee enemy |
| Enemy_Ranged.prefab | Projectile enemy |
| Boss_Demo.prefab | Demo boss |
| ItemDrop.prefab | Dropped loot |
| DamageText.prefab | Floating damage |
| Projectile_Base.prefab | Skill projectile |
| SkillEffect_Base.prefab | Skill VFX |
| InventorySlot.prefab | UI slot |
| Tooltip.prefab | UI tooltip |

## Allowed Managers

- GameManager
- SceneLoader
- AudioManager
- InputManager
- SaveManager
- LootManager
- UIManager

Do not create new managers without documenting why.

## Inspector Discipline

Every new MonoBehaviour must include:

- What prefab/object it attaches to
- What serialized fields must be assigned
- What can be left empty
- What default values to use
- What scene dependencies exist

## Player Class Architecture

Player classes must be **data-driven**. The five-class roadmap (see `Docs/02_GAME_CONCEPT_AND_SCOPE.md`) is too large to support one hand-written controller per class.

Recommended future structure:

- `PlayerClassData` (ScriptableObject) — per-class identity, base stats, starting loadout, and localization key references.
- `SkillData` (ScriptableObject) — per-skill data: cost, cooldown, damage, VFX/prefab references, and localization keys.
- `SkillLoadout` — the set of `SkillData` assigned to a class or to the runtime player.
- `ClassSelectManager` — handles class selection and applies the chosen `PlayerClassData` to the player.

A single shared player controller should read `PlayerClassData` and `SkillLoadout` at runtime instead of branching on class type.

Avoid creating separate per-class controller scripts such as:

- `BerserkerController`
- `ArcanistController`
- `HuntressController`
- `DawnwardenController`
- `ThornbinderController`

Per-class controllers duplicate logic, fragment combat behavior, and make balancing and localization harder.

`ClassSelectManager` is a planned future manager and is not yet in the Allowed Managers list above. Add it to that list with written justification when class selection is actually implemented.
