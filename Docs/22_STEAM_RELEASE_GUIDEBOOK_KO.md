# ASHENVEIL Steam 출시·제출 가이드북

작성일: 2026-08-12  
대상: Steam 상점 페이지, Steam Next Fest 2026년 10월 데모, 이후 Windows PC 출시  
내부 프로젝트: `AshenVeil` / 공식 영문 표시명: `ASHENVEIL` / 개발사 표기: `MongMaStudio`  
문서 상태: 작업용 기준서 — 코드·Unity 설정·Steamworks 외부 상태가 바뀌면 갱신 필요  

이 문서는 처음 Steam에 게임을 제출하는 사람도 순서대로 따라갈 수 있도록 작성했다. 프로젝트 문서, Unity 설정, 런타임 코드, 현지화 테이블을 2026-08-12 기준으로 읽어 확인했으며, 이 문서를 만들면서 게임 코드와 Unity 설정은 수정하지 않았다.

---

## 1. 먼저 보는 현재 결론

| 항목 | 현재 결론 | 지금 Steam에 표기해도 되는가 |
| --- | --- | --- |
| 게임명 | `ASHENVEIL` / `잿빛 장막` / `灰の帳` / `灰烬帷幕` / `灰燼帷幕` | 해당 Steam 언어에 정확히 일치시켜 표기 |
| 개발사 | `MongMaStudio` | 오너가 법적·브랜드 표기를 최종 확인한 뒤 사용 |
| 플랫폼 | Windows 64-bit / Steam | Windows만 표기 가능. macOS·Linux는 표기 금지 |
| 장르 | 2D 다크 판타지 핵앤슬래시 액션 RPG | 예 |
| 게임 모드 | 싱글 플레이 | 예 |
| 핵심 루프 | 전투 → 무작위 장비 획득 → 장착·성장 → 던전 진행 → 보스 | 예 |
| 데모 클래스 | 광전사(`Ashbound Berserker`), 원소술사(`Ember Arcanist`) | 원소술사의 최종 아트·사운드·전체 완주 검증 후 두 클래스를 함께 홍보 |
| 입력 | 키보드·마우스 | 예 |
| 컨트롤러 | 게임플레이 전체 지원 미구현 | `Controller Support` 또는 `Full Controller Support` 표기 금지 |
| 공식 지원 언어 | 현재 안전하게 확정 가능한 언어는 영어 | 한국어·일본어·중국어는 아래 조건 완료 전 공식 지원 표기 금지 |
| 출시 예정일 | 프로젝트 안에 정식 출시일 결정이 없음 | 공개 표시는 `Coming Soon` 권장. Steamworks 내부 날짜는 오너가 별도 결정 |
| 시스템 요구사항 | 최종 최소 사양 실측이 아직 없음 | 추정 CPU·GPU를 상점에 게시하지 말고 7장의 테스트 절차를 먼저 수행 |
| Steam 기능 | 싱글 플레이 외 기능은 미확정 | Steam Cloud, 도전 과제, Steam Deck 호환 등을 완료 전 선택 금지 |
| 현재 릴리스 위험도 | **높음 (High)** | 마케팅 자산, 번역 검수, 최소 사양, AI 증빙, RC 검수가 남아 있음 |

가장 중요한 원칙은 하나다.

> Steam 상점에는 “출시 때 실제로 플레이할 수 있고, 현재 심사 빌드에서 검증된 내용”만 쓴다.

---

## 2. Steamworks에 입력할 게임 정보

### 2.1 게임명

- English: **ASHENVEIL**
- 한국어: **잿빛 장막**
- 日本語: **灰の帳**
- 简体中文: **灰烬帷幕**
- 繁體中文: **灰燼帷幕**
- 개발사·퍼블리셔 : **MongMaStudio**

위 다섯 표기는 2026-08-13 오너가 확정한 공식 현지화 게임명이다. Steamworks의 각 언어 앱 이름, 캡슐 로고, 트레일러 타이틀 카드에는 해당 언어 표기를 글자 단위로 동일하게 사용한다. Unity `productName`은 공식 영문 표시명 `ASHENVEIL`을 사용한다. 코드·저장 경로·파일명의 내부 식별자 `AshenVeil`은 호환성을 위해 유지한다.

### 2.2 짧은 설명 — 한국어 초안

아래 문장은 Steam의 Short Description에 넣을 수 있는 작업용 초안이다. 공개 전 한국어 마케팅 문장 최종 검수를 한 번 진행한다.

> 저주받은 무리를 베고 무작위 장비를 모아, 잿빛 장막 너머의 수호자에게 도전하세요. 빠른 전투와 전리품 성장이 중심인 2D 다크 판타지 핵앤슬래시 액션 RPG입니다.

### 2.3 Short Description — 영어 원문 초안

영어가 프로젝트의 현지화 원문 언어다.

> Cut through cursed hordes, collect randomized gear, and challenge the guardian beyond the AshenVeil in a fast-paced 2D dark fantasy hack-and-slash action RPG.

짧은 설명에는 출시일, “Now Available”, 할인, 수상, 외부 링크를 넣지 않는다. Steam 공식 문서도 짧은 설명에 장르와 차별점을 빠르게 전달하고 시간에 따라 낡는 문구를 피하라고 안내한다.

### 2.4 게임 상세 설명 — 한국어 초안

아래는 `About This Game`에 사용할 수 있는 안전한 범위의 원고다. 미완성 기능, 멀티플레이, 런타임 절차 생성, 6개 클래스 전체를 약속하지 않는다.

> **산 자들의 세계를 지키던 장막이 재가 되어 무너졌다.**
>
> 잿불 속에서 저주받은 존재들이 기어 나온다. 휘청이는 망자와 뼈 궁수, 불타는 파수병을 헤치고 폐허 깊은 곳으로 내려가 장막의 파수꾼과 맞서라.
>
> **빠르고 읽기 쉬운 2D 전투**
>
> 적의 무리를 베고, 위험한 공격 신호를 읽어 피하고, 강력한 스킬로 전세를 뒤집으세요. 벽과 지형을 고려한 이동, 엘리트 적, 단계가 바뀌는 보스 전투가 끊임없이 판단을 요구합니다.
>
> **서로 다른 두 가지 전투 방식**
>
> 분노를 힘으로 바꾸는 근접 전사 광전사와, 잿불과 장막불을 다루는 원거리 시전자 원소술사 중 하나를 선택하세요. 각 클래스는 4개의 액티브 스킬과 고유 스킬 트리를 가집니다.
>
> **전투를 바꾸는 전리품**
>
> 적은 서로 다른 희귀도와 능력치를 지닌 무작위 장비를 떨어뜨릴 수 있습니다. 새 장비를 비교하고 장착해 공격 방식과 성장 방향을 바꾸세요.
>
> **마을에서 던전 깊은 곳까지**
>
> 마을에서 다음 원정을 준비하고, 폐허가 된 던전을 탐색하며, 웨이포인트를 열어 더 깊은 구역으로 전진하세요. 마지막에는 장막의 파수꾼이 기다립니다.
>
> **Steam Next Fest 데모**
>
> 데모에서는 두 클래스 중 하나를 선택해 마을에서 출발하고, 던전을 돌파해 보스와 맞서는 잿빛 장막의 핵심 루프를 경험할 수 있습니다.

