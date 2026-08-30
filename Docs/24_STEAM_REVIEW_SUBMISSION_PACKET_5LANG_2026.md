# ASHENVEIL Steam 심사·Next Fest 제출 패킷 — 5개 언어

작성 기준일: 2026-08-16  
대상: Steam 상점 페이지 심사, Demo Build 심사, Steam Next Fest 2026년 10월 참가 등록  
기준 문서: `Docs/22_STEAM_RELEASE_GUIDEBOOK_KO.md`  
내부 프로젝트 식별자: `AshenVeil`  
공식 영문 표시명: `ASHENVEIL`  
개발사·퍼블리셔 표기 초안: `MongMaStudio`

이 문서는 Steamworks 입력란과 Valve 검토 메모에 복사해서 사용할 수 있는 제출용 원고 모음이다. Steam 심사는 일반적으로 별도 문서 파일을 이메일로 보내는 방식이 아니라 Steamworks의 Store Presence 및 Build 체크리스트, Content Survey, Review Notes를 통해 제출한다. 따라서 필요한 블록만 복사해 해당 입력란에 붙여 넣는다.

---

## 0. 제출 전에 교체해야 하는 항목

아래 대괄호 항목은 로컬 프로젝트만으로 확인할 수 없다. 제출 직전에 Steamworks와 실제 Release Candidate 빌드에서 확인해 교체한다.

| 교체 표시 | 입력할 내용 |
| --- | --- |
| `[BASE_GAME_APP_ID]` | 기본 게임 App ID |
| `[DEMO_APP_ID]` | 데모 App ID |
| `[MAIN_DEPOT_ID]` | 기본 게임 Windows Depot ID |
| `[DEMO_DEPOT_ID]` | 데모 Windows Depot ID |
| `[STEAM_STORE_URL]` | 기본 게임 Steam 상점 URL |
| `[DEMO_BUILD_ID]` | 심사 제출한 데모 Build ID |
| `[DEMO_BUILD_VERSION]` | 화면 또는 빌드 기록에 표시할 데모 버전 |
| `[SUPPORT_EMAIL]` | 플레이어 지원용 공개 이메일 주소 |
| `[INTERNAL_FULL_RELEASE_DATE]` | 2026-10-26 10:00 PDT 이후의 달성 가능한 정식 출시 예정일 |
| `[MIN_CPU]`, `[MIN_GPU]`, `[MIN_RAM]`, `[MIN_STORAGE]` | 실제 최소 사양 PC 전체 완주 결과 |
| `[REC_CPU]`, `[REC_GPU]`, `[REC_RAM]` | 실제 권장 사양 PC 전체 완주 결과 |
| `[VERIFIED_LANGUAGE_LIST]` | 아직 5개 언어가 모두 승인되지 않았을 때 실제 승인된 언어 목록 |
| `[ISSUE]`, `[CHANGE_MADE]` | Valve 피드백 회신 시 지적 사항과 실제 수정 내용 |

제출 전에 정규식 `\[[A-Z][A-Z0-9_]*\]`으로 검색한다. 복사할 블록 안에 미교체 대괄호가 하나라도 남아 있으면 그대로 제출하지 않는다.

`MongMaStudio`는 현재 프로젝트 기준 표기다. Steamworks의 법적 계정명, 세금·은행 정보 및 실제 브랜드 표기와 일치하는지 오너가 마지막으로 확인한다.

---

## 1. 행사 일정과 출시일 — 가장 중요한 구분

Steam Next Fest 2026년 10월판의 공식 일정은 다음과 같다.

| 항목 | 태평양 시간(PDT, UTC-7) | 한국 시간(KST, UTC+9) |
| --- | --- | --- |
| 참가 등록 마감 | 2026-08-31 23:59 | 2026-09-01 15:59 |
| Press Preview 시작 | 2026-10-08 10:00 | 2026-10-09 02:00 |
| Next Fest 시작 | 2026-10-19 10:00 | 2026-10-20 02:00 |
| Next Fest 종료 | 2026-10-26 10:00 | 2026-10-27 02:00 |

AshenVeil의 권장 일정 표기는 다음과 같다.

