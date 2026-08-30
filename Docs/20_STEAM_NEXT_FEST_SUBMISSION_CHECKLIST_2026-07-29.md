# AshenVeil Steam Next Fest 제출 통합 체크리스트

작성일: 2026-07-29  
기준 시간대: Asia/Seoul  
문서 상태: Active  
최종 의사결정권자: Project owner  
목적: Steam Next Fest October 2026 등록, 심사 빌드, AI 증빙, Steam 페이지 영상·원고와 RC QA를 하나의 기준으로 추적한다.

관련 문서:

- `Docs/01_STEAM_NEXT_FEST_TIMELINE.md`
- `Docs/10_LOCALIZATION_STEAM_MARKETING.md`
- `Docs/11_QA_DEBUG_RELEASE_CHECKLIST.md`
- `Docs/12_DECISION_LOG.md`
- `Docs/13_BUG_LOG.md`
- `Docs/16_ASSET_LICENSES.md`
- `Docs/17_AI_GENERATED_ASSETS.md`
- `Docs/18_KO_TRANSLATION_REVIEW.md`
- `Docs/Compliance/AI/Tripo/README.md`

Steam 공식 기준:

- October 2026 Next Fest: <https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/2026october>
- Review Process: <https://partner.steamgames.com/doc/store/review_process>
- Demos: <https://partner.steamgames.com/doc/store/application/demos>
- Content Survey / AI: <https://partner.steamgames.com/doc/gettingstarted/contentsurvey>
- Trailers: <https://partner.steamgames.com/doc/store/trailer>
- Graphical Assets: <https://partner.steamgames.com/doc/store/assets>
- SteamPipe Uploading: <https://partner.steamgames.com/doc/sdk/uploading>
- Steam Cloud: <https://partner.steamgames.com/doc/features/cloud>

---

## 1. 오너 확정 결정 — 이후 보고 시 반드시 준수

### 1.1 마감 구분

| 마일스톤 | 날짜 | 의미 | Ember Arcanist 상태 규칙 |
| --- | --- | --- | --- |
| Next Fest 등록 마감 | 2026-08-31 | 행사 등록 및 마케팅 자료 최신화 권장 시점 | 미완성이 등록 차단 사유는 아님 |
| Press Preview 심사 제출 권장일 | 2026-09-21 | Press Preview 시작에 맞추려면 빌드와 페이지를 심사 제출 | 참여할 경우 사실상 내부 RC 목표 |
| 모든 필수 항목 심사 제출 마감 | 2026-10-05 | Next Fest 준비를 위한 최종 심사 제출 마감 | 두 클래스 약속 시 완성·검증 필수 |
| Press Preview 시작 | 2026-10-08 | 선택한 경우 공개 노출 시작 | 승인 빌드 필요 |
| Next Fest 시작 | 2026-10-19 | 데모 공개 | 승인된 RC만 공개 |

### 1.2 두 번째 클래스 결정

- [x] 두 번째 데모 클래스는 `Ember Arcanist`이다.
- [x] 한국어 공식 표시명은 `원소술사`이다.
- [x] 오너가 대화에서 사용한 “소서리스”는 해당 클래스를 지칭하는 내부 표현으로 이해한다.
- [x] 영문 플레이어 노출 명칭으로 `Sorceress`를 사용하지 않는다.
- [x] `Ember Arcanist`는 2026-08-31 등록 완료 조건에서 제외한다.
- [ ] `Ember Arcanist`를 2026-10-05 최종 심사 제출 전까지 완성한다.
- [ ] 실제 제작 완료 목표일을 기록한다. 권장 내부 목표: 2026-09-21~2026-09-28.
- [ ] 두 클래스 전체 Play Mode 통과일과 검수자를 기록한다.

### 1.3 재발 방지 보고 규칙

- [ ] 모든 Steam 진행 보고에서 `기술 빌드 가능`, `등록 가능`, `심사 제출 가능`, `공개 가능`을 별도 상태로 작성한다.
- [ ] 8월 31일과 10월 5일을 같은 마감으로 합쳐 보고하지 않는다.
- [ ] `Ember Arcanist` 미완성을 8월 31일 등록 차단 사유로 기록하지 않는다.
- [ ] `Ember Arcanist`가 미완성인데도 10월 5일 심사 준비 완료로 기록하지 않는다.
- [ ] Steam 페이지의 클래스 수, 언어, 컨트롤러, Cloud, 플레이 시간은 실제 심사 빌드와 대조한 뒤 확정한다.
- [ ] 기존 문서의 오래된 씬명·테스트 수·미구현 상태를 그대로 인용하지 않고 현재 Editor/빌드에서 재검증한다.
- [ ] `applicationIdentifier`는 “공란”이 아니라 현재 `com.DefaultCompany.2D-URP` 기본값이라고 정확히 보고한다.
- [ ] Windows Standalone 스크립팅 백엔드는 현재 실제 빌드 기준 `Mono`라고 보고한다.
- [ ] Steamworks 런타임 API 연동과 SteamPipe 업로드 도구를 구분한다. 런타임 API는 선택 사항이고 SteamPipe 업로드는 별도 필수 절차다.
- [ ] AI 증빙 개수는 `TO FILL IN`, `pending`, 실제 출시 자산을 구분해 세고 날짜를 함께 기록한다.
- [x] 오너 확인(2026-07-29): Berserker Sprite Sheet의 AI 생성 원천은 GPT다.
- [ ] Berserker 기록에서 GPT 원천 생성과 Blender/Mixamo/ComfyUI의 후속 제작 단계를 혼동하지 않는다.