주의: “두 클래스” 문장은 `Ember Arcanist`의 최종 아트, Animator, VFX, SFX, 저장·불러오기, 처음부터 보스까지의 전체 완주가 완료된 심사 빌드에서만 유지한다. 하나라도 미완이면 해당 문장을 한 클래스 기준으로 수정하고 원소술사 장면을 영상·스크린샷에서 제외한다.

### 2.5 About This Game — 영어 원문 초안

> **The Veil that guarded the living world has burned to ash.**
>
> Cursed creatures crawl from the embers. Cut through shambling thralls, bone archers, and burning wardens as you descend into the ruins and confront the guardian beyond the Veil.
>
> **Fast, readable 2D combat**
>
> Carve through enemy hordes, read dangerous attack telegraphs, and turn the fight with powerful skills. Wall-aware movement, elite enemies, and a multi-phase boss keep every encounter active.
>
> **Two distinct ways to fight**
>
> Choose the Ashbound Berserker, a relentless melee warrior fueled by fury, or the Ember Arcanist, a ranged caster wielding ember and veilfire. Each class has four active skills and its own skill tree.
>
> **Loot that changes your run**
>
> Enemies can drop randomized gear across multiple rarities. Compare and equip new items to improve your build and change how you fight.
>
> **From town to the depths**
>
> Prepare for your next sortie in town, explore a ruined dungeon, unlock waypoints, and push toward the Veilwarden waiting at the end.
>
> **Steam Next Fest Demo**
>
> Choose one of two classes, leave town, clear the dungeon, and face its guardian in a focused demonstration of AshenVeil's core combat and loot loop.

영문 원고에도 내부 참고 명칭인 `Barbarian`, `Sorceress`, `Amazon`, `Paladin`, `Druid`, `Assassin`을 사용하지 않는다. 공식 영문 클래스명은 `Ashbound Berserker`와 `Ember Arcanist`다.

### 2.6 장르와 태그

Steam 장르 선택 초안:

- Action
- RPG
- Indie

Steam 태그 권장 우선순위:

1. Action RPG
2. Hack and Slash
3. Loot
4. Dungeon Crawler
5. Dark Fantasy
6. 2D
7. Top-Down
8. Singleplayer
9. Action
10. RPG
11. Character Customization
12. Atmospheric
13. Fantasy
14. Difficult
15. Indie

첫 5개가 게임을 가장 정확하게 설명하도록 유지한다. 실제 Steam 태그 마법사에 없는 표현은 가장 가까운 공식 태그로 바꾼다. `Souls-like`, `Roguelike`, `Procedural Generation`, `Multiplayer`, `Online Co-Op`은 현재 게임 구조와 맞지 않으므로 선택하지 않는다.

### 2.7 지원 언어

2026-08-12 프로젝트 파일을 직접 집계한 결과다.

| 언어 | Unity Locale | 문자열 테이블 상태 | 사람 검수 상태 | 지금 Steam 공식 지원 표기 |
| --- | --- | ---: | --- | --- |
| 영어 | `en` | 176/176 값 존재 | 원문 언어 | **Interface만 우선 표기 가능** |
| 한국어 | `ko` | 176/176 값 존재 | AI 초안. 기존 검수표 93행 중 2행만 완료 | **아직 표기하지 않음** |
| 일본어 | `ja` | 0/176 | 번역 없음 | 표기 금지 |
| 중국어 간체 | `zh-Hans` | 0/176 | 번역 없음 | 표기 금지 |
| 중국어 번체 | `zh-Hant` | 0/176 | 번역 없음 | 표기 금지 |

중요한 정정 사항:

- 코드 구조는 5개 언어를 받을 수 있지만, “Locale가 존재한다”는 사실과 “번역이 완료됐다”는 사실은 다르다.
- 한국어는 값이 모두 들어 있으나 AI 초안이므로 176개 전체를 사람이 검수한 뒤 공식 지원으로 올린다.
- `Docs/18_KO_TRANSLATION_REVIEW.md`에는 93행만 있어 현재 테이블의 나머지 83개가 검수표에 없다. 한국어 공식 지원 전에 검수표도 최신 테이블과 맞춰야 한다.
- 일본어와 중국어 두 종류는 테이블이 비어 있으므로 현재는 영어 fallback이 보일 뿐, 해당 언어 지원이 아니다.
- 음성 더빙은 확인되지 않았다. `Full Audio`는 모든 언어에서 선택하지 않는다.
- 대사가 음성으로 재생되는 게임이 아니라면 `Subtitles`를 억지로 선택하지 말고 `Interface` 중심으로 표기한다.

Steam 상점 페이지 번역과 게임 내부 번역은 별개다. 게임 내부 한국어가 완료돼도 Steam의 한국어 Short Description과 About This Game은 Steamworks 편집기에서 따로 입력해야 한다.

### 2.8 시스템 요구사항

현재 확정 가능한 사실:

- 대상 빌드: `StandaloneWindows64`
- Unity: `6000.3.5f2`, URP `17.3.0`
- 기본 해상도: 1920×1080
- 2026-07-19 Windows 64-bit 비개발 빌드 생성과 메인 메뉴 실행 성공
- 당시 최종 빌드 약 1.3GB, 이후 체크리스트에는 약 1.8GB가 기록됨
- 메인 메뉴 상태 Working Set 약 453MB, Private Memory 약 836MB
- 빌드 내 비압축 텍스처가 약 1.1GB였고 던전에 최대 254마리 초기 배치 성능 위험이 남아 있음
- 최소 사양 PC 전체 플레이 실측은 아직 없음

따라서 아래 값을 그대로 게시하지 말고, 빈칸을 실제 테스트 결과로 채운다.

#### 최소 사양 입력 템플릿

```text
OS: Windows 10 64-bit [실제 Windows 10 실행 확인 후 확정]
Processor: [가장 낮은 테스트 PC의 CPU 모델]
Memory: [전체 던전 최고 사용량에 여유를 더한 값] GB RAM
Graphics: [1080p 최저 옵션에서 목표 FPS를 지킨 가장 낮은 GPU], [실측 VRAM] GB VRAM
DirectX: Version 11 [D3D11 전체 완주 후 확정]
Storage: [최종 Steam 설치 크기 + 업데이트 여유] GB available space
Additional Notes: Keyboard and mouse required.
```

#### 권장 사양 입력 템플릿

```text
OS: Windows 11 64-bit
Processor: [1080p 권장 옵션에서 목표 FPS를 지킨 CPU]
Memory: [실측 후 확정] GB RAM
Graphics: [1080p 권장 옵션에서 목표 FPS를 지킨 GPU], [실측 VRAM] GB VRAM
DirectX: Version 12 [D3D12 전체 완주 후 확정]
Storage: [최종 Steam 설치 크기 + 업데이트 여유] GB available space
Additional Notes: SSD recommended. [실제로 HDD와 비교한 경우에만 유지]
```

