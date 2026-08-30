# ASHENVEIL 패시브·룬 1단계 데이터 명세 (구현 결과)

작성일: 2026-08-30
근거 계획서: `ASHENVEIL_PASSIVE_RUNE_PROGRESSION_DIFFICULTY_IMPLEMENTATION_PLAN_KO.md` (0~1단계)
디자인 참고: Claude Design `Ashenveil Passive Tree.dc.html`, `Ashenveil Rune UI.dc.html` (시각·상호작용 명세로만 사용, 코드 미복사)

모든 수치는 1단계 프로토타입 시작값이며 5단계 밸런스 검수에서 조정한다.

---

## 1. 패시브 트리 — 디자인 ID ↔ 실제 nodeId 매핑

생성기: `PassiveTreeGenerator.Generate()` (결정론). 에셋: `Assets/_Project/ScriptableObjects/Passives/PassiveTree_AshboundBerserker.asset` (메뉴 `AshenVeil > Setup > Build Berserker Passive Tree`).

HTML 와이어프레임의 임시 ID는 규칙 기반으로 1:1 매핑된다. **nodeId는 세이브 식별자이므로 출시 후 변경 금지.**

| 디자인 ID | 실제 nodeId | 비고 |
|---|---|---|
| `r0e` | `berserker.passive.ember.entry` | 잿불 공격 진입(무료 시작 노드, 효과 없음) |
| `r1e` | `berserker.passive.iron.entry` | 철의 생존 진입(무료) |
| `r2e` | `berserker.passive.pursuit.entry` | 추격과 압박 진입(무료) |
| `r{i}a{j}n{k}` | `berserker.passive.{region}.b{j}.n{k:2자리}` | r0=ember, r1=iron, r2=pursuit |

예: `r0a1n7` → `berserker.passive.ember.b1.n07`, `r2a0n12` → `berserker.passive.pursuit.b0.n12`

레이아웃 수치(각도 -90/150/30, 반지름 275+k×50, 흔들림 sin/cos 항, 교차 연결 3개: ember.b2.n05↔pursuit.b0.n05, pursuit.b2.n05↔iron.b0.n05, iron.b2.n05↔ember.b0.n05)는 와이어프레임과 동일하게 이식했다. `PassiveNodeData.position`은 디자인 좌표계(+Y 아래) 그대로이며 3단계 UI에서 변환한다.

- 노드 구성: 총 120 = 영역 3 × (진입 1 + 브랜치 3 × 13). 브랜치 내 주요 노드 k=3/7/10, 핵심 노드 k=12.
- 분포: 소형 84(진입 3 포함) / 주요 27 / 핵심 9. 영역당 28/9/3.
- 비용: **모든 구매 노드 1P 고정, 진입 노드 무료 — 오너 확정 2026-08-30.** 총 구매 비용 117P > 49P (49P로 약 42% 선택).
  - HTML 디자인의 소형1/주요2/핵심3 비용(총 165P) 표기는 폐기. 3단계 UI의 비용·예산 문구는 전부 1P 기준(예산 49P / 총 117P)으로 작성한다.

## 2. 패시브 효과표 (영역 × 브랜치)

연산: F=Flat(정액), P=PercentAdd(퍼센트 합산). 조건: LowHP=체력 35% 이하, OnDmg=피격 후 N초, OnKill=처치 후 N초.

| 영역 | 브랜치 | 소형(9개 각각) | 주요(3개 각각) | 핵심(1개) |
|---|---|---|---|---|
| ember 잿불 공격 | b0 화력 | AP P+3 | AP P+6 | AP P+25, Def F-6 |
| ember | b1 속도 | AS F+2 | AS F+4 + AP P+2 | LowHP: AP P+20 / MaxHP P-10 |
| ember | b2 치명 | Crit F+1 | CritDmg F+10 | Crit F+10, CritDmg F+30, AS F-8 |
| iron 철의 생존 | b0 생명 | MaxHP P+4 | MaxHP P+8 | MaxHP P+20, MS P-8 |
| iron | b1 방벽 | Def F+2 | Def F+4 + MaxHP P+2 (단 n07은 OnDmg 3s: Def F+8) | LowHP: Def F+12 / AP P-8 |
| iron | b2 흡수 | LS F+0.5 | LS F+1.5 | LS F+3, Def F+6, AS F-8 |
| pursuit 추격과 압박 | b0 기동 | MS P+2 | MS P+4 + AS F+2 | OnKill 3s: AS F+15 + MS P+10 / MaxHP P-10 |
| pursuit | b1 쿨감 | SCR F+1 | SCR F+3 | SCR F+10, MaxHP P-10 |
| pursuit | b2 사냥 | AP P+2 | OnKill 2s: MS P+10 | AP P+15, MS P+5, MaxHP P-12 |

AP=AttackPower, AS=AttackSpeed(%p), Crit=CriticalChance(%), CritDmg=CriticalDamage(%p), Def=Defense, LS=LifeSteal(%), MS=MoveSpeed, SCR=SkillCooldownReduction(%). 치명타 기본 배율 150% + CritDmg%p, SCR 소비 시 0~70% 클램프, Q/E/R 최종 쿨타임은 행동 잠금 시간 이하로 내려가지 않음.

