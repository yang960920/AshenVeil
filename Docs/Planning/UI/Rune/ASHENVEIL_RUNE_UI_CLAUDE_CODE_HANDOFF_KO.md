# ASHENVEIL 스킬 룬 UI — Claude Code 구현 인계서

작성일: 2026-08-30
대상: Claude Code (구현) → Codex (리뷰)
참고안: `Docs/Planning/UI/Rune/Ashenveil_Rune_UI.dc.html` (Claude Design, 2026-08-30)
상위 계획: `Docs/Planning/ASHENVEIL_PASSIVE_RUNE_PROGRESSION_DIFFICULTY_IMPLEMENTATION_PLAN_KO.md` §6, §10 3단계, §11 우선순위 2
범위: `Ashbound Berserker` 단독 · Q/E/R 스킬당 룬 슬롯 3개(변형·운용·증폭) · 기본 공격 제외 · 신규 액티브 스킬 없음

> **오너용 요약**
> 이 문서는 Claude Design 참고안을 Unity UGUI로 옮길 때 Claude Code가 지켜야 할 해석 규칙, 치수·색상 매핑표, 상태 정의, 모델 연결 방법, 현지화 키, 테스트 항목을 담고 있다. Claude Code에는 아래 "0. 사용법"의 짧은 프롬프트만 붙여 넣으면 된다. 참고안의 예시 스킬 이름·수치·룬 이름은 실제 게임 데이터가 아니므로 그대로 옮기면 안 된다(§3 차이표).

---

## 0. 사용법 — Claude Code에 붙여 넣을 프롬프트

프로젝트 폴더를 연 Claude Code에 아래를 그대로 붙여 넣는다. 슬라이스 1(룬 모델)이 아직 없으면 먼저 §11-A를 보내고, 머지된 뒤 §11-B를 보낸다.

```text
Docs/Planning/UI/Rune/ASHENVEIL_RUNE_UI_CLAUDE_CODE_HANDOFF_KO.md 를 처음부터 끝까지 읽고,
그 문서의 §11-A(룬 데이터·모델 슬라이스)를 수행하세요. CLAUDE.md의 'Before Coding' 형식을
먼저 출력하고 멈춰서 승인을 기다린 뒤 구현하세요. 보고는 한국어로 작성하세요.
```

슬라이스 1이 머지된 뒤:

```text
Docs/Planning/UI/Rune/ASHENVEIL_RUNE_UI_CLAUDE_CODE_HANDOFF_KO.md 를 처음부터 끝까지 읽고,
그 문서의 §11-B(룬 UI 슬라이스)를 수행하세요. 참고안 HTML은 §2의 해석 규칙대로 시각 참고로만
사용하세요. 먼저 "참고안 → UGUI 매핑표"와 CLAUDE.md의 'Before Coding' 형식을 출력하고 멈춰서
승인을 기다린 뒤 구현하세요. 보고는 한국어로 작성하세요.
```

---

## 1. 입력 파일과 읽는 순서

| 순서 | 파일 | 읽는 이유 |
|---|---|---|
| 1 | `CLAUDE.md`, `AGENTS.md` | 보고 형식, Unity 규칙, Git 안전 규칙, 금지 사항 |
| 2 | 이 문서 전체 | 해석 규칙과 매핑표 |
| 3 | `Docs/Planning/ASHENVEIL_PASSIVE_RUNE_PROGRESSION_DIFFICULTY_IMPLEMENTATION_PLAN_KO.md` §6, §11 | 룬 규칙의 원본. 참고안과 다르면 계획서가 우선(§3 차이표 참고) |
| 4 | `Docs/Planning/UI/Rune/Ashenveil_Rune_UI.dc.html` | 시각 참고. `<script type="text/x-dc">` 안의 `slotStyle()`·`renderVals()`에 상태별 색상과 예시 데이터가 있다. `sc-for`, `sc-if`, `{{ }}`는 Claude Design 템플릿 문법이며 `support.js`는 그 런타임이므로 Unity로 옮길 대상이 아니다 |
| 5 | `Assets/_Project/Scripts/UI/UiTheme.cs`, `UiTextSource.cs`, `ItemTooltipUI.cs`, `ItemSlotUI.cs`, `InventoryPanelUI.cs`, `SkillTreeUI.cs`, `SkillBarUI.cs`, `PauseMenuUI.cs` | 기존 UI 관례(토큰, 현지화, 툴팁, 창 열기/닫기, ESC 순서) |
| 6 | `Assets/_Project/Scripts/Editor/InventoryWindowBuilder.cs`, `UiSetupBuilder.cs`, `LocalizationSetupBuilder.cs` | 멱등(idempotent) 빌더 메뉴 패턴, 내장 스프라이트 사용 방식(`UI/Skin/Knob.psd`), 한국어 초안 등록 방식(`KoreanDraft`) |
| 7 | `Assets/_Project/Scripts/Skills/SkillData.cs`, `ResolvedSkill.cs`, `SkillTreeModel.cs`, `Player/SkillCaster.cs`, `Player/PlayerSkillTree.cs`, `Progression/PlayerProgression.cs` | 스킬 카드·비교표의 데이터 원천(`GetSkillForSlot`, `Resolve`, `Level`) |
| 8 | `Assets/_Project/Scripts/Save/SaveData.cs`, `SaveSystem.cs`, `SaveRegistry.cs` | 세이브 필드 추가 방식(버전 1 유지, 리스트 추가) |

---

## 2. 해석 규칙 (필수)