#### 초보자용 최소 사양 결정 방법

1. Steam에 올릴 것과 동일한 **Release 빌드**를 만든다. `Development Build`는 끈다.
2. 후보 PC의 CPU, GPU, RAM, Windows 버전을 메모한다.
3. 1920×1080에서 새 게임부터 보스 처치까지 한 번 완주한다.
4. 가장 적이 많은 방과 보스 2페이즈에서 FPS, 끊김, 메모리, VRAM을 확인한다.
5. Town↔Dungeon 이동, 던전 초기화, 저장 후 재실행도 확인한다.
6. 목표 FPS 아래로 자주 떨어지거나 메모리 부족이 발생하면 그 PC는 최소 사양이 아니다.
7. 통과한 가장 낮은 PC를 최소 사양으로, 안정적으로 여유가 있는 PC를 권장 사양으로 적는다.

내부 첫 시험값으로 저장 공간 `4GB`를 확인해 볼 수는 있지만, 최종 Steam depot의 설치 크기와 업데이트 여유를 확인하기 전에는 게시 확정값으로 쓰지 않는다. CPU·GPU 모델은 코드만 보고 정할 수 없다.

### 2.9 출시 예정일

프로젝트 안에는 정식 출시일 결정이 없다. Steam Next Fest 2026년 10월 참가 조건상 기본 게임의 출시는 행사 종료인 **2026-10-26 이후**여야 한다.

권장 입력:

- 플레이어 공개 표시: **Coming Soon**
- Steamworks 내부 `Specified release date`: 오너가 실제로 달성 가능한 2026-10-26 이후 날짜를 입력
- 공개 범위는 나중에 정확한 날짜, 월·연도, 분기, 연도로 변경 가능

`2026-10-19`는 데모가 공개되는 Next Fest 시작일이지 정식 게임 출시일이 아니다. 두 날짜를 혼동하지 않는다. Steamworks 내부 날짜는 공개하지 않더라도 정확한 예정일을 하나 입력해야 하며, 해당 날짜 2주 전부터는 변경이 제한될 수 있다.

---

## 3. 캡슐·라이브러리·아이콘 자산 제작 가이드

### 3.1 필수 규격

| 자산 | 규격 | 형식·핵심 규칙 | 상태 |
| --- | ---: | --- | --- |
| Header Capsule | 920×430 | 게임 아트 + 읽기 쉬운 로고 | 제작 필요 |
| Small Capsule | 462×174 | 작은 크기에서도 로고를 크게·선명하게 | 제작 필요 |
| Main Capsule | 1232×706 | 장르와 실제 플레이 감각이 즉시 보여야 함 | 제작 필요 |
| Vertical Capsule | 748×896 | 세로 구도, 캐릭터 실루엣과 로고 강조 | 제작 필요 |
| Library Capsule | 600×900 | 로고 포함 필수 | 제작 필요 |
| Library Hero | 3840×1240 PNG | **글자·로고 금지**, 아트만 사용 | 제작 필요 |
| Library Logo | 가로 1280px 또는 세로 720px PNG | 투명 배경, 로고타입 외 문구 금지 | 원본 후보 존재, 최종 출력 필요 |
| Library Header | 920×430 | 로고가 읽히는 브랜드 이미지 | 제작 필요 |
| Shortcut Icon | 256×256 또는 512×512 | ICO 또는 PNG | 제작 필요 |
| App Icon | 184×184 | **JPG 필수** | 제작 필요 |
| Screenshots | 최소 1920×1080, 16:9 | 공식 최소 5장, 프로젝트 목표 7장 이상 | 촬영 필요 |
| Page Background | 1438×810 | 선택 사항, 어둡고 방해되지 않는 배경 | 선택 |

2024년 8월 이후 예전 저해상도 캡슐 규격은 허용되지 않는다. 반드시 현재 템플릿과 위 크기를 쓴다.

### 3.2 원본을 분리해서 만들어야 하는 이유와 구조

한 장으로 합쳐진 그림만 받으면 캡슐 비율마다 캐릭터 얼굴이나 로고가 잘리고, 중국어 로고 교체도 어려워진다. 제작자에게 다음 레이어가 분리된 작업 원본을 요청한다.

```text
AshenVeil_KeyArt_Master.psb 또는 .psd
├─ 01_BACKGROUND
│  ├─ ruins
│  ├─ ash_fog
│  └─ distant_fire
├─ 02_CHARACTER
│  ├─ berserker
│  ├─ ember_arcanist
│  └─ enemies_or_veilwarden
├─ 03_FOREGROUND_EFFECTS
│  ├─ embers
│  └─ weapon_or_spell_fx
└─ 04_LOGO
   ├─ logo_en
   ├─ logo_zh_hans
   └─ logo_zh_hant
```

납품받을 파일:

- 레이어가 살아 있는 마스터 `.psd` 또는 `.psb`
- 로고 없는 배경 PNG
- 캐릭터별 투명 PNG
- 전경 효과 투명 PNG
- 영어·중국어 간체·중국어 번체 로고 투명 PNG
- 규격별 최종 출력 PNG/JPG
- 사용 폰트, 제작 도구, AI 사용 여부, 라이선스 증빙

현재 프로젝트의 `Assets/_Project/Art/MainMenu/MainMenu_Logo.png`는 1881×836, 투명 알파 채널이 있는 영문 로고다. 가로 1280px Library Logo로 축소할 수 있는 원본 후보지만 다음을 먼저 확인한다.

- 최종 공식 로고로 승인됐는가
- AI 생성 또는 폰트의 상업 이용 증빙이 있는가
- 밝고 어두운 배경 모두에서 읽히는가
- 1280px로 줄였을 때 날카로운 획이 뭉개지지 않는가
- 중국어 로고의 공식 명칭과 서체가 사람 검수됐는가

### 3.3 AshenVeil 캡슐 방향성

마케팅 핵심 메시지는 “2D 다크 판타지 핵앤슬래시 + 몰려드는 적 + 강한 스킬 + 전리품”이다.

권장 키아트 구도:

- 주인공 광전사를 가장 큰 실루엣으로 배치한다.
- 반대편 또는 뒤쪽에 원소술사의 불·장막불 색을 넣어 두 전투 방식을 암시한다.
- 배경에는 폐허, 잿빛 장막, 보스의 실루엣을 넣는다.
- 작은 적 무리와 무기 궤적을 통해 액션 장르임을 보여준다.
- 회색·검정 바탕에 잿불 주황색과 장막 청록색을 포인트로 사용한다.
- 실제 게임이 2D 탑다운·쿼터뷰라는 사실과 너무 동떨어진 실사 3D 포스터처럼 보이지 않게 한다.

규격별 편집 원칙:

- `Small Capsule`: 배경 디테일을 줄이고 로고를 거의 꽉 차게 둔다. 120×45 자동 축소에서도 읽어 본다.
- `Header/Main Capsule`: 캐릭터, 적 무리, 폐허를 함께 보여 장르를 설명한다.
- `Vertical/Library Capsule`: 상단 또는 하단 로고, 중앙 캐릭터 실루엣으로 세로 흐름을 만든다.
- `Library Hero`: 로고나 글자를 절대 넣지 않는다. 핵심 얼굴·실루엣은 중앙 860×380 안전 영역 안에 둔다.
- `Library Logo`: 투명 배경 로고만 둔다. 그림자나 외곽선은 Hero 위에서도 읽힐 만큼만 사용한다.
- `App/Shortcut Icon`: 글자 전체를 억지로 넣지 말고 `A`, 장막 문양, 불씨 같은 단순한 심볼을 사용한다.

### 3.4 캡슐에 넣으면 안 되는 것

- 리뷰 점수, 수상 로고, “Best RPG” 같은 평가 문구
- 할인율, 가격, “출시 예정”, “지금 찜하기” 같은 마케팅 문구
- 다른 게임·DLC 홍보
- 게임 제목·공식 부제 외의 일반 문장
- 실제 게임에 없는 클래스·적·환경

Steam 기본 캡슐에는 게임 아트, 게임명, 공식 부제만 허용된다. 기간 한정 업데이트 문구는 `Artwork Override` 기능으로 올려야 하며, 지원 언어에 맞게 현지화해야 한다.

### 3.5 로고 현지화 작업 순서

1. 공식명은 `ASHENVEIL`, `잿빛 장막`, `灰の帳`, `灰烬帷幕`, `灰燼帷幕`로 고정한다.
2. Steamworks의 현지화 앱 이름과 로고 글자가 정확히 일치하게 한다.
3. 같은 배경·캐릭터 원본에 `logo_en`, `logo_ko`, `logo_ja`, `logo_zh_hans`, `logo_zh_hant`만 교체해 출력한다.
4. 각 언어의 Small Capsule을 실제 120×45 크기로 축소해 읽힌다는 확인을 받는다.
5. 공개 전 일본어·중국어 원어민에게 글자 형태와 자연스러움을 최종 검수받되, 명칭 변경은 오너의 새 결정 없이는 하지 않는다.

AI가 공식 게임명을 변형하거나 임의의 번역명을 새로 제안해 로고에 넣으면 안 된다. 이름 변경은 검색, 상표, Steam 라이브러리 표시까지 영향을 준다.

---

## 4. 스크린샷 7장 구성안

Steam 공식 최소는 5장이지만, AshenVeil은 7장 이상을 준비한다. 첫 4장만 보고도 전투, 클래스 차이, 전리품, 보스를 이해할 수 있어야 한다.

| 순서 | 장면 | 보여줄 핵심 | 환경·스테이지 | 촬영 조건 |
| ---: | --- | --- | --- | --- |
| 1 | 광전사 대규모 전투 | 근접 타격감, 적 무리, HUD | Ruined Outskirts 전투 구역 | 스킬 이펙트와 다수 적이 겹치되 주인공은 선명하게 |
| 2 | 원소술사 원거리 전투 | 두 번째 클래스, 투사체·광역기 | 다른 구조의 깊은 던전 방 | 최종 전용 아트·VFX·SFX 검증 후 촬영 |
| 3 | 희귀 전리품 획득 | 핵심 보상 루프, 아이템 희귀도 | 엘리트 전투 직후 | 아이템 드롭과 HUD가 읽혀야 함 |
| 4 | Veilwarden 보스전 | 공격 예고, 회피, 보스 체력바 | 보스 방 | 가장 알아보기 쉬운 패턴과 2페이즈 사용 |
| 5 | Town 출정 준비 | 분위기 전환, Emberkeeper, Waystone | Town | 전투 화면과 확실히 다른 색·조명 |
| 6 | 장비 비교·성장 | 인벤토리, 장착 전후 능력치 | UI + 실제 게임 배경 | 디버그 정보 없이 글자가 선명한 언어 버전 |
| 7 | 던전 깊이·웨이포인트 | 탐험, 진행, 환경 다양성 | Waypoint 안전 방 또는 먼 깊이 | 보스 방·입구와 다른 실루엣을 선택 |

프로젝트의 실제 플레이 씬은 현재 `01_Town`과 `02_Dungeon01_RuinedOutskirts` 두 개다. “서로 다른 환경 또는 스테이지 3개”를 시각적으로 충족하려면 다음 네 구역이 서로 다르게 보여야 한다.

1. Town
2. Ruined Outskirts 입구·전투 구역
3. 던전 깊은 곳·Waypoint 안전 방
4. Veilwarden 보스 방

던전 입구, 깊은 곳, 보스 방이 같은 타일·같은 조명으로 보이면 스크린샷만 바꿔도 환경 다양성이 생기지 않는다. 이 경우 오너가 최종 아트·조명·장식 차이를 먼저 완성한 다음 촬영한다. 새 시스템이나 새 클래스를 추가할 필요는 없고, 승인된 데모 범위 안의 구역을 명확히 구분하면 된다.

### 스크린샷 촬영 체크리스트

- [ ] 최종 RC 후보의 실제 플레이 화면이다.
- [ ] 1920×1080 이상, 16:9다.
- [ ] Unity Editor의 Game View를 대충 자른 이미지가 아니라 Release Player에서 캡처했다.
- [ ] Console, Gizmo, FPS 디버그, 마우스 커서, 임시 버튼이 없다.
- [ ] Placeholder 캐릭터·적·보스·UI가 없다.
- [ ] 실제 HUD를 적절히 보여준다.
- [ ] 콘셉트 아트나 사전 렌더 영상을 게임플레이 스크린샷으로 올리지 않는다.
- [ ] 첫 4장만 봐도 전투·클래스·전리품·보스를 이해할 수 있다.
- [ ] 최소 4장은 과한 유혈 표현이 없어 Steam의 `Suitable for all ages`로 정직하게 표시할 수 있다.
- [ ] 화면 속 언어별 UI가 실제 지원 언어와 일치한다.

---

## 5. 게임플레이 트레일러 제작안

첫 번째 트레일러는 시네마틱 티저가 아니라 실제 플레이 중심으로 만든다. 권장 길이는 약 55~75초이며, 로고 인트로를 길게 넣지 않는다.

### 60초 예시 구성

| 시간 | 화면 | 전달 메시지 |
| ---: | --- | --- |
| 0–3초 | 가장 강한 광전사 다수전 | “빠른 2D 핵앤슬래시”를 즉시 인식 |
| 3–8초 | 대시·회피·강한 스킬 | 조작감과 타격감 |
| 8–13초 | 적 처치 후 희귀 아이템 드롭 | 전투 → 전리품 핵심 루프 |
| 13–20초 | 장비 비교 후 능력치 변화 | 빌드 성장 |
| 20–29초 | 원소술사 투사체·광역기 | 클래스 차이 |
| 29–37초 | Town 출정 → Dungeon 진입 | 환경과 진행 흐름 |
| 37–49초 | Veilwarden 패턴·회피·2페이즈 | 보스전의 완성도 |
| 49–55초 | 강한 마무리 스킬·보스 피격 | 감정적 최고점 |
| 55–60초 | 해당 언어의 공식 게임명 로고 + Steam 위시리스트 문구 | 게임명 기억과 행동 유도 |

