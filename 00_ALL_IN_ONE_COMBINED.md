

---

# FILE: README_START_HERE.md

# AshenVeil Unity + Claude Code Starter Pack

이 압축 파일은 **AshenVeil** 프로젝트의 초기 개발 규칙, Git 안전 규칙, Unity 폴더 구조, Claude Code 첫 프롬프트, Codex 리뷰 규칙, Steam Next Fest 기준 타임라인을 한 번에 정리한 스타터팩입니다.

## 사용 순서

1. Unity 프로젝트를 생성합니다.
2. 이 압축 파일의 내용을 Unity 프로젝트 루트에 복사합니다.
3. `.gitignore`, `CLAUDE.md`, `AGENTS.md`, `Docs/`가 프로젝트 루트에 있는지 확인합니다.
4. VSCode에서 프로젝트 루트를 엽니다.
5. Claude Code에게 `FIRST_CLAUDE_PROMPT.md` 내용을 그대로 전달합니다.
6. Claude Code가 작업한 뒤 `git status`를 확인합니다.
7. 이상이 없으면 첫 커밋을 진행합니다.

## 가장 중요한 규칙

Claude Code가 커밋/푸시를 도와주더라도 아래 폴더는 절대 Git에 올라가면 안 됩니다.

- `Library/`
- `Temp/`
- `Obj/`
- `Build/`
- `Builds/`
- `Logs/`
- `UserSettings/`
- `.vs/`

이 규칙은 `.gitignore`, `CLAUDE.md`, `AGENTS.md`, `Docs/05_GIT_WORKFLOW.md`에 모두 반영되어 있습니다.

## 프로젝트 고정 방향

- Project Title: **AshenVeil**
- Engine: **Unity**
- IDE: **VSCode**
- Main Coding Agent: **Claude Code Opus 4.7**
- Review / Debug / Optimization: **Codex + GPT**
- Target: **Steam Next Fest October 2026**
- Genre: **2D Dark Fantasy Hack-and-Slash ARPG**
- Art Direction: **Open-source assets + AI-generated assets**


---

# FILE: .gitignore

# =========================================================
# AshenVeil Unity .gitignore
# =========================================================

# Unity generated folders
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]ser[Ss]ettings/

# Unity generated files
*.csproj
*.sln
*.suo
*.tmp
*.user
*.userprefs
*.pidb
*.booproj
*.svd
*.pdb
*.mdb
sysinfo.txt

# Unity crash reports
/[Cc]rash[Rr]eports/

# Unity memory captures
/[Mm]emoryCaptures/

# Unity Asset Store Tools
/[Aa]ssets/AssetStoreTools*

# Visual Studio / VSCode / Rider local files
.vs/
.vscode/
.idea/
*.DotSettings.user

# OS files
.DS_Store
.DS_Store?
._*
.Spotlight-V100
.Trashes
Thumbs.db
ehthumbs.db
Desktop.ini

# Build outputs
*.apk
*.aab
*.unitypackage
*.app
*.exe

# Logs
*.log

# Secrets / local credentials
.env
.env.*
*.key
*.pem
*.pfx
*.p12
secrets.json
steam_credentials.json
openai_api_key.txt
anthropic_api_key.txt

# Optional: large local exports
ExportedBuilds/
LocalBuilds/


---

# FILE: CLAUDE.md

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


---

# FILE: AGENTS.md

# AGENTS.md

## Role

You are the code reviewer and debugging assistant for **AshenVeil**, a Unity 2D dark fantasy hack-and-slash ARPG targeting Steam Next Fest October 2026.

## Review Priorities

Focus on serious issues:

1. Runtime exceptions
2. NullReference risks
3. Missing serialized references
4. Incorrect Unity lifecycle usage
5. Rigidbody2D / Collider2D mistakes
6. Animator / prefab reference risks
7. Performance issues in Update
8. Enemy loop or VFX allocation issues
9. Inventory/stat calculation bugs
10. Save/load corruption risks
11. Steam demo release blockers

## Git Review Rules

When reviewing changes, check for accidental commits of generated or local files.

Flag as Critical if any of these are tracked or staged:

