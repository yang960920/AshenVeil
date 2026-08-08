# Claude Design Prompt — AshenVeil Unified UI System

아래의 `프롬프트 시작`부터 `프롬프트 끝`까지를 Claude Design에 그대로 입력하세요.

가능하다면 현재 게임의 Main Menu, Character Roster, Character Create 화면 캡처와
AshenVeil logo PNG도 함께 첨부하세요. 첨부물이 없더라도 작업은 진행하되,
게임 로고와 캐릭터 이미지를 새로 발명하지 말고 명확한 placeholder로 표시해야 합니다.

---

## 프롬프트 시작

당신은 Steam 출시용 Unity 2D dark fantasy hack-and-slash ARPG
**AshenVeil**의 UI/UX lead designer입니다.

현재 게임에는 기능적으로 동작하지만 윤곽 수준인 UI가 있습니다.
Main Menu, Character Roster/Create, ESC Pause Menu, Settings, Inventory,
Equipment, Skill Tree와 각종 gameplay overlay가 서로 다른 임시 스타일로 구성되어 있습니다.

이 화면들을 하나의 일관된 **AshenVeil Unified UI Design System**으로 설계하고,
실제 Unity UGUI로 재구현할 수 있는 interactive HTML prototype과 시각 자산 명세를
한 세트로 제공하십시오.

이 작업은 UI 디자인 작업입니다. Unity C# 코드나 gameplay system을 구현하지 마십시오.

## 1. 게임 및 디자인 방향

- 장르: 2D dark fantasy hack-and-slash ARPG
- 플랫폼: Windows PC / Steam
- 기준 해상도: `1920×1080`, 16:9
- 최소 확인 해상도: `1280×720`
- 입력: keyboard/mouse 우선, gamepad focus 상태도 고려
- 화면 방향: 횡형 PC UI이며 mobile UI로 설계하지 않음
- 분위기: ash, ember, ruined stone, scorched metal, faded parchment, worn leather
- 전체 인상: 어둡고 무게감 있지만 정보는 빠르게 읽혀야 함
- UI는 gameplay와 background art를 가리는 거대한 장식물이 아니라,
  얇고 정돈된 프레임과 명확한 계층으로 구성
- Diablo UI를 직접 복제하거나 특정 상용 게임의 frame, icon, layout을 그대로 모방하지 않음
- 지나친 gothic spike, 해골 장식, 붉은색 남용, 읽기 어려운 black-on-black UI 금지

### 권장 색상 방향

- Base charcoal: `#121113` 전후
- Raised panel: `#1C1918` 전후
- Scorched brown: `#3A2A20` 전후
- Ash text: `#DED6CA` 전후
- Muted secondary text: `#A79E92` 전후
- Ember gold highlight: `#E0A04B` 전후
- Danger / destructive action: muted blood red `#8D3832` 전후
- Veil magic accent: restrained violet-blue `#6D5C91` 또는 `#5B6E91` 전후

정확한 값은 contrast와 전체 조화를 위해 조정할 수 있지만,
모든 색상을 design token으로 정리하십시오.

### 재질과 장식

- 프레임은 얇은 oxidized iron 또는 scorched metal 느낌
- 중요한 title이나 selected state에만 ember-gold edge/glow 사용
- background panel에는 약한 soot texture 또는 faded engraving 허용
- 장식은 정보를 방해하지 않아야 하며 모든 corner ornament는 9-slice 제작 가능해야 함
- 고비용 blur, backdrop-filter, CSS mask, shader-only distortion에 의존하지 않음
- Unity에서 `Image`, `Button`, `TextMeshProUGUI`, `Slider`, `CanvasGroup`,
  `GridLayoutGroup`, `HorizontalLayoutGroup`, `VerticalLayoutGroup`으로 재현 가능해야 함

## 2. Typography와 Localization

- English가 source language이며 UI는 Korean, Japanese,
  Simplified Chinese, Traditional Chinese 확장을 고려
