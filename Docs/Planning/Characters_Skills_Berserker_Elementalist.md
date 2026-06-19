# 캐릭터/스킬 - 버서커/원소술사

> 본 문서는 **기획(Planning) 전용**이다. 코드/씬/프리팹/에셋을 수정하지 않는다.
> 대상 클래스: Ashbound Berserker(애시바운드 버서커), Ember Arcanist(엠버 아카니스트, 본 문서에서 "원소술사"로 통칭).
> 스코프 기준: **안정적 데모(stable demo)** 목표. Docs/00 린(lean) MVP, Docs/12 결정 로그, 그리고 9개 문서 공용 스파인(spine)과 일관성을 유지한다.

---

## 0. 표기 규칙 및 사실 분류

본 문서는 정보를 세 단계로 명확히 구분한다.

| 분류 | 의미 | 출처 |
| --- | --- | --- |
| 확인된 사실 | 리포 파일을 직접 읽어 검증한 내용 | 감사(audit) 베이스라인, `SkillData.cs` / `SkillKind.cs` / `SkillTreeData.cs` 직접 확인 |
| 가정 | 합리적 추정(밸런스 수치, 신규 스킬 동작 세부) | 작성자 판단, 스파인 정렬 |
| 확인 필요 | 이번 세션에 결정 불가(Unity MCP 부재로 인스펙터 값/에셋 실체 확인 불가) | 후속 확인 항목 |

> 첫 등장 영문 기술 용어는 한국어 풀이를 괄호로 병기한다. 예: 정렬(Y-sort), 강체 물리(Rigidbody2D).

### 확인된 사실 (코드 직접 확인)

| 항목 | 확인 내용 |
| --- | --- |
| `SkillKind` enum | 현재 6개 값 존재: `MeleeBox=0`, `AoeCircle=1`, `Dash=2`, `SelfBuff=3`, `Projectile=4`, `AoeAtCursor=5`. 주석에 "새 kind는 끝에 추가(append only)"로 명시 |
| `SkillData` 필드 | `damage`, `cooldown`, `range`, `attackWidth`, `skillKind`, `damageMultiplier`, `radius`, `dashDistance`, `buffAttackPower`, `buffDuration`, `projectileSpeed`, `projectileCount`, `projectileSpread`. 이름/설명은 **로컬라이즈 키**(`skillNameKey`/`skillDescKey`)만 저장(가시 텍스트 금지) |
| 데이터 주도 구조 | `SkillData`는 `[CreateAssetMenu]` ScriptableObject. 신규 스킬 = **새 에셋 1개 + 인스펙터 값**, 코드 변경 없이 다수 생성 가능 |
| `SkillTreeData` | 클래스당 트리 = `SkillNode` 리스트(스킬 해금) + 각 노드의 `Enhancement` 리스트(강화). 구매 상태는 런타임 `SkillTreeModel`에 저장, 에셋에 저장 안 함 |
| `SkillEnhancementEffect` enum | 8종: `DamagePercent`, `CooldownReductionPercent`, `RangePercent`, `WidthPercent`, `RadiusPercent`, `DashDistancePercent`, `BuffPowerPercent`, `BuffDurationPercent` (append only 명시) |
| 시전 입력 | 기본공격 = 좌클릭(`PlayerAttack`), 액티브 스킬 = Q/E/R(`SkillCaster`). 클래스 전환은 `PlayerController.SetClass()` 단일 컨트롤러 방식 |
| 풀링(pooling) | `ProjectilePool`, `DamageTextPool` 존재. 투사체는 풀에서 재사용 |
| 현재 사운드 | `AudioManager` 6 SFX 슬롯 **전부 비어있음**(게임 무음), BGM 훅 없음 |
| 클래스 보유 스킬 | 버서커 4액티브 + 12노드 트리, 원소술사 4액티브 + 12노드 트리 (각 트리 = 해금 4 + 강화 8) |

---

## 1. 두 클래스 차별화 컨셉 — 왜 손맛이 달라야 하는가

데모에서 **2개 클래스만** 제공하므로(나머지 4 캐릭터는 후속), 두 클래스가 "같은 게임을 두 번 하는 느낌"이 되면 데모 리플레이 가치가 0이 된다. 위시리스트 전환을 노리는 Next Fest 데모에서 **클래스 손맛 차이는 핵심 셀링 포인트**다.