- `Library/`
- `Temp/`
- `Obj/`
- `Build/`
- `Builds/`
- `Logs/`
- `UserSettings/`
- `.vs/`
- `.idea/`
- Steam credentials
- API keys
- Personal access tokens
- Large untracked binary assets without Git LFS decision

Also flag vague commits or massive unrelated changes.

## Do Not

- Do not suggest large rewrites unless required.
- Do not focus on minor style preferences.
- Do not add external packages without approval.
- Do not change gameplay balance unless asked.
- Do not expand scope beyond the Next Fest demo.

## Required Output

Every review should include:

- Critical issues
- Likely Unity Editor setup issues
- Runtime risks
- Performance risks
- Git safety risks
- Minimal patch suggestions
- Play Mode test checklist
- Release risk rating: Low / Medium / High


---

# FILE: FIRST_CLAUDE_PROMPT.md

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


---

# FILE: Docs_INDEX.md

# AshenVeil Documentation Index

## Root Files

- `README_START_HERE.md`
- `.gitignore`
- `CLAUDE.md`
- `AGENTS.md`
- `FIRST_CLAUDE_PROMPT.md`

## Docs

- `Docs/00_MASTER_PLAN.md`
- `Docs/01_STEAM_NEXT_FEST_TIMELINE.md`
- `Docs/02_GAME_CONCEPT_AND_SCOPE.md`
- `Docs/03_UNITY_ARCHITECTURE.md`
- `Docs/04_AI_WORKFLOW_CLAUDE_CODEX_GPT.md`
- `Docs/05_GIT_WORKFLOW.md`
- `Docs/06_COMBAT_SYSTEM.md`
- `Docs/07_LOOT_INVENTORY_EQUIPMENT.md`
- `Docs/08_SKILLS_ENEMIES_BOSSES.md`
- `Docs/09_ART_ASSET_PIPELINE.md`
- `Docs/10_LOCALIZATION_STEAM_MARKETING.md`
- `Docs/11_QA_DEBUG_RELEASE_CHECKLIST.md`
- `Docs/12_DECISION_LOG.md`
- `Docs/13_BUG_LOG.md`
- `Docs/14_CHANGELOG.md`
- `Docs/15_PROMPT_LOG.md`
- `Docs/16_ASSET_LICENSES.md`
- `Docs/17_AI_GENERATED_ASSETS.md`


---

# FILE: Docs/00_MASTER_PLAN.md

# AshenVeil Master Plan

## Project Identity

- Title: **AshenVeil**
- Genre: 2D Dark Fantasy Hack-and-Slash ARPG
- Engine: Unity
- IDE: VSCode
- Main implementation: Claude Code Opus 4.7
- Debugging / review / optimization: Codex + GPT
- Target platform: Steam
- Target event: Steam Next Fest October 2026

## Core Goal

Create a stable Steam demo that proves the main loop:

> Move → Fight → Kill → Loot → Equip → Grow → Fight Stronger Enemies → Defeat Boss → Wishlist

## MVP Demo Scope

The demo should contain:

- One playable character
- One complete combat style
- Four active skills
- One tutorial/combat field
- One dungeon map
- One boss encounter
- Randomized loot
- Inventory and equipment
- Basic stat growth
- Demo-ending Wishlist CTA
- Steam-ready demo build

## Do Not Include in Demo

- Multiplayer
- Online accounts
- Multiple playable classes
- Complex crafting
- Full story campaign
- Runtime generative AI
- Large procedural world generation
- Overly complex localization

## Development Philosophy

1. Use Unity editor workflow.
2. Keep prefab, scene, inspector, animator, and ScriptableObject workflows.
3. Make Claude Code produce both code and Unity Editor setup checklists.
4. Use Codex after each meaningful feature to catch bugs and architectural issues.
5. Use GPT to keep scope, prompts, balance, timeline, and Steam release material aligned.
6. Freeze features early enough to polish the demo.

## Success Standard

The project succeeds if the Steam Next Fest demo is:

- Stable
- Easy to understand in the first 5 minutes
- Visually coherent
- Fun enough to earn wishlists
- Honest about its scope


---

