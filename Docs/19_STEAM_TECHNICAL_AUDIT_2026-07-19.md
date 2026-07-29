# AshenVeil Steam 출시 기술감사 보고서

작성일: 2026-07-19  
대상 브랜치: `main`  
Unity 버전: `6000.3.5f2`  
대상 플랫폼: `StandaloneWindows64`  
목표: Steam Next Fest October 2026 데모 및 이후 Steam 공개 출시 적합성 평가

## 1. 최종 판정

현재 저장소 상태 그대로는 Steam 공개 출시 및 Steam Next Fest 데모 제출에 적합하지 않다.

그러나 프로젝트의 코드·빌드 기반 자체는 정상이다. Windows 비개발 빌드, 기본 실행, EditMode/PlayMode 자동 테스트와 스크립트 참조 검사가 모두 통과했다. 현재 상태는 전면 재작성이나 핵심 시스템 교체가 필요한 단계가 아니라, 확인된 출시 차단 항목을 우선순위대로 해결하면 출시 후보로 전환할 수 있는 단계다.

| 평가 항목 | 판정 |
|---|---|
| 현재 Steam 공개 출시 적합성 | 부적합 |
| 내부 개발 빌드 안정성 | 양호 |
| 기본 Windows 빌드 가능 여부 | 가능 |
| 저장 안정성 | 개선 필요 |
| 최소 사양 성능 검증 | 미완료 |
| Steam 제출 준비 | 미완료 |
| 자산 권리·AI 공개 준비 | 미완료 |
| 현지화 출시 준비 | 조건부 미완료 |
| 종합 릴리스 위험도 | **높음 (High)** |

## 2. 감사 범위와 한계

이번 감사에서는 다음을 확인했다.

- 프로젝트 구조, Unity 버전, Player Settings, Build Settings
- `Assets/_Project` 런타임 C# 코드와 주요 Editor 도구
- 씬·프리팹·ScriptableObject 참조
- Player, Enemy, Boss, Save, UI, Localization, Audio 시스템
- Steam 제출과 관련된 로컬 설정 및 프로젝트 문서
- Git 상태, 생성 파일 추적, 시크릿 패턴, Git LFS 정책
- EditMode 및 PlayMode 자동 테스트
- 실제 Windows 64비트 비개발 빌드
- 빌드된 실행 파일의 20초 메인 메뉴 구동과 Player 로그
- Claude Code가 수행한 5개 영역 읽기 전용 감사 결과와의 교차 검증

다음 항목은 이번 감사만으로 완전히 검증할 수 없었다.

- Steamworks 파트너 사이트의 실제 App ID, depot, store page, 세금·결제 상태
- Steam 클라이언트를 통한 설치·업데이트·제거
- 최소 사양 PC에서의 전체 던전 성능
- 빌드 실행 파일로 두 클래스의 전체 게임 루프 완주
- 한국어 번역의 사람 검수 품질
- AI 생성 자산 기반 모델의 실제 상업 이용 라이선스 문서

따라서 본 보고서의 “출시 가능”은 로컬 프로젝트만을 기준으로 판단하며, Steamworks 외부 상태는 별도 확인이 필요하다.

2026-07-19 후속 교차 검증에서는 Claude Code가 보고한 5개 감사 영역을 현재 파일과 다시 대조했다. 확인된 신규 항목은 본문에 통합했으며, 현재 코드와 일치하지 않거나 이미 보완 중인 주장은 15절에 조정 근거를 기록했다.

## 3. 확인된 정상 항목

### 3.1 빌드와 실행

- `StandaloneWindows64` 비개발 빌드 성공
- 빌드 결과 오류 0건, 경고 0건
- 빌드 시간: 약 199.5초
- 빌드 크기: 약 1,296.54MB
- 다음 3개 빌드 씬이 모두 열리고 직렬화됨
  - `Assets/_Project/Scenes/00_MainMenu.unity`
  - `Assets/_Project/Scenes/01_Town.unity`
  - `Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity`
- 빌드를 20초 동안 직접 실행했을 때 크래시나 치명적 런타임 예외 없이 메인 메뉴가 유지됨

처음 `strict_mode`를 포함해 실행한 감사 빌드는 빌드 도중 `MCP-FOR-UNITY` 연결이 11회 끊긴 오류를 StrictMode가 Player 오류로 집계해 실패했다. 동일 빌드를 `strict_mode` 없이 다시 실행했을 때 오류 0건으로 성공했으므로, 이는 게임 코드 빌드 실패가 아니라 감사 연결 도구와 StrictMode의 상호작용으로 판정했다.

### 3.2 자동 테스트

| 테스트 종류 | 통과 | 실패 | 결과 |
|---|---:|---:|---|
| EditMode | 155 | 0 | 통과 |
| PlayMode | 2 | 0 | 통과 |

PlayMode 테스트 수가 2개뿐이므로 전체 게임 루프를 보증하기에는 부족하다. 자동 테스트 통과는 코드 기반이 깨지지 않았다는 긍정적 증거지만, 수동 회귀 테스트를 대체하지 않는다.

### 3.3 참조와 프로젝트 구조

- 프로젝트 씬·프리팹 16개 정적 검사에서 누락 스크립트 0건
- 중복 `.meta` GUID 0건
- Main Menu Unity 검증에서 broken prefab 0건
- Claude Code의 별도 5번 감사에서도 빌드 씬 3개·프리팹 13개에 대해 missing script 0건, 깨진 GUID 참조 0건이 확인됨
- Player의 `classData`, 두 클래스의 `primarySkill`과 `skillTree` 참조가 연결됨
- Projectile 및 DamageText pool 프리팹 참조가 연결됨
- Boss telegraph, add, loot 참조가 연결됨
- 승인된 데모 클래스 2종만 구현됨
  - Ashbound Berserker
  - Ember Arcanist
- Dawnwarden, Thornbinder, Ashen Shade 등 Early Access 클래스가 데모 구현 범위에 추가되지 않음

### 3.4 현지화 기반

- Localization collection 9개 존재
- `en`, `ko`, `ja`, `zh-Hans`, `zh-Hant` locale 테이블 구조 존재
- 영어 119개, 한국어 119개 값이 채워져 있음
- 일본어·중국어 테이블은 비어 있고 설정 UI에서 해당 버튼이 비활성화되어 있음
- 주요 UI 문자열은 `UiTextSource`와 localization key를 사용함
- 숫자 피해량 등 동적 숫자 표시는 현지화 예외로 적절함