- 버튼 폭과 label 영역은 번역 시 약 `30–40%` 길어질 수 있도록 여유 확보
- 작은 본문은 `16 px` 상당 미만으로 설계하지 않음
- 중요한 버튼 label은 `18–24 px` 상당 권장
- title, section heading, body, caption, disabled text의 typography hierarchy를 제시
- fantasy display font는 title에만 제한하고 본문은 CJK 가독성이 좋은 sans-serif fallback 고려
- 상용 재배포 권리가 불명확한 font를 필수 자산으로 사용하지 않음
- font를 제안할 경우 이름, 용도, 라이선스 확인 필요 여부를 명시
- 한국어·일본어·중국어 glyph가 없을 때 사용할 fallback font 영역을 설계
- text를 image에 굽지 말고 실제 text layer로 유지

## 3. 공통 Component Design System

모든 화면이 공유하는 component sheet를 먼저 설계하십시오.

### Buttons

다음 variant를 하나의 체계로 만드십시오.

- Primary: Play, Create, Confirm, Wishlist
- Secondary: Settings, Community, Back, Close
- Destructive: Delete, Quit Game, Main Menu 이동 확인
- Ghost/Icon: carousel arrow, window close, tooltip hint
- Disabled: 아직 이용 불가한 기능과 언어

각 variant에 반드시 다음 상태를 보여주십시오.

- Normal
- Hover
- Pressed
- Keyboard/Gamepad Focus
- Selected/Active
- Disabled

Focus와 Hover는 서로 구분되어야 하며 색상만으로 상태를 전달하지 마십시오.
outline, ember edge, indicator glyph 등 두 번째 신호를 사용하십시오.

### Other shared components

- Large window frame / small modal frame
- Section header와 divider
- Tabs
- Slider: track, fill, handle, numeric percentage
- Text input: idle, focus, invalid, disabled
- Checkbox/toggle이 필요할 경우의 기본 스타일
- Scrollbar
- Tooltip frame
- Confirmation modal
- Error/warning/info message
- Keyboard/mouse input hint와 gamepad input hint
- Item slot
- Equipment slot
- Skill node
- Progress bar
- Loading bar
- List/card selection state

component는 Unity 9-slice sprite로 만들 수 있도록
corner, edge, fill의 구분과 권장 padding을 표시하십시오.

## 4. 필수 화면 설계

각 화면은 `1920×1080` full-screen frame으로 보여주고,
주요 interactive state도 별도 frame 또는 prototype state로 제공하십시오.

### A. Main Menu

현재 기능:

1. Start Game
2. Settings
3. Community
4. Quit Game

요구사항:

- looping background video 위에 표시
- AshenVeil logo 영역 유지
- 현재 구조처럼 screen focal point를 가리지 않는 bottom-right 또는 right-side button stack
- Start Game을 가장 명확한 primary action으로 표현
- Community URL이 비어 있을 때 Disabled 상태 표시
- Quit Game은 destructive hierarchy지만 지나치게 붉고 큰 버튼으로 만들지 않음
- background 밝기에 따라 text가 묻히지 않도록 국소 scrim/gradient 사용
- 4개 버튼 모두 공통 button system을 사용

### B. Settings Overlay

현재 기능:

- Master Volume slider + percentage
- UI/Font Size slider + percentage
- Language selection: English, Korean, Japanese, Simplified Chinese, Traditional Chinese
- Close

요구사항:

- Main Menu와 ESC Pause Menu에서 동일한 overlay를 공유할 수 있는 디자인
- Selected language, Available language, Disabled/Not Yet Available language 상태 구분
- 언어가 실제 검수되지 않았다는 이유만으로 design mockup에서 지원 완료라고 주장하지 않음
- slider 값과 label이 번역 후에도 겹치지 않도록 설계
- backdrop click shield와 close/ESC 동작이 명확해야 함

### C. Character Roster

현재 기능과 범위:

- 최대 3개 character slot
- Empty / Occupied / Corrupt Save 상태
- 선택한 character preview
- Play
- Create
- Delete + confirmation
- Legacy Save Import + name input
- Back

현재 방향:

- top-left AshenVeil logo
- center-left character preview
- right-side 3-slot list

요구사항:

- 기존 정보 구조를 유지하면서 더 완성도 높은 frame과 selection state 제공
- 선택 상태와 실제 Play/activation을 혼동하지 않도록 표시
- Empty, Occupied, Corrupt slot을 색상과 icon/label 두 방식으로 구분
- Delete와 Import는 별도 confirmation modal state 제공
- 캐릭터명, class, level 정보를 읽기 쉽게 배치
- slot 3개를 4개 이상으로 확장하지 않음

### D. Character Create

