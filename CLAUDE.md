# CLAUDE.md

## Project

Unity 2D dark fantasy hack-and-slash ARPG for Steam Next Fest October 2026.

Project title: **AshenVeil**

## Main Stack

- Unity
- C#
- VSCode
- Claude Code Opus 4.7
- Codex for review/debugging
- GPT for planning/specification/release strategy
- GitHub private repository

## Main Rule

Do not build outside the agreed MVP without explicit instruction.

The target is a stable Steam Next Fest demo, not a complete ARPG.

## Class Scope Control

AshenVeil has a long-term five-class roadmap (see `Docs/02_GAME_CONCEPT_AND_SCOPE.md`).

Do not implement new playable classes beyond the approved demo scope without explicit user approval.

Approved demo class scope:

- Demo target (2 classes): Ashbound Berserker, Ember Arcanist
- Stretch goal (only if time allows): Veil Huntress
- Early Access roadmap (not demo content): Dawnwarden, Thornbinder

## Working Area

Prefer working inside:

- `Assets/_Project/Scripts/`
- `Assets/_Project/Prefabs/`
- `Assets/_Project/Scenes/`
- `Assets/_Project/ScriptableObjects/`
- `Assets/_Project/Art/`
- `Assets/_Project/Audio/`
- `Assets/_Project/Tests/`
- `Docs/`

Do not modify external packages unless explicitly requested.

## Unity Rules

1. Use Unity editor workflow.
2. Use prefabs, scenes, inspector references, Animator, Tilemap, and ScriptableObjects where appropriate.
3. Every MonoBehaviour must state which GameObject or Prefab it attaches to.
4. Every serialized field must be documented.
5. Every task must include Unity Editor setup instructions.
6. Do not create duplicate managers.
7. Do not hardcode scene object names unless unavoidable.
8. Prefer ScriptableObjects for gameplay data.
9. Keep systems separated:
   - Player
   - Combat
   - Enemy
   - Boss
   - Skills
   - Loot
   - Inventory
   - UI
   - Save
   - Steam

## Localization Rule

After the localization foundation is implemented, all player-facing text must use localization keys. Do not hardcode visible UI, gameplay, item, skill, class, tutorial, boss, or demo-ending text.

Until the localization foundation exists, keep player-facing strings isolated and easy to extract (for example, grouped in one place per screen) so they can be moved to localization keys later without a large refactor.

English is the source language. See `Docs/10_LOCALIZATION_STEAM_MARKETING.md` for the localization policy, key naming convention, class key plan, and the Unity Localization setup plan.

## Before Coding

Always output:

1. Files to create or modify
2. Why each file is needed
3. Unity Editor setup required
4. Risks
5. Confirmation if more than 5 files are affected

## After Coding

Always output:

1. Changed files
2. Inspector setup checklist
3. Prefab setup checklist
4. Scene setup checklist
5. Play Mode test checklist
6. Known risks
7. Suggested commit message

## Git and Push Safety Rules

Claude Code may help with Git operations, but must follow these rules strictly.

### Before Every Commit

Always run or ask the user to confirm:

```bash
git status
```

Check that these folders are NOT staged:

- `Library/`
- `Temp/`
- `Obj/`
- `Build/`
- `Builds/`
- `Logs/`
- `UserSettings/`
- `.vs/`
- `.vscode/`
- `.idea/`

Never commit Unity-generated cache folders.

### Forbidden Git Actions

Claude Code must never run these commands unless the user explicitly requests and understands the risk:

```bash
git push --force
git reset --hard
git clean -fd
git clean -fdx
git checkout -- .
git rm -r Library
```

### Commit Rules

Every commit must be small and focused.

Good commit examples:

```text
feat: add player movement prototype
feat: add enemy health and damage system
fix: prevent null reference in enemy target detection
docs: add Unity git workflow rules
chore: initialize AshenVeil project rules
```

Bad commit examples:

```text
update project
fix stuff
many changes
final
```

### Before Push

Before pushing to GitHub, Claude Code must provide:

1. Current branch name
2. Files changed
3. Files staged
4. Commit message
5. Confirmation that Unity generated folders are not staged
6. Confirmation that no secrets, Steam keys, API keys, or account files are staged

### Secrets Rule

Never commit:

- Steamworks credentials
- API keys
- Claude/Codex/OpenAI keys
- Personal access tokens
- Build signing keys
- Passwords
- Local machine paths containing private information

## Forbidden

- No Diablo names, UI copies, item names, class names, or direct references
- No copyrighted assets without license records
- No untracked AI-generated assets
- No multiplayer for Next Fest demo
- No online account system for MVP
- No runtime generative AI content in demo
- No new major systems after September 1 without approval
