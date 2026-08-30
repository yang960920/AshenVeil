# ASHENVEIL 스킬 아이콘 제작 프롬프트 및 스킬트리 개편 기준

작성일: 2026-08-26  
대상: ChatGPT 이미지 생성  
적용 씬: `02_Dungeon01_RuinedOutskirts_HUDCandidate.unity`

## 1. 먼저 확인된 현재 규격

- HUD 기준 해상도: 1920×1080
- 현재 `SkillBar` 전체 크기: 330×78 UI px
- 현재 Q/E/R 슬롯 한 칸: 96×78 UI px
- HUD 금속 프레임 안에서 실제 아이콘이 보일 권장 크기: 약 72×72 UI px
- 아이콘 제작 원본: 1024×1024 투명 PNG
- Unity 권장 Import Max Size: 512
- 아이콘은 프레임을 포함하지 않는다. 금속/석재 테두리는 이미 HUD 원화에 있다.
- 현재 런타임 HUD는 Q/E/R 3개만 사용하지만, 스킬트리와 향후 기본 공격 표시까지 고려해 두 클래스의 스킬 8종을 모두 제작한다.

## 2. ChatGPT에 첨부할 이미지

모든 아이콘 생성 시 아래 이미지 한 장을 첨부한다.

`Assets/_Project/Art/UI/HUDRework/Incoming/UI_HUD_Plinth_NoPotion_01.png`

이 이미지는 **색상, 재질, 명암 대비의 참고 자료**일 뿐이다. HUD 전체를 다시 그리거나 프레임을 아이콘에 포함시키면 안 된다.

권장 작업 방식:

1. 같은 ChatGPT 대화에서 위 HUD 이미지를 한 번 첨부한다.
2. 아래 프롬프트를 번호 순서대로 하나씩 복사한다.
3. 항상 한 번에 아이콘 한 장만 생성한다.
4. 결과물에 테두리, 글자, 키 표시, 검은 사각 배경이 생기면 해당 이미지만 재생성한다.
5. 모든 결과는 아래 지정 파일명으로 저장한다.

## 3. 공통 검수 기준

승인 조건:

- 1024×1024 정사각형 PNG
- 진짜 투명 배경(alpha)
- 아이콘 한 개만 중앙 배치
- 주요 형상이 전체 캔버스의 약 78~84%를 차지
- 바깥쪽 8%는 잘림 방지용 안전 여백
- 72×72로 축소해도 무엇을 뜻하는지 알아볼 수 있는 굵고 단순한 실루엣
- 좌상단의 차가운 약광, 중심의 스킬 고유 발광, 우하단의 깊은 그림자
- 검게 그을린 철, 현무암, 재, 절제된 황동, 잿불색을 HUD와 일치시킴
- 버서커는 피의 적색·주황 잿불·무거운 강철 중심
- 원소술사는 주황 잿불·보랏빛 장막불·차가운 회색 중심

불합격 조건:

- HUD 프레임이나 버튼 테두리를 아이콘 안에 그림
- 이름, Q/E/R, 숫자, 로고, 워터마크가 들어감
- 여러 아이콘을 한 장에 배치한 스프라이트 시트 또는 콘택트 시트
- 인물 전신, 복잡한 배경, 던전 방 전체가 들어감
- 밝고 깨끗한 모바일 게임풍, 만화풍, 네온풍
- 특정 상용 게임의 아이콘이나 로고를 직접 복제
- 검은색을 투명처럼 보이게만 만든 불투명 배경

---

## 4. 광전사 스킬 아이콘 4종

### 4.1 잿빛 가르기 — Ash Cleave

저장 파일명:

`UI_SkillIcon_Berserker_AshCleave_01.png`

한글 설명: 묵직한 도끼날과 한 번의 넓은 베기 궤적이 즉시 보여야 한다. 작은 크기에서도 “근접 기본 베기”로 읽혀야 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Ash Cleave, the Ashbound Berserker's heavy basic melee attack. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show one massive chipped black-steel axe blade cutting diagonally from lower left to upper right, followed by a single broad crescent of pale ash and restrained orange-red embers. The axe silhouette must be thick, brutal, and immediately readable at 72 by 72 pixels. Dark burned iron, charcoal stone dust, a small worn-brass accent, blood-red shadow, and a controlled ember edge light. Strong centered composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, dramatic high contrast, no scenery and no full character. Front-facing game icon presentation, not a perspective environment render. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 4.2 파멸 도약 — Ruin Leap

