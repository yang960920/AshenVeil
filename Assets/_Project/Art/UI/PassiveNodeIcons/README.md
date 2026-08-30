# ASHENVEIL 버서커 패시브 노드 아이콘

- 생성 도구: OpenAI built-in ImageGen
- 생성일: 2026-08-30
- 용도: 120개 버서커 패시브 노드의 공용 효과 문양
- 원본: 투명 RGBA PNG, 1254×1254. 원본 파일은 축소하지 않음.
- Unity 가져오기: `Sprite (2D and UI)`, Max Size 128, Bilinear, Mipmap 없음, 무압축

## 적용 기준

| 배열 | 노드 계열 | 파일 | 문양 |
|---:|---|---|---|
| 0 | ember entry | `UI_Passive_Berserker_Ember_Entry.png` | 세 갈래 잿불 불꽃 |
| 1 | ember b0 | `UI_Passive_Berserker_Ember_Power.png` | 잿불을 내리찍은 도끼 |
| 2 | ember b1 | `UI_Passive_Berserker_Ember_Speed.png` | 연속 회전 칼날 |
| 3 | ember b2 | `UI_Passive_Berserker_Ember_Critical.png` | 정밀 타격의 철제 눈 |
| 4 | iron entry | `UI_Passive_Berserker_Iron_Entry.png` | 맞물린 철갑 진입 문양 |
| 5 | iron b0 | `UI_Passive_Berserker_Iron_Life.png` | 철갑 심장 |
| 6 | iron b1 | `UI_Passive_Berserker_Iron_Barrier.png` | 삼중 방벽 |
| 7 | iron b2 | `UI_Passive_Berserker_Iron_Absorb.png` | 생명력 흡수 방울 |
| 8 | pursuit entry | `UI_Passive_Berserker_Pursuit_Entry.png` | 수렴하는 사냥 흔적 |
| 9 | pursuit b0 | `UI_Passive_Berserker_Pursuit_Mobility.png` | 전진하는 장갑 각반 |
| 10 | pursuit b1 | `UI_Passive_Berserker_Pursuit_Cooldown.png` | 단축된 분절 시간환 |
| 11 | pursuit b2 | `UI_Passive_Berserker_Pursuit_Hunt.png` | 사냥 표식을 가르는 도끼 |

같은 브랜치의 소형·주요·핵심 노드는 효과 계열이 같으므로 동일 문양을 재사용한다.
노드 등급은 문양이 아니라 기존 노드 지름과 외곽 링 크기로 구분한다.

## 상태 표현

- 잠김: 문양을 짙은 회색으로 쉐이딩하고 숯빛 코어·회색 링을 사용한다.
- 구매 가능: 문양은 흐리게 유지하고 황동 링으로 구매 가능 상태를 알린다.
- Hover: 문양과 링을 일시적으로 밝힌다.
- 습득 완료: PNG 원본 색상을 완전히 복원하고 잿불색 코어·밝은 황동 링을 사용한다.
- 포인트 부족: 탁한 적갈색 문양과 링을 사용한다.

## 최종 생성 프롬프트 공통 규칙

```text
Use case: stylized-concept
Asset type: ASHENVEIL passive-tree UI icon
Create one original dark-fantasy passive motif using the requested effect silhouette.
Hand-painted game UI icon with blackened iron, ash, and the region accent:
Ember = restrained molten orange-red, Iron = cold blue-gray, Pursuit = aged brass amber-olive.
One centered bold symbol on a square 1:1 canvas with generous transparent padding,
readable at 34–68 px. Genuine transparent background. Motif only; the game supplies
the circular node frame. No text, letters, numbers, UI panel, scenery, logo, watermark,
or copied commercial-game symbol. Avoid excessive detail, particles, and thin lines.
```

각 파일은 위 공통 규칙에 표의 개별 문양 설명을 결합하여 한 장씩 별도로 생성했다.
