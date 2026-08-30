# ASHENVEIL 버서커 패시브·룬 텍스트 및 시각안 초안

- 작성일: 2026-08-30
- 상태: 오너 검토용 초안
- 영어 원문(source language) 기준, 한국어 번역 병기
- 고정 규칙: 영역 진입 노드 3개는 무료 자동 획득, 나머지 117개 노드는 모두 1포인트
- 레벨 50 예산: 49P / 구매 가능 총합: 117P / 최대 선택 비율: 약 42%
- 설명문에는 비용을 넣지 않음

## 키 표기 규칙

표의 `키` 열은 변경 금지 기본 키입니다. 실제 String Table에는 각 기본 키 뒤에 `.name`과 `.desc`를 붙여 두 항목으로 등록합니다. 예: `passive.berserker.ember.b0_n00.name`, `passive.berserker.ember.b0_n00.desc`.

## 1. 패시브 노드 120개

### Ember — 잿불 공격

| 키 | EN 이름 | KO 이름 | EN 설명 | KO 설명 |
|---|---|---|---|---|
| `passive.berserker.ember.entry` | Ember Threshold | 잿불의 문턱 | Marks the entrance to the Ember Offense region. | 잿불 공격 영역으로 진입하는 시작 노드입니다. |
| `passive.berserker.ember.b0_n00` | Kindling Edge | 불씨의 날 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n01` | Ashen Grip | 재 묻은 손아귀 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n02` | Stoked Wrath | 타오르는 격노 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n03` | Ember Ignition | 잿불 점화 | Attack Power +6%. | 공격력 +6%. |
| `passive.berserker.ember.b0_n04` | Charred Resolve | 그을린 결의 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n05` | Furnace Pulse | 화로의 맥박 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n06` | Flame-Fed Strength | 불꽃 먹인 힘 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n07` | Brand of Ash | 재의 낙인 | Attack Power +6%. | 공격력 +6%. |
| `passive.berserker.ember.b0_n08` | Scorchbound Might | 작열에 묶인 힘 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n09` | Cinder Pressure | 잿불의 압박 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n10` | White-Hot Fury | 백열의 격노 | Attack Power +6%. | 공격력 +6%. |
| `passive.berserker.ember.b0_n11` | Last Coal | 마지막 숯불 | Attack Power +3%. | 공격력 +3%. |
| `passive.berserker.ember.b0_n12` | Furnace Unbound | 해방된 화로 | Attack Power +25%, but Defense -6. | 공격력 +25%, 방어력 -6. |
| `passive.berserker.ember.b1_n00` | Quickened Ember | 재촉하는 잿불 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n01` | Burning Tendons | 불타는 힘줄 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n02` | Cinderstep Rhythm | 잿걸음의 박자 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n03` | Ashen Tempo | 잿빛 박동 | Attack Speed +4 and Attack Power +2%. | 공격속도 +4, 공격력 +2%. |
| `passive.berserker.ember.b1_n04` | Sparked Reflex | 불붙은 반사 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n05` | Smoldering Haste | 훈연의 속행 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n06` | Furnace Cadence | 화로의 율동 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n07` | Red Rush | 붉은 질주 | Attack Speed +4 and Attack Power +2%. | 공격속도 +4, 공격력 +2%. |
| `passive.berserker.ember.b1_n08` | Scalding Motion | 달아오른 몸놀림 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n09` | Emberbeat | 잿불 박동 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n10` | Relentless Blaze | 멈추지 않는 불길 | Attack Speed +4 and Attack Power +2%. | 공격속도 +4, 공격력 +2%. |
| `passive.berserker.ember.b1_n11` | Breathless Heat | 숨 막히는 열기 | Attack Speed +2. | 공격속도 +2. |
| `passive.berserker.ember.b1_n12` | Cornered Inferno | 궁지의 불바다 | While at or below 35% Life, Attack Power +20%, but Maximum Life -10%. | 생명력이 35% 이하일 때 공격력 +20%, 최대 생명력 -10%. |
| `passive.berserker.ember.b2_n00` | Keen Cinder | 예리한 잿불 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n01` | Ash-Split Edge | 재를 가르는 날 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n02` | Smolderpoint | 훈연의 첨점 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n03` | Searing Edge | 작열의 칼끝 | Critical Damage +10%. | 치명타 피해 +10%. |
| `passive.berserker.ember.b2_n04` | Faultline Cut | 균열 베기 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n05` | Coalblack Precision | 숯빛 정밀 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n06` | Ember Needle | 잿불 바늘 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n07` | Pyre's Judgment | 화장터의 심판 | Critical Damage +10%. | 치명타 피해 +10%. |
| `passive.berserker.ember.b2_n08` | Charred Weakpoint | 그을린 약점 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n09` | Blackflame Aim | 검은불 조준 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n10` | Ruinous Precision | 파멸의 정밀 | Critical Damage +10%. | 치명타 피해 +10%. |
| `passive.berserker.ember.b2_n11` | Execution Spark | 처형의 불꽃 | Critical Strike Chance +1%. | 치명타 확률 +1%. |
| `passive.berserker.ember.b2_n12` | Crown of Cinders | 잿불 왕관 | Critical Strike Chance +10% and Critical Damage +30%, but Attack Speed -8. | 치명타 확률 +10%, 치명타 피해 +30%, 공격속도 -8. |