### 트레일러 출력 규격

- 해상도: 최대 1920×1080, 권장 1920×1080
- 화면비: 16:9 권장
- 프레임: 30/29.97fps 또는 60/59.94fps
- 컨테이너: `.mp4`, `.mov`, `.wmv` 중 하나
- 권장 코덱: H.264 Video + AAC Stereo Audio
- 비트레이트: 최소 5,000Kbps 이상, 가능하면 고품질 원본
- 오디오 샘플레이트: 44kHz 또는 48kHz
- 사용자 정의 썸네일: 영상에 실제로 포함된 1920×1080 프레임만 사용

### 편집 원칙

- 첫 10초 안에 이동, 전투, 적 무리, 전리품 중 최소 3개를 보여준다.
- 소리를 끈 상태에서도 장르와 플레이가 이해돼야 한다.
- 실제 게임 HUD가 보이는 장면을 포함한다.
- 첫 트레일러는 Steam에서 자동 생성하는 6초 마이크로 트레일러의 원본이 되므로 전체 구간에 대표 장면을 고르게 배치한다.
- 완성되지 않은 원소술사, 임시 적, 디버그 UI는 절대 촬영하지 않는다.
- 영어를 Base Trailer로 설정한다. 화면 문구를 최소화하면 별도 언어 영상을 만드는 비용이 줄어든다.
- 음악·SFX·로고·영상의 상업 이용 권리와 AI 사용 기록을 제출 전 확인한다.

---

## 6. Steamworks 제출 순서 — 초보자용

### 1단계: 기본 게임 앱 확인

Steamworks에서 기본 게임의 App ID를 확인한다. 데모는 기본 게임과 다른 별도 App ID를 사용하므로 두 번호를 섞지 않는다.

기록할 것:

```text
Base Game App ID:
Demo App ID:
Main Depot ID:
Demo Depot ID:
Steam Store URL:
```

### 2단계: Basic Info 입력

- 게임명: 언어별로 `ASHENVEIL` / `잿빛 장막` / `灰の帳` / `灰烬帷幕` / `灰燼帷幕`
- 개발사: `MongMaStudio` — 오너 최종 확인
- 퍼블리셔: 직접 퍼블리싱이면 `MongMaStudio` — 오너 최종 확인
- 플랫폼: Windows만
- 기능: Single-player만 우선 선택
- 입력: Keyboard and Mouse

현재 선택하면 안 되는 기능:

- Full Controller Support
- Partial Controller Support — 일부 메뉴 감지만으로는 부족하므로 전체 범위를 검증하기 전 보류
- Steam Achievements
- Steam Cloud
- Steam Deck Verified/Playable 주장
- Multiplayer 또는 Co-op

### 3단계: Description 입력

1. 영어 Short Description을 먼저 입력한다.
2. 영어 About This Game을 입력한다.
3. 한국어 원고는 사람 검수 후 언어 드롭다운에서 별도로 입력한다.
4. 중국어·일본어 원고가 없으면 빈 상태로 둔다.
5. 본문에는 외부 URL, QR 코드, 가짜 위시리스트 버튼 이미지를 넣지 않는다.

### 4단계: 장르·태그·언어 설정

- 장르: Action / RPG / Indie
- 태그: 2.6절 우선순위 사용
- 공식 지원 언어: 실제 빌드에서 완주 검증한 언어만 선택
- 음성 더빙이 없으면 Full Audio를 선택하지 않는다.

### 5단계: 그래픽 자산 업로드

1. 공식 Steam 템플릿을 내려받는다.
2. 캡슐 4종을 먼저 업로드한다.
3. Library Capsule, Hero, Logo, Header를 올린다.
4. Shortcut Icon과 App Icon을 올린다.
5. Preview에서 잘림과 로고 가독성을 확인한다.
6. Small Capsule이 120×45로 자동 축소된 상태까지 본다.

### 6단계: 스크린샷·트레일러 업로드

- 스크린샷은 7장 이상을 목표로 하고 첫 4장 순서를 고정한다.
- 첫 트레일러를 `Gameplay` 카테고리로 지정한다.
- 영상 인코딩이 끝날 때까지 기다린다. 인코딩 중에는 출시할 수 없다.
- 자동 썸네일이 나쁘면 영상 속 실제 프레임으로 교체한다.

### 7단계: Content Survey와 AI 자산 공개

현재 프로젝트에는 GPT, Tripo, Gemini, ComfyUI 등 AI가 관여한 것으로 기록된 아트·음악·현지화 자산이 있다. 출시 빌드에 포함되는 AI 생성 자산이 하나라도 있다면 `Pre-Generated AI Content` 답변과 설명을 정직하게 작성한다.

현재 코드 감사에서는 플레이 중 새 콘텐츠를 만드는 `Live-Generated AI` 기능이 발견되지 않았다. 하지만 최종 답변은 오너가 `Docs/16_ASSET_LICENSES.md`, `Docs/17_AI_GENERATED_ASSETS.md`, `Docs/Compliance/AI/` 증빙과 실제 RC 빌드를 대조한 뒤 승인해야 한다.

확인할 것:

- [ ] 어떤 최종 자산이 어떤 AI 도구·모델로 생성됐는가
- [ ] 생성 날짜, 계정 요금제, Job ID 또는 프롬프트가 남아 있는가
- [ ] 입력 이미지·3D 모델·폰트·음원의 권리를 보유했는가
- [ ] 상업 이용 가능한 약관 캡처가 있는가
- [ ] 교체돼 출시되지 않는 자산과 현재 빌드 자산이 구분돼 있는가
- [ ] 계정 비밀번호, 결제 정보, API 토큰이 증빙 파일에 없는가

### 8단계: 출시 예정일 설정과 Coming Soon 공개

1. 내부 정확한 예정일을 2026-10-26 이후로 정한다.
2. 플레이어 공개 표시는 `Coming Soon`으로 설정한다.
3. Store Presence 체크리스트를 완료한다.
4. `Mark as ready for review`를 누른다.
5. 검수 통과 후 `Post as Coming Soon`을 눌러 공개한다.

신규 게임은 실제 출시 전 Coming Soon 페이지를 최소 2주 공개해야 한다. 검수는 보통 3~5영업일이지만 수정 시간을 고려해 최소 7영업일 전에 제출한다.

### 9단계: 데모 앱 연결과 빌드 업로드

1. Steamworks에서 기본 게임에 연결된 Demo App을 만든다.
2. Demo App ID와 Demo Depot ID를 따로 기록한다.
3. Windows Release 빌드를 Demo Depot에 업로드한다.
4. 실행 파일과 Launch Option을 설정한다.
5. 비공개 branch에서 Steam Client로 설치한다.
6. 설치, 실행, 종료, 재실행, 업데이트, 제거를 시험한다.
7. 기본 게임 상점 페이지에서 데모 버튼이 올바른 앱을 여는지 확인한다.
8. 데모 엔딩의 Wishlist 버튼이 기본 게임 상점 URL을 여는지 확인한다.

### 10단계: 심사 제출