- **데모 공개:** 2026-10-19 10:00 PDT 이전에 공개 상태로 전환
- **기본 게임 공개 상태:** `Coming Soon`
- **기본 게임 정식 출시:** Steamworks 내부에 `[INTERNAL_FULL_RELEASE_DATE]` 입력
- **정식 출시 가능 시점:** 반드시 2026-10-26 10:00 PDT 이후

`2026-10-19`를 기본 게임 정식 출시일로 입력하거나 그날 정식 게임을 출시하면 안 된다. October 2026 Next Fest 참가 대상은 행사 종료 후 출시될 예정인 미출시 게임이며, 행사 시작 전까지 공개 플레이 가능한 데모가 있어야 한다.

정식 출시 날짜가 아직 안정적으로 확정되지 않았다면 플레이어에게는 `Coming Soon`을 표시한다. Steamworks 내부 날짜는 실제로 지킬 수 있는 행사 종료 이후 날짜를 사용한다.

---

## 2. 확정 제품 정보

### 2.1 언어별 공식 게임명

| Steam 언어 | 공식 표시명 |
| --- | --- |
| English | **ASHENVEIL** |
| 한국어 | **잿빛 장막** |
| 日本語 | **灰の帳** |
| 简体中文 | **灰烬帷幕** |
| 繁體中文 | **灰燼帷幕** |

위 표기는 Steamworks의 Localized Application Name, 현지화 캡슐 로고, 트레일러 타이틀 카드 및 상점 페이지에서 글자 단위로 동일하게 사용한다. 코드, 파일명, 저장 경로 및 Unity Editor 메뉴의 내부 식별자는 `AshenVeil`을 유지한다.

### 2.2 Steamworks 기본 정보

| 항목 | 제출값 |
| --- | --- |
| Developer | `MongMaStudio` |
| Publisher | `MongMaStudio` |
| Platform | Windows 64-bit |
| Game modes | Single-player |
| Input | Keyboard and Mouse |
| Genres | Action / RPG / Indie |
| Primary tags | Action RPG / Hack and Slash / Loot / Dungeon Crawler / Dark Fantasy |
| Additional tags | 2D / Top-Down / Singleplayer / Atmospheric / Fantasy / Character Customization |

현재 심사 빌드에서 선택하지 않을 기능:

- Full Controller Support 또는 Partial Controller Support
- Multiplayer 또는 Co-op
- Steam Achievements
- Steam Cloud
- Steam Deck Verified 또는 Playable 주장
- macOS 또는 Linux 지원

이 기능들은 실제 구현과 전체 완주 검증이 완료된 이후에만 추가한다.

### 2.3 데모에서 약속할 콘텐츠

- 빠른 2D 다크 판타지 핵앤슬래시 전투
- 무작위 능력치와 여러 희귀도를 가진 장비 획득·비교·장착
- Town에서 Dungeon으로 이어지는 진행
- 웨이포인트를 통한 던전 진행 보조
- 엘리트 적과 최종 보스 Veilwarden
- Ashbound Berserker와 Ember Arcanist의 두 가지 전투 방식
- 클래스별 4개 액티브 스킬과 고유 스킬 트리
- 약 15~25분의 데모 핵심 진행

두 번째 클래스인 Ember Arcanist가 최종 아트, 애니메이션, VFX, SFX, 저장·불러오기 및 보스까지의 전체 완주 검증을 통과하지 못하면 두 클래스 관련 문장을 제출 원고와 캡처에서 제거한다. Veil Huntress 및 나머지 장기 로드맵 클래스는 데모의 확정 콘텐츠로 홍보하지 않는다.

---

## 3. Valve 심사 담당자용 Review Notes — 영어 최종 초안

아래 블록은 Store Page와 Demo Build의 기능이 실제 제출 빌드와 일치하고, 5개 언어 완주 검증이 끝난 뒤 Steamworks Review Notes에 붙여 넣는다.