### Iron — 철의 생존

| 키 | EN 이름 | KO 이름 | EN 설명 | KO 설명 |
|---|---|---|---|---|
| `passive.berserker.iron.entry` | Iron Threshold | 무쇠의 문턱 | Marks the entrance to the Iron Survival region. | 철의 생존 영역으로 진입하는 시작 노드입니다. |
| `passive.berserker.iron.b0_n00` | Iron Marrow | 무쇠 골수 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n01` | Hardened Blood | 굳은 피 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n02` | Scarred Vitality | 흉터진 생명 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n03` | Iron Skin | 철의 피부 | Maximum Life +8%. | 최대 생명력 +8%. |
| `passive.berserker.iron.b0_n04` | Deep Breath | 깊은 숨 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n05` | Tempered Flesh | 단련된 살 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n06` | Furnace Heart | 화로 심장 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n07` | Bloodbound Plate | 피로 묶인 철갑 | Maximum Life +8%. | 최대 생명력 +8%. |
| `passive.berserker.iron.b0_n08` | Ashen Constitution | 잿빛 체질 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n09` | Unbroken Rib | 불굴의 늑골 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n10` | Undying Furnace | 꺼지지 않는 화로 | Maximum Life +8%. | 최대 생명력 +8%. |
| `passive.berserker.iron.b0_n11` | Lasting Pulse | 끊이지 않는 맥박 | Maximum Life +4%. | 최대 생명력 +4%. |
| `passive.berserker.iron.b0_n12` | Colossus of Iron | 무쇠 거신 | Maximum Life +20%, but Move Speed -8%. | 최대 생명력 +20%, 이동속도 -8%. |
| `passive.berserker.iron.b1_n00` | Blackened Plate | 검게 탄 철판 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n01` | Riveted Guard | 리벳 방벽 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n02` | Iron Stance | 무쇠 자세 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n03` | Bastion's Skin | 보루의 피부 | Defense +4 and Maximum Life +2%. | 방어력 +4, 최대 생명력 +2%. |
| `passive.berserker.iron.b1_n04` | Hammered Guard | 두드려 벼린 방벽 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n05` | Ashwall | 재의 성벽 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n06` | Locked Formation | 잠긴 진형 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n07` | Retaliatory Bulwark | 반격의 방벽 | After taking damage, Defense +8 for 3 seconds. | 피격 후 3초 동안 방어력 +8. |
| `passive.berserker.iron.b1_n08` | Graveplate | 무덤 철갑 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n09` | Unyielding Brace | 굽히지 않는 버팀 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n10` | Citadel of Scars | 흉터의 성채 | Defense +4 and Maximum Life +2%. | 방어력 +4, 최대 생명력 +2%. |
| `passive.berserker.iron.b1_n11` | Final Rampart | 최후의 성루 | Defense +2. | 방어력 +2. |
| `passive.berserker.iron.b1_n12` | Desperate Bulwark | 궁지의 보루 | While at or below 35% Life, Defense +12, but Attack Power -8%. | 생명력이 35% 이하일 때 방어력 +12, 공격력 -8%. |
| `passive.berserker.iron.b2_n00` | Blood in Iron | 무쇠 속 피 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n01` | Red Temper | 붉은 담금질 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n02` | Siphoning Edge | 흡혈의 칼날 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n03` | Veinforged | 혈관 담금질 | Life Steal +1.5%. | 생명력 흡수 +1.5%. |
| `passive.berserker.iron.b2_n04` | Hunger of Steel | 강철의 허기 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n05` | Bloodchannel | 핏빛 통로 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n06` | Crimson Rivet | 진홍 리벳 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n07` | Iron Leech | 무쇠 흡수 | Life Steal +1.5%. | 생명력 흡수 +1.5%. |
| `passive.berserker.iron.b2_n08` | Wound-Fed Guard | 상처 먹는 방벽 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n09` | Red Furnace | 붉은 화로 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n10` | Thirsting Plate | 갈증 난 철갑 | Life Steal +1.5%. | 생명력 흡수 +1.5%. |
| `passive.berserker.iron.b2_n11` | Harvested Vigor | 거둔 생기 | Life Steal +0.5%. | 생명력 흡수 +0.5%. |
| `passive.berserker.iron.b2_n12` | Bloodforged Bastion | 피로 벼린 보루 | Life Steal +3% and Defense +6, but Attack Speed -8. | 생명력 흡수 +3%, 방어력 +6, 공격속도 -8. |

