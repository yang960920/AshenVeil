# 아트 납품 규격 & 필요 아트 매니페스트 (스프라이트 시트 / Unity 적용)

> 문서 성격: 기획/아트 디렉션 + 납품 규격(planning only). 코드/씬/프리팹/에셋을 변경하지 않는다.
> 기준일: 2026-06-20 · 단일 개발자 · 실질 데드라인 콘텐츠 락(content lock) 2026-09-21.
> 목적: (1) 데모에 **필요한 아트를 한 곳에 수량으로 정리**, (2) **스프라이트 시트를 어떤 형태로 납품해야 Claude Code가 Unity에 바로 적용 가능한지** 규격화, (3) 프로젝트 내 **Character Reference** 활용 정의, (4) **품질 우선 컷라인 원칙** 명문화.
> 형제 문서: 아트 표준 `ArtBible_Isometric_QuarterView.md`, 수급/분류 `AssetPipeline_ComfyUI_Purchased_FreeAssets.md`, 컷라인 `RiskRegister_And_Cutline.md`, 콘텐츠 수량 `ContentMatrix_Maps_Monsters_Bosses.md`, 스킬 에셋 `Characters_Skills_Berserker_Elementalist.md`.

---

## 0. 사실 / 가정 / 확인 필요

| 분류 | 의미 |
|---|---|
| 확인된 사실 | 리포지토리/패키지 직접 확인 |
| 가정 | 컷라인 B 기준 합리적 추정(수량은 목표치, 실측 아님) |
| 확인 필요 | Unity Editor 실측 또는 오너 결정 필요 |

### 0.1 본 문서 작성의 근거가 된 확인된 사실

| 항목 | 확인된 사실 |
|---|---|
| Aseprite 임포터 | **`com.unity.2d.aseprite` 3.0.1 패키지가 manifest에 이미 설치됨** → `.aseprite/.ase` 직접 임포트 + 태그 기반 클립 자동 생성 가능 |
| 2D 패키지 | `com.unity.2d.sprite`, `com.unity.2d.animation` 13.0.2, `com.unity.2d.tilemap` + `tilemap.extras` 6.0.1 설치됨 |
| 현재 아트 | 캐릭터/몬스터/보스/타일 전부 **플레이스홀더(틴티드 사각, Animator 없음, 방향/애니 없음)** — 교체 대상이며 교체 비용 자체는 낮음(아트 제작이 병목) |
| Character Reference | 프로젝트 루트 `Character Reference/`에 PNG 12장 존재(아래 1절) |
| 캐릭터 데이터 | 단일 `Enemy_Base` + `EnemyController.ApplyDefinition` 데이터 주도, 단일 `PlayerController`+`SetClass()` — **아트만 갈아끼우면 됨** |

---

## 1. Character Reference 자산 매핑 (확인된 사실 + 활용 정의)

`Character Reference/`에 다음 12장이 있다(**전부 세로형 프리렌더 키아트/콘셉트 일러스트** — 로고 포함 영웅 정면 포즈).

| 파일 | 정체(확인된 사실) | 데모 연관 |
|---|---|---|
| `광전사.png` | "ASHBOUND BERSERKER" 키아트(흑색 갑옷 + 양날 대형 도끼, 엠버레드 배경) | **데모 클래스 1 = 버서커** |
| `마법사.png` | "EMBER ARCANIST" 키아트(여성 시전자, 적색 마법진, 고딕 드레스) | **데모 클래스 2 = 원소술사** |
| `어쌔신.png` `궁수.png` `성기사.png` `드루이드.png` | 나머지 4 클래스 키아트 | EA 확장 후보(데모 제외) |
| `*_붉은색/금색/초록색/은색/보라색/푸른색.png` | 위 6종의 색 변형 | 팔레트 변형 레퍼런스 |

### 1.1 활용 정의 (핵심)

| 용도 | 사용 여부 | 비고 |
|---|---|---|
| **스타일/팔레트 기준점(anchor)** | ✅ 채택 | 흑색 + 엠버레드/애시 팔레트가 ArtBible 가정과 **이미 정합**. 모든 인게임 아트는 이 무드에 수렴 |
| **Steam 캡슐/키아트 초안 소스** | ✅ 채택 | 이미 캡슐급 품질. 최종 제출 시 로고/문구 손보정만(`AssetPipeline` 캡슐 항목 연결) |
| **클래스 선택 화면 아트 / NPC 초상화 파생 소스** | ✅ 채택 | 버서커/원소술사 초상은 이 2장에서 크롭/리터치, NPC 3인 초상도 같은 무드로 파생 |
| **인게임 쿼터뷰 스프라이트로 직접 사용** | ❌ 금지 | 세로 정면 일러스트라 쿼터뷰 4/8방향 스프라이트가 아님. **실루엣/팔레트 참고만** 하고 인게임 스프라이트는 별도 제작(`ArtBible` 2절 규칙) |