### 1.1 차별화 축 (가정 기반 설계, 코드 동작은 확인된 사실)

| 축 | Ashbound Berserker | Ember Arcanist |
| --- | --- | --- |
| 핵심 거리 | 근접(melee), 적과 붙어 싸움 | 원거리(ranged), 거리 유지 |
| 기본 공격 형태 | `MeleeBox` 방향성 박스 | `Projectile` 직선 투사체 |
| 체력(확인된 사실) | 약 140 HP(고체력 탱키) | 약 100 HP(저체력 글래스캐넌) |
| 손맛 키워드 | 무게감, 충격, 진입-폭발 | 시야, 견제, 위치 선정 |
| 생존 방식 | 맞으면서 버팀 + 피해 감소(신규 `Ironhide Bulwark`) | 안 맞기(신규 이동기 `Veil Blink`로 회피) |
| 자원 운용(가정) | 쿨다운 회전 중심, 자원 게이지 없음 | 쿨다운 회전 중심, 자원 게이지 없음 |
| 리스크 프로필 | 진입 후 한방, 빠지기 어려움 | 빠지기 쉬우나 한 번 잡히면 죽음 |
| 카메라 연출(가정) | 강한 `CameraShake`, `HitFlash` 큰 진동 | 투사체 궤적/폭발 VFX 중심, 약한 진동 |

### 1.2 설계 의도 (가정)

| 의도 | 설명 |
| --- | --- |
| 진입 vs 견제 | 버서커는 `Ruin Leap`(돌진)으로 **들어가는** 클래스, 원소술사는 `Veil Blink`(신규 순간이동)으로 **빠지는** 클래스. 같은 "이동기" 슬롯이지만 정반대 의도 |
| 한방 vs 지속 | 버서커 궁극 `Cataclysm Slam`은 단일 대형 강타+스턴(임팩트형), 원소술사 궁극 `Cataclysm Comet`은 지정 폭격(컨트롤형). 둘 다 신규지만 손맛이 갈림 |
| 생존 공백 메우기 | **현재 두 클래스 모두 순수 생존기/회피기 부재**가 데모 최대 공백. 버서커=피해감소, 원소술사=순간이동으로 각자 정체성에 맞는 생존 수단을 신규 추가 |

> **확인 필요**: 위 HP 외 구체 밸런스 수치(데미지/쿨다운/사거리)는 인스펙터 값을 읽지 못해 미확정. 본 문서의 수치는 전부 **목표(target)/가정**으로 표기한다.

---

## 2. 버서커(Ashbound Berserker) 스킬 표

스파인 `berserkerSkills` 기준. 슬롯 6분류(기본/주력/광역/이동·회피/방어·생존/궁극).

### 2.1 슬롯 구성 및 기존/신규 표시

| 슬롯 | 스킬명 | 입력(가정) | 역할 | 기존/신규 | `SkillKind`(가정) | 비고 |
| --- | --- | --- | --- | --- | --- | --- |
| 기본 공격 | Ash Cleave | 좌클릭 | 기본 근접 박스 타격 | 기존 | `MeleeBox` | 그대로 유지 |
| 주력 공격 | Execution Spin | R→재배치 | 광역 회전 베기(주력 딜) | 기존 | `AoeCircle` | 기존 R을 주력 딜로 재배치 |
| 광역(AoE) | Blood Roar | E | 자버프(공/방 상승) | 기존 | `SelfBuff` | 광역 버프 역할 유지. 순수 AoE 딜은 컷라인 선택 |
| 이동/회피 | Ruin Leap | Q | 돌진 + 착지 AoE | 기존 | `Dash` | 진입기로 유지(벽 인식 대시 검증됨) |
| 방어/생존 | **Ironhide Bulwark** | (신규 슬롯) | 단시간 피해 감소/넉백 면역 | **신규** | `SelfBuff` 확장 | 생존기 부재 보완. 타임드 버프 시스템 재사용 |
| 궁극기 | **Cataclysm Slam** | (신규 슬롯) | 대형 광역 강타 + 스턴 | **신규** | `AoeCircle` + 상태이상 | 궁극급 임팩트 보완. `AreaTelegraph`/AoE 박스 재사용 |

### 2.2 입력 슬롯 재배치 리스크 (확인 필요)