1. **HTML/CSS/JS는 시각·정보 구조 참고다.** 코드를 Unity로 옮기지 않는다. 2026-08-08 Unified UI 작업과 같은 제약을 지킨다: UGUI `Image` / `Button` / `TMP_Text` / `Outline` / `CanvasGroup` 만 사용, 새 셰이더·스프라이트 제작 없음. 원형은 이미 `InventoryWindowBuilder`가 쓰는 내장 스프라이트 `UI/Skin/Knob.psd`로 만든다.
2. **색·간격·서체는 토큰으로.** 역할이 같은 값은 `UiTheme`의 기존 토큰을 쓰고, 참고안에만 있는 값은 `UiTheme`에 `Rune*` 토큰 그룹으로 추가한 뒤 사용한다(§5 표). 숫자를 컴포넌트마다 흩뿌리지 않는다.
3. **참고안의 예시 데이터는 쓰지 않는다.** 스킬 이름·설명·수치·룬 이름·"12 / 20" 같은 숫자는 전부 예시다. 스킬은 `SkillData`·`ResolvedSkill`에서, 룬은 `SkillRuneData`에서, 레벨은 `PlayerProgression.Level`에서 읽는다(§3).
4. **참고안에만 있는 기능은 구현하지 않는다:** 주석 라벨(`annotations`), 캔버스 슬라이더(`characterLevel`, `glowIntensity`), 점선 펄스 1.6s·✕ 흔들림 같은 연출(선택 사항, §7), "획득 — 잿불 회랑" 같은 획득처 문구(데이터 없음).
5. **눈에 보이는 문자열은 전부 현지화 키.** 영어가 원문이며 한국어는 참고안 문구를 초안으로 등록한다(§9). `ASHENVEIL — SKILL RUNES` 같은 브랜드 문구는 상수로 두되 CLAUDE.md의 타이틀 규칙을 따른다.
6. **규칙은 모델이 판정한다.** UI는 호환성·방향·레벨 잠금·중복을 다시 계산하지 않고 `RuneLoadout`의 결과 코드를 표시만 한다(§8).
7. **기준 해상도 1920×1080, 1280×720에서 잘림 없음.** `HUD_Canvas`의 CanvasScaler(Scale With Screen Size 1920×1080)를 그대로 쓴다.
8. **씬 오브젝트 이름 하드코딩 금지.** 빌더가 직렬화 참조를 연결한다.
9. **세이브 버전은 올리지 않는다.** `SaveSystem.ParseCurrentVersion`이 버전 불일치 파일을 백업까지 거부하므로 필드는 추가만 한다.

---

## 3. 참고안 ↔ 실제 게임 데이터 차이표 (그대로 옮기면 안 되는 것)

| 참고안 표기 | 실제 상태 | 구현 방법 |
|---|---|---|
| Q "잿불 강타"(부채꼴 화염 강타, 범위 3.2m · 발동 0.45s · 쿨타임 6.0s) | Q = `Skill_RuinLeap` (`SkillKind.Dash`, 피해 20, 도약 4, 착지 반경 1.5, 쿨타임 5) | 이름은 `skill.ruin_leap.name`, 설명은 `skill.ruin_leap.desc`, 수치는 `PlayerSkillTree.Resolve(skill)` |
| E "철의 포효"(방어 버프 5s, 쿨타임 12) | E = `Skill_BloodRoar` (`SelfBuff`, 공격력 +10, 지속 6, 쿨타임 12) | 위와 같음 |
| R "추격 돌진"(6m 돌진, 쿨타임 15) | R = `Skill_ExecutionSpin` (`RadialMelee`, 피해 12, 반경 2.2, 쿨타임 8) | 위와 같음 |
| 스킬 카드 "tagline"(예: 화염 강타 — 잿불 공격 계열) | 대응 데이터 없음 | 표시하지 않거나 `SkillKind` 라벨로 대체(오너 결정, 기본값: 표시 안 함) |
| 수치 줄의 "발동 0.45s", 비교표의 "발동 속도", "이동속도 버프" | `ResolvedSkill`에 준비시간·이동속도 버프 필드가 없음(타이밍은 `SkillCaster` 직렬화 상수) | 비교표 행은 §8-4처럼 `SkillKind`별로 존재하는 필드만 만든다. 준비시간 행은 타이밍 배관 작업 이후 추가 |
| 룬 예시 이름 12종(잿불 파열, 잿불 속행, 백열 증폭, 무쇠 함성, 견고한 맥박, 강철 공명, 사냥의 낙인, 추격 본능, 압박 증폭, 재의 각인, 묵직한 고동, 핏빛 추적) | 계획서의 룬 18종은 아직 이름이 없음. 영어 원문 필요 | 이름은 `skill.rune.<runeId>.name` 키로만 표시. 예시 이름은 오너가 채택하기 전까지 데이터에 넣지 않음 |
| "보유 룬 12 / 20" | 룬 인벤토리 상한은 계획서에 없음(총 18종, 수량 관리) | 기본값: 분모 없이 "보유 룬 {n}" 표시. 상한을 둘지는 오너 결정 |
| 규칙 상자 C: 변형=형태·범위, 운용=발동 속도·기동, 증폭=지속·버프 강도·쿨타임 | 계획서 §6: 변형=범위·궤적·추가 버프 종류(사용 감각), 운용=준비시간·지속·주기·쿨타임, 증폭=피해·버프 강도(+대가) | 문구는 계획서 정의를 키로 등록. 참고안 문구는 채택 여부 오너 결정 |
| 슬롯 순서 변형(슬롯1, 시작) → 운용(슬롯2, Lv 18) → 증폭(슬롯3, Lv 35) | 계획서는 슬롯 활성 레벨 1/18/35만 정하고 방향 순서는 정하지 않음 | 참고안 순서를 채택하고 계획서 §6에 한 줄 기록(오너 확인) |
| 상단 클래스 배지 "Æ", "데모 클래스" | `PlayerClassData`에 아이콘 필드 없음 | 클래스 이름은 `class.ashbound_berserker.name`, 글리프는 장식 상수, "데모 클래스" 문구는 제외 |
| 히든 드롭 칩·"획득 — 잿불 회랑 · 히든 몬스터 드롭" | 획득처 데이터 없음 | 칩만 유지(`ui.rune.hidden_drop_tag`), 획득처 줄 제외 |