> **확인 필요(오너 결정):** 신규 프롬프트는 "총 6 클래스"이나 `CLAUDE.md`/`Docs/02` 로드맵은 5 클래스(Berserker/Arcanist/Veil Huntress/Dawnwarden/Thornbinder)다. 레퍼런스 6종(어쌔신 포함)이 6클래스 계획과 일치 → 로드맵 클래스명↔레퍼런스 매핑(예: 궁수=Veil Huntress?, 성기사=Dawnwarden?, 드루이드=Thornbinder?, 어쌔신=신규?)은 **EA 범위라 데모에 영향 없음**이지만, 정식화하려면 `Docs/02` 갱신 필요. 데모 작업 범위는 버서커+원소술사 2종으로 불변.

---

## 2. 필요 아트 매니페스트 (컷라인 B 기준 · 수량은 목표/가정)

> 수량은 **컷라인 B**(맵1~6 고품질 + 맵7~9 변형 재사용, 픽셀 4방향) 기준 목표치다. 컷라인 C(맵 4개)면 맵/몬스터/보스 수량이 비례 축소된다. 실제 프레임 수는 `ArtBible` 2.3 프레임 예산 참조.

### 2.1 캐릭터/몬스터/보스 (스프라이트 세트)

| 자산 | 수량(컷B) | 방향 | 동작 세트(데모 필수) | 소스 방식 | 분류 |
|---|---|---|---|---|---|
| 플레이어 클래스 | 2 (버서커/원소술사) | 4방향(Down/Up/Right, Left=미러) · 여유 시 8 | Idle / Walk / Attack / Cast / Death (+Hit는 HitFlash 대체) | 직접+외주 핵심, 레퍼런스 무드 준수 | 신규 |
| 일반 몬스터 | ~30 신규(맵1~6) + 후반 재배치 | 4방향(미러) | Idle / Walk / Attack / Death (원거리·시전형은 Cast) | 구매 픽셀팩 + 리컬러/리타이밍 | 신규 아트(로직은 기존) |
| 보스 | 6 고품질 + 3 재조합(= 9) | 4방향(미러) | Idle / Move / Attack(다수) / Cast / Death + 텔레그래프 연동 | 직접/외주 + ComfyUI 콘셉트 초안 | 신규 아트(BossController 재사용) |

> 맵1 기존 5몬스터 + Veilwarden은 **행동 로직 "이미구성"**이라 위 수량 중 아트 교체분으로 흡수된다(`ContentMatrix` 총량 판정 참조).

### 2.2 타일셋 / 환경

| 자산 | 수량(컷B) | 규격 | 구성 | 소스 |
|---|---|---|---|---|
| 맵 테마 타일셋 | 6 고유 + 3 변형(= 9 테마) | 64×32 2:1 아이소(대형은 128×64) | 바닥/벽/문/기둥/계단/장애물 + 테마 소품 | 구매 아이소팩 + 리컬러, 맵1 우선 |
| 환경 오브젝트/장식 | 테마당 5~10 | 가변(2:1) | 가림(Y-sort) 대상 구조물 | 위와 동일 |
| 블롭 그림자 | 1 공용(크기 스케일) | 타원 PNG | 전 액터 발밑 | 직접(단순) |

### 2.3 UI / 아이콘 / 마케팅

| 자산 | 수량(컷B) | 규격 | 소스 |
|---|---|---|---|
| 스킬 아이콘 | ~12 (2클래스×6스킬) | 정사각 128×128 투명 PNG | ComfyUI 초안 → 리터치(`AssetPipeline`) |
| 스킬트리 노드 표식 | 강화 노드는 스킬 아이콘 + 배지 재사용 | 64×64 배지 | 직접 |
| 아이템 아이콘 | 기존 12 + 확장 ~20 (총 ~30, 가정) | 정사각 128×128 투명 PNG | ComfyUI 초안 → 리터치 |
| NPC 초상화 | 3 (퀘스트/상점/회복) | 세로 초상 512×512급 | Character Reference 파생 → 리터치 |
| Steam 캡슐/헤더/스크린샷/트레일러 | 캡슐 1 + 헤더 1 + 스크린샷 5+ + 트레일러 소재 | Steam 규격 | Character Reference(캡슐) + 인게임 캡처 |