| 사안 | 내용 | 분류 |
| --- | --- | --- |
| 입력 키 수 | 현재 액티브 슬롯은 Q/E/R 3개 + 좌클릭. 슬롯 6분류는 **키 4개 초과** | 확인된 사실(입력 3키) |
| 신규 2슬롯 키 배정 | `Ironhide Bulwark`/`Cataclysm Slam`을 어떤 키에 둘지 미정(예: F/Space, 또는 스킬 트리 해금형 교체) | 확인 필요 |
| 트리 노드 수 영향 | 액티브가 6개가 되면 기존 12노드 트리(해금4+강화8) 구조와 충돌 가능 | 가정/확인 필요 |

> **권장(가정)**: 데모 안정성을 위해 입력 슬롯은 **좌클릭 + Q/E/R + 신규 2키(예: Space=생존, F=궁극)**로 고정하고, `SkillCaster`에 슬롯 enum을 추가하는 최소 확장만 한다. 키 리바인드 UI는 데모 범위 밖(컷).

---

## 3. 원소술사(Ember Arcanist) 스킬 표

스파인 `elementalistSkills` 기준. 동일 6슬롯 구성.

### 3.1 슬롯 구성 및 기존/신규 표시

| 슬롯 | 스킬명 | 입력(가정) | 역할 | 기존/신규 | `SkillKind`(가정) | 비고 |
| --- | --- | --- | --- | --- | --- | --- |
| 기본 공격 | Ember Bolt | 좌클릭 | 기본 투사체 | 기존 | `Projectile` | `ProjectilePool` 그대로 유지 |
| 주력 공격 | Cinder Storm | R→재배치 | 5발 부채꼴 투사체(주력 딜) | 기존 | `Projectile`(count 5, spread) | 기존 R을 주력 딜로 재배치 |
| 광역(AoE) | Ashfall Circle | Q | 커서 지정 광역 낙하 | 기존 | `AoeAtCursor` | 핵심 AoE 유지 |
| 이동/회피 | **Veil Blink** | (신규 슬롯) | 단거리 순간이동 회피 | **신규** | `Dash` 변형(무딜) | 현재 원소술사 이동기 전무. 데모 생존 필수 |
| 방어/생존 | Veil Nova | E | 자기 중심 광역 + 밀쳐내기/보호 | 기존 | `AoeCircle` | 거리벌리기/방어 역할로 유지 |
| 궁극기 | **Cataclysm Comet** | (신규 슬롯) | 대형 단일 지점 폭격 광역 | **신규** | `AoeAtCursor` 확장 | `Ashfall Circle` 로직 확장으로 저비용 |

### 3.2 신규 스킬 동작 정의 (가정)

| 스킬 | 의도된 동작(가정) | 재사용 베이스(확인된 사실) | 확장 필요 여부 |
| --- | --- | --- | --- |
| Veil Blink | 조준 방향으로 짧은 순간이동, **데미지 없음**, 무적 프레임 짧게 | `Dash`(이동 로직) | "데미지 없는 Dash" 표현 가능 여부 확인 필요(아래 5장) |
| Cataclysm Comet | 커서 지점에 큰 반경/큰 데미지 단일 낙하, 약간의 시전 딜레이 | `AoeAtCursor` | 기존 kind로 표현 가능(반경/데미지 수치만 큼) |

---

## 4. 스킬별 필요 에셋 분리 표

각 스킬을 데모 품질로 완성하려면 아래 에셋 카테고리가 채워져야 한다. **현재 전부 플레이스홀더/미존재**(특히 SFX 6슬롯 비어있음=무음, 애니메이션 Animator 없음)이므로 신규 제작 비용으로 잡는다.

### 4.1 에셋 카테고리 정의

