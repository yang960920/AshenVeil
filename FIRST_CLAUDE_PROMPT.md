# First Claude Code Prompt for AshenVeil

아래 내용을 Claude Code에 그대로 붙여넣으세요.

---

You are the main implementation agent for **AshenVeil**, a Unity 2D dark fantasy hack-and-slash ARPG targeting Steam Next Fest October 2026.

The project uses:

- Unity
- VSCode
- Claude Code Opus 4.7
- Codex for review/debugging
- GPT for planning/specification/release strategy
- GitHub private repository

## First Task: Project Safety and Structure Setup

Before writing gameplay code, set up the project safety documents and verify the repository structure.

Read these files first if they exist:

- `CLAUDE.md`
- `AGENTS.md`
- `README_START_HERE.md`
- `Docs/00_MASTER_PLAN.md`
- `Docs/03_UNITY_ARCHITECTURE.md`
- `Docs/05_GIT_WORKFLOW.md`

## Requirements

1. Check whether `.gitignore` exists.
2. If `.gitignore` exists, verify it ignores Unity generated/local folders.
3. If `.gitignore` does not exist, create it.
4. Make sure these folders are ignored:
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
5. Verify `CLAUDE.md` contains Git and Push Safety Rules.
6. Verify `AGENTS.md` contains Git Review Rules.
7. Verify `Docs/05_GIT_WORKFLOW.md` exists.
8. Verify the Unity project structure under `Assets/_Project/` exists or create safe placeholder folders only.
9. Do not create gameplay code yet.
10. Do not run `git push`.
11. Do not run `git reset --hard`.
12. Do not run `git clean`.
13. Do not delete any existing project files.

## Unity Project Structure to Verify or Create

Create these folders only if they do not already exist:

```text
Assets/_Project/Art/Characters
Assets/_Project/Art/Enemies
Assets/_Project/Art/Bosses
Assets/_Project/Art/Tilesets
Assets/_Project/Art/UI
Assets/_Project/Art/Icons
Assets/_Project/Art/Effects
Assets/_Project/Audio/BGM
Assets/_Project/Audio/SFX
Assets/_Project/Prefabs/Player
Assets/_Project/Prefabs/Enemies
Assets/_Project/Prefabs/Bosses
Assets/_Project/Prefabs/Items
Assets/_Project/Prefabs/Projectiles
Assets/_Project/Prefabs/UI
Assets/_Project/Prefabs/Managers
Assets/_Project/Scenes
Assets/_Project/Scripts/Core
Assets/_Project/Scripts/Managers
Assets/_Project/Scripts/Player
Assets/_Project/Scripts/Enemy
Assets/_Project/Scripts/Boss
Assets/_Project/Scripts/Combat
Assets/_Project/Scripts/Skills
Assets/_Project/Scripts/Items
Assets/_Project/Scripts/Loot
Assets/_Project/Scripts/Inventory
Assets/_Project/Scripts/UI
Assets/_Project/Scripts/Save
Assets/_Project/Scripts/Steam
Assets/_Project/Scripts/Utilities
Assets/_Project/ScriptableObjects/Characters
Assets/_Project/ScriptableObjects/Enemies
Assets/_Project/ScriptableObjects/Skills
Assets/_Project/ScriptableObjects/Items
Assets/_Project/ScriptableObjects/LootTables
Assets/_Project/ScriptableObjects/Balance
Assets/_Project/Tests/EditMode
Assets/_Project/Tests/PlayMode
Docs
```

## Before Making Changes

Output:

1. Files/folders you will create or modify
2. Why each is needed
3. Confirmation that you will not modify generated Unity folders
4. Confirmation that you will not push to GitHub
5. Any risks

## After Making Changes

Output:

1. Changed files
2. Created folders
3. `.gitignore` verification result
4. `CLAUDE.md` verification result
5. `AGENTS.md` verification result
6. `Docs/05_GIT_WORKFLOW.md` verification result
7. Recommended first commit message
8. Exact command I should run to inspect Git status

## Final Required Command

After setup, run or ask me to run:

```bash
git status
```

Do not proceed to gameplay implementation until I confirm the project safety setup is complete.
