# Veilwarden Death8 적용 결과

## 적용 범위

사용자가 승인한 S47 단방향 Death의 최종 접지 보정 파일을 수정하지 않고 8방향으로 렌더링하여 기존 보스에 연결했다. 원본 동작은 `Sword And Shield Death.fbx`이며, 승인된 보스 모델·검·관절·옷 보정은 유지했다.

- 방향: SE / S / SW / W / NW / N / NE / E. 모두 실제 각도별 렌더이며 반전 대체 없음.
- 방향별 118프레임, 30fps, 3.933초. 총 944프레임.
- Unity에서는 한 번 재생한 후 마지막 자세를 0.25초 유지하고 보스를 비활성화한다.
- 확인용 GIF만 정방향 무한 반복이며 마지막 자세를 1초 유지한다. GIF 한 주기는 4,930ms.
- 기존 Idle/Attack/Walk와 같은 투영 배율·카메라 고도·발 기준점, PPU 400을 사용한다. 원래 Idle 512px 영역에 사방 384px를 추가한 1280px 캔버스에서 렌더했다. 캐릭터 자체의 크기 변경 없음.
- 알파 여백만 프레임별로 자르고 원래 발 기준점을 개별 Pivot에 보존했다. 스프라이트 축소·회전 없이 4096px 이하 아틀라스 8장에 패킹했다.
- PNG 합계 110,417,285 bytes. 944개 스프라이트, 8개 AnimationClip.
- 결과 폴더: `C:/Users/YangHyeonJoon/Downloads/Enermy/챕터1보스/Death_8Direction_S48`.
- 전체 GIF: `Veilwarden_Death8_AllDirections_ForwardLoop.gif`. `gifs`에 방향별 GIF, `atlases`에 원본 시트/배치 명세, `tools`에 재현 스크립트가 있다.

## Unity 연결

기존 `Veilwarden_Idle.controller`에 `Dead` Bool과 Death8 방향 블렌드 트리(BlendTree)를 추가했다. 기존 Idle 기본 상태와 Attack/Walk 트리·전환은 보존했다. 보스 프리팹이 동일 Controller를 참조하므로 재배치가 필요 없다.

`BossAnimator`는 사망 시 마지막 방향을 고정하고 공격 예고·공격을 취소한다. 재생 중 이동·추가 공격·중복 사망 요청으로 Death가 재시작되거나 Idle로 돌아가지 않는다.

`BossController`는 기존 처치 이벤트를 즉시 보내므로 처치 기록·보상 이벤트 시점은 유지된다. 사망 중 강체 물리 컴포넌트(Rigidbody2D)의 시뮬레이션과 충돌 컴포넌트(Collider2D)를 중지한다. 모션 종료 후 보스를 비활성화하며, `ResetEncounter`는 진행 중 사망 시퀀스를 취소하고 체력·원위치·기존 충돌 활성 상태·애니메이션을 복원한다. Death 미지원 보스는 기존 즉시 비활성화 동작을 유지한다.

`DemoEndUI`는 기존 최종 보스/첫 처치 조건을 유지하면서 사망 모션이 끝난 뒤 화면을 표시하고 게임을 일시 정지한다. 사망 중 재도전을 시작하면 이전 사망에 의한 엔딩 표시를 취소한다. 체력·이동 속도·공격 피해량·공격 판정·전투 타이밍은 변경하지 않았다.

재생성 메뉴: `AshenVeil/Sprites/Build Veilwarden Death 8-Dir (Approved S47)`.

## 검증 결과

- 944프레임 알파 경계 검사: 빈 프레임·캔버스 가장자리 잘림 없음.
- 패킹한 PNG에서 모든 프레임을 복원해 잘라낸 원본 RGBA와 바이트 단위 일치 확인.
- 개별 GIF/전체 GIF: 118프레임, 정방향, 4,930ms, 반복 설정 확인.
- Edit Mode **20/20 통과**: Idle·Attack·Walk·Death 프레임/크기/피벗/전환, 보스 프리팹 값, 최종 보스 엔딩 조건 회귀 검사.
- Play Mode **15/15 통과**: 8방향 선택·사망 방향 고정·마지막 프레임 유지·공격 취소·사망 종료 후 비활성화·엔딩 지연·재도전 복원, 기존 공격/보행/경계 복귀 회귀 검사.
- Edit Mode 작업 ID: `d0a1768bff264f1484d6bcdacfc159dd`.
- Play Mode 작업 ID: `c3157af8d359476c891869d16d070838`.
- 상세 결과: 출력 폴더의 `unity_validation.json`, `package_validation.json`.
- 기존 Idle·Attack·Walk 이미지/클립/메타데이터와 보스 프리팹 등 97개 파일 SHA-256 비교: 변경 없음.
- 승인된 S47 Blender 파일 SHA-256 유지 확인.