| 카테고리 | 내용 | 현재 상태(확인된 사실) |
| --- | --- | --- |
| 스킬 아이콘 | HUD/트리/쿨다운 UI용 정적 아이콘 | 미확인(확인 필요), 플레이스홀더 추정 |
| 시전 애니메이션 | 캐릭터 시전 모션(Animator clip) | **Animator 없음** — 신규 |
| 이펙트 VFX | 스킬 시각 효과(파티클/스프라이트 시퀀스) | 미확인, 사실상 신규 |
| 사운드 SFX | 시전/타격 사운드 | **6슬롯 전부 비어있음(무음)** — 신규 |
| 투사체/히트박스 | 투사체 프리팹 또는 히트박스 형상 | `ProjectilePool` 존재(로직), 아트는 플레이스홀더 |
| 쿨다운 UI | HUD 스킬바 쿨다운 표시 | 스킬바 HUD 존재, 신규 슬롯용 칸 추가 필요 |
| 데미지·상태이상 데이터 | `SkillData` 인스펙터 값 + 상태이상 정의 | `SkillData` 구조 존재, 상태이상(스턴/넉백) 데이터 경로 확인 필요 |

### 4.2 버서커 스킬 × 에셋 매트릭스

| 스킬 | 아이콘 | 시전 애니 | VFX | SFX | 투사체/히트박스 | 쿨다운 UI | 데미지·상태이상 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Ash Cleave | 필요 | 베기 모션 | 베기 슬래시 | 베기음 + 타격음 | 근접 박스(`MeleeBox`) | 기존 칸 | 데미지만 |
| Execution Spin | 필요 | 회전 모션 | 회전 잔상 | 회전음 + 다중타격음 | 원형 AoE(`AoeCircle`) | 기존 칸 | 데미지(다단) |
| Blood Roar | 필요 | 포효 모션 | 버프 오라 | 포효음 | 없음(자버프) | 기존 칸 | 버프(공/방), 무피해 |
| Ruin Leap | 필요 | 도약/착지 | 착지 충격파 | 도약음 + 착지음 | 착지 AoE(`Dash`) | 기존 칸 | 착지 데미지 |
| **Ironhide Bulwark**(신규) | 신규 | 방어 자세 | 방어막 셰이더/오라 | 방어 가동음 | 없음(자버프) | **신규 칸** | 피해감소%·넉백면역(상태) |
| **Cataclysm Slam**(신규) | 신규 | 대형 내려치기 | 대형 충격파 + 균열 | 임팩트 굉음 | 대형 AoE + `AreaTelegraph` | **신규 칸** | 대데미지 + 스턴(상태) |

### 4.3 원소술사 스킬 × 에셋 매트릭스

| 스킬 | 아이콘 | 시전 애니 | VFX | SFX | 투사체/히트박스 | 쿨다운 UI | 데미지·상태이상 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Ember Bolt | 필요 | 시전 모션 | 투사체 궤적 | 발사음 + 명중음 | 투사체 1발(`Projectile`) | 기존 칸 | 데미지만 |
| Cinder Storm | 필요 | 광역 시전 | 5궤적 부채꼴 | 다중 발사음 | 투사체 5발 부채꼴 | 기존 칸 | 데미지(다발) |
| Ashfall Circle | 필요 | 지정 시전 | 커서 낙하 폭발 | 낙하음 + 폭발음 | 커서 AoE(`AoeAtCursor`) | 기존 칸 | 데미지 |
| **Veil Blink**(신규) | 신규 | 점멸 모션 | 점멸 입자(in/out) | 점멸음 | 이동 로직(`Dash` 변형) | **신규 칸** | 무피해, 짧은 무적(가정) |
| Veil Nova | 필요 | 폭발 시전 | 자기중심 노바 | 노바음 | 자기중심 AoE(`AoeCircle`) | 기존 칸 | 데미지 + 넉백(상태) |
| **Cataclysm Comet**(신규) | 신규 | 대형 지정 시전 | 대형 운석 낙하 | 낙하 굉음 | 대형 커서 AoE(`AoeAtCursor`) | **신규 칸** | 대데미지 |

### 4.4 신규 스킬 4종 에셋 우선순위 (가정)

| 스킬 | 데이터/로직 비용 | 아트/오디오 비용 | 종합 우선순위 | 근거 |
| --- | --- | --- | --- | --- |
| Ironhide Bulwark | 저(타임드 버프 재사용) | 중(셰이더/오라) | P0 | 생존 공백 즉시 해소 |
| Veil Blink | 저~중(`Dash` 변형) | 저(점멸 입자) | P0 | 원소술사 생존 필수, 손맛 차별 핵심 |
| Cataclysm Slam | 저(AoE 재사용) | 고(대형 연출) | P1 | 임팩트 큼, 아트 병목 |
| Cataclysm Comet | 저(`AoeAtCursor` 확장) | 고(대형 연출) | P1 | 임팩트 큼, 아트 병목 |