---

## 4. 화면 구조와 치수 매핑표 (1920×1080 기준 유닛, 참고안 실측)

전체 창은 화면 전체를 덮는 별도 창이다(인벤토리 창처럼 우측 패널이 아님). 배경은 참고안의 방사형 그라데이션(`#15111a → #0b0c11 → #07080b`)을 단색 `#0B0C11`(또는 `UiTheme.BgBase`) 전체 딤으로 평탄화한다.

### 4-1. 상단

| 요소 | 위치·크기 | 스타일 |
|---|---|---|
| 제목판 | top 18, 가로 중앙, 패딩 9×40 | 테두리 `#574a33`, 배경 `#1a1712→#0e0d0a`(중간값 평탄화), 제목 19px 굵게 자간 8 `#e6c98d`, 부제 Cinzel 10px 자간 4 `#8a7550` |
| 클래스 배지 | top 22, left 24; 글리프 상자 34×34 | 상자 테두리 `#574a33` 배경 `#14110c`, 글리프 Cinzel 15 굵게 `#c96a2e`; 클래스명 Cinzel 12 자간 2 `#c8a86a`; 보조 줄 11px `#6d7480`, 레벨 강조 `#e0c48c` |
| 카운터 칩 | top 26, right 84; 패딩 8×14 | 테두리 `#3c3527` 배경 `rgba(13,12,9,0.92)`, 12px `#a89e88`, 숫자 `#e0c48c` |
| 닫기 버튼 | top 22, right 24; 40×40 | 테두리 `#574a33` 배경 `#14110c`, ✕ 16px `#b0885a`. `InventoryPanelUI.closeButton` 패턴 재사용 |

### 4-2. 왼쪽 — 획득한 룬 패널

| 요소 | 위치·크기 | 스타일 |
|---|---|---|
| 패널 | left 24, top 84, width 540, bottom 24 (높이 972) | 테두리 `#2a2d35`, 배경 `rgba(13,13,17,0.9)`, 패딩 16×18 |
| 머리글 | 좌우 양끝 정렬 | "획득한 룬" 14px 굵게 자간 3 `#b8a377`; 우측 "히든 드롭 전용 · n" 11.5px `#6d7480` |
| 필터 칩 줄 | 머리글 아래 12px, 간격 6 | 활성 칩: 테두리 `#b9762f` 배경 `#241a10` 글자 `#e0a45c`; 비활성 칩: 테두리 `#2a2d35` 글자 `#8a8272`; 11px, 패딩 4×10; 스킬 그룹(전체/Q/E/R)과 방향 그룹(▲변형/◆운용/●증폭) 사이 세로 구분선 1px `#2a2d35` |
| 타일 그리드 | 4열, 간격 10, 타일 높이 148 | 타일: 테두리 `#2a2d35` 배경 `#111218` 패딩 10×8; 글리프 원 42px(채움 `#14161b` 선 `#3a3527` 1.5) 안에 방향 글리프를 스킬 색으로; 이름 12px 600 `#d3c8ab`; 아래 배지 줄(간격 5): 스킬 배지 10px 굵게 배경=스킬 색 글자 `#0d0c09`, 방향 칩 10px `#8a8272` 테두리 `#2f3138`; 캡션 10px(선택됨/Hover); "장착 중" 배지 우상단 9.5px 배경 `#b8a377` 글자 `#0d0c09` |
| 빈 칸 | 타일과 같은 크기 | 점선 테두리 `#22242b`(UGUI에서는 낮은 알파 실선으로 근사) 배경 `rgba(10,11,14,0.5)`, "빈 칸" 11px `#33363f` |
| 바닥 도움말 | 패널 하단, 위쪽 선 `#22242b`, 패딩 위 10 | 11.5px `#8a8272`, 강조 `#e0c48c` |

수량이 있는 룬은 타일 우하단에 "×n"을 추가한다(참고안에는 없음, 계획서 `RuneInventory` 수량 때문).

### 4-3. 오른쪽 — Q/E/R 스킬 카드 3장

| 요소 | 위치·크기 | 스타일 |
|---|---|---|
| 카드 열 | left 588, top 84, width 1308; 카드 높이 188, 카드 간격 14 | 테두리 `#2a2d35`, 배경 `rgba(15,16,21,0.92)`, 2열 그리드 330 \| 나머지 |
| 왼쪽 열 | 패딩 18 18 0, 우측 선 `#1d1f26` | 키 상자 52×52 테두리 `#6a5636` 배경 `#14110c` 글자 Cinzel 24 굵게 `#e0a45c`; 스킬 이름 17px 굵게 `#e6d3a8`; 설명 11.5px `#8a8272` 행간 1.65; 수치 줄 11px `#5c626d` + "활성 슬롯 n / 3" |
| 슬롯 레일 | 오른쪽 영역 top 59, 높이 2, 너비 96% | 가로 그라데이션 `#6a5636 → #3a3527(72%) → 투명`(두 색 Image 두 장으로 근사 가능) |
| 슬롯 3개 | 가로 균등 배치, 각 폭 220, 위 패딩 12 | 슬롯 원 96×96(§5-1 레이어), 아래 제목 12.5px 600 `#b8a377` + "· 시작 / Lv 18 / Lv 35" `#5c626d`, 상태 라벨 11.5px 600 상태색, 상세 10.5px `#5c626d` |

### 4-4. 아래 — 장착 전후 비교 패널

