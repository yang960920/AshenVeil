# 00_ALL_IN_ONE_COMBINED.md — DEPRECATED

> **Status: DEPRECATED (2026-05-28).**
> This file was the one-shot starter pack snapshot used to bootstrap the AshenVeil
> repository in May 2026. It is **no longer maintained** and **must not be used
> as a source of truth**. Its embedded copies of `CLAUDE.md`, `AGENTS.md`, and the
> `Docs/` set are now out of date relative to the live files in this repository.
>
> Known drift in the old snapshot (kept here so reviewers can recognise it):
>
> - MVP scope is described as **"One playable character"** with **"Multiple playable
>   classes"** listed under *Do Not Include in Demo*. The current approved scope is
>   **2 demo classes (Ashbound Berserker, Ember Arcanist) + 1 stretch class
>   (Veil Huntress)**, with Dawnwarden and Thornbinder as Early Access roadmap.
>   See `Docs/00_MASTER_PLAN.md` and `Docs/02_GAME_CONCEPT_AND_SCOPE.md`.
> - `CLAUDE.md` snapshot is missing the **Class Scope Control**, **Localization
>   Rule**, and **Korean Reporting Rule** sections added later.
> - `Docs/13_BUG_LOG.md`, `Docs/14_CHANGELOG.md`, `Docs/15_PROMPT_LOG.md`, and
>   `Docs/16_ASSET_LICENSES.md` snapshots are frozen at the empty/initial state
>   and do not reflect actual logged bugs, changes, prompts, or assets.

## Authoritative sources (use these instead)

| Topic | Authoritative file |
|---|---|
| Project rules, Git safety, Class Scope Control, Localization Rule, Korean Reporting Rule | `CLAUDE.md` |
| Code review and Codex rules | `AGENTS.md` |
| MVP scope and class roadmap | `Docs/00_MASTER_PLAN.md`, `Docs/02_GAME_CONCEPT_AND_SCOPE.md` |
| Steam Next Fest timeline | `Docs/01_STEAM_NEXT_FEST_TIMELINE.md` |
| Unity architecture and scene plan | `Docs/03_UNITY_ARCHITECTURE.md` |
| AI workflow (Claude / Codex / GPT) | `Docs/04_AI_WORKFLOW_CLAUDE_CODEX_GPT.md` |
| Git workflow | `Docs/05_GIT_WORKFLOW.md` |
| Combat, loot, skills, art, localization | `Docs/06`–`Docs/10` |
| Bug log, changelog, prompt log, decision log | `Docs/12`–`Docs/15` |
| Asset licenses, AI-generated assets, attribution | `Docs/16`, `Docs/17`, `Docs/ATTRIBUTION.md` |

## Why this file is kept

The file is retained (not deleted) so that:

- Older external references to `00_ALL_IN_ONE_COMBINED.md` still resolve.
- Reviewers can see the **drift summary and deprecation rationale** above,
  i.e. *why* the original starter pack is no longer trustworthy. The full
  ~1992-line starter snapshot itself has been replaced by this notice and is
  no longer reproduced here; if it is ever needed for historical reference,
  recover it from Git history rather than from this file.
- The deprecation banner above warns readers before they trust outdated content.

If you are setting up the project for the first time, read `CLAUDE.md` and the
files under `Docs/` directly. Do not copy from this snapshot.