# FILE: Docs/01_STEAM_NEXT_FEST_TIMELINE.md

# Steam Next Fest October 2026 Timeline

## Target Event

Steam Next Fest October 2026:

- Steam event: October 19–26, 2026
- Korea time equivalent starts early October 20, 2026

Use internal deadlines earlier than the public event date.

## Key Gates

| Date | Internal Meaning |
|---|---|
| May 21–31 | Project setup, docs, Unity skeleton, AI workflow |
| June 1–14 | Combat prototype validation |
| June 15–July 12 | Core loop alpha |
| July 13–August 9 | Content alpha |
| August 10–30 | Vertical slice, store page assets, trailer draft |
| August 31 | Next Fest registration deadline target |
| September 1–20 | Demo beta, QA, press-preview-ready build |
| September 21 | Demo/store review target for Press Preview |
| October 5 | All required items review deadline target |
| October 8 | Press Preview starts |
| October 19–26 | Steam Next Fest |
| October 27 onward | Feedback analysis and post-fest roadmap |

## Phase 0 — Project Setup

**May 21 – May 31**

Goals:

- Create Unity project
- Create private GitHub repository
- Add `.gitignore`
- Add `CLAUDE.md`
- Add `AGENTS.md`
- Add `Docs/`
- Set VSCode + Claude Code + Codex workflow
- Create empty Unity folder structure

Exit criteria:

- Unity project opens
- Repository is private
- `git status` is clean after initial commit
- Generated Unity folders are ignored

## Phase 1 — Combat Prototype

**June 1 – June 14**

Goals:

- Player movement
- Mouse aim
- Basic melee attack
- Enemy chase AI
- Health/damage/death
- Floating damage text
- Test combat scene

Exit criteria:

- Player can move and attack
- Enemy can chase and die
- Game runs for 5 minutes without console errors

## Phase 2 — Core Loop Alpha

**June 15 – July 12**

Goals:

- Loot drops
- Inventory
- Equipment
- Stat calculation
- Item rarity
- Skill slots
- Basic HUD

Exit criteria:

- Monster drops equipment
- Player can equip item
- Stats visibly change
- Player can complete a 10-minute loop

## Phase 3 — Content Alpha

**July 13 – August 9**

Goals:

- Two combat maps
- Six normal enemies
- Two elite enemies
- One boss
- Four player skills
- First pass sound and VFX
- Demo intro and ending

Exit criteria:

- Player can complete the demo from start to boss
- Demo duration: 15–25 minutes
- No blocker bugs

## Phase 4 — Vertical Slice / Store Page Prep

**August 10 – August 30**

Goals:

- Steam store page draft
- Capsule direction
- Trailer draft
- Screenshots
- Next Fest registration readiness
- Localization key list
- License records

Exit criteria:

- Game can be registered for Next Fest
- Marketing materials look coherent
- Demo looks stable enough for public attention

## Phase 5 — Demo Beta

**September 1 – September 20**

Goals:

- QA pass
- Balance pass
- Localization first pass
- Performance pass
- Steam demo app setup
- Demo build review preparation

Exit criteria:

- 30-minute playtest without crash
- Demo has clear beginning and end
- Known issues are documented

## Phase 6 — Final Polish

**September 21 – October 4**

Goals:

- Fix review issues
- Improve first 5 minutes
- Stabilize boss fight
- Tune loot drops
- Fix UI text and options

Exit criteria:

- No P0/P1 bugs
- Demo is shippable even if not perfect

## Phase 7 — Next Fest

**October 19 – October 26**

Daily routine:

1. Check Steam discussions
2. Check crash/bug reports
3. Check feedback trends
4. Decide if hotfix is necessary
5. Post update if helpful
6. Track wishlist movement


---

# FILE: Docs/02_GAME_CONCEPT_AND_SCOPE.md

# Game Concept and Scope

## Title

**AshenVeil**

## One-Line Pitch

A fast 2D dark fantasy hack-and-slash ARPG where players cut through cursed hordes, collect randomized gear, and descend into ruined lands hidden behind the Ashen Veil.

## Korean Meaning

AshenVeil can be interpreted as:

> 잿빛 장막