---

## 5. 데이터 구조 — 기존 ScriptableObject로 신규 스킬 표현 가능한가

### 5.1 기존 구조 준수 원칙 (확인된 사실)

신규 스킬 4종은 **새 스크립트를 만들지 않고** 기존 경로를 따른다.

| 구성요소 | 역할 | 신규 스킬 처리 |
| --- | --- | --- |
| `SkillData`(ScriptableObject) | 스킬 1개 정의(데미지/쿨다운/사거리/kind/버프/투사체) | 신규 스킬마다 에셋 1개 추가 |
| `SkillKind`(enum) | `SkillCaster`의 실행 분기 | 가능하면 기존 값 재사용, 부족 시 **append-only**로 신규 값 추가 |
| `SkillTreeData` | 클래스 트리(해금 노드 + 강화 노드) | 신규 스킬 노드/강화 노드 추가 |
| `SkillTreeModel` | 런타임 구매 상태 | 변경 불필요(데이터 주도) |

### 5.2 신규 스킬의 `SkillKind` 표현 가능성 판정

| 신규 스킬 | 목표 동작 | 기존 kind로 가능한가 | 판정 | 비고 |
| --- | --- | --- | --- | --- |
| Ironhide Bulwark | 피해감소%·넉백면역(데미지 0) | `SelfBuff`는 **공격력 버프 전용**(`buffAttackPower`). 피해감소/면역 필드 없음 | **확장 필요** | `SelfBuff`에 "피해감소%·CC면역" 필드 추가 또는 신규 kind `DefensiveBuff` 추가 |
| Veil Blink | 순간이동, 데미지 0, 무적 | `Dash`는 이동 + **착지 AoE 데미지 포함** | **부분 확장 또는 데이터 우회** | `radius=0`/`damage=0`으로 무딜 Dash 흉내 가능(가정). 무적 프레임은 신규 필드 필요 |
| Cataclysm Slam | 대형 AoE + 스턴 | `AoeCircle`로 데미지/반경은 표현. **스턴은 상태이상 필드 없음** | **확장 필요** | 스턴/넉백 적용 경로(상태이상 데이터) 추가 필요 |
| Cataclysm Comet | 대형 커서 낙하 | `AoeAtCursor`로 완전 표현(반경/데미지만 큼) | **확장 불필요** | 기존 kind로 그대로 가능 |

### 5.3 권장 확장안 (가정, 최소 침습)

| 확장 항목 | 방식 | 침습도 | 비고 |
| --- | --- | --- | --- |
| 방어 버프 | `SkillData`에 `damageReductionPercent`, `ccImmune`(bool), `iFrameSeconds` 필드 추가하고 `SelfBuff` 처리에서 읽기 | 낮음 | 기존 `SelfBuff` 분기 확장. Ironhide/Veil Blink 무적 둘 다 커버 |
| 상태이상(스턴/넉백) | `SkillData`에 `stunSeconds`, `knockbackForce` 필드 추가, 히트 처리에서 적용 | 중간 | Cataclysm Slam, Veil Nova 넉백 커버. 적 측 스턴/넉백 수신 로직 확인 필요 |
| 신규 kind 여부 | 가능한 한 기존 6 kind로 처리하고 **필드 추가**로 해결. 신규 kind는 정말 필요할 때만 append | 낮음 | `SkillKind`/`SkillEnhancementEffect` 모두 "append only" 주석 준수 |
| 무딜 Dash | `Veil Blink`는 `Dash` + `damage=0`/`radius=0.1`로 데이터 우회(코드 무변경) 우선 시도 | 매우 낮음 | 무적이 꼭 필요하면 `iFrameSeconds`만 추가 |

> **확인 필요**:
> 1) 적 컨트롤러(`EnemyController`)에 **스턴/넉백 수신 경로**가 있는지(없으면 상태이상은 신규 시스템).
> 2) `SkillCaster`가 슬롯을 어떻게 매핑하는지(신규 2슬롯 추가 시 분기 수정 범위).
> 3) `Dash`의 착지 데미지를 `damage=0`으로 끄면 의도대로 무딜이 되는지(인스펙터/플레이 확인).

