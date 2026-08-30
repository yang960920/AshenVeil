# CLAUDE.md

## Project

Unity 2D dark fantasy hack-and-slash ARPG for Steam Next Fest October 2026.

Official English title: **ASHENVEIL**

Official localized titles: Korean **잿빛 장막**, Japanese **灰の帳**, Simplified Chinese **灰烬帷幕**, Traditional Chinese **灰燼帷幕**. Preserve `AshenVeil` as the internal project, namespace, editor-menu, filename, and save-path identifier.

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

AshenVeil has a long-term six-class roadmap (see `Docs/02_GAME_CONCEPT_AND_SCOPE.md`).

Do not implement new playable classes beyond the approved demo scope without explicit user approval.

Approved demo class scope:

- Demo target (2 classes): Ashbound Berserker, Ember Arcanist
- Stretch goal (only if time allows): Veil Huntress
- Early Access roadmap (not demo content): Dawnwarden, Thornbinder, Ashen Shade

Korean class display names use standard genre terms by the owner's 2026-06-29 decision (광전사 / 원소술사 / 드루이드 / 발키리 / 성기사 / 어쌔신; see `Docs/12_DECISION_LOG.md`). English source names stay the evocative custom names above.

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

## Korean Reporting Rule

The project owner is a Korean speaker. All user-facing reports from Claude Code must be written in Korean.

1. All user-facing explanations, summaries, risk notes, checklists, final reports, and recommendations must be written in Korean.
2. Keep code, file paths, class names, method names, Unity component names, Git commands, commit messages, terminal output, and error logs in their original English.
3. When an important technical English term appears, write a Korean explanation followed by the English term in parentheses. Examples: 강체 물리 컴포넌트(Rigidbody2D), 충돌 판정(Collider2D), 널 참조 오류(NullReferenceException).
4. Before running Git commands, explain in Korean what will be done and why.
5. Every after-task final report must use this Korean section structure:
   - `## 작업 결과 요약`
   - `## 변경된 파일`
   - `## 실행한 명령어`
   - `## 커밋 정보`
   - `## 커밋하면 안 되는 파일 확인`
   - `## Unity 생성 폴더 제외 확인`
   - `## 위험 요소 또는 사용자 확인 필요 사항`
   - `## 다음 단계 제안`
6. If terminal output is in English, quote it only when necessary and explain its meaning in Korean.
7. In report tables, table headers must be written in Korean.
8. When a task affects Unity Editor setup, the Inspector / Prefab / Scene / Play Mode checklists must be written in Korean.

This rule applies to Claude Code from this point onward.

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
