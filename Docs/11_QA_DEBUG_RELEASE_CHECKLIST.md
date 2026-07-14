# QA, Debugging, and Release Checklist

## Bug Severity

| Level | Meaning |
|---|---|
| P0 | Game cannot launch, crash, save corruption |
| P1 | Demo cannot be completed, boss/scene blocker |
| P2 | Major combat/UI/item bug |
| P3 | Minor visual, text, balance, polish issue |

## Daily Smoke Test

- Launch game
- Start demo from `01_Town`
- Confirm `Waystone_To_Dungeon01` enters `04_Test_Combat`
- Move player
- Attack enemy
- Pick up loot
- Open inventory
- Equip item
- Use all skills
- Enter boss fight
- End demo
- Return to Town through `Portal_To_Town`
- Quit game

## Town / Dungeon Loop Test

- Town has no enemies, enemy spawners, boss, or dungeon gate objects.
- `Emberkeeper` restores health and refills `PotionFlask` charges.
- Damaged HP and spent potion charges persist across Town <-> Combat transitions until the healer is used.
- `Emberkeeper` queues one runtime-only Dungeon01 regeneration request.
- Entering Combat after healer use regenerates normal enemies and Veilwarden without duplicating enemies.
- Killing Veilwarden for the first time opens `DungeonGate_Demo01` and keeps it open after save/load.
- Re-killing a regenerated Veilwarden never re-locks `DungeonGate_Demo01`.
- Existing Korean UI, potion input (`1`), and camera-range enemy aggro still work.

## Combat Test

- Kill 20 enemies
- Take damage
- Die and restart
- Use all skills
- Fight elite enemy
- Fight boss

## Berserker Animation Acceptance — Owner Verified 2026-07-12

- [x] Walk: 8-direction mapping, loop cadence, sharpness, size and ground alignment
- [x] Idle: 8-direction facing retention and Walk <-> Idle continuity
- [x] Basic Attack: direction lock, attack-speed synchronization, hit timing and recovery
- [x] Death: direction retention, Death priority, final-pose hold and revive transition
- [x] QSkill / Ruin Leap: committed movement, landing hit and recovery
- [x] BuffSkill / Blood Roar: cast direction lock, buff timing and input recovery
- [x] RSkill / Execution Spin: final 2x playback, f14 single AOE, input lock/recovery and no Transform jump
- [x] Cross-state regression: Walk, Idle, Attack, Death and skill animations operate together without an animation blocker

## Loot Test

- Common item drops
- Magic item drops
- Rare item drops
- Relic item drops if included
- Equip/unequip works
- Stats update correctly
- Tooltip shows correct values

## UI Test

- Main menu
- Options
- Pause
- Inventory
- Equipment
- Skill bar
- HP bar
- Boss HP bar
- Demo end screen

## Build Test

- Clean Windows build
- Launch outside Unity
- No missing asset errors
- Correct resolution
- Audio works
- Exit works

## Unity Console Rule

Before any demo candidate:

- No red errors
- No repeated warnings
- No missing serialized references
- No null reference exceptions
- No broken prefab references

## Hotfix Rule During Next Fest

Only hotfix:

- Crashes
- Softlocks
- Save corruption
- Unplayable bugs
- Severe input issues
- Severe performance issue

Do not hotfix:

- New skills
- New enemies
- New loot systems
- Major balance redesign
- UI redesign
- Experimental features