### 3.5 Git 기본 안전성

- `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `.vs/`, `.idea/` 추적 없음
- 감사 시점 스테이징된 파일 0개
- 일반적인 Steam credential, API key, PAT, private key 패턴 발견 0건
- `.gitignore`가 Unity 생성·로컬 파일을 대부분 적절히 제외함
- 최근 커밋 메시지는 대체로 변경 목적을 설명함

## 4. 치명적 이슈(Critical issues)

### C-1. 미추적 대형 `HollowThrall` 아트의 Git LFS·권리 결정 없음

상태: **치명적 / 스테이징 금지**

`Assets/_Project/Art/Enemies/HollowThrall/` 아래에 다음 미추적 파일이 존재한다.

- 총 37개 파일
- 총 크기 약 38,307,840 bytes
- PNG 17개
- 각 PNG 해상도 `4096x2048`
- PNG 1개당 약 1.7~2.5MB
- 현재 `.gitattributes`는 오디오만 Git LFS 대상으로 지정하며 `*.png` 정책은 없음
- `Docs/16_ASSET_LICENSES.md`와 `Docs/17_AI_GENERATED_ASSETS.md`에 이 전달본의 출처·도구·상업 이용권 기록이 없음

AGENTS.md 규칙상 “Large untracked binary assets without Git LFS decision”은 Critical이다. 다음이 완료되기 전에는 해당 폴더를 스테이징하면 안 된다.

1. 생성·구매·외주 출처 확인
2. 기반 모델 또는 원본 아트의 상업 이용 허용 확인
3. AI 생성 또는 AI 보조 여부 기록
4. Steam AI Content Survey 공개 범위 결정
5. PNG Git LFS 적용 여부 결정
6. 사용하지 않는 중복 `Idle/HollowThrall_Idle_S.png` 처리 결정

### C-2. AI 생성 자산의 개별 권리 매핑과 Steam 고지 미완료

상태: **치명적 / 제출 전 해결 필수**

최초 감사 시점의 `Docs/17_AI_GENERATED_ASSETS.md`에서 확인된 상태는 다음과 같다.

- `TO FILL IN` 9건
- 라이선스 확인 대기 또는 commercial-use 확인 관련 표현 27건
- `Pending`, `No`, `INTERIM` 승인 상태 8건
- Berserker, 환경, UI, 적 자산 다수에 Steam AI 공개 필요성이 기록됨

Steam의 Content Survey에서는 출시 빌드에 포함되는 사전 생성 AI 콘텐츠를 공개해야 한다. 설문 공개 여부와 별개로, 사용한 기반 모델·LoRA·원본 모델·애니메이션 소스의 상업 이용권 증빙도 프로젝트 내부에 보존해야 한다.

후속 상태: 별도 사용자 작업으로 `Docs/Compliance/AI/Tripo/` 증빙과 Tripo Studio Pro 유료 플랜 상업 이용 근거가 추가되고 있다. 이는 Tripo 유료 플랜에서 생성된 것으로 확인되는 작업의 일반적인 도구 라이선스 위험을 낮춘다. 그러나 다음은 여전히 열려 있다.

- 각 출시 자산과 Tripo Job ID·생성 시각·Blender source·Unity 최종 파일의 1:1 매핑
- 2026-07-06 credit event 이전으로 보이는 두 작업이 출시 자산에 사용됐는지 확인
- GPT 이미지 입력, 기타 생성 도구, 기반 모델·LoRA의 개별 상업 이용 근거
- 실제 출시 빌드와 일치하는 Steam AI Content Survey 고지문

따라서 위험 상태는 “Tripo 전체 상업 이용권 미확인”에서 “일반 증빙 일부 확보, 개별 자산 매핑과 최종 Steam 고지 미완료”로 조정한다. 모든 AI 에셋이 정리됐다는 의미는 아니다.

공식 문서: <https://partner.steamgames.com/doc/gettingstarted/contentsurvey?language=english>

### C-3. 최소 사양을 위협할 수 있는 텍스처 메모리 규모

상태: **출시 차단 / 최소 사양 프로파일링 전 승인 불가**

실제 Build Report 결과:

| 분류 | 빌드 내 비압축 사용량 | 비율 |
|---|---:|---:|
| Textures | 약 1.1GB | 97.1% |
| Sounds | 약 15.4MB | 1.3% |
| Other Assets | 약 17.0MB | 1.4% |
| 전체 사용자 자산 | 약 1.2GB | 100% |
| 최종 빌드 | 약 1.3GB | - |

주요 자산:

- `Q8/Berserker_Q8_*.png`: 방향별 약 48.1MB, 8방향 합계 약 384.8MB
- Attack/Death/Buff 시트: 방향별 약 18.1MB
- Walk/Idle 시트: 방향별 약 8.1MB
- RSkill 개별 프레임 세트도 상당한 텍스처 용량 사용

메인 메뉴만 실행한 상태에서 측정된 프로세스 메모리:

- Working Set: 약 453.2MB
- Private Memory: 약 835.8MB

이 값은 던전과 Player 애니메이션 전체가 활성화되기 전의 수치다. 실제 전투에서는 GPU texture memory와 시스템 메모리가 더 증가할 수 있다. 통합 그래픽, 2GB VRAM, 낮은 시스템 RAM 환경에서 로딩 지연·메모리 부족·드라이버 리셋이 발생할 가능성이 있다.

## 5. Steam 출시 차단 또는 높은 위험 항목

### H-1. 세이브 원본 직접 덮어쓰기

파일: `Assets/_Project/Scripts/Save/SaveSystem.cs:223-240`

현재 구현은 다음과 같다.

```csharp
File.WriteAllText(SaveFilePath, JsonUtility.ToJson(Capture(), prettyPrint: true));
```

문제:

- 저장 중 프로세스 종료 또는 전원 장애 시 파일이 0 byte 또는 불완전 JSON이 될 수 있음
- 임시 파일 없음
- 이전 저장 백업 없음
- 원자 교체(atomic replace) 없음
- checksum 또는 최소 데이터 검증 없음
- 읽기 실패 시 경고 후 이어하기가 실패하며 자동 복구 경로가 없음

최소 수정 방향:

1. `ashenveil_save.json.tmp`에 먼저 기록
2. `FileStream.Flush(true)`로 디스크 반영
3. 기존 저장을 `.bak`으로 유지
4. temp를 원본으로 원자 교체
5. 원본 읽기 실패 시 `.bak` 복구 시도
6. 지원하지 않는 save version은 삭제하지 말고 보존

### H-2. 던전 진입 시 적 254마리 동기 생성

파일:

- `Assets/_Project/Scripts/Enemy/EnemySpawner.cs:77-101`
- `Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity`

확인된 씬 구성:

- `EnemySpawner` 19개
- 각 `initialCount` 10~14
- 합계 254마리
- 각 spawner가 `Start()`에서 즉시 `SpawnRemaining()` 실행
- `Spawn()`에서 `Instantiate` 실행

모든 살아 있는 적은 `EnemyController.Update()`와 `FixedUpdate()`를 실행한다. Line-of-sight는 프레임 분산이 적용되어 있고 non-alloc 버퍼도 사용하지만, 254개의 Rigidbody2D·Collider2D·AI loop와 초기 Instantiate burst는 여전히 큰 위험이다.

최소 수정 방향:

- 방 또는 카메라 진입 시 spawner 활성화
- 프레임당 생성 수 제한
- 먼 방의 AI Update 비활성화
- 필요하면 사망·재생성 경로에 enemy pooling 적용
- 최소 사양에서 scene load spike, CPU frame time, physics time 측정

### H-3. 핵심 전투 SFX 6개 미연결

파일: `Assets/_Project/Prefabs/Systems/AudioManager.prefab:47-52`

비어 있는 참조:

- `playerAttackClip`
- `skillCastClip`
- `itemPickupClip`
- `levelUpClip`
- `playerDeathClip`
- `enemyDeathClip`

BGM과 발소리는 연결되어 있으므로 완전 무음 게임은 아니지만, 공격·스킬·성장·사망 피드백이 없는 상태는 Steam 데모의 전투 완성도를 크게 떨어뜨린다.

SFX를 추가할 때는 `Docs/16_ASSET_LICENSES.md`에 출처와 라이선스를 먼저 기록해야 한다.

### H-4. Steam 위시리스트 URL 미설정

파일:

- `Assets/_Project/Scenes/01_Town.unity:8271`
- `Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity:10457`

두 씬의 `DemoEndUI.wishlistUrl`이 비어 있다. 코드가 URL이 비어 있을 때 wishlist button을 숨기므로 보스 처치 후 Steam 전환 버튼이 표시되지 않는다.

이는 Steam의 기술 제출 필수 조건은 아니지만 Next Fest 데모의 핵심 목적을 훼손하는 출시 차단 항목이다. Steam store page와 App ID가 준비되면 두 씬 또는 공통 builder에 URL을 입력하고 실제 Steam 클라이언트에서 열림을 검증해야 한다.

### H-5. 한국어 사람 검수 미완료

파일: `Docs/18_KO_TRANSLATION_REVIEW.md`

문서에는 92개 한국어 문자열이 AI 초안이고, 공식 지원 언어로 광고하기 전에 사람 검수가 필요하다고 기록되어 있다. 클래스 표시명 일부만 완료 표시가 있으며 대부분의 행에 완료 증거가 없다. 현재 테이블에는 119개 한국어 값이 있으므로 문서 작성 이후 추가된 문자열까지 검수 범위를 확장해야 한다.

선택지는 두 가지다.

- 출시 전 119개 전체를 사람 검수하고 한국어를 공식 지원 언어로 표시
- 검수가 완료될 때까지 Steam store의 지원 언어에서 한국어를 제외

### H-6. P1 버그의 수동 회귀 테스트 미완료

`Docs/13_BUG_LOG.md`의 BUG-004 이후 여러 P1 수정이 다음 상태로 남아 있다.

- `Pending owner Play Mode pass`
- EditMode 테스트만 존재하고 전체 farming loop는 미검증
- 사망 후 종료·이어하기 검증 대기
- 카메라 외곽 walk test 대기

특히 확인해야 할 항목:

- Emberkeeper에서 E 상호작용 시 E 스킬 동시 발동 여부
- portal에서 E 입력과 스킬·이동 동시 실행 여부
- 보스 첫 처치 보상 중복 여부
- 던전 reset 후 보스·spawner 재무장
- pause 화면에서 상호작용 차단
- 사망 도중 종료 후 continue 상태
- 10x grid 외곽 camera bounds

상태 정정: 소유자는 Berserker E 스킬 `Blood Roar`의 cast animation, buff 적용 시점, input lock과 recovery 실측을 완료했다고 확인했다. 따라서 E 스킬 자체의 타이밍 검증은 완료로 본다. 다만 Town/Portal에서 같은 E 키를 상호작용에 사용할 때 스킬이 동시에 발동하지 않는지 확인하는 BUG-004 회귀 테스트는 별도 항목이며, 완료 증거가 없으면 계속 열어 둔다.

### H-7. `unity-mcp` 런타임 코드가 Player 빌드에 포함됨

상태: **Release Candidate 전 제거 또는 명시적 제외 필요**

`Packages/manifest.json`의 `com.coplaydev.unity-mcp`는 다음처럼 이동 가능한 `#main`을 직접 참조한다.