### 5.4 스킬 트리 — 현재 12노드 구성 (확인된 사실 + 가정)

각 클래스 트리 = **해금 노드 4 + 강화 노드 8 = 12노드**(확인된 사실: "4 unlock + 8 enhancement"). 강화는 `SkillEnhancementEffect` 8종 중 선택하여 % 적용.

#### 버서커 12노드 (가정 매핑, 영문 식별자 예시)

| # | 노드 | 유형 | 대상 스킬 | 효과(가정) | `SkillEnhancementEffect` |
| --- | --- | --- | --- | --- | --- |
| 1 | `berserker.ash_cleave` | 해금(기본, 기본해금) | Ash Cleave | 좌클릭 기본 | - |
| 2 | `berserker.ruin_leap` | 해금 | Ruin Leap | Q 해금 | - |
| 3 | `berserker.blood_roar` | 해금 | Blood Roar | E 해금 | - |
| 4 | `berserker.execution_spin` | 해금 | Execution Spin | R 해금 | - |
| 5 | `berserker.ash_cleave.damage` | 강화 | Ash Cleave | +데미지% | `DamagePercent` |
| 6 | `berserker.ash_cleave.width` | 강화 | Ash Cleave | +폭% | `WidthPercent` |
| 7 | `berserker.ruin_leap.distance` | 강화 | Ruin Leap | +돌진거리% | `DashDistancePercent` |
| 8 | `berserker.ruin_leap.radius` | 강화 | Ruin Leap | +착지반경% | `RadiusPercent` |
| 9 | `berserker.blood_roar.power` | 강화 | Blood Roar | +버프력% | `BuffPowerPercent` |
| 10 | `berserker.blood_roar.duration` | 강화 | Blood Roar | +버프지속% | `BuffDurationPercent` |
| 11 | `berserker.execution_spin.damage` | 강화 | Execution Spin | +데미지% | `DamagePercent` |
| 12 | `berserker.execution_spin.cdr` | 강화 | Execution Spin | -쿨다운% | `CooldownReductionPercent` |

#### 원소술사 12노드 (가정 매핑)

| # | 노드 | 유형 | 대상 스킬 | 효과(가정) | `SkillEnhancementEffect` |
| --- | --- | --- | --- | --- | --- |
| 1 | `arcanist.ember_bolt` | 해금(기본, 기본해금) | Ember Bolt | 좌클릭 기본 | - |
| 2 | `arcanist.ashfall_circle` | 해금 | Ashfall Circle | Q 해금 | - |
| 3 | `arcanist.veil_nova` | 해금 | Veil Nova | E 해금 | - |
| 4 | `arcanist.cinder_storm` | 해금 | Cinder Storm | R 해금 | - |
| 5 | `arcanist.ember_bolt.damage` | 강화 | Ember Bolt | +데미지% | `DamagePercent` |
| 6 | `arcanist.ember_bolt.range` | 강화 | Ember Bolt | +사거리% | `RangePercent` |
| 7 | `arcanist.ashfall_circle.radius` | 강화 | Ashfall Circle | +반경% | `RadiusPercent` |
| 8 | `arcanist.ashfall_circle.cdr` | 강화 | Ashfall Circle | -쿨다운% | `CooldownReductionPercent` |
| 9 | `arcanist.veil_nova.radius` | 강화 | Veil Nova | +반경% | `RadiusPercent` |
| 10 | `arcanist.veil_nova.damage` | 강화 | Veil Nova | +데미지% | `DamagePercent` |
| 11 | `arcanist.cinder_storm.damage` | 강화 | Cinder Storm | +데미지% | `DamagePercent` |
| 12 | `arcanist.cinder_storm.cdr` | 강화 | Cinder Storm | -쿨다운% | `CooldownReductionPercent` |

> **확인 필요**: 위 노드 id/배치는 가정이다. 실제 `SkillTree_*` 에셋의 `nodeId`/강화 구성은 미확인(인스펙터 확인 필요).
>
> **신규 스킬과 트리 충돌**: 신규 4스킬(생존/궁극)을 트리에 넣으면 12노드 → 더 늘어난다. 데모 안정성을 위해 **신규 스킬은 기본 해금(트리 외)**으로 두고 트리 12노드 구성을 유지하는 안을 권장(가정). 트리 확장은 컷라인 검토 대상.