### 2.4 VFX / SFX / BGM (수량 목표)

| 자산 | 수량(컷B, 가정) | 비고 |
|---|---|---|
| 스킬 VFX | 스킬당 시전/투사체/임팩트 ~2~3 → 약 24 | `ProjectilePool`/장판 연출 재사용 |
| 보스 텔레그래프 마커 | 기존 `AreaTelegraph` 재사용 + 보스별 색/모양 | 신규 최소화 |
| 피격/사망 퍼프 | 공용 ~3 | HitFlash 보완 |
| SFX | AudioManager **6 슬롯**(공격/스킬/픽업/레벨업/사망/적사망) + 스킬별 + UI | 현재 전부 비어있음(무음) — 콘텐츠 락 전 필수 |
| BGM | 맵 테마당 1 또는 무드 공유로 ~3~4 트랙 + 마을 1 | 라이선스 팩, `Docs/16` 기록 |

---

## 3. 스프라이트 시트 납품 규격 (Claude Code가 Unity에 바로 적용 가능한 형태)

### 3.1 1순위 권장: `.aseprite` 파일 + 프레임 태그 (가장 편함)

프로젝트에 **Aseprite 임포터(3.0.1)가 이미 설치**되어 있어, 아래 형태로 주시면 제가 Unity에서 **스프라이트 슬라이스 + 애니메이션 클립 + Animator를 자동 생성**합니다(수작업 슬라이싱 불필요).

| 항목 | 규격 |
|---|---|
| 파일 형식 | `.aseprite` 또는 `.ase` (액터 1개당 파일 1개 권장) |
| 프레임 태그(필수) | 동작+방향을 태그로: `idle_down`, `walk_down`, `attack_down`, `cast_down`, `death_down`, … (방향: `down/up/right`; left는 right 미러) |
| 캔버스 | **모든 프레임 동일 크기**(예: 캐릭터 96×96, 소형 몹 64×64, 대형/보스 128×128~256×256) |
| 발 접지/피벗 기준 | 캐릭터 발밑이 캔버스 **하단 중앙(Bottom Center)** 에 오도록 정렬(프레임마다 흔들림 금지) |
| 배경 | 완전 투명(알파). 매트/halo 없음 |
| 레이어 | 병합 가능(임포터가 평탄화). 그림자는 **별도 파일/오브젝트**(스프라이트에 baked 금지) |
| 네이밍 | `{Actor}.aseprite` (예: `Berserker.aseprite`, `Enemy_CryptGnawer.aseprite`, `Boss_Ashmaw.aseprite`) |

### 3.2 2순위 대안: PNG 그리드 스프라이트 시트

Aseprite가 어려우면 PNG 그리드로 주셔도 됩니다(제가 Grid 슬라이스로 임포트).

| 항목 | 규격 |
|---|---|
| 파일 형식 | **PNG, 32bit RGBA(투명)**. JPG·손실압축 금지 |
| 시트 구조 | **동작 1개 = 파일 1개** 권장. 한 시트 안 **행(row)=방향**(위→아래: Down, Up, Right 순 고정), **열(column)=프레임**(왼→오) |
| 셀 크기 | 시트 내 **모든 셀 동일 크기**(예: 96×96). 셀 간 **여백/패딩 0**(Grid By Cell Size 슬라이스 전제) |
| 정렬 | 각 셀 안에서 캐릭터 발밑 = 셀 하단 중앙 고정(프레임 간 위치 점프 금지) |
| 배경 | 완전 투명. 외곽 halo/반투명 잔상 금지 |
| 네이밍 | `{Actor}_{Action}.png` (예: `Berserker_Attack.png`). 방향이 시트에 다 들어가므로 방향은 행으로 구분 |
| 동반 메타(선택, 있으면 더 편함) | TexturePacker `.tpsheet` 또는 Aseprite JSON(Array/Hash) export 동봉 시 자동 슬라이스 정확도↑ |

### 3.3 아이콘 / 타일 / 초상화 납품 규격

| 자산 | 형식 | 규격 |
|---|---|---|
| 스킬/아이템 아이콘 | PNG RGBA(투명), **단일 스프라이트(슬라이스 불필요)** | 정사각 128×128(또는 64의 배수) |
| 아이소 타일 | PNG RGBA, 개별 파일 또는 그리드 시트 | **64×32 2:1 엄수**(대형 128×64). 파일명 `Tile_{Theme}_{Type}` |
| NPC 초상화 | PNG RGBA, 단일 | 세로 512×512급, 대화 UI 프레임 여백 고려 |