```json
"com.coplaydev.unity-mcp": "https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main"
```

실제 Windows Build Report와 `Library/Bee/PlayerScriptAssemblies`에서 `MCPForUnity.Runtime.dll`이 Player assembly로 복사된 것이 확인됐다. 이는 즉시 게임플레이 오류를 일으키지는 않았지만 다음 문제가 있다.

- 외부 Editor 보조 도구의 런타임 코드가 배포물에 포함됨
- `#main` 사용으로 같은 manifest에서도 향후 다른 package revision을 받을 수 있음
- 불필요한 코드·의존성·검토 표면 증가
- 감사 중 연결 오류가 StrictMode 빌드를 실패시키는 실제 사례 발생

에셋 연결 작업에서 이 도구를 계속 사용한다면 지금 즉시 제거할 필요는 없다. 대신 콘텐츠 제작이 끝난 Release Candidate 단계에서 package 제거 또는 Editor-only 구성 가능성을 검토하고, 제거 후 clean build와 자동 테스트를 다시 실행해야 한다. 제작 중 유지한다면 최소한 검증된 commit hash로 고정하는 것이 안전하다.

### H-8. 게임패드·Steam Deck 입력 미구현

상태: **지원 여부 결정 필요 / 미지원 표기 시 기술 차단 아님**