```text
Subject: ASHENVEIL — Store Page and Demo Build Review for Steam Next Fest: October 2026

Hello Steam Review Team,

We are submitting the store presence and playable demo for ASHENVEIL, a single-player 2D dark fantasy hack-and-slash action RPG for Windows 64-bit.

Base Game App ID: [BASE_GAME_APP_ID]
Demo App ID: [DEMO_APP_ID]
Demo Build ID: [DEMO_BUILD_ID]
Demo Version: [DEMO_BUILD_VERSION]

The demo presents the game's core loop: select a character, prepare in town, enter the ruined dungeon, defeat enemies and elites, collect and equip randomized gear, unlock waypoints, and confront the Veilwarden boss. A complete playthrough is expected to take approximately 15–25 minutes.

Review path:
1. Launch the demo and select Start Game.
2. Create or select a character.
3. Choose the Ashbound Berserker or Ember Arcanist.
4. Enter the Town hub and use the dungeon gateway.
5. Progress through the dungeon, collect equipment, and unlock waypoints.
6. Defeat the Veilwarden to reach the demo ending and wishlist call to action.

Controls:
- Move: WASD or arrow keys
- Aim: Mouse
- Basic attack: Left Mouse Button
- Active skills: Q / E / R
- Inventory: I
- Skill tree: K
- Pause / close the current menu: Escape

The submitted build supports interface text in English, Korean, Japanese, Simplified Chinese, and Traditional Chinese. The game does not include localized full audio. We only list language support that has been verified in the submitted build.

The store page claims Single-player and Keyboard and Mouse support. We do not claim controller support, multiplayer, Steam Achievements, Steam Cloud, Steam Deck compatibility, macOS support, or Linux support in this submission.

The product contains pre-generated AI-assisted content created during development, including portions of artwork, 3D source assets, rendered sprites, background video, music, and localization drafts. All shipped content is static, reviewed, edited, and integrated before being included in the build. The game does not use live-generated AI and does not contact an AI generation service while running. Further details are provided in the Generative Artificial Intelligence section of the Content Survey.

Please let us know if any additional information or build access instructions are required.

Thank you,
MongMaStudio
Support: [SUPPORT_EMAIL]
```

### 3.1 언어 작업이 미완료일 때의 대체 문장

특정 언어의 전체 완주가 끝나지 않았다면 위 언어 문단을 삭제하고 아래처럼 실제 승인된 언어만 적는다.

```text
The submitted build supports interface text in the following verified languages: [VERIFIED_LANGUAGE_LIST]. The game does not include localized full audio. We do not list unverified translations as supported languages.
```

---

## 4. Steam Next Fest 참가 등록용 게임 소개 — 영어

```text
ASHENVEIL is a fast-paced 2D dark fantasy hack-and-slash action RPG built around readable combat, randomized loot, and character growth. Players choose between two distinct combat styles, prepare in a town hub, descend into a ruined dungeon, fight cursed enemies and elites, unlock waypoints, and challenge the Veilwarden. The Steam Next Fest demo is a focused 15–25 minute presentation of the complete town-to-dungeon-to-boss core loop.
```

### 4.1 행사 참가 목적

```text
Our goals for Steam Next Fest are to validate combat readability and pacing, gather feedback on loot and progression, identify localization and usability issues across our five target interface languages, and build an audience ahead of the full game's release after the festival.
```

### 4.2 트레일러·데모 플레이 영상 사용 권한 확인 문구

Steamworks에서 해당 선택지를 실제로 승인할 때만 사용한다.

```text
We confirm that the trailer and gameplay footage submitted for ASHENVEIL may be considered for use in official Steam Next Fest marketing materials, subject to the permissions selected in Steamworks.
```

---

## 5. Content Survey — 사전 생성 AI 콘텐츠 답변 초안

### 5.1 Pre-Generated AI Content

`Docs/16_ASSET_LICENSES.md`, `Docs/17_AI_GENERATED_ASSETS.md` 및 `Docs/Compliance/AI/`의 출시 자산별 증빙이 최종 RC와 일치한 뒤 아래 영어 답변을 사용한다.

```text
Pre-generated AI tools were used during development to create or assist with portions of the content included in the product. This includes selected 2D artwork and textures, character and enemy source images, 3D source models, rendered sprite animation assets, background video, music, and localization drafts.

The development workflow has included OpenAI GPT/ChatGPT image generation, Tripo Studio for image-to-3D source models, Kling AI for pre-rendered video, Google Gemini for pre-generated music, and local ComfyUI workflows for image processing and selected asset production. Blender and other conventional content-creation tools were used for rigging, retargeting, rendering, editing, compositing, and implementation.

All AI-assisted outputs that ship with the product are pre-generated. They are reviewed, selected, edited, and integrated by the developer before being included in the build. No AI model generates content while the game is running, and the product does not send player input to an AI generation service.
```

