# ASHENVEIL 패시브·룬 시각안 산출물

- 상태: 오너 검토용 시각 초안
- 생성일: 2026-08-30
- 생성 도구: OpenAI built-in ImageGen
- 후처리: Codex 로컬 알파 정리 및 고품질 64×64 리사이즈. 문양 재설계 없음.
- 공통 금지 준수: 텍스트·숫자·워터마크 없음, 상용 게임 아이콘·프레임·문양 복제 없음

## 최종 파일

- 룬 아이콘: `UI_Rune_Berserker_*_64.png` 18장
- 노드 상태 시트: `UI_PassiveNode_StateSheet_3x5.png`
- 연결선 상태 시트: `UI_PassiveConnection_StateSheet_3x1.png`
- 중앙 셰이딩 버서커 배경: `UI_PassiveTree_Berserker_Background_Shaded_1920x1080.png`

## 룬 키와 파일 매핑

| 기본 키 | 파일 | 방향 언어 | 핵심 문양 |
|---|---|---|---|
| `rune.berserker.ruinleap.wide_impact` | `UI_Rune_Berserker_RuinLeap_WideImpact_64.png` | 변형 / 삼각형 | 넓게 퍼지는 3방향 착지 균열 |
| `rune.berserker.ruinleap.focused_wrath` | `UI_Rune_Berserker_RuinLeap_FocusedWrath_64.png` | 변형 / 삼각형 | 한 점으로 응축되는 충격 균열 |
| `rune.berserker.ruinleap.swift_leap` | `UI_Rune_Berserker_RuinLeap_SwiftLeap_64.png` | 운용 / 마름모 | 압축된 도약과 빠른 상승 |
| `rune.berserker.ruinleap.relentless_leap` | `UI_Rune_Berserker_RuinLeap_RelentlessLeap_64.png` | 운용 / 마름모 | 되돌아오는 도약 궤적 |
| `rune.berserker.ruinleap.crushing_verdict` | `UI_Rune_Berserker_RuinLeap_CrushingVerdict_64.png` | 증폭 / 이중 원 | 중앙을 짓누르는 거대 충격 |
| `rune.berserker.ruinleap.echoing_ruin` | `UI_Rune_Berserker_RuinLeap_EchoingRuin_64.png` | 증폭 / 이중 원 | 겹쳐진 두 번의 충격 잔상 |
| `rune.berserker.bloodroar.swift_howl` | `UI_Rune_Berserker_BloodRoar_SwiftHowl_64.png` | 변형 / 삼각형 | 전방으로 퍼지는 질풍 |
| `rune.berserker.bloodroar.frenzied_howl` | `UI_Rune_Berserker_BloodRoar_FrenziedHowl_64.png` | 변형 / 삼각형 | 가속되는 포효 파동 |
| `rune.berserker.bloodroar.enduring_roar` | `UI_Rune_Berserker_BloodRoar_EnduringRoar_64.png` | 운용 / 마름모 | 오래 남는 3중 공명 |
| `rune.berserker.bloodroar.rapid_roar` | `UI_Rune_Berserker_BloodRoar_RapidRoar_64.png` | 운용 / 마름모 | 압축된 두 번의 함성 파동 |
| `rune.berserker.bloodroar.overwhelming_roar` | `UI_Rune_Berserker_BloodRoar_OverwhelmingRoar_64.png` | 증폭 / 이중 원 | 외곽을 밀어내는 거대 포효 |
| `rune.berserker.bloodroar.warding_roar` | `UI_Rune_Berserker_BloodRoar_WardingRoar_64.png` | 증폭 / 이중 원 | 함성을 감싸는 세 개의 철벽 |
| `rune.berserker.executionspin.wide_arc` | `UI_Rune_Berserker_ExecutionSpin_WideArc_64.png` | 변형 / 삼각형 | 넓게 휘도는 참격 호 |
| `rune.berserker.executionspin.tight_arc` | `UI_Rune_Berserker_ExecutionSpin_TightArc_64.png` | 변형 / 삼각형 | 중앙으로 조여드는 참격 호 |
| `rune.berserker.executionspin.rapid_cycle` | `UI_Rune_Berserker_ExecutionSpin_RapidCycle_64.png` | 운용 / 마름모 | 촘촘한 고속 회전 칼날 |
| `rune.berserker.executionspin.enduring_cycle` | `UI_Rune_Berserker_ExecutionSpin_EnduringCycle_64.png` | 운용 / 마름모 | 무게추가 달린 지속 회전 |
| `rune.berserker.executionspin.executioners_edge` | `UI_Rune_Berserker_ExecutionSpin_ExecutionersEdge_64.png` | 증폭 / 이중 원 | 내부 원을 가르는 처형 도끼날 |
| `rune.berserker.executionspin.elite_hunter` | `UI_Rune_Berserker_ExecutionSpin_EliteHunter_64.png` | 증폭 / 이중 원 | 강적의 표식을 가르는 일격 |