This title is short, dark, and localization-friendly.

## Player Fantasy

The player should feel like:

- A lone cursed warrior
- Surrounded but not helpless
- Constantly finding stronger gear
- Becoming visibly more powerful
- Pulled deeper into a ruined dark fantasy world

## Core Pillars

### 1. Immediate Combat

The first enemy encounter must be understandable within 10 seconds.

### 2. Loot Excitement

The player should see item drops frequently and understand rarity quickly.

### 3. Build Growth

Equipment and skills should change how the player fights.

### 4. Dark Fantasy Mood

Use bleak environments, cursed enemies, ash/fire/ruin imagery, and heavy sound design.

### 5. Short Demo Loop

The demo should reach its strongest moment within 15–25 minutes.

## Demo Structure

1. Title screen
2. Short intro text or visual
3. Player starts in ruined camp or shrine
4. Tutorial fight
5. First loot drop
6. Skill unlock or equipment upgrade
7. Dungeon/ruins entry
8. Elite fight
9. Boss fight
10. Demo ending screen
11. Wishlist CTA

## Demo Content

| Category | Scope |
|---|---|
| Player characters | 1 |
| Active skills | 4 |
| Maps | 2 combat maps + 1 small hub or intro space |
| Normal enemies | 6 |
| Elite enemies | 2 |
| Bosses | 1 main boss, optional mini-boss |
| Item rarities | Common, Magic, Rare, Relic |
| Equipment slots | Weapon, Armor, Gloves, Boots, Amulet, Ring |
| Demo duration | 15–25 minutes |

## Avoid

- Direct Diablo UI imitation
- Direct Diablo class names
- Direct Diablo item naming style
- Overly generic AI art mixture
- Too many unrelated asset styles


---

# FILE: Docs/03_UNITY_ARCHITECTURE.md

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
    UI/
    Save/
    Steam/
    Utilities/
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


---

# FILE: Docs/04_AI_WORKFLOW_CLAUDE_CODEX_GPT.md

# AI Workflow: Claude Code + Codex + GPT

## Tool Roles

| Tool | Role |
|---|---|
| GPT | Planning, design, feature specs, prompts, balance, Steam strategy |
| Claude Code Opus 4.7 | Main coding agent in VSCode |
| Codex | Code review, debugging, optimization, regression analysis |
| Unity Editor | Scene, prefab, inspector, animator, tilemap setup |
| GitHub | Version control and review history |

## Core Loop

For every feature:

1. GPT creates feature specification.
2. Claude Code reads docs and implements code.
3. Claude Code outputs Unity Editor setup checklist.
4. User applies Unity Editor setup.
5. User runs Play Mode.
6. User gives console logs and symptoms to Claude Code/GPT.
7. Codex reviews changed files.
8. Claude Code fixes issues.
9. Commit to Git.
10. Update CHANGELOG and BUG_LOG.

## Work Unit Size

Each Claude Code task should be small.

Good task:

> Add Health component, DamageDealer component, and a simple enemy death event.

Bad task:

> Make the whole Diablo-like combat system.

## Required Logs

Maintain:

- `Docs/13_BUG_LOG.md`
- `Docs/14_CHANGELOG.md`
- `Docs/15_PROMPT_LOG.md`
- `Docs/12_DECISION_LOG.md`

## Refactor Rhythm

Refactor every 1–2 weeks.

Refactor goals:

- Remove duplicate managers
- Check system boundaries
- Check scene dependencies
- Check ScriptableObject references
- Reduce Update allocations
- Improve naming consistency
- Remove dead code


---

# FILE: Docs/05_GIT_WORKFLOW.md

# Git Workflow for AshenVeil

## Rule 1 — Do Not Commit Unity Generated Folders

Never commit:

- `Library/`
- `Temp/`
- `Obj/`
- `Build/`
- `Builds/`
- `Logs/`
- `UserSettings/`
- `.vs/`

These are generated locally by Unity or IDE tools.

## Rule 2 — Always Check Status Before Commit

Run:

```bash
git status
```

Make sure only intended files are changed.

## Rule 3 — Normal Commit Flow