---

## 2. 2026-07-29 검증 기준선

다음은 Codex가 코드 수정 없이 실제 프로젝트와 Unity Editor에서 확인한 상태다.

| 항목 | 상태 | 증거/비고 |
| --- | --- | --- |
| Unity | 확인 완료 | `6000.3.5f2`, URP `17.3.0` |
| Build Settings | 확인 완료 | `00_MainMenu`, `01_Town`, `02_Dungeon01_RuinedOutskirts` 3개 활성 |
| 씬 무결성 | 통과 | 3개 씬 Missing Script / broken Prefab 없음 |
| EditMode | 155/155 통과 | 2026-07-29 |
| PlayMode | 2/2 통과 | Berserker R 스킬 중심이라 커버리지 부족 |
| Windows Release 빌드 | 성공 | `x86_64`, `Mono`, non-development |
| 빌드 시간 | 기록 완료 | 약 69.5초 |
| 빌드 크기 | 기록 완료 | 약 1,813MB |
| 실행 스모크 | 통과 | 15초간 시작 크래시와 게임 코드 예외 없음 |
| Texture 비중 | 위험 | 약 1.6GB, 사용자 자산의 97.7% |
| Dungeon 초기 적 | 위험 | 254마리 동시 생성, Dynamic `Rigidbody2D` 256개 확인 |
| 메인 메뉴 영상 | 경고 | H.264 timestamp 보정, color primaries 미지정 |
| Steam CTA | 미완료 | Town/Dungeon `DemoEndUI.wishlistUrl` 공란 |
| 핵심 AudioCue | 미완료 | 6개 Clip null |
| 코드 변경 | 없음 | 감사 중 자동 생성된 Addressables `link.xml`은 제거 후 원상복구 |

---

## 3. 8월 31일 — 등록 및 기술 경로 체크리스트

### 3.1 계정·등록

- [x] 사업자 Steam 계정/업체 등록 완료 — 오너 확인 2026-07-29.
- [ ] Base game App ID를 문서에 기록한다. 비밀정보가 아닌 App ID만 기록한다.
- [ ] Demo App ID를 문서에 기록한다.
- [ ] Demo App의 Application Type이 `Demo`인지 확인한다.
- [ ] Demo App에 Base game App ID가 연결됐는지 확인한다.
- [ ] October 2026 Next Fest 등록 완료 화면 또는 상태를 캡처한다.
- [ ] Press Preview 참여 여부를 결정한다.
- [ ] 업로드 담당자와 권한 및 담당 범위를 확인한다. 계정 비밀번호·Steam Guard 코드는 저장소에 기록하지 않는다.

### 3.2 Unity 제출 식별 정보

- [ ] `applicationIdentifier`를 기본값 `com.DefaultCompany.2D-URP`에서 확정값으로 변경한다.
- [ ] 권장 후보 `com.MongMaStudio.AshenVeil`을 오너가 승인한다.
- [ ] `companyName = MongMaStudio`를 최종 확인한다.
- [ ] `productName = ASHENVEIL`을 최종 확인한다.
- [ ] Demo 버전 규칙을 결정한다. 예: `0.1.0-demo.1`.
- [ ] Windows Release Build Profile을 만든다.
- [ ] Standalone 스크립팅 백엔드를 `Mono` 또는 `IL2CPP` 중 하나로 명시 결정한다.
- [ ] 백엔드 변경 시 반드시 새 클린 빌드와 전체 스모크 테스트를 실행한다.

### 3.3 SteamPipe 기술 경로