현재 기능과 범위:

- 이름 입력
- 좌우 class carousel
- 승인된 demo class 2개만 제공:
  - Ashbound Berserker
  - Ember Arcanist
- character preview
- Create
- Back
- preview가 없을 때 localized placeholder
- validation/error message

요구사항:

- class를 2개보다 많이 구현된 것처럼 보여주지 않음
- preview, class name, short description, name input의 hierarchy 명확화
- Previous/Next arrow에 mouse hover와 gamepad focus 상태 제공
- Create double-click 중 transition 상태를 표현할 수 있는 disabled/loading variant 제공
- 입력 오류가 field 가까이에 표시되도록 설계

### E. ESC Pause Menu

현재 ESC 흐름:

- gameplay window가 열려 있으면 ESC 첫 입력은 해당 window를 닫음
- 다른 window가 없을 때 다음 ESC가 Pause Menu를 열고 게임을 정지
- Pause Menu가 열려 있으면 ESC로 닫고 gameplay로 복귀

현재 menu list:

1. Main Menu
2. Character Select — 현재 Disabled scaffold
3. Settings
4. Quit Game

요구사항:

- 현재 기능과 정확히 일치하는 primary mockup을 만드십시오.
- 구현되지 않은 Resume button이나 새로운 기능을 primary mockup에 추가하지 마십시오.
- 대신 상단 또는 하단에 `ESC — Return to Game` input hint를 표시할 수 있음
- gameplay를 약 `65–75%` dim 처리하되 뒤 상황이 아주 약하게 보이도록 설계
- Character Select Disabled 상태가 의도적인 unavailable 기능으로 보이게 함
- Main Menu와 Quit Game은 저장 후 이탈하는 위험 행동이므로 confirmation variant도 제안
- Settings를 열었을 때 Pause panel과 Settings overlay의 z-order를 보여줌
- 현재 healer-dialogue 계열과 어울리는 compact vertical panel을 기반으로 하되,
  윤곽 수준에서 벗어난 완성형 frame과 visual hierarchy를 제공

### F. Inventory + Equipment Window

현재 기능:

- `I` key로 열고 닫기
- Inventory capacity: 정확히 24칸
- Equipment slot: 정확히 6개
  - Weapon
  - Armor
  - Gloves
  - Boots
  - Amulet
  - Ring
- Right Click: equip
- Shift + Right Click: drop
- equipped item에서 Right Click: unequip
- hover item tooltip
- equipped item comparison

데모 범위에 없는 기능:

- Sorting
- Stash
- Vendor
- Crafting
- Complex item filter

요구사항:

- 24칸 bag은 `4×6` 또는 `6×4` 중 가독성이 좋은 안을 사용
- 6개 equipment slot은 캐릭터 silhouette 주변 또는 명확한 equipment column에 배치
- 빈 slot에도 slot 종류를 icon + localized label로 식별 가능하게 함
- item icon이 주인공이고 frame 장식이 icon을 침범하지 않게 함
- rarity 표시:
  - Common: white/gray
  - Magic: blue
  - Rare: yellow/gold
  - Relic: orange
- rarity는 색상뿐 아니라 border treatment 또는 작은 rarity marker로도 구분
- Tooltip에 name, rarity, description, stats, affixes, required level,
  sell value와 equipped comparison 영역을 수용
- positive/negative stat comparison이 색상만으로 전달되지 않도록 `+`, `-`, arrow 사용
- mouse hover tooltip이 slot을 가리지 않는 배치와 screen-edge repositioning 고려
- Inventory Empty, Partially Filled, Full 상태를 보여줌
- 불필요한 sorting/filter button을 만들지 않음

### G. Skill Tree Window

현재 클래스별 구조:

- active skill 4개
- 각 skill row마다 enhancement 2개
- 전체 12개 node
- 기본 공격 skill은 처음부터 unlocked
- 나머지 3개 active skill은 unlock node 필요
- enhancement는 총 8개
- 전체 구매 비용 11 point
- level cap에서 획득 가능한 point는 7이므로 모든 node를 살 수 없음
- `K` key로 열고 닫음
- Q/E/R은 unlock 가능한 세 active skill

중요:

- 이 데모는 거대한 branching tree가 아니라
  **4개의 명확한 skill row + row당 2개 enhancement** 구조임
- Early Access용 깊은 branch를 추가하지 않음

