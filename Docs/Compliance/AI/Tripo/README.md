# Tripo AI Commercial-Use Evidence

## Audit Status

```text
Provider: Tripo AI / Holymolly Ltd
Product: Tripo Studio
Plan shown in supplied evidence: Pro
Plan expiry shown: 2026-08-06
Evidence captured: 2026-07-19
Owner Attestation: The project owner states that Tripo was paid for before
                   production use and that the models were made on the paid account.
Commercial-use conclusion: Paid-generation commercial use is supported.
Per-asset linkage: Pending individual job captures and Unity asset mapping.
Current evidence confidence: Medium-High
```

## Confirmed From Supplied Screenshots

- 모든 4개 화면 상단에 현재 요금제가 `Pro`로 표시된다.
- 화면에 표시된 Pro 만료일은 `2026-08-06`이다.
- 크레딧 잔액은 `1825`이며, 이 중 `10`은 `2026-08-01` 만료로 표시된다.
- 사용 이력은 총 4페이지이고, 제공된 4개 화면이 페이지 1~4를 모두 포함한다.
- `2026-07-06 19:57:32`에 `크레딧 충전 +3000` 기록이 있다. 이는 Pro 월간
  크레딧 부여와 일치하는 정황 증거지만, 화면 자체에 결제 영수증 또는 구독
  시작 시각이라고 명시된 것은 아니므로 확정 사실로 과장하지 않는다.
- `2026-07-06 19:57:32` 이후 `단일 이미지를 모델로`, `리토폴로지`, `리깅`,
  `기타` 작업이 2026-07-18까지 계속 기록되어 있다.
- 모든 표시 작업의 상태는 `이행됨`이다.

전체 화면 전사와 원본 파일 해시는 `EVIDENCE_INDEX.md`에 있다.

## Timing Boundary Requiring Asset Mapping

다음 두 작업은 `+3000` 기록보다 앞에 표시된다.

```text
2026-07-06 19:52:38 | 단일 이미지를 모델로 | -35 | 이행됨
2026-07-06 19:54:44 | 리토폴로지          |  -5 | 이행됨
```

이 시각 차이만으로 무료 생성이라고 단정할 수는 없다. `+3000` 기록이 실제
구독 활성화 시각인지, 화면 기록이 지연되었는지, 별도 유료 크레딧이 먼저
적용되었는지는 현재 캡처만으로 확정할 수 없다. 프로젝트 소유자는 결제 후
제작했다고 진술했다.

향후 감사에서 이 두 작업이 최종 게임에 사용되지 않은 시험 작업임을 확인하거나,
사용되었다면 영수증의 구독 시작 시각 또는 Tripo 작업 상세 화면으로 유료 적용을
연결해야 한다. 최종 출시 자산이 모두 `2026-07-06 19:57:32` 이후 작업으로
확인되면 이 시간 경계 리스크는 해소된다.

## Commercial-Use Basis

검토일 2026-07-19 기준 공식 자료:

- Terms: https://www.tripo3d.ai/terms
- Pricing: https://www.tripo3d.ai/pricing

Tripo의 Paid Users 조항은 법률·약관 준수를 전제로 유료 사용자가 입력과 출력에
대해 사용, 복제, 수정, 2차적 제작, 배포, 라이선스 및 수익화 권리를 일반적으로
가진다고 설명한다. 현재 가격 페이지도 Pro에 `Private models & commercial use`를
표시한다.

이 허가는 입력 이미지에 존재하는 제3자 권리까지 정리해 주지는 않는다. 각 Tripo
입력으로 사용한 GPT 원본 이미지와 최종 자산의 타사 저작권·상표 유사성 검토는
별도 기록으로 유지한다.

## Evidence Layout

- `Evidence/` - 이번에 제공된 Pro 회원 상태 및 4페이지 사용 이력 원본
- `EVIDENCE_INDEX.md` - 화면별 SHA-256과 전체 전사
- `AssetJobs/` - 최종 게임에 사용된 Tripo 자산별 상세 화면과 1:1 매핑

## Required Completion Condition

Tripo 항목을 향후 기술 감사에서 `Low`로 판정하려면 다음 조건을 모두 만족해야 한다.

1. 결제 영수증 또는 구독 내역에서 Pro 적용 기간이 확인된다.
2. 실제 출시 사용 3D 베이스 모델마다 작업 날짜/시간 또는 Job ID가 확인된다.
3. 각 작업을 Unity 최종 자산 경로와 연결한다.
4. `+3000` 기록 이전 두 작업의 출시 사용 여부를 분류한다.
5. GPT 입력 이미지의 출처와 프롬프트 기록을 연결한다.
6. Steam Content Survey에 사전 생성 AI 콘텐츠로 공개한다.

현재 회원·사용 이력 증빙은 충분히 강하지만 2~4번이 미완료이므로, Tripo 출처
기록의 현재 감사 위험도는 `보통(Medium)`이다.