- 상점 페이지를 먼저 심사 제출한다.
- 그 다음 근접한 최종 상태의 Demo Build를 심사 제출한다.
- 상점에 선택한 모든 기능이 현재 빌드에서 동작해야 한다.
- Valve 피드백을 받을 시간을 남겨 최소 7영업일 여유를 둔다.

---

## 7. 컨트롤러 대응 가이드

### 현재 코드 판정

`Assets/InputSystem_Actions.inputactions`에는 Unity 기본 Gamepad binding이 들어 있지만, 실제 핵심 게임플레이 코드는 다음처럼 키보드와 마우스를 직접 읽는다.

- `PlayerMovement`: `Keyboard.current`
- `PlayerAim`: `Mouse.current`
- `PlayerAttack`: `Mouse.current`
- `SkillCaster`: `Keyboard.current`
- `PotionFlask`: `Keyboard.current`
- 상호작용·인벤토리·스킬 트리 다수: `Keyboard.current` 또는 `Mouse.current`

일부 캐릭터·웨이포인트 UI가 `Gamepad.current`를 감지하는 것만으로 게임 전체 컨트롤러 지원이 되지는 않는다. 현재 상태에서는 **키보드·마우스만 지원한다고 표기**한다.

### 나중에 컨트롤러 지원을 추가할 때의 완료 조건

이 항목은 별도의 코드 작업이 필요하며 이번 문서 작업에서는 수정하지 않았다.

- [ ] 왼쪽 스틱 이동
- [ ] 오른쪽 스틱 조준 또는 합리적인 자동 조준
- [ ] 기본 공격, 4개 스킬, 물약, 상호작용
- [ ] Pause, Settings, Character, Inventory, Skill Tree, Waypoint UI 전체 탐색
- [ ] 아이템 비교·장착·버리기
- [ ] 컨트롤러용 버튼 안내 아이콘 자동 전환
- [ ] 컨트롤러 연결 해제·재연결 처리
- [ ] 캐릭터 생성 이름 입력 처리
- [ ] 광전사·원소술사 각각 새 게임부터 보스까지 컨트롤러만으로 완주
- [ ] Xbox 계열과 PlayStation 계열 패드 검증
- [ ] Steam Input과 Steam Deck 해상도·가상 키보드 검증

이 체크리스트 전체를 통과한 다음 Steam의 Partial 또는 Full Controller Support 범위를 결정한다.

---

## 8. 현지화 대응 가이드

### 현재 잘되어 있는 부분

- Unity Localization `1.5.11` 설치
- 영어 원문 테이블과 Locale 구조 존재
- 한국어, 일본어, 중국어 간체, 중국어 번체 Locale 존재
- 플레이어 노출 문자열용 키 기반 구조 존재
- 영어·한국어 테이블에 176개 값 존재

### 출시 전 해야 할 부분

1. 영어 176개를 기준 원문으로 동결한다.
2. 한국어 176개 전체를 사람이 검수한다.
3. 일본어·중국어 간체·중국어 번체 176개를 번역한다.
4. 각 언어에서 버튼 잘림, 줄바꿈, 폰트 누락, 네모 글자를 확인한다.
5. 각 언어로 새 게임부터 보스까지 완주한다.
6. 번역과 검수가 끝난 언어만 Steam의 공식 지원 언어로 선택한다.
7. Steam Short Description, About This Game, 트레일러 자막, 이미지 속 글자도 별도 번역한다.

### 언어별 최종 승인표

| 언어 | 게임 내 176개 | 사람 검수 | UI 전체 완주 | Steam 원고 | 로고 | 공식 지원 승인 |
| --- | --- | --- | --- | --- | --- | --- |
| English | 값 있음 | [ ] | [ ] | 초안 있음 | 후보 있음 | [ ] |
| 한국어 | AI 초안 있음 | [ ] | [ ] | 초안 있음 | 영문 브랜드 유지 결정 필요 | [ ] |
| 日本語 | 비어 있음 | [ ] | [ ] | [ ] | 정책 결정 | [ ] |
| 简体中文 | 비어 있음 | [ ] | [ ] | [ ] | [ ] | [ ] |
| 繁體中文 | 비어 있음 | [ ] | [ ] | [ ] | [ ] | [ ] |

---

## 9. 오너가 직접 해야 하는 일

프로젝트 파일만으로 결정하거나 실행할 수 없는 항목이다.

| 해야 할 일 | 초보자용 완료 기준 |
| --- | --- |
| 정식 출시 예정일 결정 | 2026-10-26 이후의 현실적인 내부 날짜를 Steamworks에 입력 |
| Steamworks ID 기록 | Base App, Demo App, Depot ID를 6.1절에 기록 |
| 가격·세금·지급 정보 | Steamworks의 법인·세금·은행 체크리스트 완료 |
| 키아트 제작 발주 | 분리 레이어 마스터와 5개 공식 로고 언어 버전을 납품받음 |
| 5개 공식 게임명 검수 | 확정 표기와 Steam 표시명 일치, 일본어·중국어 원어민 글자 검수 확인 |
| 트레일러 제작 | RC 실제 플레이로 1개 이상 완성·업로드 |
| 스크린샷 촬영 | 7장 이상, 첫 4장 핵심 루프, 3개 이상 시각적 환경 |
| 한국어 검수 | 현재 176개 전체 검수와 UI 완주 |
| 일본어·중국어 번역 | 각 176개 + Steam 원고 + 이미지 글자 완료 후에만 지원 표기 |
| 최소·권장 사양 실측 | 서로 다른 PC에서 전체 완주하고 CPU/GPU/RAM/VRAM/FPS 기록 |
| AI·라이선스 승인 | 출시 자산별 생성 정보와 상업 이용 증빙 확보 |
| Steam 기능 선택 | 실제 구현된 Single-player 외 기능은 검증 전 선택하지 않음 |
| 심사 제출 버튼 | Store Page와 Demo Build 각각 `Mark as ready for review` 실행 |

### 외부 아트 제작자에게 바로 보낼 요청문

```text
AshenVeil Steam 키아트와 캡슐 자산 제작을 요청드립니다.

장르가 한눈에 보이도록 2D 다크 판타지 핵앤슬래시 전투, 적 무리,
광전사와 원소술사, 폐허와 잿불 분위기를 핵심으로 구성해 주세요.

비율별 재배치와 로고 현지화를 위해 아래 원본을 분리 납품해 주세요.
1) 로고 없는 배경
2) 캐릭터별 투명 PNG
3) 전경 이펙트 투명 PNG
4) 영어/중국어 간체/중국어 번체 로고 투명 PNG
5) 레이어가 유지된 PSD 또는 PSB
6) Steam 규격별 최종 출력본
7) 폰트·AI 도구·원본 소스·상업 이용 라이선스 기록

기본 캡슐에는 게임 제목 외 문구, 리뷰 점수, 수상, 할인 문구를 넣지 말아 주세요.
Library Hero는 글자와 로고 없이 아트만 들어가야 합니다.
Small Capsule은 120×45로 줄여도 로고가 읽혀야 합니다.
```

---

