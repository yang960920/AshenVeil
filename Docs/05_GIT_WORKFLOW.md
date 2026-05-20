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

## Rule 7 — Korean Safety Explanations

Before staging, committing, or pushing, explain in Korean what the Git operation will do and why.

- State in Korean which files will be staged and which must never be committed.
- Keep the actual Git commands, file paths, branch names, and commit messages in English.
- After the operation, report the result in Korean (see the Korean Reporting Rule in `CLAUDE.md`).

## Emergency Rule

Do not use these commands casually:

```bash
git reset --hard
git clean -fd
git clean -fdx
git push --force
```

Only use them if the user explicitly confirms and understands the risk.
