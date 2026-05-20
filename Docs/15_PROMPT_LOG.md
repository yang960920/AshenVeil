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