### 5.2 Live-Generated AI Content

```text
No. ASHENVEIL does not use live-generated AI. No artwork, audio, text, gameplay content, or other player-facing material is generated by an AI service while the game is running.
```

### 5.3 제출 전 AI 증빙 게이트

- [ ] RC 빌드에 포함된 AI 보조 자산이 `Docs/17_AI_GENERATED_ASSETS.md`에 모두 기록됨
- [ ] GPT/ChatGPT 사용 자산의 제품·계정·상업 이용 조건 증빙 완료
- [ ] Tripo Studio 출시 모델별 Job ID와 최종 Unity 자산 연결 완료
- [ ] Kling AI 영상별 생성 기록과 유료 플랜·상업 이용 조건 증빙 완료
- [ ] Google Gemini 음악 생성 기록과 유료 플랜·상업 이용 조건 증빙 완료
- [ ] ComfyUI 기반 모델·LoRA·후처리 도구의 라이선스 확인 완료
- [ ] 제출 답변의 도구 목록과 실제 RC 빌드가 일치함
- [ ] 플레이 중 AI 서비스에 접속하거나 콘텐츠를 생성하는 코드가 없음
- [ ] 증빙 파일에 비밀번호, 결제 정보, API Key 또는 Personal Access Token이 없음

Content Survey를 심사 승인 후 변경해야 하는 경우 Steam Support 연락이 필요할 수 있으므로, 초안이 아니라 최종 RC 기준으로 제출한다.

---

## 6. Content Survey — 일반·성숙 콘텐츠 설명 초안

현재 기획과 아트 방향에 맞춘 영어 설명이다. 실제 RC에 접근 불가능한 숨은 장면이나 사용되지 않는 성인 콘텐츠가 포함돼 있지 않은지 확인한 뒤 제출한다.

```text
ASHENVEIL contains stylized fantasy violence in a dark fantasy setting. The player fights undead and monstrous enemies using melee weapons, magic, projectiles, and explosions. Enemies display non-realistic death animations and may remain briefly as non-interactive corpses before fading. The intended presentation does not include realistic gore, dismemberment, sexual content, nudity, drug use, gambling, or user-generated content.
```

제출 전 확인:

- [ ] 모든 무기·마법·자폭 적·보스 장면을 실제 RC에서 확인
- [ ] 현실적인 절단, 내장, 과도한 유혈 또는 고문 표현 없음
- [ ] 성적 콘텐츠·노출·약물·도박·사용자 생성 콘텐츠 없음
- [ ] 접근할 수 없는 테스트 씬이나 미사용 빌드 콘텐츠도 설문과 모순되지 않음
- [ ] 스크린샷과 트레일러가 실제 게임플레이만 보여 줌

---

## 7. Steam 지원 언어 입력표

Steam 상점 페이지 번역과 게임 내 언어 지원은 별도 항목이다. 상점 원고를 번역했다고 해당 언어의 게임 내 지원을 선택할 수 있는 것은 아니다.

5개 언어 전체 검증이 끝났을 때의 최종 목표:

| 언어 | Interface | Full Audio | Subtitles | 승인 조건 |
| --- | --- | --- | --- | --- |
| English | 예 | 아니요 | 아니요 | 영어 원문 전체 완주 |
| 한국어 | 예 | 아니요 | 아니요 | 전체 문자열 사람 검수 및 한국어 완주 |
| 日本語 | 예 | 아니요 | 아니요 | 전체 번역·폰트·줄바꿈 검수 및 일본어 완주 |
| 简体中文 | 예 | 아니요 | 아니요 | 전체 번역·폰트·줄바꿈 검수 및 간체 완주 |
| 繁體中文 | 예 | 아니요 | 아니요 | 전체 번역·폰트·줄바꿈 검수 및 번체 완주 |

게임에 음성 대사 기반 자막 기능이 없다면 `Subtitles`를 선택하지 않는다. 음성 더빙이 없으므로 모든 언어에서 `Full Audio`를 선택하지 않는다.

---

## 8. 상점 Short Description — 5개 언어

Short Description에는 서식, 줄바꿈, 출시일, `Now Available`, 할인 문구 또는 외부 링크를 넣지 않는다.

### 8.1 English — ASHENVEIL