- [ ] Windows 빌드 출력 루트를 확정한다.
- [ ] Steam Launch Option의 실행 파일을 실제 Release 출력명 `ASHENVEIL.exe`로 지정한다.
- [ ] Depot ID와 `app_build_*.vdf`, `depot_build_*.vdf` 보관 위치를 정한다.
- [ ] VDF에 계정 비밀번호나 Steam Guard 코드를 저장하지 않는다.
- [ ] Depot에서 `*_BurstDebugInformation_DoNotShip/`, `*.log`, 테스트 전용 파일을 제외한다.
- [ ] SteamPipe Preview 모드로 포함 파일 목록을 검토한다.
- [ ] 비공개 개발 브랜치에 첫 업로드를 완료한다.
- [ ] Steam Client에서 설치 후 실행한다.
- [ ] 다른 폴더/다른 PC에서 새 설치를 시험한다.
- [ ] 기존 빌드 위에 업데이트 설치를 시험한다.
- [ ] 제거 후 잔여 파일과 세이브 보존 정책을 확인한다.
- [ ] 오프라인 모드에서 실행한다.

### 3.4 8월 31일 범위에서 제외되는 항목

- [x] `Ember Arcanist` 최종 아트·Animator 완성은 8월 31일 필수가 아니다.
- [x] `Ember Arcanist` 미완성을 이유로 Next Fest 등록 자체를 보류하지 않는다.
- [ ] 다만 8월 31일 페이지 초안이 실제로 미완성인 Arcanist 플레이 영상을 완성품처럼 보여주지 않는지 확인한다.

---

## 4. AI 증빙 — `TO FILL IN` 9건

### 4.1 9개 위치 추적

`Docs/17_AI_GENERATED_ASSETS.md`에서 2026-07-29 기준 `TO FILL IN`이 남은 위치다.

- [x] 공통 생성 원천 확인: Berserker Sprite Sheet는 GPT로 제작 — 오너 확인 2026-07-29.
- [ ] 정확한 GPT 제품/서비스명과 모델·버전은 증빙을 확인한 뒤 기록한다.
- [ ] Blender/Mixamo/ComfyUI는 실제 사용이 입증된 자산에 한해 리타게팅·렌더·합성·후처리 단계로 분리해 기록한다.
- [ ] Tripo는 Berserker 자산별 Job ID 또는 원본-최종본 매핑이 확인되기 전에는 사용 도구로 기록하지 않는다.

| 번호 | Docs/17 줄 | 대상 기록 | 출시 관련성 | 상태 |
| --- | ---: | --- | --- | --- |
| 1 | 96 | Berserker Walk8 최초 32-frame 전달 | 과거 상태/대체 관계 기록 필요 | [ ] |
| 2 | 110 | Berserker Walk8 24-frame resample | Superseded, 최종본과 연결 기록 필요 | [ ] |
| 3 | 124 | Berserker Walk8 최종 32-frame re-render | 현재 출시 자산 | [ ] |
| 4 | 138 | Berserker Idle8 32-frame | 현재 출시 자산 | [ ] |
| 5 | 152 | Berserker Attack8 32-frame | 현재 출시 자산 | [ ] |
| 6 | 166 | Berserker Death8 32-frame | 현재 출시 자산 | [ ] |
| 7 | 180 | Berserker Q8 48-frame | 현재 출시 자산 | [ ] |
| 8 | 194 | Berserker Buff8 32-frame | 현재 출시 자산 | [ ] |
| 9 | 208 | Berserker RSkill 360Low 32-frame | 현재 출시 자산 | [ ] |

### 4.2 각 기록에 필요한 공통 증빙

각 행은 아래 항목을 모두 채운 뒤에만 완료 처리한다.

- [x] AI 생성 원천: GPT — 오너 확인 2026-07-29
- [ ] GPT의 정확한 제품/서비스명
- [ ] 사용한 모델 또는 서비스 버전
- [ ] 생성 계정의 당시 요금제
- [ ] 생성 날짜와 가능한 경우 Job ID
- [ ] 입력 이미지/3D 모델/FBX의 출처와 소유권
- [ ] GPT/AI 입력 원본의 출처
- [ ] 프롬프트 요약 또는 원본 보관 위치
- [ ] Seed 또는 재현 가능한 Workflow/metadata 위치
- [ ] Blender/Mixamo/ComfyUI 후처리 흐름
- [ ] 원본 Master와 Unity 최종 자산의 연결 경로
- [ ] 상업 이용 가능 근거의 공식 URL
- [ ] 이용약관 또는 요금제 화면의 캡처 날짜
- [ ] 현재 빌드에 포함되는지 `Current / Superseded / Not Shipped`로 표시
- [ ] Steam Content Survey의 `Pre-Generated AI` 설명에 포함
- [ ] 증빙 파일에 계정 비밀번호, 결제 정보, 토큰이 없는지 확인

### 4.3 9건 외에 남은 AI/라이선스 확인