| 요소 | 위치·크기 | 스타일 |
|---|---|---|
| 패널 | left 588, top 690, width 1308, bottom 24 (높이 366) | 테두리 `#2a2d35` 배경 `rgba(13,13,17,0.92)` 패딩 16×20, 내부 간격 22 |
| 룬 카드 | 폭 320 고정 | 테두리 `#3c3527` 배경 `#0f0e0b` 패딩 14×16; 아이콘 원 52(선 `#b9762f` 2, 글리프 `#e08033`); 이름 17px 굵게 `#eed9a8`; 칩 줄: 스킬 배지, 방향 칩, "히든 드롭" 칩(글자 `#c96a2e` 테두리 `#6a4522`); 구분선 `#26231a`; 효과 줄 12.5px `#a8b4e0` 행간 1.8 |
| 화살표 | 세로 중앙 | ⟶ 26px `#6a5636` |
| 비교표 | 나머지 폭 | 제목 14px 굵게 자간 2 `#b8a377` + "(운용 슬롯 · 호환)" 12px `#5c626d`; 우측 안내 11px `#6d7480`; 열 폭 170 / 가변 / 34 / 가변 / 200; 헤더 12px `#6d7480` 아래선 `#26282f`; 행 13px 패딩 8 아래선 `#1a1c22`; 항목 `#9a917c`, 장착 전 `#c9ccd4`, 화살표 `#5c626d`, 장착 후 `#e6d3a8`, 변화 600 굵기 상태색 |

### 4-5. 툴팁 (참고안 예시: 빈 슬롯 — 변형)

폭 186. 머리 부분 테두리 `#6b5a3a` 배경 `#221c12→#141009` 패딩 6×10 제목 12.5px 굵게 `#eed9a8`; 본문 테두리 `#3a3527` 배경 `rgba(10,9,7,0.95)` 패딩 7×10 11px `#a8b4e0`, 보조 `#8a8272`. 기존 `ItemTooltipUI.ShowText(title, titleColor, body)`를 재사용하고 화면 가장자리 반전 동작을 그대로 쓴다.

---

## 5. 상태 정의표

### 5-1. 슬롯 원 레이어 (참고안 SVG 96×96 → UGUI Image 스택, 모두 `Knob` 스프라이트)

바깥부터: 발광 링(r41, 두께 7, 알파=glowOp) → 외곽선(r37, 두께 2, 점선은 낮은 알파 실선으로 근사) → 코어(r30, 채움 + 링 2.2) → 안쪽 링(r25, 0.8, 알파 0.5) → 글리프(TMP ▲ ◆ ● 또는 룬 아이콘) → 오버레이(자물쇠 / 슬래시 / ✕).

### 5-2. 룬 슬롯 7상태 (참고안 `slotStyle()` 실측값)

| 상태 | 키 | 코어 채움 | 링 | 글리프 | 외곽선 | 발광(알파) | 오버레이 | 라벨색 | 조건 |
|---|---|---|---|---|---|---|---|---|---|
| 빈 슬롯 | `empty` | `#14161b` | `#6a5636` | `#454b57` | 없음 | 없음 | 없음 | `#8a8272` | 해금됨·미장착. 방향 글리프를 흐리게 |
| 장착됨 | `equipped` | `#2b1c0e` | `#ffce8f` | `#f09d3c` | 없음 | `#e0812f` (0.50) | 없음 | `#ffce8f` | 룬 장착. 룬 아이콘이 있으면 글리프 대신 아이콘 |
| 레벨 잠김 | `locked` | `#0e0f13` | `#333945` | 없음 | 없음 | 없음 | 자물쇠 `#5c626d` | `#5c626d` | `PlayerProgression.Level` < 슬롯 활성 레벨. 상세 줄 "Lv N 도달 시 해금" |
| Hover | `hover` | `#1a1712` | `#ffdca3` | `#8a8272` | `#ffdca3` 실선 | `#ffb24d` (0.50) | 없음 | `#ffdca3` | 커서 진입 + 툴팁 |
| 호환 가능 | `compat` | `#1a1712` | `#b9762f` | `#b9762f` | `#e08033` 점선 | `#e08033` (0.45) | 없음 | `#e08033` | 선택·드래그 중 룬과 스킬·방향 모두 일치, 슬롯 활성 |
| 스킬 불일치 | `skillx` | `#141018` | `#4a3a3e` | `#3a3440` | 없음 | 없음 | 슬래시 `#a04a52` | `#a04a52` | 선택 룬이 다른 스킬 전용 |
| 방향 불일치 | `dirx` | `#14161b` | `#6a5636` | 없음 | `#8a3d43` 점선 | `#a04a52` (0.18) | ✕ `#c25a63` | `#c25a63` | 같은 스킬·다른 방향 |

우선순위: `locked` > (선택 중 룬이 있으면) `compat` / `skillx` / `dirx` > `equipped` > `hover` > `empty`. 선택 중 룬이 이미 그 슬롯에 장착된 룬이면 `equipped` 유지. 이 판정은 UI가 아니라 순수 C# `RuneSlotStateResolver`(§8-3)가 한다.

### 5-3. 인벤토리 타일 4상태

| 상태 | 테두리 | 추가 표현 | 캡션 |
|---|---|---|---|
| 기본 | `#2a2d35` | 없음 | 없음 |
| Hover | `#8a7550` | 은은한 밝은 그림자(`rgba(255,220,163,0.15)` → 알파 낮은 밝은 테두리로 근사) | "Hover" `#ffdca3` |
| 선택됨 | `#e08033` | 잿불 발광(`rgba(224,128,51,0.3)` 근사) + 호환 슬롯 점선 강조 연동 | "선택됨" `#e08033` |
| 장착 중 | 기본 | 전체 알파 0.72 + 우상단 황동 배지 | 배지 "장착 중" |

### 5-4. 색 상수 (UiTheme `Rune*` 토큰으로 추가)