## 노드 상태 시트 추출 순서

- 열, 왼쪽→오른쪽: 잠김 / 구매 가능 / 구매 완료 / Hover / 포인트 부족
- 행, 위→아래: 소형 / 주요 / 핵심
- 상대 지름: 24 / 36 / 50
- 등급과 상태에 관계없이 구매 비용은 모두 1P. 영역 진입 노드 3개만 무료 자동 획득.

## 연결선 상태 시트 추출 순서

- 위: 비활성
- 가운데: 활성
- 아래: 교차 점선

## 검증 결과

- 룬 18장: 모두 64×64 RGBA PNG
- 룬 18장: 네 모서리 알파 0, 체크무늬 잔존 0
- Q/E/R 색 구분: 잿불 주황 / 강철 청회색 / 황동 금색
- 방향 구분: 삼각형 / 마름모 / 이중 원
- 버서커 배경: 1920×1080 RGBA, 중앙 배치, 셰이딩 적용

## 최종 프롬프트 세트

### 룬 공통 생성 프롬프트

```text
Create one original ASHENVEIL dark-fantasy rune-stone UI icon.
Use one centered blackened-iron and ash object with worn brass, a large simple silhouette, and moderate tactile 3D relief.
Design for exact 64x64 final use. Keep the physical symbol bold and readable.
Skill color: Q ember orange / E steel blue-gray / R aged brass gold.
Direction shape: Transform triangle / Operation diamond / Amplify double concentric circle.
Use the rune-specific effect motif from the mapping table.
Genuine transparent PNG background. No frame, text, letters, numbers, watermark, scene, or copied commercial-game motif.
```

### 노드 시트 프롬프트

```text
Create exactly fifteen original circular ASHENVEIL passive-node frames in a 3-row by 5-column extraction grid.
Columns: Locked, Purchasable, Purchased, Hover, Insufficient Points.
Rows: Small, Major, Keystone with exact relative diameter 24:36:50.
Purchased uses #FFCE8F ring and #F09D3C core; Purchasable uses aged brass; Locked uses charcoal; Hover uses a bright outline; Insufficient uses muted red-brown.
All nodes cost 1 point; show no cost text. Transparent background, no copied commercial-game ornament.
```

### 연결선 시트 프롬프트

```text
Create exactly three equal-length horizontal ASHENVEIL passive-tree connection lines in three extraction rows.
Top inactive soot-gray, middle active #FFCE8F with compact #F09D3C halo, bottom subdued aged-brass dashed cross-link.
Genuine transparent background. No nodes, arrows, labels, panels, or watermark.
```

### 버서커 중앙 배경 프롬프트

```text
Preserve the supplied Berserker's exact identity, face, armor, cape, axe, pose, and proportions.
Center the full body on a transparent 16:9 canvas as a subdued passive-tree background presence.
Reduce front exposure and contrast, keep a restrained ember-red rim light, and add only a compact feathered ash aura.
Leave wide transparent areas for passive nodes. No environment, extra objects, UI, text, logo, or watermark.
```

## Unity 적용 전 참고

- 아직 씬·프리팹·ScriptableObject에 연결하지 않은 시각 초안입니다.
- 승인 후 Texture Type을 `Sprite (2D and UI)`로 설정하고, 64px 실제 표시에서 필터링·압축·가독성을 확인해야 합니다.
- 노드 시트는 시각 방향 검토용입니다. 최종 개별 Sprite 분할 전 외곽 광륜과 셀 패딩을 한 차례 정리하는 것을 권장합니다.