- [ ] Tripo 생성 Job ID와 `HollowThrall` 최종 자산을 1:1 매핑한다.
- [ ] Tripo 생성 Job ID와 `RotHound` 최종 자산을 1:1 매핑한다.
- [ ] Tripo paid generation 시점과 Pro 상업 이용 범위를 증명한다.
- [ ] Google Gemini 생성 `MainMenu_Theme_Loop.wav`의 생성일·요금제·약관을 기록한다.
- [ ] Main menu background video 생성 도구와 상업 이용 근거를 기록한다.
- [ ] Main menu logo 생성 도구와 상업 이용 근거를 기록한다.
- [ ] Gateway/Waystone 생성 도구·모델·상업 이용 근거를 기록한다.
- [ ] Ember Potion의 base model/LoRA 상업 이용 근거와 Workflow를 기록한다.
- [ ] Dungeon/Town 환경 아트의 생성 도구·모델·프롬프트 연결을 확인한다.
- [ ] 한국어를 포함한 AI-assisted localization 사용 범위를 Steam 설문 설명과 맞춘다.
- [ ] `Docs/16_ASSET_LICENSES.md`, `Docs/17_AI_GENERATED_ASSETS.md`, `ATTRIBUTION.md`가 서로 모순되지 않는지 확인한다.

### 4.4 Steam AI Content Survey 초안 확인

- [x] 현재 Repository 기준 런타임 Live-Generated AI 기능은 발견되지 않았다.
- [ ] `Pre-Generated AI: Yes`로 답변할지 오너가 최종 승인한다.
- [ ] 포함 범위를 아트, 캐릭터/적, 환경, 로고/영상, 음악, localization으로 분류한다.
- [ ] 실제 출시 빌드에 포함되지 않는 Superseded 자산은 현재 빌드 자산과 구분해 설명한다.
- [ ] 불법·침해 콘텐츠가 없고 입력 자산을 사용할 권리가 있다는 근거를 확인한다.
- [ ] Steam 페이지 마케팅 이미지와 실제 빌드의 AI 자산 설명이 일치하는지 확인한다.
- [ ] Content Survey 제출 전 최종 답변을 별도 승인 기록으로 남긴다.

---

## 5. Ember Arcanist — 10월 5일 심사 제출 전 완료 조건

### 5.1 고유 시각 표현

- [ ] Arcanist 고유 Sprite/방향별 애니메이션 세트를 확정한다.
- [ ] Arcanist 전용 Animator Controller를 만든다.
- [ ] 클래스 선택 시 Berserker Controller가 남지 않도록 클래스별 Visual Profile을 적용한다.
- [ ] Idle/Walk/Attack/Death 상태를 검증한다.
- [ ] 기본 투사체 공격 애니메이션과 실제 발사 프레임을 맞춘다.
- [ ] 4개 Active Skill VFX와 애니메이션을 검증한다.
- [ ] 클래스 선택 UI Portrait/Preview를 최종 아트로 교체한다.
- [ ] 모든 Arcanist 자산의 AI/라이선스 증빙을 `Docs/17`에 추가한다.

### 5.2 게임플레이·저장

- [ ] Arcanist 기본 공격이 Projectile 경로를 사용하는지 확인한다.
- [ ] 4개 스킬의 피해·재사용 대기시간·범위를 확인한다.
- [ ] Skill Tree 8개 노드를 모두 구매·적용해 본다.
- [ ] Arcanist 상태로 Town↔Dungeon 전환 후 클래스가 유지되는지 확인한다.
- [ ] 저장 종료 후 Continue 시 클래스, 스킬, 장비, HP, Potion이 복원되는지 확인한다.
- [ ] 사망·Respawn·Boss 동시 사망 경로를 확인한다.
- [ ] Arcanist로 처음부터 Veilwarden까지 전체 완주한다.
- [ ] Arcanist Play Mode 검수 일자, 빌드 버전, 검수자를 기록한다.

### 5.3 원고 일치

- [ ] Steam 원고의 “Two ways to fight” 문구가 실제 플레이와 일치한다.
- [ ] Arcanist가 보이는 Screenshot을 실제 RC 빌드에서 촬영한다.
- [ ] Arcanist가 보이는 Trailer 구간을 실제 RC 빌드에서 촬영한다.
- [ ] 미완성 Placeholder나 Berserker 외형이 Arcanist 자료에 남지 않았는지 확인한다.

---

## 6. 아트·오디오 콘텐츠 완료

### 6.1 적·보스