저장 파일명:

`UI_SkillIcon_Berserker_RuinLeap_01.png`

한글 설명: 위에서 떨어지는 장화 또는 무거운 무기와 착지 균열을 결합한다. “도약 + 착지 충격”이 한눈에 읽혀야 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Ruin Leap, the Ashbound Berserker's committed leap and crushing landing attack. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show a heavy armored boot and the lower end of a brutal weapon descending from the upper left into a cracked black-basalt impact point, with one compact circular shockwave and several thick orange ember fissures radiating outward. Emphasize downward momentum and the instant of impact, with a bold triangular silhouette that remains readable at 72 by 72 pixels. Dark iron, ash-gray stone, blood-red shadow, restrained worn brass, and hot orange-red impact light. Strong centered composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, no environment and no full character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 4.3 피의 포효 — Blood Roar

저장 파일명:

`UI_SkillIcon_Berserker_BloodRoar_01.png`

한글 설명: 사람 얼굴보다 금이 간 광전사 투구와 굵은 포효 파동을 사용해 축소 시 형태가 무너지지 않도록 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Blood Roar, the Ashbound Berserker's temporary self-buff. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show one cracked horned black-iron berserker helm facing forward, its mouth opening glowing deep blood red, with two thick semicircular roar waves expanding from it and a few sparks of orange ember. The helm must be the dominant simple silhouette and the sound waves must read clearly at 72 by 72 pixels. Use blackened steel, dried-blood crimson, charcoal ash, restrained worn brass, and a controlled red-orange inner glow. Ominous and forceful, never cartoonish, no full character and no scene. Strong centered composition occupying about 82 percent of the square canvas, clean 8 percent safe margin. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 4.4 처형의 회전 — Execution Spin

저장 파일명:

`UI_SkillIcon_Berserker_ExecutionSpin_01.png`

한글 설명: 원형 회전 궤적과 도끼날 두 개를 단순한 환형 실루엣으로 만든다. 잔상은 많아도 한 개의 명확한 원으로 읽혀야 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Execution Spin, the Ashbound Berserker's radial execution attack. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show two chipped black-steel axe heads on opposite sides of one powerful circular spinning arc, forming a near-complete ring of pale ash, blood-red motion, and restrained orange embers. Keep the center dark and the outer ring thick so the radial attack remains unmistakable at 72 by 72 pixels. Use blackened iron, charcoal gray, dried-blood crimson, worn brass accents, and hot ember highlights. Strong centered circular composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, no environment and no full character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

---

## 5. 원소술사 스킬 아이콘 4종

### 5.1 잿불 화살 — Ember Bolt

저장 파일명:

`UI_SkillIcon_Arcanist_EmberBolt_01.png`

한글 설명: 날카로운 단일 잿불 투사체가 핵심이다. 여러 발이나 폭발 장면을 넣지 않는다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Ember Bolt, the Ember Arcanist's basic single projectile. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show one sharp spearhead-shaped ember projectile flying diagonally from lower left to upper right, with a white-hot orange core, a dark crimson shell, a short charcoal-ash trail, and a faint restrained violet veilfire edge. It must read as one fast precise projectile at 72 by 72 pixels, not as an explosion or a group of missiles. Strong centered diagonal composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, dark fantasy painted game art, no environment and no character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 5.2 잿비의 원 — Ashfall Circle

저장 파일명:

`UI_SkillIcon_Arcanist_AshfallCircle_01.png`

한글 설명: 위에서 내려오는 재와 바닥의 원형 범위를 함께 보여준다. 원은 두껍고 단순해야 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Ashfall Circle, the Ember Arcanist's targeted area spell. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show one thick ritual circle viewed at a slight top-down angle, drawn in broken orange ember runes over dark ash, while three large burning ash fragments descend into its center. The circle and falling motion must remain clearly readable at 72 by 72 pixels. Use charcoal black, ash gray, burnt orange, deep red, and only a small violet veilfire accent. Strong centered circular composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, no floor tile, no room, and no character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no readable text or alphabetic runes, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 5.3 장막 노바 — Veil Nova