## 치명적 문제

이번 적용 및 자동 검사 범위에서 확인된 치명적 문제는 없다. 모든 던전 상황이나 최종 아트 품질을 보증하는 전면 테스트는 아니다.

## Unity Editor 설정 위험

Death 아틀라스는 Max Texture Size 4096, NPOT Scale None, PPU 400, 밉맵/Read Write 비활성을 유지해야 한다. 프레임별 Pivot이 다르므로 일괄 중앙 피벗이나 균일 격자로 재분할하면 발 기준점이 무너진다. 반드시 배치 명세를 사용하는 전용 메뉴로 재생성한다. 이번 스크립트 컴파일과 테스트는 정상 완료됐다.

## 런타임 위험

기존 Idle은 방패가 있는 이전 외형이고 Attack/Walk/Death는 승인된 양손검 외형이다. 이번에는 Idle을 수정하지 않았으므로 외형 전환 차이는 남는다. Death는 게임 시간에 따라 재생되므로 일반 일시 정지 중에는 함께 정지한다. 마지막 사망 자세에서 기존 처치 지점과 몸체 위치가 다른 것은 원본 쓰러짐 동작의 이동이며 루트 물리 위치를 옮기지는 않았다.

## 성능 위험

새 사망 처리는 한 번의 코루틴과 사망 시 충돌 상태 저장을 사용한다. DemoEndUI의 보스 검색은 최종 보스 처치 이벤트 때만 실행되며 Update 검색을 추가하지 않았다.

Death 아틀라스는 총 113,491,360픽셀로, 자르기 전 캔버스 대비 약 92.7% 줄었다. 1 byte/pixel 압축 텍스처 기준 약 108.2MiB로 추산되며, 실제 배포 빌드의 GPU 상주 메모리는 측정하지 않았다. 기존 고해상도 Idle/Attack/Walk를 포함한 전체 메모리 측정은 별도 확인이 필요하다.

## Git 안전 위험

새 PNG는 기존 `Assets/_Project/Art/**/*.png` Git LFS 정책 적용을 확인했다. `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `.vs/`, `.idea/`의 추적 파일은 없었다. GIF·Blender·렌더 중간 자료는 프로젝트 밖에 저장했다. 커밋·스테이징하지 않았으며 기존 다른 작업의 변경을 보존했다. 이번 수정 소스의 `git diff --check`에서 오류 없음.

## 최소 후속 수정안

우선 실제 던전 카메라에서 Death와 보상·출구·엔딩 흐름을 눈으로 확인한다. 이후 사용자가 선택하면 기존 Idle 외형을 양손검 모델로 통일한다. 이번 요청 외의 재리깅이나 전투 변경은 진행하지 않았다.

## Play Mode 확인 목록

- [x] 8방향에 맞는 Death 선택 및 마지막 방향 고정
- [x] 공격 예고 취소, 사망 중 이동·공격으로 상태 변경 방지
- [x] 118프레임 단회 재생, 마지막 프레임 유지, 중복 요청으로 재시작 방지
- [x] 처치 이벤트 즉시 1회, 사망 중 충돌 중지
- [x] 모션 종료 후 비활성화 및 엔딩 표시/일시 정지
- [x] 사망 종료 후 재도전 시 체력·위치·충돌·애니메이션 복원
- [x] 사망 중 재도전 시 지연 비활성화·공격·엔딩 취소
- [x] 기존 Idle/Walk/Attack 및 보스 경계 복귀 회귀 검사
- [ ] 실제 던전 카메라에서 보상·출구·사망 외형 전환 최종 확인
- [ ] 배포 빌드 텍스처 상주 메모리 측정

출시 위험: 보통 (Medium). 자동 기능 검증은 통과했으며 실전 시각 검수와 전체 메모리 측정이 남아 있다.

## 원본 추적

FBX: `C:/Users/YangHyeonJoon/Downloads/Enermy/챕터1보스/Sword And Shield Death.fbx`.

FBX SHA-256: `05a396e163d6a45354decdc3f8dbd52120dda5058925882348948b45fff9d483`.

승인 파일: `C:/Users/YangHyeonJoon/Downloads/Enermy/챕터1보스/Death_SingleDirection_S47/Grounded/Boss_Death_S47_Grounded.blend`.

S47 SHA-256: `b7674199d80f5a990d459675c47405be75d3866bb0ee95e83ce08942b12a0de3`.