| 역할 | 값 | 비고 |
|---|---|---|
| 스킬 색 Q / E / R | `#e08033` / `#8fa3ad` / `#d9a441` | 배지·글리프·아이콘 링 |
| 황동 제목 | `#b8a377` | 머리글, 슬롯 제목 |
| 잿불 강조 | `#e08033` | 선택·호환 |
| 향상 / 페널티 / 변화 없음 | `#E0C48C` / `#C25A63` / `#5c626d` | 비교표 델타. 색만으로 구분하지 말고 ▲ ▼ — 기호 병기 |
| 패널 테두리 / 배경 | `#2a2d35` / `#0d0d11` | 기존 `FrameLine`(`#453A31`)과 다르므로 별도 토큰. 통일 여부는 오너 결정 |
| 효과 본문 | `#a8b4e0` | 룬 효과 줄, 툴팁 본문 |

---

## 6. 규칙 (계획서 §6 확정값 — UI는 표시만, 판정은 모델)

- Q/E/R 각각 슬롯 3개, 순서 변형(1) → 운용(2) → 증폭(3). 활성 레벨 1 / 18 / 35. 활성 슬롯 수 = 스킬 3 × 현재 레벨에서 열린 슬롯 수(Lv 26이면 6 / 9).
- 장착 조건: 룬의 호환 스킬 = 카드 스킬 AND 룬 방향 = 슬롯 방향 AND 슬롯 활성 AND 같은 룬이 다른 슬롯에 없음.
- 교체 장착 시 기존 룬은 인벤토리로 복귀. 해제 시에도 복귀. 룬은 장비 인벤토리 칸을 쓰지 않는다.
- 불일치 드롭·클릭은 반려하고 룬은 인벤토리에 남는다. 반려 사유는 결과 코드 → 현지화 키(§9).
- 기본 공격에는 슬롯이 없다. 룬은 새 액티브 스킬을 추가하지 않는다.
- 첫 프로토타입 제외: 룬 분해·판매·검색·정렬. 필터 칩(전체/Q/E/R, 방향)은 참고안에 있으므로 구현하되 저장하지 않는 뷰 상태로만 둔다.

---

## 7. 상호작용

| 조작 | 필수/선택 | 동작 |
|---|---|---|
| 창 열기/닫기 | 필수 | 단축키 **[오너 결정: 기본값 `U`, 현재 미사용 키]**, 우상단 ✕, ESC. `PauseMenuUI`의 ESC 처리 순서에 `RunePanelUI.IsOpen`을 추가해 룬 창이 열려 있으면 일시정지 대신 창을 닫는다(`InventoryPanelUI`, `SkillTreeUI`와 같은 방식). 사망·`Time.timeScale == 0` 처리도 `InventoryPanelUI`를 따른다 |
| 타일 클릭 → 선택 | 필수 | 선택 타일 "선택됨", 9개 슬롯이 `compat` / `skillx` / `dirx` / `locked`로 즉시 갱신, 비교 패널이 "가상 장착" 결과를 표시 |
| 호환 슬롯 클릭 → 장착 | 필수 | `PlayerRunes.TryEquip` 호출. 성공 시 선택 해제, 비교 패널은 실제 상태로 |
| 슬롯 우클릭 → 해제 | 필수 | `TryUnequip`, 룬 인벤토리 복귀 |
| 드래그 장착 | 참고안 기본 조작, 클릭 방식 완성 후 추가 | `IBeginDragHandler` / `IDragHandler` / `IEndDragHandler`(타일) + `IDropHandler`(슬롯). 프로젝트에 드래그 구현이 아직 없으므로 새 코드. 고스트 아이콘은 `Knob` + 글리프 Image 한 장 |
| 더블클릭 자동 장착 | 선택 | 첫 번째 호환·활성·빈 슬롯에 장착. 없으면 반려 |
| 반려 연출 | 선택 | 참고안의 ✕ 흔들림·점선 펄스 1.6s는 선택. 최소 구현은 상태색 변화 + 반려 사유 텍스트 |
| Hover 툴팁 | 필수 | 타일: 이름·방향·호환 스킬·효과 요약. 슬롯: "빈 슬롯 — 변형" 식 제목 + 안내. `ItemTooltipUI.ShowText` 재사용 |
| 키보드/게임패드 이동 | 이번 범위 제외 | 포커스 아웃라인은 기존 `UiButtonFocusOutline` 자동 적용만 확인 |

---

## 8. 모델 연결

### 8-1. 전제 (슬라이스 1, §11-A)

