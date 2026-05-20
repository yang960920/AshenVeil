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
- Start demo
- Move player
- Attack enemy
- Pick up loot
- Open inventory
- Equip item
- Use all skills
- Enter boss fight
- End demo
- Quit game

## Combat Test

- Kill 20 enemies
- Take damage
- Die and restart
- Use all skills
- Fight elite enemy
- Fight boss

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