### Pursuit — 추격과 압박

| 키 | EN 이름 | KO 이름 | EN 설명 | KO 설명 |
|---|---|---|---|---|
| `passive.berserker.pursuit.entry` | Pursuit Threshold | 추격의 문턱 | Marks the entrance to the Pursuit and Pressure region. | 추격과 압박 영역으로 진입하는 시작 노드입니다. |
| `passive.berserker.pursuit.b0_n00` | Hunter's Step | 사냥꾼의 걸음 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n01` | Ashtrail | 재의 자취 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n02` | Fleet Cinderfoot | 날랜 잿발 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n03` | Pursuit Instinct | 추격 본능 | Move Speed +4% and Attack Speed +2. | 이동속도 +4%, 공격속도 +2. |
| `passive.berserker.pursuit.b0_n04` | Quarry's Shadow | 사냥감의 그림자 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n05` | Hound's Pace | 사냥개의 보폭 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n06` | Relentless Stride | 멈추지 않는 걸음 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n07` | Closing Distance | 좁혀드는 거리 | Move Speed +4% and Attack Speed +2. | 이동속도 +4%, 공격속도 +2. |
| `passive.berserker.pursuit.b0_n08` | Smoke Runner | 연기 질주 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n09` | Predatory Rush | 포식자의 질주 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n10` | Unbroken Chase | 끊기지 않는 추격 | Move Speed +4% and Attack Speed +2. | 이동속도 +4%, 공격속도 +2. |
| `passive.berserker.pursuit.b0_n11` | Heel of Ash | 재의 발꿈치 | Move Speed +2%. | 이동속도 +2%. |
| `passive.berserker.pursuit.b0_n12` | Endless Hunt | 멈추지 않는 사냥 | After a kill, gain +15 Attack Speed and +10% Move Speed for 3 seconds, but Maximum Life -10%. | 처치 후 3초 동안 공격속도 +15, 이동속도 +10%를 얻지만 최대 생명력 -10%. |
| `passive.berserker.pursuit.b1_n00` | Quickened Blood | 재촉하는 피 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n01` | Shortened Breath | 짧아진 숨 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n02` | Ready Violence | 준비된 폭력 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n03` | Ashen Recurrence | 잿빛 재동 | Skill Cooldown Reduction +3%. | 스킬 쿨타임 감소 +3%. |
| `passive.berserker.pursuit.b1_n04` | Relit Fury | 되살아난 격노 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n05` | Furnace Turn | 돌아가는 화로 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n06` | Urgent Wrath | 다급한 격노 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n07` | No Respite | 쉴 틈 없음 | Skill Cooldown Reduction +3%. | 스킬 쿨타임 감소 +3%. |
| `passive.berserker.pursuit.b1_n08` | Cinder Return | 잿불 회귀 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n09` | Warbeat Renewal | 전쟁 박동의 쇄신 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n10` | Relentless Invocation | 끊임없는 발동 | Skill Cooldown Reduction +3%. | 스킬 쿨타임 감소 +3%. |
| `passive.berserker.pursuit.b1_n11` | Raging Cycle | 격노의 순환 | Skill Cooldown Reduction +1%. | 스킬 쿨타임 감소 +1%. |
| `passive.berserker.pursuit.b1_n12` | Timeworn Rage | 시간을 갉는 분노 | Skill Cooldown Reduction +10%, but Maximum Life -10%. | 스킬 쿨타임 감소 +10%, 최대 생명력 -10%. |
| `passive.berserker.pursuit.b2_n00` | Scent of Ash | 재의 냄새 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n01` | Marked Quarry | 낙인찍힌 사냥감 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n02` | Predator's Eye | 포식자의 눈 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n03` | Blood Trail | 핏자국 추적 | After a kill, Move Speed +10% for 2 seconds. | 처치 후 2초 동안 이동속도 +10%. |
| `passive.berserker.pursuit.b2_n04` | Ruthless Advance | 무자비한 전진 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n05` | Cornering Step | 몰아붙이는 걸음 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n06` | Killer's Patience | 살육자의 인내 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n07` | Fresh Quarry | 새 사냥감 | After a kill, Move Speed +10% for 2 seconds. | 처치 후 2초 동안 이동속도 +10%. |
| `passive.berserker.pursuit.b2_n08` | No Escape | 도주 불가 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n09` | Harrier's Pressure | 몰이꾼의 압박 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n10` | Hunt Renewed | 되살아난 사냥 | After a kill, Move Speed +10% for 2 seconds. | 처치 후 2초 동안 이동속도 +10%. |
| `passive.berserker.pursuit.b2_n11` | Final Pursuit | 최후의 추격 | Attack Power +2%. | 공격력 +2%. |
| `passive.berserker.pursuit.b2_n12` | Cornered Executioner | 궁지의 처형자 | Attack Power +15% and Move Speed +5%, but Maximum Life -12%. | 공격력 +15%, 이동속도 +5%, 최대 생명력 -12%. |