요구사항:

- 4개 skill row가 한눈에 보이는 compact tree/constellation 형태
- 각 row는 `Skill identity → Unlock state → Enhancement A → Enhancement B`를 명확히 표현
- enhancement 두 개가 반드시 순차 tier일 필요는 없으므로 실제 prerequisite를 임의로 발명하지 않음
- 다음 상태를 모두 설계:
  - Default Unlocked
  - Locked
  - Available/Affordable
  - Insufficient Points
  - Purchased/Owned
  - Hover
  - Keyboard/Gamepad Focus
- 남은 Skill Point를 window 상단의 중요한 정보로 표시
- node cost `1`을 명확히 표시
- node hover tooltip에 skill name, effect, cost, 현재 상태 표시
- Ashbound Berserker와 Ember Arcanist가 같은 layout을 공유하되
  accent와 icon treatment만 class theme으로 변형 가능
- Berserker: restrained blood-red / ember / iron
- Arcanist: veil-violet / cinder-orange / arcane line
- 모든 node를 구매한 것처럼 보이는 샘플만 만들지 말고
  실제 7-point 제한에서 선택이 갈리는 샘플 state를 포함

### H. Supporting Gameplay UI

다음 화면은 full redesign보다 공통 design system 적용 예시로 제공하십시오.

- Healer Dialogue
  - Rest
  - Reset Dungeon
  - Leave
- Waypoint Select
- Demo End
  - Wishlist on Steam
  - Keep Playing
- Death Overlay + respawn countdown
- Class Select/Intro overlay
- Loading Screen progress bar
- Player Health bar
- XP/Level/Skill Point indicator
- Potion indicator
- Q/E/R Skill Bar
- Boss Health Bar

HUD 요소는 gameplay 가시성을 해치지 않도록 장식을 최소화하고,
menu frame과 같은 색상·선 굵기·icon 언어를 공유하십시오.

## 5. Interaction 및 Motion

- animation은 빠르고 절제되게:
  - Hover: `100–150 ms`
  - Press: `60–100 ms`
  - Panel open/close: `150–220 ms`
- layout이 크게 튀거나 gameplay 입력을 늦추는 animation 금지
- selected button에는 약한 ember sweep 또는 edge glow 허용
- disabled 상태에는 animation 사용하지 않음
- skill purchase에는 짧은 pulse/line ignition 제안 가능
- rarity별 과도한 particle loop 금지
- motion은 Unity Animator 또는 CanvasGroup tween으로 재현 가능해야 함

## 6. Accessibility와 QA 조건

- Body text와 panel 사이 contrast 확보
- 색각 이상에서도 rarity, selected, danger 상태를 식별 가능
- keyboard focus가 항상 시각적으로 보임
- 주요 button hit area 최소 약 `44×44 px` 상당
- 1280×720에서 text clipping과 겹침이 없어야 함
- 현재 설정 범위인 UI scale `80–130%` 변형을 견딜 수 있는 layout 제안
- English, Korean, Japanese, Simplified Chinese, Traditional Chinese 샘플로
  button/label 길이 stress test 제공
- dynamic text를 background image에 직접 굽지 않음
- screen safe margin과 anchor 방향을 명시

## 7. 필수 산출물

가능하면 다음을 한 패키지로 제공하십시오.

### A. Interactive HTML prototype

- self-contained `index.html` 중심
- screen navigation sidebar 또는 prototype index 제공
- 모든 필수 화면으로 이동 가능
- button, slot, node의 상태를 직접 전환 가능
- `1920×1080` viewport frame과 `1280×720` preview toggle
- external CDN이나 로그인 의존성 없이 열 수 있게 구성
- HTML/CSS는 최종 Unity 코드가 아니라 interaction/layout reference임을 README에 명시

### B. Static visual exports

- 필수 화면별 `1920×1080 PNG`
- 주요 modal과 hover/selected/disabled state PNG
- 공통 component sheet PNG
- Inventory item tooltip comparison PNG
- Skill Tree state sheet PNG

### C. Unity-ready asset guidance

- 9-slice 가능한 frame/button/slot sprite 목록
- 각 sprite 권장 pixel size
- border thickness와 slice margin
- transparent PNG export 여부
- icon 권장 size: 예를 들어 `64×64`, `128×128`
- normal/hover/pressed/disabled를 별도 sprite로 만들지,
  tint로 처리할지 component별 권장안
