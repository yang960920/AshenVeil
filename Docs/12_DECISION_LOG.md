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

### 2026-06-10 — Demo progression: level-up system with a 12-node mini skill tree

Decision: Add a level-up system to the demo (XP from kills, level cap 8, +1 skill point and small flat stat growth per level) with a skill-point mini skill tree per class: one unlock node per active skill plus two enhancement nodes per skill (12 nodes for the Ashbound Berserker; the basic attack is unlocked by default). Total purchasable cost (11 points) intentionally exceeds the obtainable points (7), so builds involve choices.

Reason: Docs/00 promises "Basic stat growth" and Docs/02's demo structure lists "Skill unlock" (step 6); the project owner explicitly wants level-ups to grant skill-learning goals with some granularity. Docs/08's "no complex build guide" principle caps the depth at one enhancement layer.

Alternatives considered: (1) linear unlock track without points - lowest risk but no granularity; (2) hybrid with one rank-up per skill - middle ground. The owner chose the point + enhancement-node tree.

Impact: New Progression and Skills runtime systems, a K-key skill tree screen, Q/W/E skill slots, and a level/XP HUD. The full branching multi-tier tree remains Early Access roadmap content, not demo scope.

Owner: Project owner (선택), implemented by Claude Code.