- [ ] `Veilwarden` 최종 Sprite/Animation/VFX를 연결한다.
- [x] `AshCaster` 8방향 Idle/Attack, 전용 투사체, 실제 발사 연동, 공격 중 이동 잠금을 연결하고 오너 Play Mode 실측을 완료한다 — 2026-08-10 완료.
- [x] `AshCaster` 8방향 Walk를 연결한다 — 2026-08-13 오너가 조기 재개를 지시하고 8방향 결과물을 승인(Approved Deferred에서 Walk만 해제, Docs/12). 시트/클립/Walk 상태·전환 구현, EditMode 257/257·PlayMode 3/3 통과, 오너 Play Mode 실측 완료 — 2026-08-13 완료.
- [ ] `AshCaster` Death/독립 마법 VFX를 제작한다 — **Approved Deferred 유지: 오너 일정상 2026-08-31 이후 제작. 그 전 전수조사에서는 결함·회귀·Steam 등록 차단 사유로 판정하지 않는다. 재개 시점은 오너가 별도 지정한다.**
- [ ] `BoneArcher` 최종 아트와 Animator를 연결한다.
- [x] `BurningWarden` 최종 아트와 Animator를 연결한다 — Idle/Walk/Attack/Death 8방향 시트·클립과 Animator 연결 완료. Walk는 오너 승인본의 팔꿈치 보정을 유지한 채 32프레임·24fps로 적용했고, 전체 EditMode 331/331·PlayMode 3/3 통과 — 2026-08-25 완료.
- [ ] `CursedCaptain` 최종 아트와 Animator를 연결한다.
- [ ] `EmberCrawler` 최종 아트와 Animator를 연결한다.
- [ ] `GraveBrute` 최종 아트와 Animator를 연결한다.
- [ ] `HollowThrall` 최종 Play Mode 검수를 기록한다.
- [ ] `RotHound` 최종 Play Mode 검수를 기록한다.
- [ ] 모든 최종 적/보스 아트의 AI/라이선스 기록을 갱신한다.

### 6.2 핵심 SFX

- [ ] `playerAttackClip`
- [ ] `skillCastClip`
- [ ] `itemPickupClip`
- [ ] `levelUpClip`
- [ ] `playerDeathClip`
- [ ] `enemyDeathClip`
- [ ] Berserker Q/E/R 전용 사운드
- [ ] Arcanist 기본 공격과 4개 스킬 사운드
- [ ] Veilwarden Pattern/Hit/Death 사운드
- [ ] UI Click/Back/Confirm 사운드
- [ ] 각 음원의 제작자·도구·라이선스를 `Docs/16` 또는 `Docs/17`에 기록
- [ ] BGM/SFX 볼륨 밸런스를 Headphone/Speaker에서 검수

### 6.3 Wishlist CTA

- [ ] Base game Steam Store URL을 확정한다.
- [ ] `01_Town`의 `DemoEndUI.wishlistUrl`에 입력한다.
- [ ] `02_Dungeon01_RuinedOutskirts`의 `DemoEndUI.wishlistUrl`에 입력한다.
- [ ] Demo Ending에서 버튼이 실제 표시되는지 확인한다.
- [ ] Steam Client 내 Overlay/외부 브라우저에서 정확한 페이지가 열리는지 확인한다.

---

## 7. 코드·안정성·성능 작업

이 섹션은 현재 감사에서 발견된 작업을 추적하며, 본 문서 작성 시 코드는 수정하지 않았다.

### 7.1 저장 안정성

- [ ] `SaveSystem`이 임시 파일에 먼저 기록한다.
- [ ] 임시 파일 기록 성공 후 원본을 원자적으로 교체한다.
- [ ] 마지막 정상 저장의 `.bak`을 유지한다.
- [ ] JSON 파싱 실패 시 `.bak` 복구를 시도한다.
- [ ] 저장 중 강제 종료 테스트를 한다.
- [ ] Steam Auto-Cloud 사용 여부를 결정한다.
- [ ] Cloud에는 `ashenveil_save.json`과 필요한 backup만 포함하고 기기별 그래픽 설정은 제외한다.

### 7.2 Dungeon 성능

- [ ] 254마리 동시 Spawn의 첫 프레임 시간을 Release Player에서 측정한다.
- [ ] 초기 Spawn을 여러 프레임 또는 방 활성화 시점으로 분산한다.
- [ ] 256개 Dynamic `Rigidbody2D`의 Physics2D 비용을 측정한다.
- [ ] 최소 사양 GPU/CPU에서 Dungeon 입장 Stutter를 측정한다.
- [ ] Q8/Attack8/Death8/Buff8 Texture 해상도와 Frame 수를 검토한다.
- [ ] 현재 약 1.6GB Texture가 실제 VRAM과 로딩에 미치는 영향을 기록한다.
- [ ] Build size 1.8GB를 최적화 전/후 비교한다.

### 7.3 런타임 위험

- [ ] `ScenePortal`의 복수 Player Collider 진입/이탈을 overlap count로 검증한다.
- [ ] `EnemyAura`의 16개 Collider buffer 초과 여부를 확인한다.
- [ ] Boss Telegraph/VFX Instantiate/Destroy 할당량을 측정한다.
- [ ] Addressables `ProfileValueReference: GetValue called with empty id`를 제거한다.
- [ ] Release 빌드 Console/Player.log에서 게임 코드 Error/Exception 0건을 확인한다.