---

## 4. Claude Code의 Unity 적용 절차 (납품받으면 제가 이렇게 합니다)

### 4.1 공통 임포트 설정 (픽셀 아트 기준)

| 설정 | 값 | 이유 |
|---|---|---|
| Texture Type | Sprite (2D and UI) | — |
| Filter Mode | **Point (no filter)** | 픽셀 선명도 |
| Compression | **None** | 픽셀 아티팩트 방지 |
| Pixels Per Unit | **32**(타일 64×32 정합) — *Unity 실측 후 확정(확인 필요)* | 스케일 일관성 |
| Mip Maps | Off | 2D 불필요 |
| Generate Physics Shape | Off(콜라이더는 프리팹에서 별도) | 불필요 연산 제거 |

### 4.2 자산별 처리

| 자산 | 절차 |
|---|---|
| `.aseprite` | Aseprite Importer → Import Mode = Animated Sprite → **태그로 Animation Clip + Animator Controller 자동 생성**, 피벗 Bottom Center 지정. 거의 자동 |
| PNG 그리드 시트 | Sprite Mode = **Multiple** → Sprite Editor → Slice = **Grid By Cell Size**(셀 W×H 입력) → Pivot = **Bottom Center**(또는 Custom) → 행별 프레임을 모아 Animation Clip 생성 |
| 아이콘 | Sprite Mode = Single, Pivot Center. UI 슬롯/스킬바에 연결 |
| 타일 | 개별 스프라이트 → Tile 에셋 생성 → Isometric Tile Palette 등록(아이소 Grid) |
| 그림자 | 별도 SpriteRenderer, `Shadow` Sorting Layer 고정(`ArtBible` 5절) |

### 4.3 폴더/네이밍 규칙 (내가 배치하는 위치)

```
Assets/_Project/Art/
  Characters/{ClassName}/      # Berserker, Arcanist
  Enemies/{EnemyName}/
  Bosses/{BossName}/
  Tilesets/{Theme}/            # AshenVeil, Crypt, Mire, ...
  UI/Icons/Skills/  UI/Icons/Items/
  UI/Portraits/
  Effects/                     # VFX 시트
```

> 산출물 연결: 캐릭터/적/보스 스프라이트는 기존 `Enemy_Base`/`Player` 프리팹의 SpriteRenderer+Animator에 연결, 스킬 아이콘은 `SkillData`/스킬바 UI에, 아이템 아이콘은 `ItemData`에, 타일은 일반화된 `MapSetupBuilder` 데이터에 연결한다. (코드 작업은 별도 태스크, 본 문서는 규격만 정의)

---

## 5. 보내면 안 되는 형태 (안티패턴 — 받으면 리터치/반려)

| 안티패턴 | 문제 | 판정 |
|---|---|---|
| 사이드뷰/플랫포머 시트(Jump/WallClimb/Crouch/Slide 중심, 측면 단일 방향) | 쿼터뷰 시점 깨짐 | Prototype Only(데모 미사용) |
| 프레임마다 캔버스 크기/발 위치가 다른 시트 | Y-sort 정렬·접지 깨짐, 떨림 | Needs Retouch |
| 그림자가 스프라이트에 baked | 정렬 시 그림자가 캐릭터와 함께 가려짐 | Needs Retouch |
| JPG/손실압축, 불투명 배경, 알파 halo | 외곽 잔상/아티팩트 | Reject/Retouch |
| 출처/라이선스 미상, AI 사용 미기록 | Steam 제출·분쟁 리스크 | Reject(`Docs/16`/`Docs/17` 기록 필수) |
| 픽셀 밀도/팔레트가 다른 여러 팩 혼용 | 스타일 충돌 | 통일 처리 전 Needs Retouch |

---

## 6. 품질 우선 원칙 (타협의 방향 — 오너 의도 반영)

> **핵심 원칙: 품질은 다이얼이 아니다.** 우리가 줄이는 것은 **(1) 맵 수**와 **(2) 기능 범위(feature scope)** 두 가지뿐이며, **개별 맵·캐릭터·보스·에셋의 완성도(폴리시)는 어떤 컷라인에서도 낮추지 않는다.** "맵 2~3개라도 풀 퀄리티"가 "맵 9개 얕음"보다 항상 우선이다.