```bash
git status
git add .gitignore CLAUDE.md AGENTS.md README_START_HERE.md Docs Assets/_Project
git status
git commit -m "chore: initialize AshenVeil project rules"
git push origin main
```

Use `main` only if working directly on main.

For feature branches:

```bash
git checkout -b feature/player-movement
git add Assets/_Project/Scripts Assets/_Project/Prefabs Assets/_Project/Scenes Docs
git commit -m "feat: add player movement prototype"
git push origin feature/player-movement
```

## Rule 4 — Avoid Blind `git add .`

Avoid:

```bash
git add .
```

Prefer explicit paths:

```bash
git add Assets/_Project/Scripts
git add Assets/_Project/Scenes
git add Assets/_Project/Prefabs
git add Docs
```

## Rule 5 — Safe Push Checklist

Before push, confirm:

- No `Library/`
- No `Temp/`
- No `Obj/`
- No `Build/` or `Builds/`
- No `Logs/`
- No `UserSettings/`
- No `.vs/`
- No API keys
- No Steam credentials
- No unnecessary large files

## Rule 6 — Commit Message Format

Use:

```text
feat: add new feature
fix: fix bug
docs: update documentation
refactor: improve code structure
chore: project setup or maintenance
art: add or update assets
balance: adjust gameplay values
```

Examples:

```text
feat: add player movement
fix: prevent enemy null target error
docs: add Git workflow guide
art: add placeholder enemy sprites
balance: tune basic attack damage
```

## Emergency Rule

Do not use these commands casually:

```bash
git reset --hard
git clean -fd
git clean -fdx
git push --force
```

Only use them if the user explicitly confirms and understands the risk.


---

# FILE: Docs/06_COMBAT_SYSTEM.md

# Combat System

## Goal

Combat must feel immediate, readable, and rewarding.

The player should understand:

- Where they are attacking
- When they hit an enemy
- When they are in danger
- Why they died
- Why an item or stat upgrade made them stronger

## Core Combat Components

| Component | Purpose |
|---|---|
| Health | HP, death, damage event |
| DamageDealer | Damage amount and source |
| Hitbox | Attack area |
| Hurtbox | Receiver area |
| PlayerController | Movement |
| PlayerAim | Mouse-facing direction |
| PlayerAttack | Basic attack |
| EnemyAI | Movement and targeting |
| EnemyAttack | Enemy damage behavior |
| DamageText | Floating numbers |
| Knockback | Hit reaction |
| StatusEffect | Burn, chill, poison, bleed |

## MVP Combat

### Player

- WASD movement
- Mouse aim
- Left-click basic attack
- Space or right-click dodge optional
- Four skill slots later

### Basic Attack

- Short range
- Cone or box hitbox
- 0.4–0.6 sec cooldown
- Clear attack animation
- Small hit stop or screen shake
- Damage text on hit

### Enemy Types for Demo

1. Slow melee corpse
2. Fast hound
3. Shielded soldier
4. Ranged caster
5. Exploding crawler
6. Elite variant

## Combat Feel Checklist

Must have:

- Hit sound
- Enemy flash on hit
- Damage number
- Knockback or stagger
- Death animation or dissolve
- Loot drop sound
- Player hurt feedback
- Boss attack telegraph

## Damage Formula

Initial simple formula:

```text
FinalDamage = Max(1, AttackPower * SkillMultiplier - Defense)
```

## Boss Combat

Demo boss should have 3 clear attacks:

1. Frontal slash
2. Ground circle AoE
3. Summon minions or projectile wave

Boss must show:

- Large HP bar
- Attack telegraphs
- Phase change at 50% HP
- Loot explosion after death
- Demo-ending CTA


---

# FILE: Docs/07_LOOT_INVENTORY_EQUIPMENT.md

# Loot, Inventory, and Equipment

## Goal

The demo must quickly prove ARPG loot satisfaction.

The player should see:

- Items drop from enemies
- Item rarity colors
- Item comparison
- Equip action
- Stat change
- Stronger combat after equipping

## Item Rarity

| Rarity | Color Concept | Options |
|---|---|---|
| Common | White/gray | Base stats only |
| Magic | Blue | 1 affix |
| Rare | Yellow | 2–3 affixes |
| Relic | Orange | Unique effect |