`SkillRuneData`(ScriptableObject), `RuneInventory`, `RuneLoadout`, `RuneEffectResolver`(모두 plain C#), `PlayerRunes`(MonoBehaviour, `Player.prefab`에 부착, `PlayerSkillTree`와 같은 래퍼 패턴), 세이브 필드, `SaveRegistry` 룬 등록.

### 8-2. UI가 읽고 쓰는 것

| 필요 | 출처 |
|---|---|
| 현재 레벨 | `PlayerProgression.Level` (+ `OnChanged` 구독으로 잠김 갱신) |
| Q/E/R 스킬 | `SkillCaster.GetSkillForSlot(1..3)` (`SkillBarUI`와 동일) |
| 스킬 이름·설명·아이콘 | `SkillData.SkillNameKey`, `SkillDescKey`, `Icon` |
| 스킬 수치(룬 없음/있음) | `PlayerSkillTree.Resolve(skill)` → `RuneEffectResolver.Apply(resolved, loadoutForSkill)` |
| 보유 룬·수량 | `PlayerRunes.Inventory` |
| 장착 상태 | `PlayerRunes.Loadout` (스킬 슬롯 1..3 × 방향 3) |
| 장착/해제 | `PlayerRunes.TryEquip(runeId, skillSlot, direction)` → 결과 코드, `TryUnequip(skillSlot, direction)` |
| 저장 | `PlayerRunes.OnChanged` → `SaveSystem.MarkDirty`(기존 구독 패턴). UI는 저장을 직접 호출하지 않음 |

### 8-3. 상태 판정을 순수 C#로 분리

`RuneSlotStateResolver.Resolve(level, loadout, selectedRune, skillSlot, direction) → RuneSlotState` (`Empty / Equipped / Locked / Hover / Compatible / SkillMismatch / DirectionMismatch`). Hover는 UI가 마지막에 덮어쓴다. 이렇게 하면 §12의 EditMode 테스트로 참고안의 "기준 상태" 예시를 그대로 검증할 수 있다.

### 8-4. 비교표 행은 `SkillKind`별로 데이터에서 생성

| `SkillKind` | 행 |
|---|---|
| `Dash` (Q Ruin Leap) | 피해(`Damage`), 도약 거리(`DashDistance`), 착지 반경(`Radius`), 쿨타임(`Cooldown`) |
| `SelfBuff` (E Blood Roar) | 버프 강도(`BuffAttackPower`), 버프 지속(`BuffDuration`), 쿨타임 |
| `RadialMelee` (R Execution Spin) | 피해, 반경(`Radius`), 쿨타임 |
| 공통 규칙 | 값이 같으면 "— 변화 없음", 해당 없는 항목은 행 자체를 만들지 않음(참고안의 "— 해당 없음"은 사용하지 않음). 쿨타임은 낮을수록 향상, 나머지는 높을수록 향상. 준비시간·이동속도 버프 행은 `ResolvedSkill`에 필드가 생긴 뒤 추가 |

스킬 카드의 수치 줄도 같은 행 목록에서 " · "로 이어 붙여 만든다.

---

## 9. 현지화 키 (영어 원문, 한국어는 참고안 문구를 초안으로)

키 이름은 `Docs/10` 규칙을 따른다. `ui.` 접두어는 `UI_Text`, `skill.` 접두어는 `Skill_Text`로 라우팅되므로(`UiTextSource.GetTableName`) 룬 이름·설명은 `skill.rune.<runeId>.name` / `.desc`를 쓴다. 등록은 `UiTextSource`의 영어 사전 + `LocalizationSetupBuilder.KoreanDraft`에 넣고 `Build Localization Tables`로 내보낸다. ja/zh는 영문 폴백이 그대로 보이는지만 확인한다.

| 키 | English (source) | 한국어 초안 |
|---|---|---|
| `ui.rune.title` | Skill Runes | 스킬 룬 |
| `ui.rune.inventory_heading` | Acquired Runes | 획득한 룬 |
| `ui.rune.hidden_drop_note` | Hidden drops only | 히든 드롭 전용 |
| `ui.rune.hidden_drop_tag` | Hidden drop | 히든 드롭 |
| `ui.rune.owned_count` | Runes owned {0} | 보유 룬 {0} |
| `ui.rune.active_slots` | Active slots {0} / {1} | 활성 슬롯 {0} / {1} |
| `ui.rune.card.active_slots` | Active slots {0} / 3 | 활성 슬롯 {0} / 3 |
| `ui.rune.level` | Lv {0} | Lv {0} |
| `ui.rune.next_unlock` | {0} slot unlocks at Lv {1} | {0} 슬롯 Lv {1} 해금 |
| `ui.rune.filter.all` | All | 전체 |
| `ui.rune.dir.transform` | Transform | 변형 |
| `ui.rune.dir.handling` | Handling | 운용 |
| `ui.rune.dir.amplify` | Amplify | 증폭 |
| `ui.rune.dir.transform_desc` | Changes how the skill plays — area, path, added buff type | 범위·궤적·추가 버프 종류 등 사용 감각 변경 |
| `ui.rune.dir.handling_desc` | Changes timing — wind-up, duration, tempo, cooldown | 준비시간·지속시간·공격 주기·쿨타임 변경 |
| `ui.rune.dir.amplify_desc` | Raises damage or buff power, always at a cost | 피해량·버프 강도 증가, 명확한 대가 부여 |
| `ui.rune.slot.unlock_start` | From start | 시작 |
| `ui.rune.slot.unlock_level` | Lv {0} | Lv {0} |
| `ui.rune.slot.unlock_at` | Unlocks at Lv {0} | Lv {0} 도달 시 해금 |
| `ui.rune.state.empty` | Empty slot | 빈 슬롯 |
| `ui.rune.state.equipped` | Equipped | 장착됨 |
| `ui.rune.state.locked` | Level locked | 레벨 잠김 |
| `ui.rune.state.hover` | Hover | Hover |
| `ui.rune.state.compatible` | Compatible | 호환 가능 |
| `ui.rune.state.skill_mismatch` | Skill mismatch | 스킬 불일치 |
| `ui.rune.state.direction_mismatch` | Direction mismatch | 방향 불일치 |
| `ui.rune.badge.equipped` | Equipped | 장착 중 |
| `ui.rune.tile.selected` | Selected | 선택됨 |
| `ui.rune.empty_cell` | Empty | 빈 칸 |
| `ui.rune.hints` | Drag — Equip · RMB — Unequip · Double-click — Auto-equip | 드래그 — 장착 · 우클릭 — 해제 · 더블클릭 — 호환 슬롯 자동 장착 |
| `ui.rune.compare.title` | Before / After — {0} | 장착 전후 비교 — {0} |
| `ui.rune.compare.slot_note` | ({0} slot · {1}) | ({0} 슬롯 · {1}) |
| `ui.rune.compare.hint` | Click a compatible slot to confirm · A replaced rune returns to the inventory | 호환 슬롯 클릭 시 확정 · 교체 시 기존 룬 인벤토리 복귀 |
| `ui.rune.compare.col.stat` / `.before` / `.after` / `.delta` | Stat / Before / After / Change | 항목 / 장착 전 / 장착 후 / 변화 |
| `ui.rune.compare.none` | — No change | — 변화 없음 |
| `ui.rune.compare.new` | ▲ New | ▲ 신규 부여 |
| `ui.rune.compare.penalty` | ▼ Penalty | ▼ 페널티 |
| `ui.rune.stat.damage` / `.cooldown` / `.radius` / `.range` / `.dash_distance` / `.buff_power` / `.buff_duration` | Damage / Cooldown / Radius / Range / Leap distance / Buff power / Buff duration | 피해 / 쿨타임 / 반경 / 범위 / 도약 거리 / 버프 강도 / 버프 지속시간 |
| `ui.rune.tooltip.empty_slot` | Empty slot — {0} | 빈 슬롯 — {0} |
| `ui.rune.tooltip.empty_body` | Drag a {0} rune here to equip | {0} 룬 드래그 장착 |
| `ui.rune.tooltip.slot_owner` | {0} only · RMB to unequip | {0} 전용 · 우클릭 해제 |
| `ui.rune.reject.skill` | This rune belongs to {0} | {0} 전용 룬입니다 |
| `ui.rune.reject.direction` | Only {0} runes fit this slot | {0} 룬만 장착할 수 있습니다 |
| `ui.rune.reject.locked` | Unlocks at Lv {0} | Lv {0}에 해금됩니다 |
| `ui.rune.reject.duplicate` | Already equipped | 이미 장착 중입니다 |
| `skill.rune.<runeId>.name` / `.desc` | (룬 데이터마다) | (룬 데이터마다) |

`{0}` 치환은 기존 접두어 결합 방식이 아니라 `string.Format`으로 한다(Docs/14의 "smart-string pass" 항목과 충돌하지 않도록 키 자체에 자리표시자를 둔다).

---

## 10. 컴포넌트·빌더 명세 (제안 — Before Coding에서 조정 가능)

| 컴포넌트 | 부착 대상 | 직렬화 필드 | 비고 |
|---|---|---|---|
| `PlayerRunes` | `Player.prefab` | 없음(런타임 모델 보유) | 슬라이스 1. `Inventory`, `Loadout`, `OnChanged`, `TryEquip`, `TryUnequip` |
| `RunePanelUI` | `HUD_Canvas/RunePanel` (두 게임플레이 씬) | `windowRoot`, `closeButton`, `titleText`, `classText`, `counterText`, `tileParent`, `tilePrefab`, `filterChips[]`, `skillCards[3]`, `compareView`, `player`(PlayerRunes), `progression`, `caster`, `skillTree` | `IsOpen`, 토글 키, `PauseMenuUI` 연동. `windowRoot`만 숨기고 컴포넌트 오브젝트는 활성 유지(`SkillTreeUI` 관례) |
| `RuneSkillCardUI` | 카드 루트(빌더 생성) | `keyText`, `icon`, `nameText`, `descText`, `statsText`, `activeSlotsText`, `slots[3]` | 스킬 슬롯 인덱스 1..3 |
| `RuneSlotUI` | 슬롯 루트 | `glow`, `outline`, `core`, `innerRing`, `glyphText`, `iconImage`, `lockOverlay`, `slashOverlay`, `xOverlay`, `titleText`, `stateText`, `detailText`, `button` | `ApplyState(RuneSlotState)`; 우클릭은 `IPointerClickHandler`의 `button == Right` |
| `RuneTileUI` | `RuneTile.prefab` | `border`, `glyphText`, `iconImage`, `nameText`, `skillBadge`, `skillBadgeText`, `orientChipText`, `captionText`, `equippedBadge`, `countText`, `button` | 클릭 선택, 더블클릭, (후속) 드래그 |
| `RuneCompareUI` | 비교 패널 루트 | `runeIcon`, `runeNameText`, `chips`, `effectText`, `titleText`, `hintText`, `rowParent`, `rowPrefab` 또는 고정 행 5개 | 행은 §8-4 목록으로 생성 |

빌더: `AshenVeil > Setup > Build Rune Window` (`RuneWindowBuilder.cs`, `InventoryWindowBuilder` 패턴). 멱등·in-place: 이미 있으면 참조를 다시 연결만 한다. `01_Town`, `02_Dungeon01_RuinedOutskirts` 둘 다에 생성. 기존 `UiWindowDrag`·직렬화 참조를 깨지 않는다. 프리팹 `RuneTile.prefab`은 `Assets/_Project/Prefabs/UI/`에 둔다.

---

## 11. 슬라이스와 프롬프트

### 11-A. 슬라이스 1 — 룬 데이터·모델·세이브 (화면 없음)

```text
[범위]
1. SkillRuneData (ScriptableObject, Create > AshenVeil > Skill Rune, Assets/_Project/ScriptableObjects/Runes/): runeId(안정 문자열), nameKey/descKey, icon(비워도 됨), compatibleSkill(SkillData), direction(enum RuneDirection { Transform=0, Handling=1, Amplify=2 } — append-only), 수치 효과 목록(ResolvedSkill 필드별 퍼센트/가산), rarity.
2. RuneInventory / RuneLoadout (plain C#): §6 규칙 전부. TryEquip 결과 코드 enum(Ok, SkillMismatch, DirectionMismatch, SlotLocked, Duplicate, NotOwned).
3. RuneEffectResolver (plain C#): ResolvedSkill에 룬 층 적용. 같은 항목 퍼센트는 합산 후 1회 곱셈, 피해 증폭은 DamageMultiplier 축, 최종 쿨타임은 애니메이션 잠금(Q leapDuration, R radialCastDuration) 이상 클램프. 준비시간·행동 변경형은 TODO.
4. PlayerRunes (MonoBehaviour, Player.prefab): 모델 보유, OnChanged, 활성 슬롯 수 계산(레벨 1/18/35).
5. SaveData: 추가 필드만(ownedRunes: runeId+count 목록, loadout: 9개 항목). CurrentVersion 유지. SaveRegistry에 runes 목록 + Build Save System 스캔 확장. 미등록 ID는 경고 후 스킵. SaveSystem.Apply에서 레벨 복원 뒤 로드아웃 복원, 잠긴 슬롯의 룬은 인벤토리로 반환.
6. RuneSlotStateResolver (plain C#, §8-3).
7. EditMode 테스트 RuneModelTests.cs: 호환/방향/잠금/중복/9슬롯, 교체 시 복귀, 장착·해제 100회 후 ResolvedSkill 불변, 퍼센트 합산 순서, 쿨타임 하한, 세이브 라운드트립, 미등록 ID 스킵, 참고안 기준 상태(§12-1) 판정.
[하지 않는 것] UI, 프리팹·씬 변경, 드롭 연결, 룬 18종 실제 데이터, 밸런스 값, 신규 액티브 스킬·클래스·패키지.
[진행] Before Coding 출력 후 정지 → 승인 → 구현 → After Coding + 한국어 최종 보고. 커밋 예: feat: add rune data model, loadout rules and save fields
```

### 11-B. 슬라이스 2 — 룬 UI

```text
[전제] 슬라이스 1이 머지되어 PlayerRunes / RuneLoadout / RuneEffectResolver / RuneSlotStateResolver가 존재. 없으면 멈추고 알릴 것.
[범위] §4 화면 구조, §5 상태, §6 규칙 표시, §7의 필수 조작(클릭 선택→슬롯 클릭 장착, 우클릭 해제, 툴팁, 열기/닫기/ESC), §8 모델 연결, §9 현지화 키(en+ko 등록 및 내보내기), §10 컴포넌트와 빌더 메뉴, UiTheme Rune* 토큰.
[순서] 참고안 → UGUI 매핑표(영역·치수·토큰·상태·제외 항목) 출력 → Before Coding 출력 → 정지 → 승인 후 구현 → After Coding(Inspector / Prefab / Scene / Play Mode 체크리스트 한국어) → 한국어 최종 보고.
[드래그] 클릭 방식이 Play Mode에서 통과한 뒤 별도 커밋으로 추가.
[하지 않는 것] 룬 18종 데이터, 드롭 연결, 밸런스, 세이브 버전 변경, 운영 던전 변경, 기본 공격 슬롯, 참고안 전용 요소(§2-4).
커밋 예: feat: add rune window UI with three-slot loadout panel / feat: add drag-and-drop rune equip
```

---

## 12. 테스트

### 12-1. EditMode (슬라이스 1·2 공통)

- 참고안 "기준 상태" 재현: Lv 26, Q 운용 룬 선택 → Q 운용 = `Compatible`, Q 변형 = `DirectionMismatch`, E 운용 = `SkillMismatch`, 증폭 열 3개 = `Locked`, 활성 슬롯 6 / 9.
- Lv 1 / 17 / 18 / 34 / 35 / 50에서 활성 슬롯 수 3 / 3 / 6 / 6 / 9 / 9.
- 선택 룬이 이미 장착된 슬롯은 `Equipped` 유지.
- 교체 장착 후 인벤토리 수량이 정확히 +1 / −1.
- 비교표 행 생성: `Dash` 4행, `SelfBuff` 3행, `RadialMelee` 3행, 값 동일 항목은 "변화 없음", 쿨타임 감소는 향상으로 분류.
- 현지화: 모든 `ui.rune.*` 키가 영어 사전과 `KoreanDraft`에 존재, 내보내기 후 `UI_Text_en`/`_ko` 항목 수 증가.

### 12-2. Play Mode (한국어 체크리스트로 보고)

- [ ] 단축키 · ✕ · ESC로 열고 닫힘. 룬 창이 열린 상태의 ESC는 일시정지가 아니라 창 닫기.
- [ ] 인벤토리(I)·스킬트리(K) 창과 동시에 열리지 않거나, 열려도 입력이 충돌하지 않음.
- [ ] Lv 1 / 18 / 35 세이브에서 잠김 열이 참고안대로 표시(Lv 18 미만: 운용·증폭 잠김).
- [ ] 타일 선택 시 9개 슬롯 상태가 즉시 바뀌고, 비교 패널이 가상 장착 결과를 보여 줌.
- [ ] 장착 후 스킬 실제 수치(쿨타임 등)가 `SkillCaster`에 반영되고, 마을 왕복·재접속 후 복원됨.
- [ ] 교체 시 기존 룬이 인벤토리로 돌아오고, 우클릭 해제가 동작하며, 중복 장착이 반려됨.
- [ ] 반려 사유 텍스트가 현지화 키로 표시됨(en/ko 전환 시 즉시 갱신, ja는 영문 폴백).
- [ ] 1280×720에서 잘림·겹침 없음, 1920×1080에서 참고안 배치와 일치.
- [ ] 룬 아이콘이 없는 데이터는 방향 글리프 플레이스홀더로 표시됨.
- [ ] 콘솔에 오류·반복 경고·누락 참조 없음.

---

## 13. 오너 결정 필요 항목

| 항목 | 기본값(결정 전) |
|---|---|
| 창 단축키 | `U` |
| 룬 인벤토리 상한("12 / 20"의 분모) | 상한 없음, 분모 숨김 |
| 방향 설명 문구(참고안 상자 C vs 계획서 §6) | 계획서 §6 |
| 슬롯 순서 변형→운용→증폭 = 레벨 1→18→35 | 참고안 채택, 계획서에 기록 |
| 스킬 카드 tagline | 표시 안 함 |
| 드래그 장착 | 클릭 방식 완성 후 별도 커밋 |
| 반려·호환 연출(흔들림, 펄스) | 색 변화만 |
| 참고안 룬 예시 이름 12종 채택 여부 | 미채택(키만 준비) |
| 패널 테두리 `#2a2d35`를 `UiTheme.FrameLine`으로 통일할지 | 별도 토큰 유지 |

---

## 14. 하지 않는 것 (재확인)

신규 액티브 스킬 · 신규 클래스 · 외부 패키지 · 밸런스 값 변경 · 운영 던전 변경 · `SaveData.CurrentVersion` 변경 · 기본 공격 룬 슬롯 · 룬 분해/판매/검색/정렬 · 참고안 HTML/JS 이식 · 참고안 예시 데이터의 하드코딩.