---

## 6. 향후 6캐릭터 확장 구조 (나머지 4 캐릭터는 후속)

> 확인된 사실: 단일 `PlayerController`가 `PlayerClassData`를 읽고 `SetClass()`로 런타임 교체. **클래스별 컨트롤러 스크립트가 없음**(좋은 구조). 따라서 신규 클래스 = **새 데이터 에셋 묶음**이지 새 코드가 아니다.

### 6.1 5클래스 로드맵 정렬 (Docs/02, CLAUDE.md 클래스 스코프)

| 클래스 | 영문 | 데모 스코프 | 역할(가정) | 비고 |
| --- | --- | --- | --- | --- |
| 애시바운드 버서커 | Ashbound Berserker | **데모 포함** | 근접 탱키 | 본 문서 대상 |
| 엠버 아카니스트 | Ember Arcanist | **데모 포함** | 원거리 캐스터 | 본 문서 대상 |
| 베일 헌트리스 | Veil Huntress | 스트레치(시간 허용 시) | 원거리 기동 | 데모 필수 아님 |
| 던워든 | Dawnwarden | EA 로드맵 | (후속) | 데모 외 |
| 손바인더 | Thornbinder | EA 로드맵 | (후속) | 데모 외 |

> **스코프 주의(CLAUDE.md 강제 규칙)**: 승인된 데모 클래스 = 2개(버서커/아카니스트). **신규 플레이어 클래스를 명시적 오너 승인 없이 구현 금지.** 본 6장은 "확장 구조 설계"일 뿐 구현 지시가 아니다.

### 6.2 클래스 1개 추가에 필요한 데이터 묶음 (확장 템플릿, 가정)

| 항목 | 신규 에셋 | 코드 변경 | 비고 |
| --- | --- | --- | --- |
| `PlayerClassData` | 1개 | 없음 | HP/스탯/시작 스킬 정의 |
| `SkillData` | 약 6개(6슬롯) | 없음(기존 kind 재사용 시) | 기존 6 kind로 대부분 커버 |
| `SkillTreeData` | 1개(12노드) | 없음 | 해금4+강화8 패턴 복제 |
| 신규 `SkillKind` | 0~소수 | append only | 정말 새 동작일 때만 |
| 로컬라이즈 키 | 스킬명/설명 키 다수 | 없음 | en/ko 우선, ja/zh 폴백 |
| 아트/오디오 | 클래스 스프라이트 + 스킬 VFX/SFX | 없음 | **진짜 병목**(아트) |

### 6.3 확장 성립 조건 (가정)

| 조건 | 설명 |
| --- | --- |
| kind 추상화 유지 | 모든 스킬이 `SkillKind` + `SkillData` 필드로 표현되어야 신규 클래스가 코드 0으로 추가됨. 신규 클래스가 "특수 동작 1개"를 요구하면 kind를 append하되 기존 클래스 동작은 불변 |
| 트리 패턴 고정 | 모든 클래스 트리를 "해금4 + 강화8 = 12" 패턴으로 통일하면 트리 UI/모델이 클래스 무관하게 재사용됨 |
| 상태이상 데이터화 | 5.3의 상태이상 필드를 데이터로 만들어두면, 신규 클래스가 스턴/슬로우/넉백을 코드 없이 조합 가능 |
| 아트 단가 우선 | 신규 클래스의 실제 비용은 데이터가 아니라 아트. 픽셀 4방향 파이프라인(스파인 artDirection)이 확립돼야 EA에서 클래스 양산 가능 |

---

## 7. 기존 결정과의 충돌 및 권장 결정 (요약)

본 문서 범위에서 스파인의 scopeReconciliation과 직접 닿는 부분만 발췌한다.

| 충돌/리스크 | 본 문서 영향 | 권장(스파인 정렬) | 컷라인 |
| --- | --- | --- | --- |
| 신규 스킬 4종이 상태이상 시스템을 요구 | 적 측 스턴/넉백 수신이 없으면 신규 주요 시스템 | `SkillData` 필드 추가 + 최소 수신 경로만. 풀 상태이상 시스템은 EA | A/B |
| 입력 슬롯 6개 vs 현재 3키 | `SkillCaster` 슬롯 확장 필요 | 키 2개 고정 추가, 리바인드 UI는 컷 | B |
| 트리 12노드 vs 신규 스킬 | 트리 비대화 | 신규 스킬은 기본 해금(트리 외) 유지 권장 | B |
| 무음(SFX 6슬롯 비어있음) | 모든 스킬 SFX 신규 | 라이선스 SFX 팩 소싱, 콘텐츠 락 전 필수 | C |
| 아트 병목(VFX/애니 전부 신규) | 궁극 2종 연출 비용 큼 | 픽셀 4방향, 컷라인 B 채택 | B/C |