```text
Cut through cursed hordes, collect randomized gear, and challenge the guardian beyond the Veil in a fast-paced 2D dark fantasy hack-and-slash action RPG.
```

### 8.2 한국어 — 잿빛 장막

```text
저주받은 무리를 베고 무작위 능력치 장비를 모아, 잿빛 장막 너머의 수호자에게 도전하세요. 빠른 전투와 전리품 성장이 중심인 2D 다크 판타지 핵앤슬래시 액션 RPG입니다.
```

### 8.3 日本語 — 灰の帳

```text
呪われた群れを斬り伏せ、ランダムな性能を持つ装備を集め、灰の帳の奥に待つ守護者へ挑め。スピーディーな戦闘と戦利品による成長を軸にした、2Dダークファンタジー・ハック＆スラッシュ・アクションRPG。
```

### 8.4 简体中文 — 灰烬帷幕

```text
斩破受诅咒的怪群，收集带有随机属性的装备，挑战灰烬帷幕彼端的守护者。这是一款以爽快战斗和战利品成长为核心的2D黑暗奇幻砍杀动作角色扮演游戏。
```

### 8.5 繁體中文 — 灰燼帷幕

```text
斬破受詛咒的怪群，收集帶有隨機屬性的裝備，挑戰灰燼帷幕彼端的守護者。這是一款以爽快戰鬥和戰利品成長為核心的2D黑暗奇幻砍殺動作角色扮演遊戲。
```

---

## 9. About This Game — English

Steamworks 편집기에서 각 제목 줄을 굵게 처리한다.

```text
THE VEIL THAT GUARDED THE LIVING WORLD HAS BURNED TO ASH.

Cursed creatures crawl from the embers. Cut through shambling thralls, bone archers, and burning wardens as you descend into the ruins and confront the guardian beyond the Veil.

FAST, READABLE 2D COMBAT

Carve through enemy hordes, read dangerous attack telegraphs, and turn the fight with powerful skills. Wall-aware movement, elite enemies, and a multi-phase boss keep every encounter active.

TWO DISTINCT WAYS TO FIGHT

Choose the Ashbound Berserker, a relentless melee warrior fueled by fury, or the Ember Arcanist, a ranged caster wielding ember and veilfire. Each class has four active skills and its own skill tree.

LOOT THAT CHANGES YOUR BUILD

Enemies can drop gear with randomized stats across multiple rarities. Compare and equip new items to strengthen your character and change how you fight.

FROM TOWN TO THE DEPTHS

Prepare for your next sortie in town, explore a ruined dungeon, unlock waypoints, and push toward the Veilwarden waiting at the end.

STEAM NEXT FEST DEMO

Choose one of two classes, leave town, clear the dungeon, and face its guardian in a focused demonstration of ASHENVEIL's core combat, loot, and progression loop.
```

행사 종료 후 상점 페이지를 갱신할 때 마지막 `STEAM NEXT FEST DEMO` 단락을 현재 데모 제공 상태에 맞춰 수정하거나 제거한다.

---

## 10. 게임 정보 — 한국어

```text
산 자들의 세계를 지키던 장막이 재가 되어 무너졌다.

잿불 속에서 저주받은 존재들이 기어 나온다. 휘청이는 망자와 뼈 궁수, 불타는 파수병을 헤치고 폐허 깊은 곳으로 내려가 장막 너머의 수호자와 맞서세요.

빠르고 읽기 쉬운 2D 전투

적의 무리를 베고, 위험한 공격 신호를 읽어 피하고, 강력한 스킬로 전세를 뒤집으세요. 벽과 지형을 고려한 이동, 엘리트 적, 단계가 바뀌는 보스 전투가 끊임없이 판단을 요구합니다.

서로 다른 두 가지 전투 방식

분노를 힘으로 바꾸는 근접 전사 광전사와, 잿불과 장막불을 다루는 원거리 시전자 원소술사 중 하나를 선택하세요. 각 클래스는 4개의 액티브 스킬과 고유 스킬 트리를 가집니다.

전투 방식을 바꾸는 전리품

적은 서로 다른 희귀도와 무작위 능력치를 지닌 장비를 떨어뜨릴 수 있습니다. 새 장비를 비교하고 장착해 캐릭터를 강화하고 전투 방식을 바꾸세요.

마을에서 던전 깊은 곳까지

마을에서 다음 원정을 준비하고, 폐허가 된 던전을 탐색하며, 웨이포인트를 열어 더 깊은 구역으로 전진하세요. 마지막에는 장막의 파수꾼이 기다립니다.

Steam Next Fest 데모

두 클래스 중 하나를 선택해 마을에서 출발하고, 던전을 돌파해 수호자와 맞서세요. 잿빛 장막의 전투, 전리품, 성장이라는 핵심 흐름을 집중적으로 경험할 수 있습니다.
```

