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