### 7.4 Windows 설정

- [ ] 메인 메뉴 MP4를 Constant Frame Rate, `yuv420p`, Rec.709 정보 포함으로 재인코딩한다.
- [ ] D3D11에서 영상 Loop/색상/오디오를 검수한다.
- [ ] D3D12에서 영상 Loop/색상/오디오를 검수한다.
- [ ] Fullscreen/Windowed 전환 제공 여부를 결정한다.
- [ ] Resolution 선택 제공 여부를 결정한다.
- [ ] VSync 또는 FPS 제한 제공 여부를 결정한다.
- [ ] 16:9, 16:10, 21:9에서 UI와 Camera를 확인한다.

---

## 8. 한국어 및 Steam 지원 표기

### 8.1 현재 상태

- [x] Shared Localization Key 총 119개 확인.
- [x] `Docs/18` 검수 행 93개 확인.
- [x] 완료 표시 2개는 클래스명 `광전사`, `원소술사`.
- [ ] 나머지 91개 검수 행을 사람 검수한다.
- [ ] `Docs/18`에 없는 26개 Key의 검수 상태를 추가한다.
- [ ] 한국어 119개 전체 검수 완료일을 기록한다.

### 8.2 Steam 페이지 지원 표기

- [ ] English 지원을 확인한다.
- [ ] Korean은 119개 전체 검수 완료 후 공식 지원으로 표기한다.
- [ ] Japanese는 실제 번역·검수 전 공식 지원으로 표기하지 않는다.
- [ ] Simplified Chinese는 실제 번역·검수 전 공식 지원으로 표기하지 않는다.
- [ ] Traditional Chinese는 실제 번역·검수 전 공식 지원으로 표기하지 않는다.
- [ ] Controller Support는 실제로 없으므로 Keyboard/Mouse 기준으로 표기한다.
- [ ] Native Gamepad/Steam Input이 완성되기 전 Full Controller Support를 표기하지 않는다.
- [ ] Steam Cloud가 Steamworks에서 설정·검증되기 전 Cloud 기능을 표기하지 않는다.
- [ ] Achievement가 구현되기 전 Achievement 기능을 표기하지 않는다.
- [ ] Single-player 이외 모드를 표기하지 않는다.

---

## 9. Steam 페이지 영상·스크린샷·원고

### 9.1 영상

- [ ] 첫 Trailer는 실제 Gameplay 중심으로 구성한다.
- [ ] 10초 안에 이동·전투·적 무리·Loot 중 핵심 Loop를 보여준다.
- [ ] 실제 HUD가 보이는 구간을 포함한다.
- [ ] Berserker 전투를 포함한다.
- [ ] 완성된 Arcanist 전투를 포함한다.
- [ ] Veilwarden Pattern/Phase 전환을 포함한다.
- [ ] Loot 획득·장비 비교·성장을 짧게 포함한다.
- [ ] 마지막에 AshenVeil Logo와 Wishlist CTA를 넣는다.
- [ ] 1920×1080, 16:9로 Export한다.
- [ ] 30/29.97 또는 60/59.94fps를 사용한다.
- [ ] H.264 Video + AAC Stereo Audio로 Export한다.
- [ ] Video bitrate 5Mbps 이상을 사용한다.
- [ ] 음소거 상태에서도 게임 특징을 이해할 수 있는지 확인한다.
- [ ] Trailer에 미완성 Placeholder, Debug UI, Console, Cursor 문제가 없는지 확인한다.
- [ ] Trailer의 모든 음악·SFX·영상 자산 라이선스를 확인한다.

### 9.2 스크린샷

- [ ] 실제 게임 Screenshot 최소 5장을 준비한다.
- [ ] 1920×1080 이상, 16:9로 준비한다.
- [ ] Town/Emberkeeper 장면
- [ ] Berserker 다수 적 전투
- [ ] Arcanist 다수 적 전투
- [ ] Loot/Inventory/Equipment
- [ ] Veilwarden 전투
- [ ] Concept art나 사전 렌더 영상 Frame을 Gameplay Screenshot으로 사용하지 않는다.
- [ ] Screenshot에 Placeholder 적·보스·클래스가 없는지 확인한다.

### 9.3 원고

- [ ] English Short Description 확정
- [ ] Korean Short Description 사람 검수
- [ ] English About This Game 확정
- [ ] Korean About This Game 사람 검수
- [ ] Demo에서 실제 제공되는 클래스 수를 정확히 작성
- [ ] Demo에서 실제 제공되는 맵/보스 수를 정확히 작성
- [ ] 실제 완주 시간 5회 이상 측정 후 플레이 시간을 작성
- [ ] Loot/Skill Tree/Waypoint/Town Loop 설명을 실제 구현과 대조
- [ ] Multiplayer, Procedural World, 6개 클래스 등 미구현 범위를 약속하지 않는다.
- [ ] `Sorceress`, `Barbarian` 등 내부 영감 명칭을 영문 원고에 사용하지 않는다.
- [ ] Website/Social URL은 전용 Steamworks 필드에 넣고 본문에 직접 링크하지 않는다.
- [ ] AI 콘텐츠 설명과 Store Page 자산이 일치하는지 확인한다.
- [ ] 최소·권장 사양은 실제 최소 사양 테스트 후 작성한다.