---

## 11. ゲームについて — 日本語

```text
生者の世界を守っていた帳は、灰となって崩れ落ちた。

残り火の中から、呪われた者たちが這い出してくる。よろめく亡者、骸骨の弓兵、炎をまとう番人を斬り抜け、廃墟の奥深くへ進み、帳の向こうに待つ守護者と対峙せよ。

素早く、状況を把握しやすい2D戦闘

敵の群れを斬り払い、危険な攻撃の予兆を見極め、強力なスキルで戦況を覆せ。壁や地形を意識した移動、精鋭の敵、段階的に変化するボス戦が、絶えず判断を迫る。

異なる二つの戦闘スタイル

怒りを力に変える近接戦士と、残り火とヴェイルファイアを操る遠距離術師から一人を選択。各クラスは4つのアクティブスキルと固有のスキルツリーを持つ。

戦い方を変える戦利品

敵は、複数のレアリティとランダムな性能を持つ装備を落とすことがある。新たな装備を比較して身に着け、キャラクターを強化し、自分の戦い方を形作ろう。

町からダンジョンの最深部へ

町で次の遠征に備え、荒廃したダンジョンを探索し、ウェイポイントを解放しながら奥へ進め。その果てでは、守護者が待ち受けている。

Steam Nextフェス体験版

二つのクラスから一人を選び、町を出発してダンジョンを攻略し、その守護者に挑め。『灰の帳』の戦闘、戦利品、成長という中核の流れを凝縮して体験できる。
```

---

## 12. 关于这款游戏 — 简体中文

```text
守护生者世界的帷幕，已燃为灰烬。

受诅咒的生物从余烬中爬出。斩开蹒跚的亡者、骸骨弓手和燃烧的守卫，深入废墟，与帷幕彼端的守护者正面对决。

快速且清晰易读的2D战斗

突破敌群，观察危险攻击的预警，并用强力技能扭转战局。需要考虑墙壁和地形的移动、精英敌人以及阶段变化的首领战，让每场遭遇都充满抉择。

两种截然不同的战斗方式

选择以怒火强化自身的近战战士，或驾驭余烬与帷幕之火的远程施法者。每个职业都拥有4个主动技能和专属技能树。

改变战斗方式的战利品

敌人可能掉落不同稀有度且带有随机属性的装备。比较并装备新的物品，强化角色，塑造自己的战斗方式。

从城镇深入地牢

在城镇为下一次远征做好准备，探索荒废的地牢，解锁传送点，并向更深处推进。守护者正在终点等待。

Steam 新品节试玩版

从两个职业中选择其一，自城镇出发，突破地牢并挑战最终守护者。集中体验《灰烬帷幕》以战斗、战利品和成长为核心的游戏循环。
```

---

## 13. 關於此遊戲 — 繁體中文

```text
守護生者世界的帷幕，已燃為灰燼。

受詛咒的生物從餘燼中爬出。斬開蹣跚的亡者、骸骨弓手和燃燒的守衛，深入廢墟，與帷幕彼端的守護者正面對決。

快速且清晰易讀的2D戰鬥

突破敵群，觀察危險攻擊的預警，並用強力技能扭轉戰局。需要考量牆壁和地形的移動、精英敵人以及階段變化的頭目戰，讓每場遭遇都充滿抉擇。

兩種截然不同的戰鬥方式

選擇以怒火強化自身的近戰戰士，或駕馭餘燼與帷幕之火的遠距離施法者。每個職業都擁有4個主動技能和專屬技能樹。

改變戰鬥方式的戰利品

敵人可能掉落不同稀有度且帶有隨機屬性的裝備。比較並裝備新的物品，強化角色，塑造自己的戰鬥方式。

從城鎮深入地城

在城鎮為下一次遠征做好準備，探索荒廢的地城，解鎖傳送點，並向更深處推進。守護者正在終點等待。

Steam 新品節試玩版

從兩個職業中選擇其一，自城鎮出發，突破地城並挑戰最終守護者。集中體驗《灰燼帷幕》以戰鬥、戰利品和成長為核心的遊戲循環。
```