## Equipment Slots

MVP slots:

- Weapon
- Armor
- Gloves
- Boots
- Amulet
- Ring

## Core Item Data

Each item should have:

- ID
- Display name key
- Description key
- Icon
- Rarity
- Item type
- Base stats
- Affixes
- Required level
- Sell value

## Stats

Initial stat list:

| Stat | Purpose |
|---|---|
| Attack Power | Damage |
| Defense | Reduces damage |
| Max HP | Survival |
| Attack Speed | Faster attacks |
| Move Speed | Faster movement |
| Critical Chance | Burst |
| Critical Damage | Burst scaling |
| Life Steal | Sustain |
| Skill Cooldown Reduction | Build variety |

## Loot Drop Rules

Early demo should be generous.

Recommended first tuning:

- Common: 55%
- Magic: 30%
- Rare: 12%
- Relic: 3%

For boss:

- Guaranteed Rare
- Small chance Relic
- Several currency or material drops

## Inventory MVP

Required:

- Grid inventory
- Item hover tooltip
- Left-click pickup
- Right-click equip
- Compare equipped item

Not required for demo:

- Sorting
- Stash
- Vendor economy
- Crafting
- Complex item filters


---

# FILE: Docs/08_SKILLS_ENEMIES_BOSSES.md

# Skills, Enemies, and Bosses

## Player Skill Design

The demo should use one character with four active skills.

| Skill | Role | Description |
|---|---|---|
| Ash Slash | Basic cone burst | Short-range slash in mouse direction |
| Ember Bolt | Ranged projectile | Pierces or explodes on impact |
| Grave Chain | Crowd control | Pulls or slows nearby enemies |
| Veil Burst | Ultimate AoE | Large circular burst around player |

## Skill Principles

- Each skill must have a clear combat role.
- Each skill must be visually readable.
- Cooldowns must be short enough for demo fun.
- The player should not need a complex build guide.
- Skills should scale with equipment.

## Enemy Roster

### Normal Enemies

| Enemy | Role |
|---|---|
| Hollow Thrall | Basic melee enemy |
| Rot Hound | Fast melee enemy |
| Bone Archer | Ranged enemy |
| Ash Caster | Slow projectile caster |
| Grave Brute | High HP enemy |
| Ember Crawler | Exploding enemy |

### Elite Enemies

| Elite | Modifier |
|---|---|
| Cursed Captain | More HP, aura buff |
| Burning Warden | Fire trail or AoE |

## Demo Boss

### Name

**The Veilwarden**

Korean meaning: 장막의 감시자 / 장막 수호자

### Pattern Set

1. Cleaving Arc  
   Wide frontal slash with visible telegraph.

2. Ashfall Circle  
   Ground AoE circles appear, then explode.

3. Call the Hollow  
   Summons 3–5 small enemies.

4. Phase 2 at 50% HP  
   Faster attacks and more AoE.

## Boss Fight Requirements

- Boss intro text or short camera focus
- Screen-top boss HP bar
- Attack telegraphs
- Arena boundary
- Loot drop after death
- Demo ending screen
- Wishlist CTA


---

# FILE: Docs/09_ART_ASSET_PIPELINE.md

# Art and Asset Pipeline

## Direction

Art will use:

- Open-source assets
- Asset packs with allowed commercial licenses
- AI-generated images
- AI-assisted editing
- Manual consistency editing

No external art outsourcing is assumed.

## Main Risk

The biggest art risk is not low resolution.  
The biggest risk is **inconsistent style**.

## Art Style Target

Recommended:

> Dark fantasy 2D with readable silhouettes, muted backgrounds, high-contrast attacks, and ember/ash visual effects.

## Asset Categories

| Category | Source |
|---|---|
| Player sprite | Open-source base or generated/edit-assisted |
| Enemy sprites | Open-source + AI-assisted edits |
| Boss sprite | AI-generated concept + sprite adaptation |
| Tilesets | Open-source tile packs |
| UI frames | Open-source UI pack or AI-assisted |
| Item icons | AI-generated + edited |
| Skill icons | AI-generated + edited |
| VFX | Open-source particles/sprites + recolor |
| Music/SFX | Open-source audio or AI-generated with license records |

