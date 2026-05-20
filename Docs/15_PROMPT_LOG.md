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

### 2026-05-21 — Class roadmap documentation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Add class roadmap documentation after the first commit
Prompt summary: Document the long-term 5-class roadmap (Ashbound Berserker, Dawnwarden, Veil Huntress, Ember Arcanist, Thornbinder) and the controlled Steam Next Fest demo class scope across Docs/02, Docs/03, Docs/08, Docs/10, CLAUDE.md, and AGENTS.md. Repository housekeeping: rename branch master to main and ignore .claude/.
Result: Documentation updated; branch renamed to main; .claude/ added to .gitignore; committed as "docs: add class roadmap and demo scope".
Follow-up needed: Reconcile Docs/00_MASTER_PLAN.md, which still states "one playable character" and lists "Multiple playable classes" under "Do Not Include in Demo".
```

### 2026-05-21 — Master plan reconciliation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Reconcile Docs/00_MASTER_PLAN.md with the approved class roadmap
Prompt summary: Update MVP Demo Scope to state 2 demo classes plus 1 stretch class (5 total are long-term roadmap, not a demo promise) and revise "Do Not Include in Demo" so it no longer contradicts the approved 2-class demo target.
Result: Docs/00 reconciled; changelog and prompt log updated; committed as "docs: reconcile master plan class scope".
Follow-up needed: None for class scope. Master plan is now consistent with Docs/02, Docs/03, and Docs/08.
```

### 2026-05-21 — Localization foundation

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Define the localization foundation before gameplay implementation
Prompt summary: Document the AshenVeil localization policy (English source; Korean, Japanese, Simplified Chinese, Traditional Chinese as priority verified demo languages; broad language support as a long-term scalable goal, not a demo promise), a localization key naming convention, the 5-class localization key plan, an implementation plan, and future Unity Localization package setup notes. Strengthen the localization rules in CLAUDE.md and AGENTS.md. No packages installed and no Unity Localization tables created.
Result: Docs/10 expanded; CLAUDE.md and AGENTS.md localization rules strengthened; changelog and prompt log updated; committed as "docs: define localization foundation".
Follow-up needed: Installing the Unity Localization package and creating locales/string tables requires explicit user approval in a later task.
```

### 2026-05-21 — Korean reporting rule

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Enforce Korean-language AI reporting before gameplay implementation
Prompt summary: Add a Korean reporting policy so Claude Code and Codex deliver all user-facing reports in Korean while keeping code, file paths, commands, terminal output, error logs, and commit messages in English. Updated CLAUDE.md, AGENTS.md, Docs/04, and Docs/05.
Result: Korean reporting rules added; changelog and prompt log updated; committed as "docs: require Korean AI reports".
Follow-up needed: From this task onward, all final reports are written in Korean.
```

### 2026-05-21 — First combat prototype

```text
Date: 2026-05-21
Tool: Claude Code Opus 4.7
Purpose: Implement the first combat prototype (Move -> Fight -> Kill)
Prompt summary: Build a data-driven combat prototype for the Ashbound Berserker - top-down movement, melee attack, and one chaser enemy with health, damage, and death. Claude authored the C# scripts; the user built the data assets, prefabs, and the 04_Test_Combat scene in the Unity editor following Korean checklists. Implemented in three stages.
Result: Combat core, player, and chaser enemy implemented and verified in Play Mode. Enemy contact damage was fixed to use Collision2D detection. Committed across 8 commits (2cce91c..969a7c4).
Follow-up needed: Codex review of the combat scripts; add SkillLoadout and ClassSelectManager when a second class is introduced.
```