> 상세 컷라인 정의(A/B/C)와 주차별 일정은 공용 스파인 및 컷라인 문서를 따른다. **본 문서는 안정 데모 우선이며, 야심 항목은 위 표에서 컷라인으로 명시했다.**

---

## 완료 기준

본 문서(캐릭터/스킬 기획 영역)가 "완료"로 간주되는 조건.

| # | 완료 기준 | 상태 |
| --- | --- | --- |
| 1 | 두 클래스의 손맛 차별화 컨셉이 축/의도 표로 정의됨 | 충족 |
| 2 | 버서커 6슬롯 스킬 표가 기존/신규 표시와 함께 작성됨 | 충족 |
| 3 | 원소술사 6슬롯 스킬 표가 기존/신규 표시와 함께 작성됨 | 충족 |
| 4 | 스킬 12종 전부 7개 에셋 카테고리로 분리된 매트릭스가 작성됨 | 충족 |
| 5 | 신규 4스킬이 기존 `SkillKind`로 표현 가능한지 스킬별로 판정됨 | 충족 |
| 6 | 두 클래스의 현행 4스킬 + 12노드 트리가 명시됨 | 충족(노드 매핑은 가정, 실제 에셋 검증은 확인 필요) |
| 7 | 6캐릭터 확장 구조(데이터 묶음 템플릿 + 성립 조건)가 작성됨 | 충족 |
| 8 | 확인된 사실 / 가정 / 확인 필요가 명확히 분리됨 | 충족 |
| 9 | 기존 결정 충돌 + 컷라인 연결이 명시됨 | 충족 |

> 미충족(확인 필요)으로 남는 항목: 실제 인스펙터 수치, `SkillTree_*` 에셋의 nodeId 구성, 적 측 상태이상 수신 경로, `SkillCaster` 슬롯 매핑. 이들은 다음 액션에서 Unity 확인으로 해소한다.

## 다음 액션

| 순서 | 액션 | 담당/도구 | 산출물 |
| --- | --- | --- | --- |
| 1 | 오너 결정: 신규 스킬 4종을 데모에 포함할지, 트리 외 기본 해금으로 둘지 확정 | 오너 | Docs/12 결정 엔트리 |
| 2 | `SkillCaster` 슬롯 매핑 + 입력 키(좌클릭/Q/E/R + 신규 2키) 실제 코드 확인 | Claude Code(읽기) | 확장 범위 확정 |
| 3 | `EnemyController`에 스턴/넉백 수신 경로 존재 여부 확인 | Claude Code(읽기) | 상태이상 시스템 비용 산정 |
| 4 | `SkillData` 최소 확장안 검토(`damageReductionPercent`/`ccImmune`/`iFrameSeconds`/`stunSeconds`/`knockbackForce`) | Claude Code(설계) | 필드 추가 PR 계획 |
| 5 | 신규 스킬 4종 `SkillData` 에셋 스켈레톤 생성(플레이스홀더 값) | Claude Code | 에셋 4개 |
| 6 | `Veil Blink`를 `Dash`+무딜 데이터 우회로 PoC, 의도대로 무피해 점멸 되는지 플레이 확인 | 오너 Play Mode | 실측 결과 |
| 7 | 스킬 SFX/VFX/아이콘 라이선스 팩 후보 조사(무음 해소) | 오너/소싱 | Docs/16 에셋 라이선스 기록 |
| 8 | 두 클래스 스킬명/설명 로컬라이즈 키 en/ko 초안 작성 | Claude Code | 로컬라이즈 키 목록 |

> 워크플로 케이던스 준수: 슬라이스 → 오너 Play Mode 실측("실측 완료") → 씬/에셋 재검증 → 푸시. 본 기획은 어떤 코드/씬/에셋도 변경하지 않았다.