현재 gameplay 입력은 `Keyboard.current`와 `Mouse.current`를 직접 읽는다. `Gamepad.current`, gameplay용 `PlayerInput`, 실제 사용되는 Input Action binding은 확인되지 않았다.

영향:

- 현재 상태로는 controller-only 플레이 불가
- Steam Deck에서 기본 게임 조작이 불가능하거나 Steam Input의 키보드·마우스 에뮬레이션에 의존
- key rebinding UI 없음

게임패드 지원은 데모 필수 기능은 아니다. 다만 지원하지 않을 경우 Steam store에서 Full Controller Support 또는 Steam Deck 호환을 주장하면 안 된다. 지원하기로 결정하면 에셋 연결 이후 별도 입력 시스템 작업과 두 클래스 전체 루프 회귀 테스트가 필요하다.

## 6. 예상되는 Unity Editor 설정 문제

### 6.1 HIGH — Main Menu Build Settings GUID 불일치

`ProjectSettings/EditorBuildSettings.asset`에서 `00_MainMenu`의 GUID가 다음처럼 저장되어 있다.

```yaml
- enabled: 1
  path: Assets/_Project/Scenes/00_MainMenu.unity
  guid: 00000000000000000000000000000000
```

Unity의 live Build Settings에서는 정상 GUID로 해석되었고 실제 빌드도 성공했다. 씬 내부 참조가 깨진 문제는 아니지만, 디스크의 build metadata에는 시작 씬 GUID가 영값으로 남아 있으므로 Release Candidate 기준 HIGH 설정 결함으로 분류한다. CI·headless build·씬 이동·meta 변경 시 불일치 위험이 있다.

Unity Editor에서 Build Profiles 또는 Build Settings를 열고 세 씬을 다시 지정한 뒤 저장해 YAML GUID를 정상화해야 한다.

### 6.2 Player Settings 식별자와 버전

`ProjectSettings/ProjectSettings.asset` 상태:

- `companyName: MongMaStudio`
- `productName: AshenVeil`
- `bundleVersion: 1.0`
- `applicationIdentifier:` 비어 있음
- `resizableWindow: 0`
- `allowFullscreenSwitch: 1`
- `scriptingBackend:` 명시값 없음

권장:

- 고유 application identifier 설정
- 데모 빌드 버전 규칙 결정, 예: `0.x.y-demo`
- Mono 또는 IL2CPP 중 실제 출시 backend를 명시적으로 고정
- 창 모드·해상도·전체 화면 정책 확정
- Build Settings 변경 후 clean build 재검증

Windows Steam 빌드에서 application identifier가 비어 있다는 사실 자체는 Steam의 공식 거절 사유는 아니지만, 빌드 식별과 향후 플랫폼 확장을 위해 고유값을 지정하는 것이 안전하다.

### 6.3 사용하지 않을 가능성이 높은 패키지의 Player 포함

실제 빌드의 `Managed` 폴더에서 다음 assembly가 확인되었다.

- `MCPForUnity.Runtime.dll`
- `Unity.Multiplayer.Center.Common.dll`
- `Unity.VisualScripting.*`
- `UnityEngine.MultiplayerModule.dll`

현재 게임 코드가 이 기능을 사용하지 않는다면 빌드 크기·컴파일 시간·공격 표면을 줄이기 위해 제거 후보로 검토한다. 특히 `MCPForUnity.Runtime.dll`은 H-7의 Release Candidate 조치 대상이다. 패키지를 제거하기 전에 프로젝트 의존성을 확인해야 하며, 승인 없이 외부 패키지를 추가하거나 대규모로 교체하면 안 된다.

### 6.4 메인 메뉴 MP4 인코딩 경고

실행 로그에서 다음 경고가 발생했다.

```text
Unexpected timestamp values detected. This can occur in H.264 videos not encoded with the baseline profile.
Color primaries 0 is unknown or unsupported by WindowsMediaFoundation.
```

현재 영상은 재생되지만 다음 위험이 있다.

- 프레임 timestamp 보정에 따른 루프 흔들림
- 특정 GPU·Windows 버전에서 색상 변화
- Windows Media Foundation decoder별 차이

원본을 baseline-compatible H.264로 재인코딩하고 color primaries를 명시한 뒤 D3D11과 D3D12에서 다시 검증하는 것이 안전하다.

### 6.5 PC 그래픽 옵션 부재

현재 설정 UI에는 volume, UI scale, language가 있으나 다음 PC 옵션은 확인되지 않았다.

- 해상도 선택
- 창 모드·전체 화면 선택
- VSync 선택
- frame rate limit
- quality preset

Steam 제출의 절대 필수 조건은 아니지만, `resizableWindow: 0`과 결합하면 다양한 모니터 환경에서 사용자가 문제를 회피할 수단이 적다. 최소 데모 범위는 전체 화면/창 모드, 해상도 또는 안전한 desktop-resolution 적용, VSync/frame cap 정책 확정이다.

### 6.6 템플릿 잔재 씬

`Assets/Scenes/SampleScene.unity`와 URP 2D scene template이 남아 있다. 현재 빌드 씬에는 포함되지 않아 실행 위험은 없다. Release Candidate 정리 단계에서 SampleScene의 보존 목적을 결정한다. `Assets/Settings/Renderer2D.asset`, `UniversalRP.asset` 등 실제 URP 설정 자산은 삭제하면 안 된다.

## 7. 런타임 위험(Runtime risks)

### 7.1 확인된 널 참조 상태

확인된 게임 코드 널 참조 오류(NullReferenceException)는 없다. 주요 씬·프리팹 직렬화 참조도 연결되어 있다.

긍정적인 부분:

- `PlayerController`는 필수 component에 대해 `GetComponent` fallback 또는 null guard를 사용함
- `EnemyController`는 `RequireComponent`로 `Health`, `Rigidbody2D` 요구사항을 표현함
- `DemoEndUI.panelRoot`, `ClassSelectUI.player/panelRoot`, SaveSystem player/registry 참조가 씬에 연결됨
- Projectile 및 DamageText pool이 존재함

남은 위험:

- Editor builder 재실행이나 프리팹 재구성 후 serialized field가 누락될 수 있으므로 scene validation을 release checklist에 유지해야 함
- `DemoEndUI`는 `panelRoot`가 누락되면 보이지 않는 상태에서 `Time.timeScale = 0`이 될 수 있으므로 방어 코드를 추가할 가치가 있음

### 7.2 `EnemyAura` 고정 버퍼

`Assets/_Project/Scripts/Enemy/EnemyAura.cs`는 다음 버퍼를 사용한다.

```csharp
private readonly Collider2D[] overlapBuffer = new Collider2D[16];
```

오라 범위에 17개 이상의 collider가 들어오면 추가 대상은 버프를 받지 못할 수 있다. 현재 적 밀도가 높기 때문에 실제 발생 가능성이 있다. 배열을 무조건 크게 만들기보다는 최대 밀도를 측정하고 overflow 감지 로그 또는 안전한 버퍼 크기를 결정하는 것이 좋다.

### 7.3 Boss·VFX 할당

`BossController`는 Ashfall 시전마다 `new Vector2[count]`를 생성하고 `AreaTelegraph`를 Instantiate한다. Boss 한정이고 호출 빈도가 낮아 현재 최우선 문제는 아니지만, boss fight Profiler에서 GC allocation이 보이면 telegraph pool을 적용할 수 있다.

### 7.4 Pause와 `Time.timeScale`

주요 버튼 경로에서는 `Time.timeScale`을 복구한다. 다만 pause UI 또는 demo end UI가 예상하지 않은 외부 경로로 비활성화·파괴될 때 `timeScale` 복구가 보장되는지 수동 테스트가 필요하다.

### 7.5 새 게임에서 `DungeonFieldState` 미초기화

`SaveSystem.BeginNewRun()`은 `DungeonProgress.ResetAll()`만 호출하고 runtime-only 처치 원장인 `DungeonFieldState.Clear()`는 호출하지 않는다. `DungeonFieldState`는 앱 시작 시 `SubsystemRegistration`에서만 자동 초기화된다.

따라서 앱을 재시작하지 않고 이전 런을 종료한 뒤 새 게임을 시작하면, 이전 런에서 처치한 spawner의 적이 비어 있는 상태로 이어질 수 있다. 새 게임 진입 시 `DungeonFieldState.Clear()`와 `DungeonResetRequest.Clear()` 등 새 런 소유 정적 상태를 명시적으로 초기화해야 한다.

### 7.6 저장 버전 마이그레이션 부재

`SaveData.CurrentVersion`은 1이고, 다른 version의 파일은 경고 후 전체가 무시된다. Early demo 패치에서 필드를 추가하며 version을 올리면 기존 플레이어가 Continue를 사용할 수 없게 될 수 있다.

Release Candidate 전 최소 정책을 결정해야 한다.

- additive field 변경은 같은 version에서 기본값으로 호환
- breaking change만 version 증가
- 지원하는 이전 version에 대한 명시적 migration
- migration 실패 시 원본 save 보존과 사용자 안내

### 7.7 빈 `itemId` 아이템의 무경고 저장 제외

`SaveSystem.Capture()`는 `ItemData.ItemId`가 비어 있으면 bag과 equipment 저장 목록에 넣지 않는다. 현재는 경고가 없어 신규 콘텐츠 제작자가 `itemId`를 누락하면 플레이 중에는 보이지만 Continue 후 사라질 수 있다.

Editor `OnValidate`, SaveRegistry 검증 또는 save 직전 오류 로그 중 하나로 빈 ID를 Release Candidate 전에 탐지해야 한다.

### 7.8 E 스킬 임시 진단 로그 잔존

`SkillCaster.cs:385-406`에 `[Battlecry]` cast start와 lock release를 출력하는 `TEMP diagnostic` 로그가 남아 있다. E 스킬 실측은 완료되었으므로 이 로그의 목적도 종료된 것으로 볼 수 있다. 콘텐츠 제작 중에는 유용할 수 있지만 공개 빌드 전에는 제거하거나 development build 조건으로 제한해야 한다.

### 7.9 `PlayerPrefs.Save()` 명시 호출 없음

`GameSettings`는 volume, UI scale, locale을 `PlayerPrefs.Set*`로 갱신하지만 `PlayerPrefs.Save()`를 명시적으로 호출하지 않는다. 정상 종료 시 Unity가 저장할 수 있어 위험도는 낮지만 설정 변경 직후 크래시하면 마지막 변경이 유실될 수 있다. 설정 패널 닫기 또는 적용 버튼에서 한 번 저장하는 정책을 검토한다.

## 8. 성능 위험(Performance risks)

### 8.1 Player 애니메이션 텍스처

가장 큰 성능·용량 문제다. BC7 압축이 이미 적용된 세트가 있지만 원본 canvas와 방향·프레임 수가 매우 커 최종 Player data에서 약 1.1GB를 사용한다.

대규모 재작성 없이 가능한 순서:

1. 각 시트의 alpha bounding box와 투명 여백 측정
2. Q/Attack/Death/Buff부터 `Max Size`를 한 단계 낮춘 비교 빌드 생성
3. 1080p 실제 카메라 배율에서 시각 차이 확인
4. 중복·사용하지 않는 프레임 제거
5. 필요하면 큰 시트를 더 작은 clip 단위로 분리
6. Addressables 도입은 실제 지연 로딩 이점이 확인될 때만 검토

목표는 단순히 빌드 파일 크기를 줄이는 것이 아니라, Player 진입 시 동시에 resident가 되는 GPU texture memory를 줄이는 것이다.

### 8.2 Enemy loop와 물리

`EnemyController`에는 다음 최적화가 이미 있다.

- Line-of-sight 검사 프레임 분산
- non-alloc overlap buffer 사용
- idle/combat/returning 상태 분리
- projectile/damage text pooling

하지만 254개 초기 적은 이 최적화를 넘어설 수 있다. 최소 사양에서 다음 profiler 지표를 기록해야 한다.

- Scene load 최대 frame time
- `EnemySpawner.Start`와 `Object.Instantiate` 시간
- `Physics2D.Simulate`
- Scripts `Update` 및 `FixedUpdate`
- GC.Alloc/frame
- 전투 중 평균 FPS, 1% low, 0.1% low
- boss add와 VFX가 겹칠 때 peak memory

### 8.3 Enemy·Loot lifecycle churn