### 9.4 Capsule/Library 자산 확인

업로드를 외부 담당자가 하더라도 우리 쪽 전달물이 필요한지 확인한다.

- [ ] Header Capsule `920×430`
- [ ] Small Capsule `462×174`
- [ ] Main Capsule `1232×706`
- [ ] Vertical Capsule `748×896`
- [ ] Library Capsule `600×900`
- [ ] Library Hero `3840×1240`
- [ ] Library Logo transparent PNG
- [ ] Library Header `920×430`
- [ ] Capsule에는 Logo/Game Art 외 평가 점수·수상·할인 문구를 넣지 않는다.

---

## 10. Play Mode 및 RC 테스트

### 10.1 전체 흐름

- [ ] Main Menu → New Game
- [ ] Main Menu → Continue
- [ ] Settings 저장/재실행
- [ ] Quit
- [ ] Town → Dungeon → Town 반복
- [ ] Dungeon Reset / 그대로 두기 / 회복 선택지
- [ ] Boss 처치 → Demo Ending → Wishlist

### 10.2 클래스

- [ ] Berserker 전체 완주
- [ ] Arcanist 전체 완주
- [ ] 각 클래스 4개 Skill
- [ ] 각 클래스 Skill Tree
- [ ] 각 클래스 Save/Continue
- [ ] 클래스별 Death/Respawn

### 10.3 BUG-004~011 회귀

- [ ] BUG-004: E 상호작용과 E Skill 동시 발동 없음
- [ ] BUG-005: Boss 재처치 시 Demo Ending 재표시 없음
- [ ] BUG-006: Boss/Player 동시 사망 시 Respawn 멈춤 없음
- [ ] BUG-007: Pause 중 Healer/Portal 입력 없음
- [ ] BUG-008: Boss 사망 시 Summoned Add 정리
- [ ] BUG-009: 사망 중 종료 후 Continue 상태 정상
- [ ] BUG-010: Dungeon 끝단 Camera 이탈 없음
- [ ] BUG-011: 3마리 이상 근접 공격과 Damage Number 정상

### 10.4 Release Player

- [ ] 개발 빌드가 아닌 Release 빌드
- [ ] 최소 사양 PC
- [ ] 권장 사양 PC
- [ ] D3D11
- [ ] D3D12
- [ ] 1920×1080
- [ ] 2560×1440
- [ ] 16:10
- [ ] 21:9
- [ ] Headphone/Speaker
- [ ] English/Korean
- [ ] Player.log Error/Exception 0건
- [ ] 30분 이상 연속 플레이
- [ ] 메모리 증가와 GC Spike 확인

---

## 11. Git 및 배포 안전

- [ ] Release branch를 깨끗한 상태로 만든다.
- [ ] `NotoSansKR-Regular SDF.asset` 대규모 변경을 검토하고 별도 Commit한다.
- [ ] `Assets/_Project/Art/References.meta` 포함 여부를 결정한다.
- [ ] `Docs/19_STEAM_TECHNICAL_AUDIT_2026-07-19.md` 포함 여부를 결정한다.
- [ ] `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`가 추적되지 않는지 확인한다.
- [ ] Steam credential/API key/token이 Commit되지 않는지 확인한다.
- [ ] 다음 3개 BGM의 Git LFS 상태를 정리한다.
  - [ ] `Ancient_Wilderness_Loop_A.wav`
  - [ ] `Ethereal_Rites_Loop_A.wav`
  - [ ] `Ash_and_Dust_Loop_A.wav`
- [ ] LFS history rewrite가 필요하면 팀 동의 없이 `git lfs migrate`/force push를 실행하지 않는다.
- [ ] `com.coplaydev.unity-mcp#main`을 특정 Commit으로 고정하거나 Release 작업 환경에서 제외한다.
- [ ] Release Tag와 대응 Steam Build ID를 기록한다.
- [ ] Build hash/checksum을 인수인계 문서에 기록한다.

---

## 12. 최종 심사 제출 승인 조건

다음 항목이 모두 완료되어야 “심사 제출 준비 완료”로 보고한다.

