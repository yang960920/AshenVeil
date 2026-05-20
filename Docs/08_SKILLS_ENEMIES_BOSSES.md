# Skills, Enemies, and Bosses

## Player Skill Design

Each playable demo class has four active skills. The table below is the original single-prototype skill set; it is superseded by the per-class direction in **Class Skill Direction** below and is kept for reference only.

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

## Class Skill Direction

Initial four-skill direction per class. Skill names are working titles and serve as English source names; all player-facing skill names must use localization keys (see `Docs/10_LOCALIZATION_STEAM_MARKETING.md`).

### Ashbound Berserker — demo class

1. Ash Cleave
2. Ruin Leap
3. Blood Roar
4. Execution Spin

### Ember Arcanist — demo class

1. Ember Bolt
2. Ashfall Circle
3. Veil Nova
4. Cinder Storm

### Veil Huntress — stretch goal

1. Piercing Shot
2. Trap of Thorns
3. Rain of Ash
4. Shadow Step

### Dawnwarden — Early Access roadmap

Early Access roadmap class. Skill direction is not yet defined. Do not implement for the Next Fest demo.

### Thornbinder — Early Access roadmap

Early Access roadmap class. Skill direction is not yet defined. Do not implement for the Next Fest demo.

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