저장 파일명:

`UI_SkillIcon_Arcanist_VeilNova_01.png`

한글 설명: 보라색 장막불의 방사형 폭발을 사용한다. 원소술사의 방어적 거리 벌리기 스킬로 보이도록 중심은 어둡고 바깥 파동은 밝게 한다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Veil Nova, the Ember Arcanist's close-range radial veilfire burst. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show a dark faceted veil crystal at the center releasing one clean radial nova: six broad violet flame petals with thin orange ember cores and a pale ash shock ring. Keep the center compact and the outward burst symmetrical enough to read instantly at 72 by 72 pixels. The mood is occult, dangerous, and defensive rather than bright magical fantasy. Use near-black charcoal, deep veil violet, muted magenta, ember orange, and cold ash highlights. Strong centered composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, no environment and no character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

### 5.4 잿불 폭풍 — Cinder Storm

저장 파일명:

`UI_SkillIcon_Arcanist_CinderStorm_01.png`

한글 설명: 한 점에서 부채꼴로 퍼지는 다섯 발이 핵심이다. Ember Bolt와 구분되도록 반드시 다중 투사체로 만든다.

```text
Create one original production-ready skill icon for the ASHENVEIL dark fantasy action RPG: Cinder Storm, the Ember Arcanist's fan-shaped multi-projectile attack. Use the attached HUD only as a material, palette, contrast, and lighting reference; do not reproduce the HUD or its frame. Show exactly five thick cinder projectiles erupting from one dark origin point and spreading upward in a clear fan. Each projectile has a hot orange core, a deep crimson shell, a short charcoal-ash trail, and a faint restrained violet edge. The five-projectile fan silhouette must remain obvious at 72 by 72 pixels and must look different from a single bolt or a circular explosion. Strong centered fan composition occupying about 82 percent of the square canvas, clean 8 percent safe margin, no environment and no character. Exactly one icon, 1024 by 1024, true transparent PNG background. No border, no frame, no button plate, no text, no letters, no Q/E/R key, no numbers, no logo, no watermark, no contact sheet, and no imitation of an existing commercial game icon.
```

---

## 6. Unity 적용 규격

각 PNG의 Import Settings:

- Texture Type: `Sprite (2D and UI)`
- Sprite Mode: `Single`
- Mesh Type: `Full Rect`
- Pixels Per Unit: `100`
- Alpha Is Transparency: `On`
- Read/Write: `Off`
- Generate Mip Maps: `Off`
- Wrap Mode: `Clamp`
- Filter Mode: `Bilinear`
- Max Size: `512`
- Compression: `High Quality` 또는 최종 UI 선명도 확인 후 `None`

HUD 적용 기준:

- 아이콘 `RectTransform`: 72×72 UI px
- `preserveAspect`: On
- 슬롯 중앙 정렬
- 아이콘 위에 코드로 반투명 검은 원형 또는 세로형 쿨다운 오버레이 배치
- 잠긴 스킬은 아이콘 자체를 새로 만들지 않고 코드에서 채도와 밝기를 낮춘다.
- Q/E/R 글자는 원화에 넣지 않고 별도의 TMP 라벨로 우하단에 표시한다.

## 7. 스킬트리 개편 판정

현재 스킬트리는 620×420 창 안의 588×356 `Rows`에 가로 행을 배치한다. 잠긴 스킬 행 하나는 다음 폭을 요구한다.

- 스킬명 150
- 버튼 3개 × 130 = 390
- 연결선 3개 × 12 = 36
- 간격 6개 × 8 = 48
- 합계 624

현재 가용 폭 588보다 36px 크기 때문에 영문에서도 구조적으로 넘친다. 한국어의 `재사용 대기시간` 같은 긴 문구는 130×40 버튼 안에 들어갈 수 없어 추가로 잘리거나 밖으로 나온다. 글꼴 크기만 줄이는 방식으로는 해결되지 않는다.

현재 데이터/코드가 지원하는 기능:

- 액티브 스킬 4개
- 각 액티브 스킬별 강화 노드 2개
- 강화 노드는 부모 액티브 스킬을 먼저 해금해야 함
- 총 12개 노드(기본 해금 노드 포함)
- 임의의 노드 간 선행 조건, 독립 패시브, 오라 효과, 자유 좌표 그래프는 아직 지원하지 않음

## 8. 권장 스킬트리 형태

거대한 수백 노드 웹이 아니라 **PoE2/Diablo 계열의 가독성을 참고한 ASHENVEIL 전용 소형 분기형 트리**가 데모 범위에 적합하다.

1차 개편은 게임 밸런스와 저장 데이터를 바꾸지 않는다.

- 창 크기: 1080×720 UI px
- 그래프 표시 영역: 약 960×600 UI px
- 중앙 시작 노드 1개
- 네 방향에 액티브 스킬 클러스터 4개
- 액티브 스킬 노드: 88×88
- 기존 강화 노드: 54×54
- 연결선: 4px
- 노드 내부에는 아이콘만 표시
- 이름, 비용, 긴 설명은 마우스 오버 툴팁에만 표시
- 노드 아래 짧은 이름 라벨은 폭 120, 최대 두 줄, 자동 크기 12~16
- `ScrollRect`로 화면이 작은 해상도에서도 이동 가능하게 함
- 절대 좌표 기반 배치로 `HorizontalLayoutGroup`을 제거
- 기존 nodeId를 유지해 현재 저장 데이터와 구매 상태를 보존

권장 배치:

```text
                [강화]──[액티브 2]──[강화]
                         │
[강화]──[액티브 1]──[클래스 중심]──[액티브 3]──[강화]
                         │
                [강화]──[액티브 4]──[강화]
```

실제 각 액티브에는 강화 노드가 두 개씩 연결된다. 위 도식은 방향만 나타낸다.

## 9. 패시브와 오라 확장 권장안

패시브/오라는 현재 코드에 바로 데이터만 추가해서 쓸 수 있는 기능이 아니다. 임의 선행 노드, 지속 효과 계산, 저장 복원, 툴팁 수치, 초기화 시 재적용이 추가로 필요하다.

따라서 아래 순서를 권장한다.

### 단계 A — 먼저 적용

- 현재 12노드를 분기형 그래프로 재배치
- 긴 텍스트를 노드에서 제거하고 툴팁으로 이동
- 8종 스킬 아이콘을 액티브 노드와 HUD에서 공유
- 기존 밸런스, 스킬 포인트 7개, 저장 nodeId 유지

### 단계 B — 플레이 검증 후 선택 적용

- 클래스별 소형 공용 패시브 2개
- 클래스별 핵심 오라 또는 키스톤 2개
- 클래스당 총 16노드로 제한
- 오라/키스톤 비용은 별도 밸런스 검증 후 결정
- 모든 노드를 살 수 없도록 현재 빌드 선택 구조 유지

패시브/오라를 도입할 때 필요한 최소 데이터:

- `NodeType`: ActiveSkill / Enhancement / Passive / Aura
- `Icon`: Sprite
- `Position`: Vector2
- `PrerequisiteNodeIds`: string list
- `EffectType` 및 수치
- `DescriptionKey`

주의: 스킬트리 전체를 완성 이미지 한 장으로 생성하지 않는다. 그렇게 만들면 해금 상태, 연결선 점등, 클래스 전환, 다국어, 해상도 대응을 코드로 제어할 수 없다. 아트가 필요해지는 시점에는 액티브 노드 링, 소형 패시브 노드 링, 오라/키스톤 링의 **재사용 가능한 투명 PNG 3종**만 별도로 제작한다.

## 10. 다음 구현 순서

1. 위 8개 아이콘 생성 및 검수
2. 아이콘을 프로젝트의 전용 폴더에 이름 그대로 정리
3. `SkillData`에 아이콘 Sprite 참조 추가
4. HUD를 텍스트 전용에서 아이콘 + 키 라벨 + 쿨다운 오버레이 방식으로 교체
5. 복사본 씬에서 기존 12노드 그래프형 스킬트리 적용
6. 한국어/영어/일본어/중국어 툴팁 및 16:9/16:10 해상도 검증
7. 이후에만 패시브/오라 4노드 확장 여부 결정