## Required License Records

Create and maintain:

- `Docs/16_ASSET_LICENSES.md`
- `Docs/17_AI_GENERATED_ASSETS.md`
- `Docs/ATTRIBUTION.md`

Every asset should record:

- File name
- Source URL or local origin
- License
- Author if applicable
- Modified or unmodified
- Used in which scene/system
- AI-generated: yes/no
- Tool used
- Prompt summary if AI-generated
- Date added

## AI Asset Rule

For Steam readiness, separate:

- Pre-generated AI content
- Live-generated AI content

For this project:

> Runtime live AI content should not be included in the Next Fest demo.

All AI content should be generated before release and reviewed manually.


---

# FILE: Docs/10_LOCALIZATION_STEAM_MARKETING.md

# Localization and Steam Marketing

## Localization Strategy

The title is English-first, but meaning should survive translation.

Title:

- English: AshenVeil
- Korean meaning: 잿빛 장막

Good localization traits:

- Short
- Concrete imagery
- No puns
- No idioms
- No deep culture-specific meaning
- Easy to pronounce
- Visually strong in capsule art

## Initial Languages

For demo, prioritize:

1. English
2. Korean
3. Japanese
4. Simplified Chinese
5. Traditional Chinese

Optional after demo:

- Spanish
- German
- French
- Portuguese-Brazil
- Russian

## Localization Scope for Demo

Localize only essential text:

- Menu
- Options
- Controls
- Skill names
- Item stat labels
- Tutorial text
- Boss name
- Demo ending CTA
- Steam store short description

## String Key Rule

Use localization keys from the start.

Example:

```text
ui.start_demo
ui.options
skill.ash_slash.name
skill.ash_slash.desc
item.stat.attack_power
boss.veilwarden.name
demo.end.wishlist
```

## Steam Page Positioning

Short description draft:

> Cut through cursed hordes, collect randomized gear, and challenge the guardian beyond the AshenVeil in a fast-paced 2D dark fantasy hack-and-slash ARPG.

## Steam Tags

Potential tags:

- Action RPG
- Hack and Slash
- Dungeon Crawler
- Loot
- 2D
- Dark Fantasy
- Singleplayer
- Isometric or Top-Down
- Action
- RPG
- Fantasy
- Atmospheric

Final tags should match the actual demo.


---

# FILE: Docs/11_QA_DEBUG_RELEASE_CHECKLIST.md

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


---

# FILE: Docs/12_DECISION_LOG.md

# Decision Log

Use this file to record major project decisions.

## Format

```text
Date:
Decision:
Reason:
Alternatives considered:
Impact:
Owner:
```

## Decisions

### 2026-05-21 — Project title fixed as AshenVeil

Decision: Use AshenVeil as the project title.

Reason: English-first, dark fantasy tone, localization-friendly, suitable for Steam.

Impact: All project docs, prompts, and Steam planning should use AshenVeil.


---

# FILE: Docs/13_BUG_LOG.md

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

No bugs logged yet.


---

# FILE: Docs/14_CHANGELOG.md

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


---

# FILE: Docs/15_PROMPT_LOG.md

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

No prompts logged yet.


---

# FILE: Docs/16_ASSET_LICENSES.md

# Asset Licenses

Record every open-source, free, paid, or third-party asset used in AshenVeil.

## Format

```text
Asset Name:
File Path:
Source:
Author:
License:
Commercial Use Allowed: Yes/No/Unknown
Modification Allowed: Yes/No/Unknown
Attribution Required: Yes/No
Used In:
Date Added:
Notes:
```

## Assets

No assets logged yet.


---

# FILE: Docs/17_AI_GENERATED_ASSETS.md

# AI-Generated Assets

Record every AI-generated or AI-assisted asset used in AshenVeil.

## Format

```text
Asset Name:
File Path:
AI Tool:
Prompt Summary:
Generated Date:
Edited By:
Used In:
Risk Notes:
Approved for Demo: Yes/No
```

## Assets

No AI-generated assets logged yet.