## 2. 룬 18종

| 키 | EN 이름 | KO 이름 | EN 설명 | KO 설명 |
|---|---|---|---|---|
| `rune.berserker.ruinleap.wide_impact` | Sundering Landing | 파쇄 착지 | Increases Ruin Leap's landing radius by 40%, but reduces its damage by 20%. | 대지 강타 도약의 착지 반경이 40% 증가하지만 피해가 20% 감소합니다. |
| `rune.berserker.ruinleap.focused_wrath` | Focused Wrath | 응축된 격노 | Reduces Ruin Leap's landing radius by 25%, but increases its damage to Elites by 30%. | 대지 강타 도약의 착지 반경이 25% 감소하지만 정예 대상 피해가 30% 증가합니다. |
| `rune.berserker.ruinleap.swift_leap` | Cinderbound Spring | 잿불 도약 | Reduces Ruin Leap's wind-up time by 20%, but increases its cooldown by 2 seconds. | 대지 강타 도약의 준비 시간이 20% 감소하지만 쿨타임이 2초 증가합니다. |
| `rune.berserker.ruinleap.relentless_leap` | Unbroken Descent | 끊임없는 강하 | Reduces Ruin Leap's cooldown by 25%, but increases its wind-up time by 15%. | 대지 강타 도약의 쿨타임이 25% 감소하지만 준비 시간이 15% 증가합니다. |
| `rune.berserker.ruinleap.crushing_verdict` | Ruinous Verdict | 파멸의 선고 | Increases Ruin Leap's final damage by 30%, but increases its wind-up time by 20%. | 대지 강타 도약의 최종 피해가 30% 증가하지만 준비 시간이 20% 증가합니다. |
| `rune.berserker.ruinleap.echoing_ruin` | Echo of Ruin | 파멸의 메아리 | Adds 1 charge to Ruin Leap, but reduces its final damage by 25%. | 대지 강타 도약의 충전 횟수가 1회 증가하지만 최종 피해가 25% 감소합니다. |
| `rune.berserker.bloodroar.swift_howl` | Gale Howl | 질풍의 포효 | Adds +10% Move Speed to Blood Roar's buff. | 전투 함성 버프에 이동속도 +10%가 추가됩니다. |
| `rune.berserker.bloodroar.frenzied_howl` | Frenzy Cry | 광란의 함성 | Adds +12 Attack Speed to Blood Roar's buff. | 전투 함성 버프에 공격속도 +12가 추가됩니다. |
| `rune.berserker.bloodroar.enduring_roar` | Lasting Roar | 끊이지 않는 포효 | Increases Blood Roar's duration by 40%, but increases its cooldown by 25%. | 전투 함성의 지속시간이 40% 증가하지만 쿨타임이 25% 증가합니다. |
| `rune.berserker.bloodroar.rapid_roar` | Hasty Roar | 성급한 포효 | Reduces Blood Roar's duration by 30% and reduces its cooldown by 30%. | 전투 함성의 지속시간이 30% 감소하고 쿨타임도 30% 감소합니다. |
| `rune.berserker.bloodroar.overwhelming_roar` | Tyrant's Roar | 폭군의 포효 | Increases Blood Roar's buff power by 50%, but reduces its duration by 25%. | 전투 함성의 버프 강도가 50% 증가하지만 지속시간이 25% 감소합니다. |
| `rune.berserker.bloodroar.warding_roar` | Iron-Throat Ward | 무쇠 목청 | Adds +10 Defense to Blood Roar's buff, but reduces its buff power by 20%. | 전투 함성 버프에 방어력 +10이 추가되지만 버프 강도가 20% 감소합니다. |
| `rune.berserker.executionspin.wide_arc` | Reaping Circle | 수확의 원 | Increases Execution Spin's radius by 30%, but reduces its damage by 15%. | 회전 참격의 반경이 30% 증가하지만 피해가 15% 감소합니다. |
| `rune.berserker.executionspin.tight_arc` | Butcher's Orbit | 도살자의 궤도 | Reduces Execution Spin's radius by 20%, but increases its damage by 20%. | 회전 참격의 반경이 20% 감소하지만 피해가 20% 증가합니다. |
| `rune.berserker.executionspin.rapid_cycle` | Bladed Whirl | 칼날 회오리 | Reduces Execution Spin's rotation period by 20%, but reduces its duration by 25%. | 회전 참격의 회전 주기가 20% 감소하지만 지속시간이 25% 감소합니다. |
| `rune.berserker.executionspin.enduring_cycle` | Relentless Wheel | 멈추지 않는 수레바퀴 | Increases Execution Spin's duration by 30%, but reduces movement while spinning by 30%. | 회전 참격의 지속시간이 30% 증가하지만 회전 중 이동속도가 30% 감소합니다. |
| `rune.berserker.executionspin.executioners_edge` | Executioner's Edge | 처형인의 칼끝 | Increases Execution Spin's final damage by 35%, but increases its cooldown by 30%. | 회전 참격의 최종 피해가 35% 증가하지만 쿨타임이 30% 증가합니다. |
| `rune.berserker.executionspin.elite_hunter` | Bane of the Mighty | 강자의 파멸 | Increases Execution Spin's damage to Elites by 40%, but reduces its final damage by 15%. | 회전 참격의 정예 대상 피해가 40% 증가하지만 최종 피해가 15% 감소합니다. |