스탯 합산 순서(고정 계약): 클래스 기본+레벨 성장 → 장비·패시브 정액 → 패시브 퍼센트 합산 → 출처별 시간제 버프(동일 출처 갱신·비중첩).

## 3. 룬 18종 (버서커, 히든 드롭)

에셋: `Assets/_Project/ScriptableObjects/Runes/Rune_*.asset` (메뉴 `AshenVeil > Setup > Build Berserker Runes And Drop Profiles`). runeId = `berserker.rune.{skill}.{slug}` — 세이브 식별자, 변경 금지. 슬롯 해금: 변형 시작 / 운용 Lv18 / 증폭 Lv35. (행동형)=4단계에서 SkillCaster/Animator 연결 예정, 수치형은 리졸버 적용 완료.

| 스킬 | 방향 | runeId slug | 효과 |
|---|---|---|---|
| Q RuinLeap | 변형 | wide_impact | 반경 +40% / 피해 -20% |
| Q | 변형 | focused_wrath | 반경 -25% / 엘리트 피해 +30%(행동형) |
| Q | 운용 | swift_leap | 준비 -20%(행동형) / 쿨타임 +2s |
| Q | 운용 | relentless_leap | 쿨타임 -25% / 준비 +15%(행동형) |
| Q | 증폭 | crushing_verdict | 최종 피해 +30% / 준비 +20%(행동형) |
| Q | 증폭 | echoing_ruin | 충전 +1(행동형) / 최종 피해 -25% |
| E BloodRoar | 변형 | swift_howl | 이동속도 버프 +10% 부여(행동형) |
| E | 변형 | frenzied_howl | 공격속도 버프 +12%p 부여(행동형) |
| E | 운용 | enduring_roar | 지속 +40% / 쿨타임 +25% |
| E | 운용 | rapid_roar | 지속 -30% / 쿨타임 -30% |
| E | 증폭 | overwhelming_roar | 버프 강도 +50% / 지속 -25% |
| E | 증폭 | warding_roar | 방어 버프 F+10(행동형) / 버프 강도 -20% |
| R ExecutionSpin | 변형 | wide_arc | 반경 +30% / 피해 -15% |
| R | 변형 | tight_arc | 반경 -20% / 피해 +20% |
| R | 운용 | rapid_cycle | 회전 주기 -20% / 지속 -25% (행동형) |
| R | 운용 | enduring_cycle | 지속 +30% / 회전 중 이동 -30% (행동형) |
| R | 증폭 | executioners_edge | 최종 피해 +35% / 쿨타임 +30% |
| R | 증폭 | elite_hunter | 엘리트 피해 +40%(행동형) / 최종 피해 -15% |

증폭의 "최종 피해"는 DamageCalculator 공식 이후 곱해지는 별도 축(FinalDamageMultiplier)이라 레벨 50 AttackPower 성장과 무관하게 표기 증가율이 유지된다.

## 4. 드롭 프로필 5종 (계획서 6·7장 시작값)

에셋: `Assets/_Project/ScriptableObjects/Balance/DropProfiles/DropProfile_*.asset`. 희귀도 선택과 아이템 선택은 분리(빈 등급은 아래 등급으로 강하). 적/스포너 주입(`LootDropper.Configure`)은 4단계.

| 프로필 | 장비 게이트 | C/M/R/Relic 가중치 | 룬 게이트 |
|---|---:|---|---:|
| EarlyNormal | 1.0% | 800/180/18/2 | 0.10% |
| MidNormal | 1.5% | 650/300/45/5 | 0.20% |
| LateNormal | 2.5% | 500/350/130/20 | 0.40% |
| Elite | 12% | 200/420/330/50 | 4% |
| Boss | 100% | 0/0/850/150 | 20% |

## 5. 경험치·해금 변경값

- `Progression_Default`: maxLevel 50, baseXpToNext 20, xpGrowthPerLevel 6 (총 8,036 XP, 49P)
- 적 XP: HollowThrall 6, RotHound 6, EmberCrawler 8, BoneArcher 10, AshCaster 11, GraveBrute 14, CursedCaptain 28, BurningWarden 32, 보스 150
- `SkillTree_AshboundBerserker`: Q/E/R `unlockedByDefault=1` (시작부터 사용)
- 첫 클리어 보너스(초반15/중간25/엘리트50/보스300)는 원장(`FirstClearProgress`)과 세이브 필드만 구현 — 방 트리거·수치 연결은 2단계

## 6. 세이브 additive 필드 (version 1 유지)

`purchasedPassiveIds: string[]`, `ownedRunes: {runeId, count}[]`, `equippedRunes: {skillSlot 0~2, family 0~2, runeId}[]`, `firstClearRoomIds: string[]`. 미사용 패시브 포인트는 저장하지 않고 `(레벨-1) − 구매 비용 합계`로 재계산. 알 수 없는 ID·잠긴 슬롯은 예외 없이 건너뛰고 룬은 인벤토리 유지.
