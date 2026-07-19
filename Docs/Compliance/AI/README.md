# AI Commercial-Use Evidence

AshenVeil에 사용된 AI 서비스의 상업 이용권과 자산 출처를 감사 가능한 형태로
보관하는 폴더다.

## Provider Records

- `Tripo/README.md` - Tripo Studio Pro 회원 상태, 사용 이력, 개별 자산 연결 상태

## Storage Rule

- 공개 가능한 요금제 화면, 사용 이력, 작업 화면은 공급자별 `Evidence/` 또는
  `AssetJobs/`에 보관한다.
- 카드번호, 실명, 주소, 전체 이메일, 세금 정보가 표시된 영수증 원본은 이
  Git 저장소에 넣지 않는다. 해당 원본은 프로젝트 소유자의 비공개 법무 증빙
  보관소에 저장한다.
- 저장소에는 영수증 날짜, 구독 적용 기간, 일부 마스킹한 주문번호, 비공개
  보관 위치와 필요 시 SHA-256 해시만 기록한다.
- 화면만으로 확인할 수 없는 사실은 `Owner Attestation`과 `Pending`을 구분한다.