적 사망 시 enemy를 `Destroy`하고 loot을 `Instantiate`한다. 254마리 전체를 반복 사냥·reset하면 lifecycle churn이 커진다. 첫 단계에서는 spawn 분산과 room activation을 우선하고, Profiler에서 병목이 확인될 때 enemy/loot pooling을 적용하는 것이 최소 변경 원칙에 맞다.

### 8.4 전투 중 동기 저장 히치 가능성

Health, inventory, equipment, skill, progression 변경은 save를 dirty로 만들고, `SaveSystem.Update()`는 기본 1초 cooldown 이후 메인 스레드에서 JSON 생성과 `File.WriteAllText`를 실행한다. 피해가 반복되거나 loot·장비 변경이 이어지는 구간에서는 HDD, 실시간 백신, 느린 저장 장치에서 주기적인 frame hitch가 발생할 수 있다.

원자 저장을 구현할 때 다음을 함께 측정한다.

- `JsonUtility.ToJson(Capture())` 시간
- temp file write/flush/replace 시간
- save 발생 프레임의 CPU spike
- dirty event를 scene transition·checkpoint 단위로 합칠 필요가 있는지

## 9. Git 안전 위험(Git safety risks)

### 9.1 정상 항목

- Unity 생성 폴더 추적 없음
- Steam credential 또는 주요 secret 패턴 없음
- 스테이징된 변경 없음
- `.gitignore` 정상
- 오디오 Git LFS 정책 존재

### 9.2 대형 미추적 바이너리

`HollowThrall` 폴더는 C-1에 따라 Critical이다. 권리와 LFS 정책이 결정되기 전에는 `git add Assets/_Project/Art/Enemies/HollowThrall`을 실행하면 안 된다.

### 9.3 기존 일반 Git 오디오 blob

`Assets/_Project/Audio/BGM/Ancient_Wilderness_Loop_A.wav`는 약 51.7MB 일반 Git blob이다. `.gitattributes`에는 이후 오디오를 LFS로 보내는 forward-only 결정이 명시되어 있다.

기존 히스토리를 LFS로 재작성하려면 force push가 필요하므로 현재 프로젝트 규칙에 따라 권장하지 않는다. 대신 이후 대형 오디오는 반드시 LFS pointer인지 커밋 전에 확인한다.

### 9.4 대규모 Unity YAML 커밋

최근 커밋 중 다음과 같은 대규모 변경이 있었다.

- 약 52,307 insertions / 47,092 deletions
- scene rename 과정에서 약 177,000줄 규모 변경
- pause/menu 구축에서 수천 줄 변경

Unity YAML 특성상 정당한 변경일 수 있으나, 실제 기능 변경과 대규모 재직렬화를 같은 커밋에 섞으면 검토가 어려워진다.

권장:

- 씬 재직렬화와 코드 변경 커밋 분리
- 커밋 전에 `git diff --stat` 확인
- 예상보다 큰 `.unity`, `.prefab`, `.controller` diff는 Editor 재저장 원인 확인
- import asset과 gameplay code를 가능한 한 별도 커밋으로 유지

### 9.5 Git 객체 DB 정리 필요

`git count-objects -vH` 확인 결과:

- loose objects: 4,228개
- loose object size: 약 491.53MiB
- pack files: 0개
- garbage: 5개
- garbage size: 약 10.74MiB

현재 push를 직접 막는 상태는 아니지만 로컬 Git 작업 속도와 디스크 효율이 좋지 않다. PNG LFS 전환 커밋을 안전하게 push하고 원격 상태를 확인한 뒤, 별도 승인된 유지보수 단계에서 `git gc`를 실행하는 것이 적절하다. LFS 전환과 `git gc`를 같은 원인 분석 단계로 섞지 않는다.

## 10. Steam 준비 상태

### 10.1 Steamworks API와 SDK

프로젝트에는 실제 Steam API 코드, App ID 파일, depot VDF, ContentBuilder script가 없다. `Assets/_Project/Scripts/Steam/`에는 `.gitkeep`만 있다.

중요한 구분:

- Steamworks API 통합은 출시 필수가 아님
- Steamworks SDK/ContentBuilder는 build upload에 필요
- Overlay, achievements, stats 등은 선택 기능
- 데모는 기본 게임과 별도 App ID, depot, build, release checklist를 가짐

따라서 “Steam API 코드가 없다”는 사실만으로 빌드 거절 사유는 아니다. 그러나 실제 App ID, demo association, depot, store page, upload pipeline을 준비하지 않으면 제출할 수 없다.

공식 문서:

- Steamworks API: <https://partner.steamgames.com/doc/sdk/api?language=english>
- Steamworks SDK: <https://partner.steamgames.com/doc/sdk?l=english&language=english>
- Steam Demos: <https://partner.steamgames.com/doc/store/application/demos?l=english>

### 10.2 Steam Cloud

코드에 Steam Cloud 연동은 없다. Steam Auto-Cloud를 사용하면 별도 API 코드 없이 Unity의 `Application.persistentDataPath`를 동기화할 수 있다.

현재 저장 위치에 맞춘 검토 대상:

- Root: `WinAppDataLocalLow`
- 경로: `MongMaStudio/AshenVeil`
- 파일 패턴: `ashenveil_save.json`
- backup을 추가하면 `.bak` 포함 여부 결정
- demo에서 full game으로 이어가려면 Shared Cloud App ID 검토

설정 PlayerPrefs까지 무조건 Cloud에 포함하지 말고 게임 진행 저장만 동기화하는 것이 안전하다.

공식 문서: <https://partner.steamgames.com/doc/features/cloud?l=english>

### 10.3 October 2026 Next Fest 일정

공식 일정:

| 일정 | 날짜 |
|---|---|
| Next Fest 등록 마감 | 2026-08-31 |
| Press Preview 대상 demo/store review 권장 마감 | 2026-09-21 |
| 모든 필수 항목 review 제출 마감 | 2026-10-05 |
| 행사 | 2026-10-19 10:00 PDT ~ 2026-10-26 |

추가 고려사항:

- base game은 행사 종료 전 출시하면 안 됨
- 게임은 한 번의 Next Fest에만 참가할 수 있음
- store page와 demo가 행사 시점에 공개·플레이 가능해야 함
- store/build review는 보통 3~5영업일이며 최소 7영업일 여유 권장
- 새 제품의 Coming Soon page는 출시 전 최소 2주 공개 필요

