# Korean Draft Translation Review

Review worksheet for the 92 AI-drafted Korean strings exported on 2026-06-12
(Phase 4 slice 1). Per the Docs/10 AI-translation rule, Korean must be
human-reviewed before it is advertised as an officially supported language.

## How to review

1. Open **Window > Asset Management > Localization Tables** in the Unity editor.
2. Pick the collection named in the `Table` column, find the key, and edit the
   **Korean (ko)** cell directly. Edits are safe: the Build Localization Tables
   menu never overwrites non-empty entries.
3. Mark the row's `OK` column in this file (or note the change) so progress is
   visible. When every row is checked, record the review completion in
   `Docs/14_CHANGELOG.md` and this file can be deleted or archived.

Do NOT edit the `en` tables or `UiTextSource.cs` for translation fixes - English
is the source language and changes there are content changes, not translations.

## Item_Text

| OK | Key | English | Korean draft |
|---|---|---|---|
| | item.ash_practice_blade.name | Ash Practice Blade | 잿빛 수련검 |
| | item.ash_practice_blade.desc | A worn training blade dusted with ash. | 재가 내려앉은 낡은 수련용 검. |
| | item.cinderhide_vest.name | Cinderhide Vest | 잿불가죽 조끼 |
| | item.cinderhide_vest.desc | A toughened hide vest cured over cinder pits. | 잿불 구덩이에서 그을려 단단해진 가죽 조끼. |
| | item.wanderers_boots.name | Wanderer's Boots | 방랑자의 장화 |
| | item.wanderers_boots.desc | Worn boots that have outlasted many roads. | 수많은 길을 견뎌 낸 낡은 장화. |
| | item.emberforged_blade.name | Emberforged Blade | 잉걸불로 벼린 검 |
| | item.emberforged_blade.desc | A blade quenched in living embers. | 살아 있는 잉걸불에 담금질한 검. |
| | item.veilstitched_cloak.name | Veilstitched Cloak | 장막실 망토 |
| | item.veilstitched_cloak.desc | A cloak threaded with strands of the Veil. | 장막에서 풀어낸 올로 기워 낸 망토. |
| | item.gravewalker_boots.name | Gravewalker Boots | 무덤길 장화 |
| | item.gravewalker_boots.desc | They make no sound on ash or bone. | 재 위에서도 뼈 위에서도 소리가 나지 않는다. |
| | item.ashen_knuckles.name | Ashen Knuckles | 잿빛 너클 |
| | item.ashen_knuckles.desc | Gauntlets caked in the ash of old battles. | 오랜 전장의 재가 눌어붙은 건틀릿. |
| | item.pyrewarden_edge.name | Pyrewarden Edge | 화장불 파수꾼의 날 |
| | item.pyrewarden_edge.desc | Carried by the wardens who tend the great pyres. | 거대한 화장불을 지키는 파수꾼들이 들던 검. |
| | item.hollowbone_amulet.name | Hollowbone Amulet | 공허뼈 부적 |
| | item.hollowbone_amulet.desc | An amulet carved from a hollowed, whispering bone. | 속이 빈 채 속삭이는 뼈를 깎아 만든 부적. |
| | item.charred_seal_ring.name | Charred Seal Ring | 그을린 인장 반지 |
| | item.charred_seal_ring.desc | Its seal has been burned beyond recognition. | 인장은 알아볼 수 없을 만큼 타 버렸다. |
| | item.heart_of_the_veil.name | Heart of the Veil | 장막의 심장 |
| | item.heart_of_the_veil.desc | A shard of the Veil itself. It is still beating. | 장막 그 자체의 파편. 아직도 뛰고 있다. |
| | item.kingsbane_ember.name | Kingsbane Ember | 왕을 멸한 잉걸불 |
| | item.kingsbane_ember.desc | An ember said to have unmade a king. | 한 왕을 무너뜨렸다고 전해지는 잉걸불. |

## Skill_Text (skills)

