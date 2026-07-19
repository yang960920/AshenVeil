# Tripo Per-Asset Job Evidence

## What To Capture

작업공간 그리드에서 최종 게임에 사용된 각 베이스 모델에 마우스를 올렸을 때
표시되는 자산 기록을 개별 캡처한다. 가능하면 상세 화면도 열어 다음 정보가 한
장 또는 두 장에 나타나게 한다.

- 자산 썸네일 또는 식별 가능한 결과물
- 자산명
- 생성 날짜와 시간
- Job ID 또는 작업 URL의 식별자
- 사용한 기능 또는 모델 버전
- 입력 이미지 썸네일
- 생성·리토폴로지·리깅 완료 상태

회원 요금제 화면을 매 자산마다 반복 캡처할 필요는 없다. `../Evidence/`의 회원
증빙이 공통으로 적용되므로, 자산별 화면은 작업 식별과 날짜 연결에 집중한다.

## Capture Scope

- 출시 빌드에 들어가는 모든 Tripo 베이스 모델: 필수
- 최종 자산 제작에 일부라도 사용한 변형·리토폴로지·리깅 작업: 필수
- 비교만 하고 폐기한 실험: 선택 사항. 보관한다면 `Unused`로 표시
- `2026-07-06 19:52:38` 생성과 `19:54:44` 리토폴로지: 우선 확인 대상

모든 실험을 무조건 캡처하는 것보다, 출시 자산을 빠짐없이 1:1 연결하는 것이
감사상 더 중요하다. 다만 어떤 것이 사용됐는지 기억이 불확실하면 지금 전체를
캡처한 뒤 아래 표에서 `Used`, `Unused`, `Unknown`으로 분류하는 편이 안전하다.

## File Naming

```text
YYYY-MM-DD_HHMMSS_Tripo_<ProjectAsset>_<JobId-or-Unknown>.png
```

예시:

```text
2026-07-06_200232_Tripo_Berserker_Base_JobId-Unknown.png
2026-07-14_215505_Tripo_EmberWarden_Base_JobId-Unknown.png
```

## Asset-to-Project Mapping

| 상태 | Tripo 생성 시각 | Tripo Job ID | Tripo 캡처 | GPT 입력 원본 | Blender 원본 | Unity 최종 자산 | 비고 |
|---|---|---|---|---|---|---|---|
| Pending | 미확인 | 미확인 | 미제공 | 미연결 | 미연결 | Berserker directional sprite sets | 우선 매핑 |
| Pending | 미확인 | 미확인 | 미제공 | 미연결 | 미연결 | EmberWarden idle sprite sheets | 우선 매핑 |
| Pending | 미확인 | 미확인 | 미제공 | 미연결 | 미연결 | HollowThrall directional sprite sets (Idle8/Walk8) | 우선 매핑 |

상태 값은 다음 중 하나를 사용한다.

- `Used-Verified`: 출시 자산과 작업이 확인됨
- `Unused-Verified`: 실험 후 폐기됨
- `Pending`: 아직 확인하지 않음
- `Unknown`: 증빙을 찾을 수 없음

## Privacy Check

새 캡처에 실명, 이메일, 카드 정보, 주소, 전화번호 또는 전체 주문번호가 보이면
저장소에 넣기 전에 가린다. 원본은 비공개 법무 증빙 보관소에 별도로 보관한다.