공식 문서:

- October 2026 Next Fest: <https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/2026october?language=english>
- Review Process: <https://partner.steamgames.com/doc/store/Review_Process>
- Coming Soon: <https://partner.steamgames.com/doc/store/coming_soon?l=english>

### 10.4 콘텐츠와 스토어 자산의 실제 크리티컬 패스

코드 기반보다 일정 위험이 큰 항목은 다음 콘텐츠·마케팅 트랙이다.

- Ember Arcanist 기능은 존재하지만 전용 최종 캐릭터 아트가 확인되지 않음
- Veilwarden과 다수 적은 동작 로직은 있으나 계획 문서상 아트가 placeholder 또는 교체 대기
- 핵심 전투 SFX 6개 미연결
- Steam store screenshot 5장, trailer, capsule 최종본 완료 증거 없음
- 한국어 119개 전체 사람 검수 미완료

따라서 권장 크리티컬 패스는 `AI/자산 권리 확인 → 대형 PNG LFS → 최종 에셋·SFX 연결 → 보여줄 수 있는 수직 슬라이스 캡처 → store media → 한국어 검수 → Release Candidate 안정화`다.

## 11. 최소 패치 제안(Minimal patch suggestions)

아래 순서는 출시 위험을 가장 빠르게 낮추는 권장 순서다.

### P0 — 스테이징·제출 전 필수

- [ ] `HollowThrall` 전달본의 출처·AI 도구·상업 이용권 확인
- [ ] 현재 대형 애니메이션 PNG와 `HollowThrall`을 Git LFS로 전환하고 pointer·LFS upload 검증
- [ ] `Docs/17_AI_GENERATED_ASSETS.md`의 `TO FILL IN`과 license pending 항목 정리
- [ ] Steam AI Content Survey용 공개 문구 작성
- [ ] `DemoEndUI.wishlistUrl`에 실제 Steam store URL 설정
- [ ] 핵심 전투 SFX 6개 확보, 라이선스 등록, prefab 연결
- [ ] 한국어 전체 사람 검수 또는 Steam 한국어 지원 표기 보류

### P1 — Release Candidate 전 필수

- [ ] 세이브 temp/backup/atomic replace 및 복구 구현
- [ ] Player texture memory 축소 비교 빌드 제작
- [ ] 적 spawn을 room activation 또는 프레임 분산으로 변경
- [ ] 최소 사양 성능 프로파일링
- [ ] BUG-004~BUG-010 owner Play Mode 결과 기록
- [ ] 새 게임에서 `DungeonFieldState` 등 runtime static 초기화
- [ ] E 스킬 `TEMP diagnostic` 로그 제거 또는 development 조건화
- [ ] `unity-mcp` 제거/Editor-only화 후 clean Player build, 또는 제작 중에는 검증 commit hash로 고정
- [ ] controller 미지원 표기 또는 실제 게임패드 지원 범위 확정
- [ ] 최소 PC 그래픽 옵션 범위 확정
- [ ] Main Menu MP4 재인코딩 및 D3D11/D3D12 검증
- [ ] Build Settings 재저장으로 Main Menu GUID 정상화
- [ ] application identifier, version, scripting backend 결정

### P2 — Steam 업로드 전 필수

- [ ] Steam demo App ID와 base game 연결 확인
- [ ] depot와 launch option 구성
- [ ] SteamPipe upload script 또는 안전한 수동 upload 절차 작성
- [ ] Steam client install/update/uninstall smoke test
- [ ] Steam Auto-Cloud 또는 명시적 비지원 결정
- [ ] store page 지원 언어, 시스템 요구사항, controller 지원 표기 검증
- [ ] Content Survey 최종 제출

## 12. Play Mode 테스트 체크리스트

### 12.1 기본 실행과 UI

- [ ] 720p 창 모드에서 Main Menu UI가 잘리지 않음
- [ ] 1080p 전체 화면에서 버튼과 영상 정상
- [ ] 1440p 및 ultrawide에서 UI anchor 정상
- [ ] Alt+Enter 전환 후 입력과 UI scale 정상
- [ ] Settings volume, UI scale, language 설정 정상
- [ ] Main Menu video loop, 색상, audio sync 정상
- [ ] D3D11과 D3D12에서 영상 경고·검은 화면 없음

### 12.2 클래스와 전투

- [ ] Berserker 새 게임부터 boss 처치까지 완주
- [ ] Arcanist 새 게임부터 boss 처치까지 완주
- [ ] 기본 공격, Q/R, cooldown, animation lock 정상
- [x] Berserker E `Blood Roar` cast animation, buff timing, input lock/recovery 실측 완료(소유자 확인)
- [ ] 사망 중 skill/attack/movement 차단
- [ ] 장비 AttackSpeed가 animation, hit timing, cooldown에 함께 적용
- [ ] damage text와 projectile pool 누적·누락 없음
- [ ] boss phase 2, Ashfall, Cleave, adds 정상
- [ ] boss 사망 후 XP·loot·clear reward가 정확히 한 번만 발생

### 12.3 Town, portal, reset

- [ ] Town에서 E 상호작용 시 E 스킬이 발동하지 않음
- [ ] Portal E 입력 시 스킬과 scene travel이 동시에 실행되지 않음
- [ ] Town → Dungeon 이동 시 class/level/XP/skills/inventory/equipment/HP/flask 유지
- [ ] Dungeon → Town 복귀 시 동일 상태 유지
- [ ] Healer rest가 HP와 flask를 의도대로 복구
- [ ] Dungeon reset 후 spawner와 boss가 정확히 한 번 재무장
- [ ] boss clear와 gate unlock은 reset 후에도 보존
- [ ] re-fight에서 XP·loot farming 정책이 의도와 일치

### 12.4 저장과 복구

- [ ] 새 게임이 기존 save를 의도대로 덮어씀
- [ ] Continue가 클래스·스킬·장비·진행도를 복구
- [ ] 죽은 상태에서 종료 후 Continue가 설계대로 full HP 복구
- [ ] 저장 직전 강제 종료 후 원본 또는 backup 복구
- [ ] 잘린 JSON 저장 파일에서 게임이 크래시하지 않음
- [ ] 알 수 없는 item/class ID를 경고 후 안전하게 무시
- [ ] 이전 save version 처리 정책 검증
- [ ] Steam Cloud 충돌 시 최신 save 선택 정책 확인

