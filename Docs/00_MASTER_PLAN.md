# ASHENVEIL Master Plan

## Project Identity

- Official English title: **ASHENVEIL**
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

- 2 playable classes for the Next Fest demo target (Ashbound Berserker, Ember Arcanist)
- 1 additional stretch class, only if the schedule allows (Veil Huntress)
- 5 total classes are long-term roadmap content, not a demo promise (see `Docs/02_GAME_CONCEPT_AND_SCOPE.md`)
- One complete combat style per playable class
- Four active skills per playable class
- A minimal Town hub scene (healer/regenerate NPC + dungeon waystone; Docs/12 2026-06-21)
- One tutorial/combat field
- One large boss-gated dungeon map: an editor-baked room grid roughly 10x the original arena, with a corner boss room and an in-map waypoint network (Docs/12 2026-07-03)
- One boss encounter
- Randomized loot
- Inventory and equipment
- Basic stat growth
- Demo-ending Wishlist CTA
- Steam-ready demo build

## Do Not Include in Demo

- Multiplayer
- Online accounts
- All 6 playable classes in the Next Fest demo (demo target is 2 classes, with 1 stretch class)
- Expansion beyond the approved demo class scope without explicit user approval
- Complex crafting
- Full story campaign
- Runtime generative AI
- Runtime procedural world generation (per-run random maps). A seeded editor tool that bakes one fixed dungeon layout into the shipped scene is allowed — every player gets the same map (Docs/12 2026-07-03)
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