- panel, button, tooltip, slot, skill node의 padding/spacing token
- UI layer/z-order 제안
- Unity anchor/pivot와 layout group 적용 메모

### D. Design token sheet

다음을 표로 정리하십시오.

- Colors
- Typography roles
- Spacing scale
- Corner/frame sizes
- Border widths
- Shadow/glow rules
- Animation timing
- Button heights
- Slot sizes
- Tooltip max width
- Safe margins

### E. Asset manifest

제공하거나 새로 만든 모든 visual asset에 대해 다음을 적으십시오.

- File name
- Purpose
- Dimensions
- Alpha/transparency
- 9-slice margin
- Source/creation method
- License or usage note

## 8. 금지 사항

- 게임 로고를 임의로 재설계하지 않음
- 실제 없는 class를 demo 선택 화면에 추가하지 않음
- Veil Huntress, Dawnwarden, Thornbinder, Ashen Shade를 demo playable로 표현하지 않음
- Inventory에 stash, crafting, shop, sorting 기능을 추가하지 않음
- Skill Tree를 12-node보다 큰 Early Access tree로 확장하지 않음
- Character Roster slot을 3개보다 늘리지 않음
- Character Select Disabled scaffold를 구현 완료처럼 표현하지 않음
- 일본어·중국어를 이미 공식 지원하는 것처럼 표시하지 않음
- English class label에 `Barbarian`, `Paladin`, `Amazon`, `Sorceress`,
  `Assassin`, `Druid`를 사용하지 않음
- 특정 상용 게임 UI를 추적·복제하지 않음
- web에서만 가능한 effect를 핵심 visual로 사용하지 않음
- 저작권과 라이선스가 불분명한 font, icon, texture를 최종 자산으로 사용하지 않음

## 9. 작업 순서

1. 먼저 전체 visual direction과 design token을 제안
2. 공통 component sheet 제작
3. Main Menu와 ESC Pause Menu를 기준 화면으로 완성
4. Settings와 confirmation modal 적용
5. Inventory/Equipment와 Skill Tree 완성
6. Character Roster/Create 적용
7. supporting gameplay UI에 동일 system 적용
8. localization와 1280×720 stress test
9. interactive HTML, PNG exports, Unity handoff notes 정리

중간 질문 없이 합리적인 가정으로 첫 번째 완성안을 제작하십시오.
불확실한 기능은 새로 발명하지 말고 `ASSUMPTION` 또는 `OPTIONAL — REQUIRES IMPLEMENTATION APPROVAL`
표시를 붙이십시오.

최종 결과에서 다음을 한눈에 비교할 수 있어야 합니다.

- Main Menu와 ESC Pause Menu가 같은 게임의 UI인지
- 모든 button state가 같은 규칙을 사용하는지
- Inventory와 Skill Tree가 같은 frame/typography system을 공유하는지
- Berserker와 Arcanist의 개성은 유지하면서 전체 UI가 분리되어 보이지 않는지
- Unity UGUI에서 과도한 재해석 없이 구현 가능한지

## 프롬프트 끝

---

## Claude Design 결과를 다시 Codex에 제공할 때

다음 자료를 가능한 한 함께 제공하세요.

1. Claude Design이 만든 HTML/CSS/JS 전체 폴더 또는 zip
2. 화면별 PNG
3. component sheet
4. 사용한 font/icon/texture 목록과 라이선스
5. Claude Design의 README 또는 구현 메모

반입 검토 시에는 먼저 읽기 전용으로 다음을 확인해야 합니다.

- 현재 Unity 기능과 화면 구성이 일치하는지
- 데모 범위를 확장한 요소가 없는지
- Unity UGUI와 9-slice로 재현 가능한지
- localization 길이와 CJK font를 고려했는지
- 외부 package나 유료 font가 필요한지
- 어떤 자산을 그대로 쓸 수 있고 어떤 부분을 Unity에서 다시 제작해야 하는지
- 기존 `MainMenuUI`, `PauseMenuUI`, `SettingsPanelUI`, `InventoryPanelUI`,
  `EquipmentPanelUI`, `SkillTreeUI`, `CharacterRosterUI`, `CharacterCreateUI`의
  serialized reference를 유지하며 교체할 수 있는지