### 12.5 성능과 장시간 실행

- [ ] 던전 첫 진입 최대 frame time 기록
- [ ] 적 254마리 초기 상태의 FPS, 1% low 기록
- [ ] boss + adds + VFX 동시 상태 peak CPU/GPU/memory 기록
- [ ] 30분 이상 전투 후 메모리 지속 증가 없음
- [ ] 반복 reset 후 enemy/loot/VFX 중복 누적 없음
- [ ] GC.Alloc/frame 기준 충족
- [ ] Console에 게임 코드 Error/Exception 없음
- [ ] 통합 그래픽 또는 프로젝트 최소 사양 GPU에서 완주 가능

### 12.6 Steam 클라이언트

- [ ] Steam client를 통해 설치한 depot build가 실행됨
- [ ] launch option과 executable path 정상
- [ ] 게임 종료 후 프로세스가 남지 않음
- [ ] update 후 save 유지
- [ ] uninstall/reinstall 후 Cloud save 복구 또는 비지원 정책과 일치
- [ ] wishlist button이 올바른 store page를 엶
- [ ] Overlay를 지원한다고 표기했다면 실제 동작
- [ ] Controller/Steam Deck을 지원한다고 표기했다면 전체 조작 가능

## 13. 출시 승인 기준

다음 조건을 모두 충족하기 전에는 Release Candidate를 Steam review에 제출하지 않는 것이 안전하다.

- Critical 자산·LFS·AI 라이선스 항목 0건
- Windows clean build 오류 0건
- 실행 시작과 전체 demo loop에서 게임 코드 예외 0건
- 최소 사양에서 허용 가능한 frame time과 memory 확인
- save 강제 종료 복구 테스트 통과
- SFX와 wishlist CTA 연결 완료
- 한국어 공식 지원 여부 확정
- P1 bug 수동 회귀 테스트 완료
- Steam demo App ID, depot, store page, review checklist 확인
- Content Survey 제출 내용과 실제 빌드 자산 일치

## 14. 최종 릴리스 위험 평가

**릴리스 위험도: 높음 (High)**

판정 근거:

- 실제 Windows 빌드와 기본 실행은 성공함
- 컴파일 오류, 누락 스크립트, 중복 GUID, 확인된 NullReferenceException은 없음
- 승인 범위 밖 클래스 구현도 없음
- 반면 자산 권리·AI 공개·대형 미추적 바이너리 문제가 아직 Critical 상태임
- 1.1GB 텍스처와 254마리 초기 생성은 최소 사양 release blocker가 될 수 있음
- 세이브가 원자적이지 않아 사용자 진행 데이터 손상 가능성이 있음
- 핵심 SFX와 Steam wishlist CTA가 미완료임
- 한국어 사람 검수와 P1 수동 회귀 테스트가 끝나지 않음
- Steamworks 외부 제출 상태가 로컬 저장소에서 확인되지 않음
- `unity-mcp` runtime assembly와 이동 가능한 `#main` dependency가 Player 제작 경로에 남아 있음
- 앱 재시작 없는 새 게임에서 던전 처치 원장이 초기화되지 않을 수 있음
- 게임패드·Steam Deck 지원 여부와 store 표기가 결정되지 않음

현재 프로젝트는 “출시 불가능한 코드베이스”가 아니라 “출시 차단 항목이 남아 있는 안정적인 개발 빌드”다. 위 P0/P1 항목을 해결하고 최소 사양 전체 루프를 통과하면 Steam Next Fest 제출 후보로 전환할 수 있다.

## 15. Claude Code 5개 영역 감사 교차 검증

| Claude Code 보고 항목 | 교차 검증 결과 | 본 보고서 처리 |
|---|---|---|
| 씬 3개·프리팹 13개 missing script/깨진 참조 0건 | 확인됨 | 3.3 강점에 추가 |
| 시작 씬 GUID 영값 | 확인됨. 실제 빌드는 성공했지만 disk metadata 결함 | 6.1을 HIGH로 명시 |
| 세이브 비원자 쓰기 | 확인됨 | C/H 항목 유지 |
| `unity-mcp` runtime Player 포함 | Build Report와 DLL로 확인됨 | H-7 추가 |
| 새 게임 정적 던전 상태 미초기화 | 코드로 확인됨 | 7.5 추가 |
| save version migration 없음 | 코드로 확인됨 | 7.6 추가 |
| 빈 `itemId` 무경고 제외 | 코드로 확인됨 | 7.7 추가 |
| E 스킬 TEMP 로그 | 코드로 확인됨. E 실측은 완료 | 7.8 및 체크리스트 정정 |
| 전투 중 1초 cooldown 동기 저장 | 코드로 확인됨 | 8.4 추가 |
| 게임패드 미지원 | direct Keyboard/Mouse 입력으로 확인됨 | H-8 추가 |
| PC 그래픽 옵션 부재 | 확인됨 | 6.5 추가 |
| Git loose objects/garbage | 현재 수치로 재확인 | 9.5 추가 |
| Arcanist·보스·적 아트와 store media 부족 | 계획 문서와 자산 상태에서 확인 | 10.4 추가 |
| ja/zh를 선택하면 영어가 노출됨 | 현재 `SettingsPanelUI`에서 ja/zh 버튼은 non-interactable | 신규 결함으로 채택하지 않음 |
| AI 상업 이용권 전체 미확인 | Tripo Pro 일반 증빙은 후속 작업으로 일부 보강됨. 개별 asset mapping과 다른 도구 증빙은 미완료 | C-2 상태 조정 |
| 테스트 156개 | 본 감사에서 실제 실행한 결과는 EditMode 155 + PlayMode 2 | 실제 실행값 유지 |
| `Sound/` 후보 SFX 라이선스 누락 | 현재 저장소에서 해당 `Sound/` 경로를 확인하지 못함. 연결된 footstep은 Pixabay 기록 존재 | 신규 결함으로 채택하지 않음 |

교차 검증 결론: 두 감사 모두 게임 코드와 씬 데이터에 구조적 붕괴가 없다는 점에는 일치한다. 최종 출시 위험은 저장 내구성, 외부 도구의 Player 포함, 콘텐츠·스토어 자산, AI 개별 권리 매핑, 대형 텍스처·적 수 성능, Steam 제출 준비에 집중된다.