## 3. 시각안 제작 고정 사양

- 룬 아이콘: 18종, 개별 투명 PNG, 1:1, 텍스트·숫자·외곽 프레임 없음, 64×64 최종 사용을 고려한 굵고 단순한 실루엣
- 공통 재질: 검게 그을린 철, 재, 낡은 황동, 잿불 주황
- 스킬 색 힌트: Q 잿불 주황 / E 강철 청회색 / R 황동 금색
- 방향 문양: 변형 삼각형 / 운용 마름모 / 증폭 이중 원
- 패시브 노드: 소형 24 / 주요 36 / 핵심 50 상대 비율, 등급과 무관하게 구매 비용은 모두 1P
- 상태: 잠김 / 구매 가능 / 구매 완료 / Hover / 포인트 부족
- 연결선: 비활성 / 활성 / 교차 점선
- 버서커 배경: 제공 원본의 인물 정체성·장비·포즈를 유지하고, 중앙 배치와 어두운 셰이딩만 적용

## 4. 구현 전 확인이 필요한 항목

1. 현재 `PassiveNodeData`는 단일 `nameKey`만 직렬화하며 값도 `.name` 접미사 없는 기본 키입니다. UI 구현 단계에서 `nameKey`를 `.name`으로 정규화하고 `descKey`를 추가할지 확정이 필요합니다.
2. 버서커 중앙 배경의 최종 사용 화면과 정확한 픽셀 규격이 지정되지 않았습니다. 이번 시각안은 제공된 1920×1080 UI 와이어프레임을 기준으로 16:9 배경 초안을 제작합니다.
3. 이미지가 최종 승인되면 Unity 임포트 설정에서 Sprite (2D and UI), Alpha Is Transparency, 압축 품질과 64px 판독성을 별도로 검수해야 합니다.

## 5. 생성 기록

- 텍스트 초안: OpenAI Codex, 2026-08-30
- 이미지 생성 도구: OpenAI built-in ImageGen, 2026-08-30
- 참조: 오너 제공 Claude Design HTML 2종과 `광전사_투명.png`
- 금지 준수: 기존 상용 게임의 이름·아이콘·프레임·문양을 복제하지 않음

## 6. 생성 산출물

- 시각안 폴더: `Assets/_Project/Art/UI/PassiveRuneDrafts/`
- 룬 아이콘: 18장, 모두 64×64 실제 투명 PNG
- 패시브 노드 상태 시트: `UI_PassiveNode_StateSheet_3x5.png`
- 연결선 상태 시트: `UI_PassiveConnection_StateSheet_3x1.png`
- 중앙 셰이딩 버서커 배경: `UI_PassiveTree_Berserker_Background_Shaded_1920x1080.png`
- 세부 키/파일 매핑과 최종 프롬프트 세트: `Assets/_Project/Art/UI/PassiveRuneDrafts/README.md`