---

## 14. 시스템 요구사항 입력본

시스템 요구사항은 번역보다 실측 정확성이 우선이다. 아래 항목을 최종 Steam Depot과 동일한 비개발 Release 빌드로 완주 측정한 뒤 대괄호를 교체한다.

### Minimum

```text
Requires a 64-bit processor and operating system
OS: Windows 10 64-bit
Processor: [MIN_CPU]
Memory: [MIN_RAM] GB RAM
Graphics: [MIN_GPU]
DirectX: Version 11
Storage: [MIN_STORAGE] GB available space
Additional Notes: Keyboard and mouse required.
```

### Recommended

```text
Requires a 64-bit processor and operating system
OS: Windows 11 64-bit
Processor: [REC_CPU]
Memory: [REC_RAM] GB RAM
Graphics: [REC_GPU]
DirectX: Version 12
Storage: [MIN_STORAGE] GB available space
Additional Notes: SSD recommended.
```

`SSD recommended`는 HDD와 SSD를 실제 비교했거나 로딩 특성상 근거가 있을 때만 유지한다. D3D11과 D3D12 문구도 해당 API로 전체 완주한 뒤 확정한다.

---

## 15. Steamworks 입력 순서

1. 기본 게임과 데모의 App ID 및 Depot ID를 0절에 기록한다.
2. General Application Settings에 5개 언어의 공식 게임명을 입력한다.
3. Basic Info에서 Windows, Single-player, Keyboard and Mouse만 선택한다.
4. 영어 Short Description과 About This Game을 먼저 입력한다.
5. 한국어·일본어·중국어 간체·중국어 번체 원고를 언어별 입력란에 넣는다.
6. 실제 빌드에서 완주 검증한 언어만 Interface 지원으로 선택한다.
7. 캡슐, 실제 게임플레이 스크린샷, 게임플레이 트레일러를 업로드한다.
8. Content Survey의 일반 콘텐츠, 성숙 콘텐츠 및 사전 생성 AI 항목을 실제 RC 기준으로 작성한다.
9. Store Presence 체크리스트를 완료하고 `Mark as ready for review`를 누른다.
10. 승인 후 Coming Soon 페이지를 공개한다.
11. 데모 Windows Release 빌드를 Demo Depot에 올리고 Steam Client 비공개 branch에서 설치·실행한다.
12. Demo Build 체크리스트와 Review Notes를 완료하고 `Mark as ready for review`를 누른다.
13. 2026-10-19 10:00 PDT 이전에 승인된 데모를 공개 상태로 전환한다.

Store Presence는 Build보다 먼저 심사 제출해야 한다. Valve 검토는 통상 3~5영업일이지만 수정 가능성을 고려해 적어도 7영업일의 여유를 둔다. 신규 게임의 Coming Soon 페이지는 정식 출시 전에 최소 2주 동안 공개돼 있어야 한다.

---

## 16. Valve 피드백 회신용 영어 템플릿

```text
Hello Steam Review Team,

Thank you for reviewing ASHENVEIL.

We addressed the requested items as follows:
1. [ISSUE] — [CHANGE_MADE]
2. [ISSUE] — [CHANGE_MADE]
3. [ISSUE] — [CHANGE_MADE]

The updated demo is available in Build ID [DEMO_BUILD_ID]. We re-tested installation, launch, the main demo flow, and the affected content on Windows 64-bit through the Steam client.

Please let us know if any additional changes or access instructions are required.

Thank you,
MongMaStudio
Support: [SUPPORT_EMAIL]
```

---

## 17. 최종 제출 체크리스트

### 17.1 제품 정보

- [ ] Base Game App ID, Demo App ID 및 Depot ID를 서로 혼동하지 않음
- [ ] 5개 공식 게임명이 2.1절과 정확히 일치함
- [ ] Developer/Publisher `MongMaStudio`가 Steamworks 법적·브랜드 정보와 일치함
- [ ] Windows 64-bit, Single-player, Keyboard and Mouse만 현재 기능으로 선택함
- [ ] 미구현 Controller, Cloud, Achievement, Steam Deck, Multiplayer 기능을 선택하지 않음