이 원칙은 `RiskRegister_And_Cutline.md` §3(최종 품질 방어 전략) / §3-2(절대 보존 원칙)와 정합한다. 즉 컷라인 C(맵 4개) 또는 그 이하 쇼케이스로 줄이는 것은 **실패가 아니라 품질 우선의 정상적 선택**이다.

### 6.1 기능 우선순위 사다리 (먼저 줄이는 순 — 품질 영향 작은 것부터)

| 순위 | 먼저 줄이는 "기능/범위" | 보존되는 품질 |
|---|---|---|
| 1 | 8방향 → 4방향(미러) | 4방향 룩의 완성도 |
| 2 | 후반 맵(7~9) → 기존 타일셋 변형 챌린지 맵 | 맵1~6 각각의 고유 완성도 |
| 3 | 마을 경제: 구매/강화 → EA 이연, 데모는 판매+분해 | 남는 기능의 완성도 |
| 4 | 후반 보스 → 3페이즈→2페이즈/패턴 재조합 | 핵심 보스의 연출 완성도 |
| 5 | ja/zh → 영어 폴백(en/ko만 보장) | en/ko의 번역 품질 |
| 6 | 맵 수 자체 축소(컷라인 C: 4맵, 또는 2~3맵 쇼케이스) | 남는 맵 전부 풀 퀄리티 |
| — | **절대 비대상**: 개별 에셋 폴리시 · 세이브/빌드 안정성 · 무음 해소 · 시점 일관성 · 라이선스/AI 추적 | 항상 보존 |

---

## 완료 기준

| # | 완료 기준 | 분류 |
|---|---|---|
| 1 | Character Reference 12종의 용도(스타일 anchor / 캡슐 / 초상화 소스 / 인게임 직접사용 금지)가 합의됨 | 완료(본 문서) |
| 2 | 필요 아트 매니페스트(캐릭터·몬·보스·타일·아이콘·초상·VFX·SFX·BGM) 수량 목표가 컷라인 B 기준으로 정리됨 | 완료(본 문서) |
| 3 | 스프라이트 시트 납품 규격(1순위 .aseprite+태그 / 2순위 PNG 그리드) 확정 | 완료(본 문서) |
| 4 | Claude Code의 Unity 임포트 절차(설정/슬라이스/피벗/클립/폴더)가 문서화됨 | 완료(본 문서) |
| 5 | 품질 우선 원칙 + 기능 우선순위 사다리가 명문화됨 | 완료(본 문서) |
| 6 | PPU/Pixel Perfect 등 실측값이 Unity에서 확정됨 | 확인 필요(실측) |
| 7 | 6 vs 5 클래스 매핑이 `Docs/02`에 정리됨(EA 범위) | 확인 필요(오너) |
| 8 | 캐릭터 1종 + 타일셋 1세트로 납품→임포트 파이프라인이 1회 검증됨 | 확인 필요(파이프라인 검증) |

## 다음 액션

| 순서 | 액션 | 담당/도구 | 산출물 |
|---|---|---|---|
| 1 | 버서커 1종을 **테스트 납품**(`Berserker.aseprite` + idle/walk/attack/death 태그, down/up/right) | 아트 | 파이프라인 검증 입력 |
| 2 | 위 파일을 Aseprite 임포터로 임포트 → 클립/Animator 자동 생성 검증, 피벗/PPU 실측 확정 | Claude Code + Unity 실측 | 임포트 절차 확정, 완료기준 6·8 해소 |
| 3 | 맵1 아이소 타일셋 1세트(64×32 바닥/벽/기둥/문) 납품 → Tile Palette 등록 | 아트 + Claude Code | 맵1 아이소 전환 입력 |
| 4 | Character Reference에서 버서커/원소술사 + NPC 3 초상 크롭/리터치 | 아트 | 클래스 선택/대화 UI 소스 |
| 5 | 라이선스 픽셀팩(몬스터/타일) 후보를 사이드뷰 배제 규격으로 스크리닝 → `Docs/16` 기록 | 오너/조사 | 소싱 후보 + 라이선스 대장 |
| 6 | 6 vs 5 클래스 매핑 오너 확인 → 필요 시 `Docs/02` 갱신 | 오너 | 로드맵 정합 |

---

> 참고: 본 문서 수량은 컷라인 B 기준 **목표/가정**이며 실측이 아니다. 납품 규격·임포트 절차는 설치된 `com.unity.2d.aseprite` 3.0.1 및 픽셀 4방향(`ArtBible`) 결정과 정합한다.