## 10. Steam Next Fest 2026년 10월 일정

| 일정 | Steam 공식 날짜 | AshenVeil에서 할 일 |
| --- | --- | --- |
| 등록 마감 | 2026-08-31 23:59 PDT | 참가 등록, 기본 페이지 정보, 최신 마케팅 자산 준비 |
| 공식 트레일러 자료 수집 | 2026-09-07 | 선정 연락을 받았다면 최신 트레일러가 기본 게임 페이지에 있어야 함 |
| Press Preview용 심사 권장 마감 | 2026-09-21 | 참여한다면 Store Page와 Demo Build 제출 |
| 모든 필수 항목 심사 제출 마감 | 2026-10-05 | 원소술사 포함 최종 약속, 자산, 언어, 빌드 제출 |
| Press Preview 시작 | 2026-10-08 10:00 PDT | 선택한 경우 승인 데모 공개 준비 |
| Next Fest 시작 | 2026-10-19 10:00 PDT | 승인된 데모를 공개 |
| Next Fest 종료 | 2026-10-26 10:00 PDT | 데모 운영과 피드백 정리 |

한국 시간으로 본 행사는 2026-10-20 02:00부터 2026-10-27 02:00까지다. 정식 기본 게임은 행사 종료 전 출시하면 참가 자격을 잃으므로 출시 예정일을 행사 뒤로 잡는다.

---

## 11. 현재 프로젝트 출시 위험 검토

### 11.1 치명적·제출 차단 가능 이슈

- 컨트롤러를 지원한다고 잘못 표기하면 현재 빌드와 상점 기능이 불일치한다.
- 한국어·일본어·중국어를 검수 전에 공식 지원으로 표기하면 실제 빌드와 상점 정보가 불일치한다.
- 최소 사양을 실측하지 않아 저사양 PC에서 던전 성능과 텍스처 메모리 안전성을 보장할 수 없다.
- 출시 자산의 AI 생성 정보와 상업 이용 증빙에 미완료 항목이 남아 있다.
- 최종 캡슐, 트레일러, 7장 스크린샷이 아직 프로젝트에서 확인되지 않는다.
- 정식 출시일과 Steamworks Base/Demo App ID, Depot 상태는 로컬 프로젝트만으로 확인할 수 없다.

### 11.2 예상되는 Unity Editor 설정 이슈

- `applicationIdentifier`가 현재 `com.DefaultCompany.2D-URP` 기본값이다. Release Candidate 전에 고유 식별자로 바꾸고 clean build를 다시 검증해야 한다.
- `bundleVersion`이 `1.0`이다. 데모용 버전 규칙을 별도로 결정해야 한다.
- `resizableWindow`가 꺼져 있고 기본 해상도는 1920×1080이다. 720p, 16:10, 21:9와 창 모드 정책을 확인해야 한다.
- `scriptingBackend`는 Standalone에 명시값이 없고 이전 실제 빌드는 Mono였다. 출시 백엔드를 명확히 정하고 재검증한다.
- 현재 Build Settings에는 Main Menu, Town, Dungeon, Loading, Character Roster, Character Create가 포함돼 있다. 최종 데모 진입 흐름을 clean build에서 다시 확인한다.

### 11.3 런타임 위험

- 저장 파일을 안전하게 임시 파일·백업으로 교체하는 경로가 출시 체크리스트상 아직 미완료다.
- Town과 Portal의 `E` 상호작용이 `E` 스킬과 동시에 실행되지 않는지 회귀 검증이 필요하다.
- Demo Ending의 실제 Wishlist URL과 Steam Client 동작 검증이 필요하다.
- Steam 비공개 branch에서 설치·업데이트·오프라인·재실행 검증이 필요하다.
- 원소술사의 전체 전투·저장·사망·보스 완주 검증이 필요하다.

### 11.4 성능 위험

- 2026-07-19 Build Report에서 텍스처가 약 1.1GB로 사용자 자산의 약 97%였다.
- 큰 Berserker 애니메이션 시트가 VRAM과 로딩 시간을 압박할 수 있다.
- 던전에 최대 254개의 적과 다수의 `Rigidbody2D`, `Collider2D`, AI loop가 존재한다.
- Boss Telegraph/VFX의 Instantiate/Destroy 할당은 실제 보스전 Profiler 확인이 필요하다.
- 최소 사양 PC 수치가 없으므로 Steam 시스템 요구사항을 확정할 근거가 부족하다.

### 11.5 Git 안전 위험

2026-08-12 문서 작성 시 아래 기존 수정 파일 3개가 있었다. 이 문서 작업에서 수정하지 않았다.

- `Assets/_Project/Art/Fonts/Cinzel-Regular SDF.asset`
- `Assets/_Project/Art/Fonts/NotoSansKR-Regular SDF.asset`
- `Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold SDF.asset`

Steam 제출 커밋 전에 해당 변경의 목적과 diff 크기를 확인한다. 또한 다음 폴더가 추적·스테이징되지 않았는지 확인한다.

- `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`
- `.vs/`, `.idea/`
- Steam 로그인 정보, Steamworks 비밀번호, API key, Personal Access Token
- Git LFS 적용 여부를 결정하지 않은 대형 바이너리 원본

### 11.6 최소 조치 제안

이번 요청에 따라 코드는 수정하지 않았다. 다음은 별도 승인·작업으로 진행할 최소 범위다.

1. 먼저 Steam 원고와 캡슐·트레일러·스크린샷 제작을 완료한다.
2. 한국어 176개를 모두 사람 검수하고, 일본어·중국어는 완료 전 비지원으로 둔다.
3. 최소 사양 PC에서 Release 빌드 전체 완주와 Profiler 측정을 한다.
4. 컨트롤러를 이번 데모에서 제외할지, 별도 코드 작업으로 완성할지 결정한다.
5. Wishlist URL, 저장 안전성, App Identifier, 버전, Release 빌드를 RC 작업으로 검증한다.
6. AI 생성 자산과 라이선스 증빙을 실제 RC 자산과 1:1로 맞춘다.

### 11.7 Play Mode·Release Player 테스트 체크리스트

- [ ] Main Menu → Character Roster → Character Create → Town 진입
- [ ] New Game과 Continue 모두 정상
- [ ] 광전사 새 게임부터 Veilwarden까지 완주
- [ ] 원소술사 새 게임부터 Veilwarden까지 완주
- [ ] 각 클래스 기본 공격과 4개 스킬
- [ ] 각 클래스 Skill Tree 구매·저장·재실행
- [ ] Town → Dungeon → Town 왕복
- [ ] 회복 / 던전 초기화 / 그대로 유지 선택지
- [ ] Waypoint 열기·이동·재실행
- [ ] Inventory 장착·비교·아이템 드롭
- [ ] 사망·Respawn·Boss와 동시 사망
- [ ] Boss 처치 → Demo Ending → Wishlist 버튼
- [ ] 1920×1080, 2560×1440, 16:10, 21:9 UI 확인
- [ ] D3D11과 D3D12에서 메인 메뉴 영상·전투 확인
- [ ] English 전체 완주
- [ ] 공식 지원으로 올릴 각 언어 전체 완주
- [ ] 최소 사양 PC 30분 이상 플레이
- [ ] `Player.log` 게임 코드 Error/Exception 0건
- [ ] Steam Client 설치·업데이트·제거·오프라인 실행
- [ ] 캡처에 사용한 최종 RC와 제출한 Steam Build ID가 일치