- [ ] Ember Arcanist 고유 시각·전투·저장·전체 완주 검증
- [ ] Berserker 전체 완주 검증
- [ ] Veilwarden과 출시 적 아트 최종 연결
- [ ] 핵심 SFX 및 BGM 검수
- [ ] AI `TO FILL IN` 9건 종료
- [ ] 현재 출시 AI 자산의 상업 이용 증빙과 Steam Content Survey 일치
- [ ] 한국어 공식 지원 표기 시 119개 전체 사람 검수
- [ ] Save 원자화/backup 복구 검증
- [ ] Dungeon 254 적 부하의 최소 사양 검증
- [ ] Wishlist URL 실제 동작
- [ ] BUG-004~011 Play Mode 통과
- [ ] 비개발 Windows Release 클린 빌드 성공
- [ ] Player.log 게임 코드 Error/Exception 0건
- [ ] Steam 비공개 브랜치 설치·실행·업데이트·오프라인 테스트
- [ ] Trailer/Screenshot/원고가 실제 RC 빌드와 일치
- [ ] Content Survey, 언어, 입력, Cloud, System Requirements 표기가 사실과 일치
- [ ] 오너 최종 승인

최종 승인 기록:

| 항목 | 값 |
| --- | --- |
| RC Version | |
| Git Commit/Tag | |
| Steam Build ID | |
| Build Date | |
| QA 완료일 | |
| AI 증빙 승인일 | |
| Store Page 승인일 | |
| Owner 승인 | |

---

## 13. 2026-07-29 대화 및 감사 로그 요약

1. 오너는 AshenVeil 프로젝트를 Steam 빌드 테스트에 제출하기 위해 필요한 전반 작업을 코드 수정 없이 점검해 달라고 요청했다.
2. Codex는 Unity 씬, Player Settings, 저장, 로컬라이제이션, AI 자산, Git/LFS, 테스트와 실제 Windows Release 빌드를 점검했다.
3. Windows 빌드 생성과 15초 실행은 성공했지만, 콘텐츠·AI 증빙·저장 안정성·성능·수동 QA가 남아 있어 최종 심사 준비 위험을 `높음`으로 평가했다.
4. 오너는 Steam 사업자 계정과 업체 등록은 완료됐고 우리 쪽에는 Steam 페이지 영상과 원고 작업이 남았다고 명확히 했다.
5. 오너는 Claude Code의 별도 감사 결과를 제공했고, Codex는 다음을 교차 확인했다.
   - `applicationIdentifier`는 공란이 아니라 `com.DefaultCompany.2D-URP` 기본값이다.
   - Windows 빌드의 실제 스크립팅 백엔드는 `Mono`다.
   - Steamworks 런타임 API는 필수 제출 조건이 아니지만 SteamPipe 업로드 경로 검증은 필요하다.
   - 한국어 Shared Key는 119개이고, `Docs/18`의 검수 행은 93개이며 완료 표시는 2개다.
   - `Docs/17`의 `TO FILL IN`은 9건이다.
6. 오너는 2026-07-29 두 번째 클래스 `Ember Arcanist`를 8월 31일 등록 시점에는 완료하지 않고 10월 5일 최종 심사 제출 전까지 완성하기로 결정했다.
7. 오너는 2026-07-29 Berserker Sprite Sheet가 GPT로 제작됐다고 확인했다.
   - Berserker Sprite Sheet의 AI 생성 원천은 GPT로 기록한다.
   - Blender/Mixamo/ComfyUI는 실제 증빙이 있는 경우에만 리타게팅·렌더·합성·후처리 단계로 분리한다.
   - 정확한 GPT 제품·모델·생성일·프롬프트·요금제·상업 이용 약관은 아직 증빙이 필요하므로 9건을 완료 처리하지 않는다.
   - Tripo는 Berserker 자산별 사용 증거가 확인되기 전에는 추정해 기록하지 않는다.
8. 재발 방지 결론:
   - 8월 31일 등록과 10월 5일 심사 제출을 구분한다.
   - Arcanist 미완성을 8월 31일 등록 차단 사유로 잘못 보고하지 않는다.
   - 두 클래스를 약속하는 10월 5일 심사 빌드에서는 Arcanist 완성·검증을 필수로 본다.
   - 앞으로 진행 상태는 이 문서를 기준으로 업데이트한다.

---

## 14. 문서 갱신 규칙

- `[ ]` 미착수
- `[~]` 진행 중
- `[x]` 완료 및 증거 확인
- `[!]` 차단

완료 처리 시 다음 중 하나를 반드시 함께 기록한다.

- Commit hash
- Steam Build ID
- Screenshot/영상 경로
- Play Mode 테스트 날짜와 검수자
- 공식 약관/라이선스 URL과 캡처 날짜
- 오너 승인 날짜

근거 없이 `[x]`로 변경하지 않는다. 상태가 바뀌면 이 문서와 원본 문서(`Docs/12`, `Docs/13`, `Docs/16`, `Docs/17`, `Docs/18`)를 함께 갱신한다.