| OK | Key | English | Korean draft |
|---|---|---|---|
| | skill.ash_cleave.name | Ash Cleave | 잿빛 가르기 |
| | skill.ash_cleave.desc | A heavy cleave through the ash in front of you. | 눈앞의 재를 가르는 묵직한 일격. |
| | skill.ruin_leap.name | Ruin Leap | 파멸 도약 |
| | skill.ruin_leap.desc | Leap toward the cursor and smash the landing ground. | 커서 방향으로 도약해 착지 지점을 내리친다. |
| | skill.blood_roar.name | Blood Roar | 피의 포효 |
| | skill.blood_roar.desc | A furious roar that sharpens your attacks for a short time. | 잠시 동안 공격을 날카롭게 벼리는 분노의 포효. |
| | skill.execution_spin.name | Execution Spin | 처형의 회전 |
| | skill.execution_spin.desc | Spin with full force, cutting everything around you. | 온 힘을 다해 회전하며 주위의 모든 것을 벤다. |
| | skill.ember_bolt.name | Ember Bolt | 잿불 화살 |
| | skill.ember_bolt.desc | Hurl a searing bolt of ember toward the cursor. | 타오르는 잿불 줄기를 커서를 향해 내던진다. |
| | skill.ashfall_circle.name | Ashfall Circle | 잿비의 원 |
| | skill.ashfall_circle.desc | Call down a circle of burning ash at the cursor. | 커서 위치에 불타는 재의 원을 불러 내린다. |
| | skill.veil_nova.name | Veil Nova | 장막 노바 |
| | skill.veil_nova.desc | Unleash a nova of veilfire around you. | 주위로 장막불의 파동을 터뜨린다. |
| | skill.cinder_storm.name | Cinder Storm | 잿불 폭풍 |
| | skill.cinder_storm.desc | Loose a fan of cinders that tear through the horde. | 무리를 찢어발기는 잿불 부채꼴을 쏟아낸다. |

## Skill_Text (skill tree nodes)

| OK | Key | English | Korean draft |
|---|---|---|---|
| | skilltree.ash_cleave.damage | Sharpened Edge (+25% damage) | 벼려진 날 (피해 +25%) |
| | skilltree.ash_cleave.width | Wide Arc (+30% width) | 넓은 호 (범위 폭 +30%) |
| | skilltree.ruin_leap.distance | Far Ruin (+30% leap distance) | 머나먼 파멸 (도약 거리 +30%) |
| | skilltree.ruin_leap.cooldown | Restless Legs (-25% cooldown) | 쉼 없는 다리 (재사용 대기시간 -25%) |
| | skilltree.blood_roar.power | Deeper Fury (+50% buff power) | 깊어진 분노 (강화 효과 +50%) |
| | skilltree.blood_roar.duration | Lasting Rage (+50% duration) | 꺼지지 않는 격노 (지속시간 +50%) |
| | skilltree.execution_spin.damage | Executioner (+25% damage) | 처형인 (피해 +25%) |
| | skilltree.execution_spin.radius | Reaping Circle (+30% radius) | 수확의 원 (반경 +30%) |
| | skilltree.ember_bolt.damage | Searing Bolt (+25% damage) | 작열하는 화살 (피해 +25%) |
| | skilltree.ember_bolt.cooldown | Quick Casting (-20% cooldown) | 빠른 시전 (재사용 대기시간 -20%) |
| | skilltree.ashfall_circle.radius | Widening Ash (+30% radius) | 번지는 재 (반경 +30%) |
| | skilltree.ashfall_circle.damage | Heavy Ashfall (+25% damage) | 무거운 잿비 (피해 +25%) |
| | skilltree.veil_nova.radius | Expanding Veil (+30% radius) | 펼쳐지는 장막 (반경 +30%) |
| | skilltree.veil_nova.cooldown | Returning Veil (-25% cooldown) | 되돌아오는 장막 (재사용 대기시간 -25%) |
| | skilltree.cinder_storm.damage | Roaring Cinders (+25% damage) | 울부짖는 잿불 (피해 +25%) |
| | skilltree.cinder_storm.cooldown | Endless Storm (-25% cooldown) | 끝없는 폭풍 (재사용 대기시간 -25%) |

## Class_Text