### 11.8 릴리스 위험 등급

**높음 (High)**

코드 기반과 Windows 빌드 기반은 존재하지만, Steam에 공개 약속을 확정하는 데 필요한 최종 마케팅 자산, 번역 검수, 최소 사양, AI 권리 증빙, 컨트롤러 정책, Steam 비공개 배포 검증이 남아 있다. 이 항목들이 완료되면 별도 RC 감사에서 다시 평가한다.

---

## 12. 최종 납품 폴더 권장 구조

아트 제작자와 영상 제작자에게도 이 구조를 공유하면 파일을 찾기 쉽다. 실제 폴더 생성은 최종 자산이 준비됐을 때 진행한다.

```text
Marketing/Steam/
├─ 00_Source/
│  ├─ KeyArt_Master.psb
│  ├─ Background_NoLogo.png
│  ├─ Character_Berserker.png
│  ├─ Character_EmberArcanist.png
│  └─ Logo/
│     ├─ Logo_EN.png
│     ├─ Logo_ZH_Hans.png
│     └─ Logo_ZH_Hant.png
├─ 01_Capsules/
│  ├─ AshenVeil_Header_920x430_EN.png
│  ├─ AshenVeil_Small_462x174_EN.png
│  ├─ AshenVeil_Main_1232x706_EN.png
│  └─ AshenVeil_Vertical_748x896_EN.png
├─ 02_Library/
│  ├─ AshenVeil_LibraryCapsule_600x900_EN.png
│  ├─ AshenVeil_LibraryHero_3840x1240.png
│  ├─ AshenVeil_LibraryLogo_1280w_EN.png
│  └─ AshenVeil_LibraryHeader_920x430_EN.png
├─ 03_Icons/
│  ├─ AshenVeil_Shortcut_256x256.png
│  └─ AshenVeil_AppIcon_184x184.jpg
├─ 04_Screenshots/
│  ├─ 01_Berserker_Combat_1920x1080.png
│  ├─ 02_Arcanist_Combat_1920x1080.png
│  ├─ 03_Loot_1920x1080.png
│  ├─ 04_Veilwarden_1920x1080.png
│  ├─ 05_Town_1920x1080.png
│  ├─ 06_Equipment_1920x1080.png
│  └─ 07_Waypoint_1920x1080.png
├─ 05_Trailer/
│  ├─ AshenVeil_GameplayTrailer_EN_1080p60.mp4
│  └─ AshenVeil_GameplayTrailer_Thumbnail_1920x1080.png
└─ 06_Licenses/
   ├─ Asset_License_Index.md
   ├─ AI_Generation_Evidence.md
   └─ Font_Licenses/
```

대형 PSD/PSB, WAV, 무손실 영상, 고해상도 PNG를 Git에 넣기 전 Git LFS 또는 별도 마케팅 저장소 정책을 결정한다.

---

## 13. 최종 제출 전 한 장 체크리스트

### Steam 정보

- [ ] 게임명 `ASHENVEIL` / `잿빛 장막` / `灰の帳` / `灰烬帷幕` / `灰燼帷幕`
- [ ] 개발사·퍼블리셔 표기 승인
- [ ] 한국어·영어 Short Description 승인
- [ ] 한국어·영어 About This Game 승인
- [ ] Action / RPG / Indie 및 태그 순서 확정
- [ ] 실제 지원 언어만 선택
- [ ] 최소·권장 사양 실측값 입력
- [ ] 내부 정확한 출시 예정일 입력, 공개 표시는 `Coming Soon`

### 자산

- [ ] Store Capsule 4종
- [ ] Library Capsule / Hero / Logo / Header
- [ ] Shortcut Icon / App Icon
- [ ] 영어·중국어 간체·중국어 번체 로고 정책 확정 및 출력
- [ ] 실제 게임플레이 스크린샷 7장 이상
- [ ] 실제 게임플레이 트레일러 1개 이상
- [ ] 첫 4장과 첫 10초가 핵심 루프를 설명
- [ ] 모든 자산의 저작권·폰트·AI 증빙

### 게임·심사

- [ ] Keyboard/Mouse 표기와 실제 조작 일치
- [ ] Controller 기능을 미완성 상태에서 선택하지 않음
- [ ] 원소술사 약속과 최종 빌드 상태 일치
- [ ] Wishlist URL 정상
- [ ] 두 클래스 전체 완주
- [ ] 최소 사양 성능 통과
- [ ] Steam Client 비공개 branch 설치·업데이트·실행 통과
- [ ] Store Page 검수 통과
- [ ] Demo Build 검수 통과
- [ ] 2026-10-05까지 모든 필수 항목 심사 제출

---

## 14. 공식 참고 링크

- Steam 그래픽 자산 규격: <https://partner.steamgames.com/doc/store/assets?language=english>
- Store Capsule 세부 규칙: <https://partner.steamgames.com/doc/store/assets/standard?language=english>
- Library 자산 세부 규칙: <https://partner.steamgames.com/doc/store/assets/libraryassets?language=english>
- 아이콘 규격: <https://partner.steamgames.com/doc/store/assets/community?language=english>
- 캡슐 문구 제한: <https://partner.steamgames.com/doc/store/assets/rules?language=english>
- 트레일러 규격·권장 구성: <https://partner.steamgames.com/doc/store/trailer?language=english>
- Store Page 설명 작성법: <https://partner.steamgames.com/doc/store/page/description?language=english>
- 상점·빌드 심사 절차: <https://partner.steamgames.com/doc/store/review_process?language=english>
- Coming Soon 페이지: <https://partner.steamgames.com/doc/store/coming_soon?language=english>
- 출시일 표시 방식: <https://partner.steamgames.com/doc/store/release_dates?language=english>
- Steam 언어 설정: <https://partner.steamgames.com/doc/store/localization?language=english>
- Steam Demo 설정: <https://partner.steamgames.com/doc/store/application/demos?language=english>
- Content Survey·AI 공개: <https://partner.steamgames.com/doc/gettingstarted/contentsurvey?language=english>
- Steam Next Fest 2026년 10월: <https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/2026october?language=english>

프로젝트 내부 관련 문서:

- `Docs/02_GAME_CONCEPT_AND_SCOPE.md`
- `Docs/10_LOCALIZATION_STEAM_MARKETING.md`
- `Docs/12_DECISION_LOG.md`
- `Docs/16_ASSET_LICENSES.md`
- `Docs/17_AI_GENERATED_ASSETS.md`
- `Docs/18_KO_TRANSLATION_REVIEW.md`
- `Docs/19_STEAM_TECHNICAL_AUDIT_2026-07-19.md`
- `Docs/20_STEAM_NEXT_FEST_SUBMISSION_CHECKLIST_2026-07-29.md`
