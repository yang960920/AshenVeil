# Combat System

## Goal

Combat must feel immediate, readable, and rewarding.

The player should understand:

- Where they are attacking
- When they hit an enemy
- When they are in danger
- Why they died
- Why an item or stat upgrade made them stronger

## Core Combat Components

| Component | Purpose |
|---|---|
| Health | HP, death, damage event |
| DamageDealer | Damage amount and source |
| Hitbox | Attack area |
| Hurtbox | Receiver area |
| PlayerController | Movement |
| PlayerAim | Mouse-facing direction |
| PlayerAttack | Basic attack |
| EnemyAI | Movement and targeting |
| EnemyAttack | Enemy damage behavior |
| DamageText | Floating numbers |
| Knockback | Hit reaction |
| StatusEffect | Burn, chill, poison, bleed |

## MVP Combat

### Player

- WASD movement
- Mouse aim
- Left-click basic attack
- Space or right-click dodge optional
- Four skill slots later

### Basic Attack

- Short range
- Cone or box hitbox
- 0.4–0.6 sec cooldown
- Clear attack animation
- Small hit stop or screen shake
- Damage text on hit

### Enemy Types for Demo

1. Slow melee corpse
2. Fast hound
3. Shielded soldier
4. Ranged caster
5. Exploding crawler
6. Elite variant

## Combat Feel Checklist

Must have:

- Hit sound
- Enemy flash on hit
- Damage number
- Knockback or stagger
- Death animation or dissolve
- Loot drop sound
- Player hurt feedback
- Boss attack telegraph

## Damage Formula

Initial simple formula:

```text
FinalDamage = Max(1, AttackPower * SkillMultiplier - Defense)
```

## Boss Combat

Demo boss should have 3 clear attacks:

1. Frontal slash
2. Ground circle AoE
3. Summon minions or projectile wave

Boss must show:

- Large HP bar
- Attack telegraphs
- Phase change at 50% HP
- Loot explosion after death
- Demo-ending CTA