| OK | Key | English | Korean draft |
|---|---|---|---|
| ✅ 2026-06-29 | class.ashbound_berserker.name | Ashbound Berserker | 광전사 |
| | class.ashbound_berserker.desc | A relentless melee warrior fueled by fury. | 분노를 연료 삼아 몰아치는 근접 전사. |
| ✅ 2026-06-29 | class.ember_arcanist.name | Ember Arcanist | 원소술사 |
| | class.ember_arcanist.desc | A ranged caster wielding ember and veilfire. | 잿불과 장막불을 다루는 원거리 시전자. |

## Boss_Text

| OK | Key | English | Korean draft |
|---|---|---|---|
| | boss.veilwarden.name | The Veilwarden | 장막의 파수꾼 |

## UI_Text

| OK | Key | English | Korean draft |
|---|---|---|---|
| | ui.inventory.title | Inventory | 인벤토리 |
| | ui.equipment.title | Equipment | 장비 |
| | ui.tooltip.equipped_heading | Currently equipped: | 현재 장착 중: |
| | ui.skilltree.title | Skill Tree | 스킬 트리 |
| | ui.skilltree.points_prefix | Skill Points:  | 스킬 포인트:  |
| | ui.skilltree.unlock | Unlock | 해금 |
| | ui.skilltree.owned | Owned | 습득함 |
| | ui.hud.level_prefix | Lv.  | Lv.  |
| | ui.intro.title | Choose Your Path | 그대의 길을 선택하라 |
| | ui.intro.controls | Move: WASD ... (3 lines) | 이동: WASD ... (3줄, 테이블에서 확인) |
| | ui.intro.continue | Continue | 이어하기 |
| | ui.demoend.title | The Veil Holds... For Now | 장막은 버텼다... 지금은. |
| | ui.demoend.body | Thank you for playing ... (3 lines) | AshenVeil 데모를 플레이해 주셔서 ... (3줄, 테이블에서 확인) |
| | ui.demoend.wishlist | Wishlist on Steam | Steam 찜 목록에 추가 |
| | ui.demoend.continue | Keep Playing | 계속 플레이 |
| | ui.death.title | You Died | 당신은 죽었습니다 |
| | ui.death.respawn_prefix | Rising from the ash in  | 재에서 다시 일어나기까지:  |
| | ui.slot.weapon | Weapon | 무기 |
| | ui.slot.armor | Armor | 방어구 |
| | ui.slot.gloves | Gloves | 장갑 |
| | ui.slot.boots | Boots | 장화 |
| | ui.slot.amulet | Amulet | 부적 |
| | ui.slot.ring | Ring | 반지 |
| | ui.stat.attack_power | Attack Power | 공격력 |
| | ui.stat.defense | Defense | 방어력 |
| | ui.stat.max_hp | Max HP | 최대 생명력 |
| | ui.stat.attack_speed | Attack Speed | 공격 속도 |
| | ui.stat.move_speed | Move Speed | 이동 속도 |
| | ui.stat.critical_chance | Critical Chance | 치명타 확률 |
| | ui.stat.critical_damage | Critical Damage | 치명타 피해 |
| | ui.stat.life_steal | Life Steal | 생명력 흡수 |
| | ui.stat.skill_cooldown_reduction | Cooldown Reduction | 재사용 대기시간 감소 |

## Review watch list

Items the drafter (Claude) flags as most likely to need owner taste decisions:

- `class.ashbound_berserker.name` / `class.ember_arcanist.name` - RESOLVED
  2026-06-29: the owner fixed Korean class names to standard genre terms
  (광전사 / 원소술사), which also fixes the earlier "long for buttons" concern.
  See `Docs/12_DECISION_LOG.md` (2026-06-29).
- `ui.death.respawn_prefix` / `ui.skilltree.points_prefix` - prefix
  concatenation reads slightly stiff in Korean word order; acceptable for the
  demo, smart-string conversion is the long-term fix.
- `skill.ember_bolt.name` - "잿불 화살" (arrow) vs "잿불 볼트" (gamer loanword);
  pick one and keep `skilltree.ember_bolt.damage` ("작열하는 화살") consistent.
- `ui.skilltree.owned` - "습득함" vs "보유" - check against the button width.
- `item.pyrewarden_edge.name` - "화장불" is uncommon; "장작불 파수꾼의 날" or
  keeping "파이어워든" sound may read better.