### 17.2 출시일·Next Fest

- [ ] 참가 등록을 2026-08-31 23:59 PDT 이전에 완료함
- [ ] 기본 게임 상점 페이지가 공개 상태임
- [ ] 데모가 행사 시작 전 공개 플레이 가능함
- [ ] 기본 게임 정식 출시일이 2026-10-26 10:00 PDT 이후임
- [ ] 2026-10-19를 기본 게임 정식 출시일로 잘못 입력하지 않음
- [ ] October 2026 Next Fest는 이 게임이 참가하는 유일한 Next Fest임

### 17.3 현지화

- [ ] 영어 원문 동결 및 전체 완주
- [ ] 한국어 전체 문자열 사람 검수 및 전체 완주
- [ ] 일본어 전체 번역·폰트·줄바꿈 검수 및 전체 완주
- [ ] 중국어 간체 전체 번역·폰트·줄바꿈 검수 및 전체 완주
- [ ] 중국어 번체 전체 번역·폰트·줄바꿈 검수 및 전체 완주
- [ ] 상점 원고와 게임 내 공식 지원 언어가 모순되지 않음
- [ ] 캡슐·트레일러·이미지 속 언어도 해당 Locale과 일치함

### 17.4 심사 빌드

- [ ] Steam Client에서 Demo Depot 설치·실행·종료·재실행·업데이트·제거 성공
- [ ] 새 게임부터 Veilwarden 및 Demo Ending까지 두 클래스 완주
- [ ] Wishlist CTA가 `[STEAM_STORE_URL]`의 기본 게임 페이지를 엶
- [ ] 지원 언어별 메인 메뉴부터 Demo Ending까지 UI 잘림·폰트 누락 없음
- [ ] `Player.log` 게임 코드 Error/Exception 0건
- [ ] 실제 제출 Build ID가 `[DEMO_BUILD_ID]`와 일치함
- [ ] 시스템 요구사항이 실제 최소·권장 PC 완주 결과와 일치함

### 17.5 마케팅·Content Survey

- [ ] 스크린샷은 실제 게임플레이만 사용함
- [ ] 트레일러의 기능과 아트가 제출 빌드에 존재함
- [ ] 캡슐에 읽을 수 있는 공식 게임명이 있음
- [ ] Short Description에 날짜·할인·외부 링크가 없음
- [ ] Description에 외부 URL, QR Code, 가짜 Steam 버튼이 없음
- [ ] 일반·성숙 콘텐츠 답변이 접근 불가능한 빌드 콘텐츠까지 포함해 사실과 일치함
- [ ] 사전 생성 AI 답변과 실제 RC 자산·라이선스 증빙이 일치함
- [ ] Live-Generated AI가 없다는 답변을 코드와 네트워크 동작으로 확인함

---

## 18. 공식 Steamworks 참고 문서

- Steam Next Fest: October 2026: <https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/2026october?language=english>
- Steam Next Fest 참가 등록: <https://partner.steamgames.com/optin/sale/nextfest_october_2026>
- Release Process: <https://partner.steamgames.com/doc/store/releasing?language=english>
- Review Process: <https://partner.steamgames.com/doc/store/review_process?language=english>
- Store Page Written Description: <https://partner.steamgames.com/doc/store/page/description?language=english>
- Localization and Languages: <https://partner.steamgames.com/doc/store/localization?language=english>
- Content Survey: <https://partner.steamgames.com/doc/gettingstarted/contentsurvey?language=english>

---

## 19. 문서 사용 원칙

- 영어가 기준 원문이다. 번역 간 의미가 충돌하면 영어 원문과 실제 빌드를 기준으로 수정한다.
- 이 문서의 번역은 제출 초안이다. 일본어·중국어는 각 언어 UI 전체 완주와 원어민 또는 동등 수준의 최종 검수를 거쳐 승인한다.
- 공개 약속은 현재 제출 빌드에서 플레이 가능한 기능으로 한정한다.
- 출시 콘텐츠, 언어 또는 AI 자산 구성이 바뀌면 Review Notes와 Content Survey도 함께 갱신한다.
- Steam 계정 비밀번호, 세금·은행 정보, API Key, Steamworks 비공개 자격 증명은 이 문서나 Git에 기록하지 않는다.
