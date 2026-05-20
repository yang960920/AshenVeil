# AI Workflow: Claude Code + Codex + GPT

## Tool Roles

| Tool | Role |
|---|---|
| GPT | Planning, design, feature specs, prompts, balance, Steam strategy |
| Claude Code Opus 4.7 | Main coding agent in VSCode |
| Codex | Code review, debugging, optimization, regression analysis |
| Unity Editor | Scene, prefab, inspector, animator, tilemap setup |
| GitHub | Version control and review history |

## Reporting Language

Claude Code and Codex must deliver their user-facing reports in Korean, because the project owner is a Korean speaker.

- User-facing explanations, summaries, risk notes, checklists, and final reports are written in Korean.
- Code, file paths, class names, method names, Unity component names, Git commands, commit messages, terminal output, and error logs stay in their original English.
- Important technical English terms are written as a Korean explanation followed by the English term in parentheses, for example 충돌 판정(Collider2D).
- GPT planning material may be produced in whatever language a planning task requests, but anything delivered to the owner as a report follows the Korean reporting rule.

See the Korean Reporting Rule in `CLAUDE.md` and the Korean Review Reporting Rule in `AGENTS.md`.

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
