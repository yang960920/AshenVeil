# 데모 아트 생성 요청 목록 — 타일 / 배치 오브젝트 / 몬스터 / 보스 (복붙용 프롬프트)

작성일: 2026-07-06 · 갱신: 2026-07-16 (납품 현황 정리 — §0.1)
근거 규격: `ArtDelivery_RequiredAssets_SpriteSheet.md` §3.0 (페인티드 디아블로 룩 확정 규격, PPU 256), `Docs/12` 2026-06-20 아트 결정
용도: 이 파일의 영어 프롬프트 블록을 이미지 생성기(GPT / ComfyUI)에 그대로 복붙해서 에셋을 뽑는다.

## 0. 확정 스코프 (2026-07-06 오너 방향)

- **맵 2개만**: 현재 10x 던전 그리드(`04_Test_Combat`) + 마을(`01_Town`). 추가 맵 없음.
- **클래스 1개만**: Ashbound Berserker(광전사). 원소술사는 데모에서 제외.
- 광전사 본체는 **오너가 3D 렌더링으로 별도 제작** — ~~현재 인게임 광전사 스프라이트는 확인용 임시본~~ (2026-07-12 갱신: 8방향 풀 세트 Idle/Walk/Attack/Death/Q/E/R 납품·실측 수용 완료, §6.1). 이 문서는 광전사 이미지를 요청하지 않고 §5의 **스케일 기준만** 제공한다.
- 몬스터/보스는 **A-포즈(또는 중립 스탠드) 마스터 1장**씩 요청 → 오너의 AI/3D 애니메이션 생성 파이프라인 입력으로 사용.
- 공식 스코프 문서(`Docs/02`, `Docs/12`, `CLAUDE.md` 클래스 스코프) 갱신은 오너 확정 후 별도 진행.
- **벽 표현 A안 확정 (2026-07-06)**: 벽은 위에서 본 상판 평면 텍스처(§2.2 그대로). 디아블로식 벽 앞면(B안, RuleTile 유사 입체)은 §7 후순위로 보류 — 채택해도 상판 텍스처는 그대로 재사용된다.

## 0.1 납품 현황 요약 (2026-07-16 정리)

`Assets/_Project/Art` 실제 적용 상태 + `Docs/17_AI_GENERATED_ASSETS.md` 납품 기록 대조 결과.

| 섹션 | 항목 | 필수/선택 | 상태 |
|---|---|---|---|
| §2.1 | 던전 바닥 | 필수 | **완료 2026-07-06** (16변형 `Tile_DungeonGround` 적용) |
| §2.2 | 던전 벽 상판 | 필수 | **완료 2026-07-06** (16변형 `Tile_DungeonWall` 적용) |
| §2.3 | 보스방 바닥 액센트 | 선택 | 미납품 |
| §2.4 | 마을 바닥 | 필수 | **완료 2026-07-14** (`TownGround` 16변형) |
| §2.5 | 마을 길/광장 액센트 | 선택 | **완료 2026-07-14** (`TownRoad` 16변형) |
| §2.6 | 던전 벽 앞면 (B안 진짜 아트) | B안 유지 시 필수 | 임시 합성본 적용 중 — 진짜 아트 대기 |
| §2.7 | 마을 벽 (방책 상판+앞면) | 필수 | **완료 2026-07-15** (`Tile_TownWall`) |
| §3.1 | 던전 프롭 9종 | 혼합 | 전체 미납품 — 7번 웨이포인트 비석(필수) 포함 |
| §3.2 | 마을 프롭 8종 | 혼합 | **8종 완료** — 2번 웨이스톤 포탈 2026-07-16 납품(정적 게이트웨이, 상세: §3.2 표) |
| §3.3-1 | 적 투사체 | 필수 | 미납품 |
| §3.3-2 | 아이템 드랍 자루 | 선택 | 미납품 |
| §3.4 | UI 프레임 2종 | 선택 | 미납품 (프로시저럴 프레임 유지 중) |
| §4 | 몬스터 A-포즈 마스터 8종 | 필수 | 미납품 (색 틴트 임시 상태 유지) |
| §5 | 보스 Veilwarden | 필수 | 미납품 |
| §6.1 | 광전사 8방향 Walk 재렌더 | 필수 | **완료 2026-07-11** (풀 세트 2026-07-12 오너 최종 수용) |

**남은 필수 아트**: 몬스터 8종(§4) · 보스(§5) · 적 투사체(§3.3-1) · 웨이포인트 비석(§3.1-7, 대안: 게이트웨이 아트 재사용) · (B안 유지 시) 던전 벽 앞면(§2.6)

> 2026-07-16: 게이트웨이 포탈 아트(`Gateway.png`, **정적** 단일 프레임)를 마을 웨이스톤(§3.2-2)과 던전 안전지대 복귀 포탈(`Portal_To_Town`)에 적용. 납품 시트는 24칸이 독립 생성본이라 애니메이션 시 석조가 3~5px 떨려 정적으로 확정(진짜 애니메이션은 고정 카메라 연속 시퀀스 재납품 필요). 던전 웨이포인트 방(R8/R10/R13)에 마을 복귀 게이트웨이 3개를 **파랑 박스 플레이스홀더**로 신규 배치(위치 실측 후 아트 적용 예정).

---

## 1. 공통 규칙 (모든 프롬프트에 이미 포함되어 있음 — 참고용)

| 항목 | 값 |
|---|---|
| 스타일 | 다크 판타지, 페인티드(유화 질감) 게임 아트, 채도 낮은 잿빛 팔레트 + 불씨 주황 포인트 |
| 시점 | 캐릭터/프롭: 높은 각도 3/4 쿼터뷰(카메라 약 40° 내려봄) · 타일: 완전 탑다운 |
| 배경 | 단색 중립 배경(누끼는 기존 파이프라인에서 제거) · 바닥 그림자 금지(블롭 섀도 별도) |
| 마스터 해상도 | 캐릭터류 1024×1024 (인게임 축소: 몬스터 256², 보스 512²는 내가 처리) |
| 금지 | 텍스트/워터마크/잘린 신체/실사 사진풍 · 프롬프트에 타사 IP 이름 사용 금지(스타일 표절 리스크) |
| 기록 | 생성된 모든 에셋은 `Docs/17_AI_GENERATED_ASSETS.md`에 로그 (Steam AI 고지 의무) |

네거티브 프롬프트 칸이 있는 도구(ComfyUI)는 아래를 붙여넣기:

```text
photo, photorealistic, 3d render look, text, watermark, signature, cropped body, cut off, multiple characters, drop shadow on ground, blurry, low detail, bright saturated colors, cartoon, chibi
```

네거티브 칸이 없는 도구(GPT)는 프롬프트 끝의 "Avoid:" 줄이 그 역할을 한다.

### A-포즈 공통 규격 (인간형 몬스터 §3, NPC §2.2)

- 정면, 팔을 몸에서 45° 벌린 A-포즈, 다리는 어깨너비, 무기/소품은 손에 쥐지 않고 몸 옆이나 등에 부착
- 전신이 잘리지 않게, 캔버스 중앙, 발끝까지 표시
- 4족/기는 형(§3.2 Rot Hound, §3.6 Ember Crawler)은 A-포즈 불가 → **측면 중립 스탠드 포즈**로 명시되어 있음

---

## 2. 타일 (Tilemap용 — 완전 탑다운, 심리스)

현재 셀 크기 1월드유닛 = 256px(PPU 256). **1024×1024 심리스 텍스처**로 받으면 내가 256px 타일 4×4 = 16변형으로 슬라이스한다. 타일은 투명 배경이 아니라 **꽉 찬 텍스처**다.

### 2.1 던전 바닥 (필수 — 납품 완료 2026-07-06)

```text
Seamless tileable dungeon floor texture, strict top-down view, dark fantasy painted game art style with gritty oil-paint texture. Ancient cracked stone flagstones covered in a thin layer of gray ash, scattered soot stains and faint ember flecks between the cracks, muted desaturated gray-brown palette with very subtle warm ember-orange accents, uniform ambient lighting, no directional shadows, no objects, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, bright colors, visible seams, large unique landmarks that break tiling, text, watermark.
```

### 2.2 던전 벽 (필수 — 납품 완료 2026-07-06)

벽은 셀을 가득 채우는 블록으로 스탬프된다(위에서 본 벽 상판).

```text
Seamless tileable dungeon wall texture seen from directly above (top of a thick stone wall), strict top-down view, dark fantasy painted game art style. Blackened fitted stone blocks, charred mortar lines, ash dust in the crevices, darker and more solid than a floor texture so it clearly reads as impassable wall, muted near-black palette with faint gray highlights, uniform ambient lighting, no directional shadows, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, bright colors, visible seams, perspective side view of the wall, text, watermark.
```

### 2.3 보스방 바닥 액센트 (선택)

```text
Seamless tileable dungeon floor texture, strict top-down view, dark fantasy painted game art style. Ritual chamber floor: dark basalt slabs with thin glowing ember-orange cracks running between the stones and faint scorched circular sigil fragments, ominous ceremonial mood, muted charcoal palette with restrained ember glow, uniform ambient lighting, no directional shadows, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, bright colors, visible seams, readable symbols or letters, text, watermark.
```

### 2.4 마을 바닥 (필수 — 납품 완료 2026-07-14)

```text
Seamless tileable ground texture for a small refugee camp town, strict top-down view, dark fantasy painted game art style. Packed dirt and sparse dry grass with scattered flat stones and light ash dusting, worn foot-path feel, muted earthy brown-gray palette with a hint of warm firelight tone, uniform ambient lighting, no directional shadows, no objects, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, lush green grass, bright colors, visible seams, text, watermark.
```

### 2.5 마을 길/광장 액센트 (선택 — 납품 완료 2026-07-14)

```text
Seamless tileable cobblestone path texture, strict top-down view, dark fantasy painted game art style. Rough weathered cobblestones partly sunken into packed dirt, ash dust in the gaps, muted gray-brown palette, uniform ambient lighting, no directional shadows, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, bright colors, visible seams, text, watermark.
```

### 2.6 던전 벽 앞면 (B안 채택 시 필수) — 2026-07-06 추가

벽의 수직면(앞면). 상판(§2.2)과 짝을 이뤄 유사 입체 벽을 만든다. **생성할 때 wall.png(상판)를 참고 이미지로 함께 업로드**해서 같은 석재 스타일/색으로 나오게 할 것. 가로 방향만 심리스면 된다(세로는 한 줄만 쓴다).

```text
Vertical stone wall surface seen straight on (the front face of a dungeon wall), dark fantasy painted game art style matching the attached wall-top texture: the same blackened fitted stone blocks and charred mortar. Lit softly from above - slightly brighter along the top edge, falling to near-black at the bottom edge so it reads as a tall surface meeting the floor in shadow. Muted near-black palette with faint gray highlights, no directional side shadows, no text. The texture must tile seamlessly on the LEFT and RIGHT edges. Square format, 1024x1024.
Avoid: photorealism, top-down view, bright colors, visible vertical seams, moss or vegetation, text, watermark.
```

> 수령 후 처리: 세로 밴드 하나(1024×256)를 잘라 4변형 × 256px로 슬라이스하고, 이웃 인식 벽 타일(WallFaceTile)이 "아래가 바닥인 벽 칸"에만 앞면을 그린다. 상판(§2.2)은 그대로 재사용 — 순수 비주얼 작업, 충돌/베이크 불변.
>
> **2026-07-06 상태: B안 구현 완료.** `WallFaceTile`이 적용되어 있고, 실제 아트가 오기 전까지 wall.png에서 합성한 임시 앞면(상단 하이라이트 + 하단 그림자)이 들어가 있다. 이 프롬프트로 진짜 앞면을 뽑으면 `Assets/_Project/Art/Tilesets/DungeonWallFace/DungeonWallFace_c0~c3.png` **4개 파일 내용만 교체**하면 된다(파일명/GUID 유지 → 코드·에셋 수정 불필요).

## 2.7 마을 벽 (납품 완료 2026-07-15)

피난 캠프 방책(palisade). 상판+앞면 2종 — 던전과 같은 WallFaceTile 유사 입체 방식으로 통합됨 (`Art/Tilesets/Town/Tile_TownWall.asset`). 사용한 프롬프트:

```text
[2.7-1 상판] Seamless tileable texture of the top of a wooden palisade wall seen from directly above (a tight row of rough log ends packed side by side), strict top-down view, dark fantasy painted game art style. Weathered gray-brown timber, slightly uneven log heights, ash dust settled in the gaps, clearly denser and darker than a floor texture so it reads as an impassable barrier, muted earthy palette, uniform ambient lighting, no directional shadows, no text. The texture must tile seamlessly on all four edges. Square format, 1024x1024.
Avoid: photorealism, bright colors, visible seams, metal, green fresh wood, text, watermark.
```

```text
[2.7-2 앞면] Vertical wooden palisade wall surface seen straight on (the front face of a camp stockade), dark fantasy painted game art style matching the attached wall-top texture: rough vertical logs lashed together with old rope, sharpened tops, weathered gray-brown timber. Lit softly from above - slightly brighter along the top edge, falling to near-black at the bottom edge so it reads as a tall surface meeting the ground in shadow. Muted earthy palette, no directional side shadows, no text. The texture must tile seamlessly on the LEFT and RIGHT edges. Square format, 1024x1024.
Avoid: photorealism, top-down view, bright colors, visible vertical seams, green fresh wood, text, watermark.
```

---

## 3. 배치 오브젝트 / 프롭 (쿼터뷰, 단색 배경 → 누끼)

프롭은 캐릭터와 같은 **약 40° 쿼터뷰**로 통일해야 씬에서 붕 떠 보이지 않는다. 받침/바닥면이 이미지 하단 중앙에 오게(임포트 피벗 Bottom Center). 표기한 크기는 인게임 목표 크기이며 마스터는 1024²로 받아도 된다.

공통 프롬프트 꼬리(모든 프롭 블록에 이미 포함):
`single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), dark fantasy painted game art style, muted ashen palette, base of the object at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.`

### 3.1 던전 프롭

| # | 프롭 | 용도 | 인게임 크기 목표 | 필수/선택 |
|---|---|---|---|---|
| 1 | 부서진 석조 기둥 | 방 안 2×2셀 기둥(충돌체) 비주얼 교체 | 2×2유닛 footprint | 필수 |
| 2 | 재 화로(불씨) | 방/복도 분위기, 발광 포인트 | ~1유닛 | 필수 |
| 3 | 뼈 무더기 | 바닥 장식(비충돌) | ~1유닛 | 필수 |
| 4 | 돌무더기 잔해 | 바닥 장식(비충돌) | ~1유닛 | 필수 |
| 5 | 금간 항아리 2~3종 | 바닥 장식(비충돌) | ~0.7유닛 | 선택 |
| 6 | 부서진 잿빛 석상 | 랜드마크 장식 | ~2유닛 높이 | 선택 |
| 7 | 웨이포인트 비석 (꺼짐/켜짐 2상태) | **슬라이스 4 웨이포인트 오브젝트** (R8/R10/R13 안전방) | ~1.5유닛 높이 | 필수 |
| 8 | 보스방 제단 | 보스방 랜드마크 | ~2유닛 | 선택 |
| 9 | 게이트 차단막(재의 장벽) | `DungeonGate_Demo01` 비주얼 | 3유닛 폭 | 선택 |

```text
[3.1-1 기둥] A single broken ancient stone pillar, square cross-section, charred and cracked with ash dust on its ledges, top jaggedly broken off, dark fantasy painted game art style with gritty oil-paint texture, muted gray-black palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base of the object at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, multiple objects, text, watermark.
```

```text
[3.1-2 화로] A single iron fire brazier on three legs filled with smoldering embers, faint warm ember-orange glow rising from gray coals, thin wisp of smoke, dark fantasy painted game art style, muted palette with one warm glow accent. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, large flames, bright colors, multiple objects, text, watermark.
```

```text
[3.1-3 뼈 무더기] A small pile of old weathered bones and a cracked skull half-buried in gray ash, dark fantasy painted game art style, muted bone-white and gray palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, gore, blood, bright colors, multiple separate piles, text, watermark.
```

```text
[3.1-4 잔해] A small heap of collapsed masonry rubble, broken stone blocks and dust, one block with a faint charred carving fragment, dark fantasy painted game art style, muted gray palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, multiple separate heaps, text, watermark.
```

```text
[3.1-5 항아리] A single cracked clay funeral urn with ash spilling from a broken rim, simple worn ornament band, dark fantasy painted game art style, muted terracotta-gray palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, multiple objects, text, watermark.
```
> 항아리는 이 프롬프트로 2~3회 생성해 변형을 얻는다.

```text
[3.1-6 석상] A single broken weathered stone statue of a hooded mourning figure, missing one arm, covered in ash streaks, standing on a low square pedestal, dark fantasy painted game art style, muted gray palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), pedestal base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, recognizable real-world religious symbols, bright colors, text, watermark.
```

```text
[3.1-7a 웨이포인트(꺼짐)] A single dormant ancient waystone obelisk, dark gray standing stone with carved spiral groove channels that are cold and unlit, slightly tilted, ash at its base, dark fantasy painted game art style, muted palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, glow, bright colors, text, watermark.
```

```text
[3.1-7b 웨이포인트(켜짐)] The same ancient waystone obelisk now awakened: the carved spiral groove channels glow warm ember-orange from within, small floating ember particles around the tip, dark fantasy painted game art style, muted palette with a single strong ember glow accent. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, blue or green glow, bright saturated colors, text, watermark.
```
> 7a를 먼저 뽑고, 같은 세션/시드에서 7b를 변형 생성하면 실루엣이 일치한다.

```text
[3.1-8 제단] A single low ritual altar of blackened stone, cracked slab top with faint ember-orange fissures, melted candle stubs and gray ash on top, dark fantasy painted game art style, muted charcoal palette with restrained ember glow. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, readable symbols, gore, bright colors, text, watermark.
```

```text
[3.1-9 게이트 차단막] A wide barrier of intertwined ash-gray thorned branches and smoldering embers sealing a doorway, wall-to-wall horizontal barricade, faint ember-orange glow inside the weave, dark fantasy painted game art style, muted palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Wide format if available, otherwise square 1024x1024 with the barrier filling the width.
Avoid: photorealism, green vegetation, bright colors, text, watermark.
```

### 3.2 마을 프롭 (작업 완료)

| # | 프롭 | 용도 | 인게임 크기 목표 | 필수/선택 | 상태 |
|---|---|---|---|---|---|
| 1 | 잿불지기(Emberkeeper) NPC | 힐러 NPC 본체 | 캐릭터 ~2유닛 (영웅급 512²) | **필수** | **완료 2026-07-15** (96프레임 아이들 적용, 스케일 0.85 조정 2026-07-16) |
| 2 | 웨이스톤 포탈 | `Waystone_To_Dungeon01` 비주얼 | ~2유닛 높이 | 필수 | 미납품 (파랑 박스 유지) |
| 3 | 모닥불 | 마을 중앙 분위기 | ~1유닛 | 필수 | **완료 2026-07-14** (16프레임 애니메이션) |
| 4 | 낡은 천막 | 피난 캠프 분위기 | ~2.5유닛 | 선택 | **완료 2026-07-14** |
| 5 | 나무 울타리 조각 | 마을 경계 장식 | ~1유닛 단위 | 선택 | **완료 2026-07-14** |
| 6 | 상자/나무통 세트 | 장식 | ~0.8유닛 | 선택 | **완료 2026-07-14** |
| 7 | 랜턴 기둥 | 발광 포인트 | ~1.5유닛 높이 | 선택 | **완료 2026-07-14** |
| 8 | 잿불지기 초상화 | 힐러 대화창 확장 대비 | 512² 세로 초상 | 선택 | **완료 2026-07-14** (대화창 적용) |

```text
[3.2-1 잿불지기 NPC · A-포즈] Full body dark fantasy character concept, single character: an elderly ash-keeper healer, weathered kind face, long gray hooded robe streaked with soot, a bundle of dried herbs and a small ember lantern hanging from the belt (not held in hands), warm ember-orange glow from the lantern, gritty painted oil-paint texture, muted ashen palette with one warm accent. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, neutral expression, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, weapons, aggressive pose, bright colors, cropped body, multiple characters, text, watermark.
```

```text
[3.2-2 웨이스톤 포탈] A single large town waystone: an arched standing stone gate fragment with a soft ember-orange rune-less glow filling its inner gap like a calm portal surface, worn carvings on the frame, dark fantasy painted game art style, muted palette with one warm glow accent. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, readable runes or letters, blue sci-fi glow, bright colors, text, watermark.
```

```text
[3.2-3 모닥불] A single small campfire with low warm flames over glowing embers, ring of blackened stones, one charred log, dark fantasy painted game art style, muted palette with one warm ember accent. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, tall bright flames, bright colors, text, watermark.
```

```text
[3.2-4 천막] A single worn refugee tent of patched gray canvas over wooden poles, sagging roofline, small bundle of supplies at the entrance, dark fantasy painted game art style, muted earthy palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, people, text, watermark.
```

```text
[3.2-5 울타리] A single short section of crude wooden fence, two weathered posts with rough crossbars, slightly leaning, dark fantasy painted game art style, muted gray-brown palette. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, text, watermark.
```

```text
[3.2-6 상자/통] A single weathered wooden supply crate with rope binding, next to it one old wooden barrel with iron bands, dark fantasy painted game art style, muted gray-brown palette. Game props, high-angle three-quarter top-down view (camera tilted about 40 degrees), bases at the bottom center, entirely visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, bright colors, text, watermark.
```
> 이 블록만 예외로 2오브젝트(상자+통) — 받아서 내가 분리한다. 분리가 번거로우면 따로따로 생성해도 된다.

```text
[3.2-7 랜턴 기둥] A single tall wooden lamp post with a hanging iron lantern, warm ember-orange candlelight inside the glass, slightly crooked post, dark fantasy painted game art style, muted palette with one warm accent. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, electric light, bright colors, text, watermark.
```

```text
[3.2-8 잿불지기 초상화 · 선택] Bust portrait of an elderly ash-keeper healer, weathered kind face with soot-streaked wrinkles, gray hood partially up, warm ember lantern light from below-left, dark fantasy painted portrait style, gritty oil-paint texture, muted ashen palette with one warm accent, gaze slightly off-camera, dignified and gentle mood, plain dark background, no text. Square format, 1024x1024.
Avoid: photorealism, smiling teeth, bright colors, modern clothing, text, watermark.
```

### 3.3 전투/루팅 연출 프롭

```text
[3.3-1 적 투사체 (필수)] A single small magical projectile orb of compressed gray ash with a smoldering ember core, short faint trail of ash particles behind it, flying toward the right, dark fantasy painted game art style, muted palette with one ember accent. Single game effect sprite, side view, centered, flat solid neutral dark background, no text. Square format, 512x512.
Avoid: photorealism, blue or green energy, long bright trail, text, watermark.
```
> 현재 적 원거리(뼈 궁수/재 술사)와 보스가 공용 `Projectile.prefab` 하나를 쓴다. 우선 이 1종으로 전체 교체, 화살 등 분화는 이후.

```text
[3.3-2 아이템 드랍 자루 (선택)] A single small loot bundle: a light-gray cloth pouch tied with cord, nearly monochrome pale gray so it can be tinted by rarity color in engine, simple readable silhouette, dark fantasy painted game art style. Single game prop, high-angle three-quarter top-down view (camera tilted about 40 degrees), base at the bottom center, entire object visible, flat solid neutral dark background, no ground shadow, no text. Square format, 512x512.
Avoid: photorealism, strong colors (must stay near-white/gray for engine tinting), gold coins, text, watermark.
```
> 주의: 드랍 스프라이트는 엔진에서 `RarityColors`로 틴트되므로 **바탕이 밝은 무채색**이어야 한다.

---

## 3.4 UI 프레임 (선택 — 2026-07-14 추가, 대화창 스타일 업그레이드용)

현재 잿불지기 대화창은 프로시저럴 스타일(2~3px 잿빛 황동 테두리 + 암흑 충전면)이다. 더 장식적인 룩을 원하면 아래 2종을 9-slice로 받아 교체한다. **9-slice 규격: 1024² 마스터, 테두리 장식이 가장자리 ~96px 안에만 있고 중앙부는 단순/평탄해야 늘려도 안 깨진다.**

```text
[3.4-1 대화창 프레임] An ornate rectangular UI panel frame for a dark fantasy game dialogue window, blackened iron border with subtle ash-brass inlay corners and faint ember-orange rivets, decorative elements confined to the outer 96 pixels of the border, the large center area a plain very dark charcoal surface suitable for stretching, painted game art style, muted palette. Strict front view, square format, 1024x1024, no text.
Avoid: photorealism, bright colors, ornament in the center area, readable symbols, text, watermark.
```

```text
[3.4-2 버튼 프레임] A rectangular UI button frame for a dark fantasy game, worn blackened metal border with a thin ash-brass edge line, decorative elements confined to the outer 32 pixels, plain dark center suitable for stretching and tinting, painted game art style, muted palette. Strict front view, wide rectangle centered in a square 1024x1024 canvas (button aspect about 5:1), no text.
Avoid: photorealism, bright colors, ornament in the center, gems, text, watermark.
```

> 수령 후 처리: 9-slice border 설정으로 임포트 → `TownSceneBuilder`의 CreateFramedBox/CreateFramedButton이 스프라이트를 쓰도록 교체(현 색상 프레임은 폴백 유지). 인벤토리/스킬트리 등 다른 패널에도 같은 프레임을 확장 적용할 수 있다.

---

## 4. 몬스터 A-포즈 마스터 (8종 — 필수)

각 1장, 1024×1024, 오너의 애니메이션 생성 파이프라인 입력용. 인게임 최종 크기는 `EnemyData.scale`로 제어하므로 **이미지 안에서는 전신 비례만 정확하면 된다**. 아래 표의 "체감 크기"는 실루엣 설계 참고용(영웅 = 2.0유닛 기준).

> **틴트 주의(내 처리)**: 지금은 8종이 색 틴트로 구분되는 임시 상태다. 진짜 아트가 들어오면 `EnemyData`의 tint를 흰색으로 되돌린다 — 아래 "고유색"은 틴트가 아니라 **아트 자체에 넣을 포인트 컬러**다.

| # | 몬스터 | 역할(행동 로직 기존 구현) | 속도/HP | 체감 크기 | 고유 포인트 컬러 |
|---|---|---|---|---|---|
| 1 | Hollow Thrall | 기본 근접 추격 | 2.5 / 40 | 1.9유닛 | 잿빛+붉은 눈 |
| 2 | Rot Hound | 고속 4족 돌격 | 4.2 / 25 | 1.1유닛(몸길이 1.6) | 부패 녹갈색 |
| 3 | Bone Archer | 원거리, 거리 유지 | 2.0 / 30 | 1.8유닛 | 뼈 백황색 |
| 4 | Ash Caster | 원거리 시전형 | 1.6 / 35 | 1.9유닛 | 보랏빛 재 |
| 5 | Grave Brute | 저속 탱커 근접 | 1.8 / 90 | 2.4유닛 | 흙갈색 |
| 6 | Ember Crawler | 접촉 자폭 | 3.5 / 20 | 0.7유닛 | 불씨 주황 |
| 7 | Cursed Captain | 엘리트, 아군 가속 오라 | 2.6 / 180 | 2.2유닛 | 저주 보라 |
| 8 | Burning Warden | 엘리트, 화염 펄스 | 2.2 / 200 | 2.2유닛 | 화염 주황 |

```text
[4-1 Hollow Thrall] Full body dark fantasy monster concept, single creature: an emaciated undead husk of a former villager, gaunt ash-gray dried skin stretched over bone, sunken face with faint dull red pinprick eyes, tattered burial rags, long-fingered clawed hands, slight forward hunch in the neck only, gritty painted oil-paint texture, muted ashen palette with a faint red eye accent. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, gore, blood pools, weapons, armor, bright colors, cropped body, multiple creatures, text, watermark.
```

```text
[4-2 Rot Hound] Full body dark fantasy monster concept, single creature: a decayed hound, lean four-legged predator with patchy mange-ridden hide, exposed ribs on one flank, rot-green discoloration along the spine, torn ears, bared teeth, gritty painted oil-paint texture, muted gray palette with sickly green-brown accents. Neutral standing pose in full side view facing right, all four legs visible and planted, tail visible, entire body visible, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, cute dog features, gore, bright colors, jumping or running pose, cropped body, multiple creatures, text, watermark.
```

```text
[4-3 Bone Archer] Full body dark fantasy monster concept, single creature: an animated skeleton archer, bleached yellow-white bones held together by scraps of dried sinew and a rotted leather strap harness, a crude shortbow slung across the back and a thin quiver at the hip (not held in hands), skull with hollow black eye sockets, gritty painted oil-paint texture, muted bone palette. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, drawing the bow, heavy armor, glowing eyes, bright colors, cropped body, multiple creatures, text, watermark.
```

```text
[4-4 Ash Caster] Full body dark fantasy monster concept, single creature: a hooded cultist sorcerer, face hidden in shadow under a deep hood except a faint violet glow, layered dark robes dusted with ash, ritual cords and small bone charms on the belt, a short gnarled wand tucked into the sash (not held in hands), thin pale corpse-like hands, gritty painted oil-paint texture, muted charcoal palette with restrained violet accents. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, casting pose, spell effects, bright colors, visible face, cropped body, multiple creatures, text, watermark.
```

```text
[4-5 Grave Brute] Full body dark fantasy monster concept, single creature: a hulking grave golem, massive top-heavy body fused from grave soil, broken headstone fragments and old coffin planks, small dim head sunken between huge shoulders, oversized forearms with stone-knuckled fists, moss and ash in the crevices, gritty painted oil-paint texture, muted earth-brown and gray palette. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs apart and firmly planted, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, sleek muscles, weapons, bright colors, cropped body, multiple creatures, text, watermark.
```

```text
[4-6 Ember Crawler] Full body dark fantasy monster concept, single creature: a fire-bellied insectoid crawler the size of a large dog, low six-legged chitin body, charred black carapace plates, swollen glowing ember-orange abdomen with cracked shell showing inner fire (it explodes on contact), small head with simple mandibles, gritty painted oil-paint texture, muted black palette with one strong ember-orange glow accent. Neutral standing pose in full side view facing right, all legs visible and planted, entire body visible, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, wings, spider realism, explosion effect, bright colors elsewhere, cropped body, multiple creatures, text, watermark.
```

```text
[4-7 Cursed Captain] Full body dark fantasy monster concept, single creature: an elite undead commander, tall corpse knight in battered dark plate armor with a torn officer's half-cape, a cursed war-banner pole strapped upright to the back (aura visual anchor), gaunt gray face with cold violet-glowing eyes, an old longsword sheathed at the hip (not held in hands), faint violet curse-wisp accents around the banner, gritty painted oil-paint texture, muted iron palette with restrained violet accents. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, heroic noble look, bright colors, drawn weapon, cropped body, multiple creatures, text, watermark.
```

```text
[4-8 Burning Warden] Full body dark fantasy monster concept, single creature: an elite burning sentinel, heavy charred plate armor with glowing ember-orange cracks between every plate as if the body inside is made of fire, faceless closed helm with a thin horizontal glowing slit, embers drifting off the shoulders (fire pulse visual anchor), no weapon, gritty painted oil-paint texture, muted blackened-iron palette with strong ember-orange crack glow. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs shoulder-width apart, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, open flames engulfing the body, bright yellow fire, visible face, cropped body, multiple creatures, text, watermark.
```

---

## 5. 보스: Veilwarden (필수 · 1장)

인게임 512², 체감 크기 ~3.2유닛(영웅의 1.6배). 패턴 연동 디자인 훅: **대검(Cleaving Arc 전방 부채꼴)** / **재의 장판(Ashfall Circle)** / **소환(Call the Hollow)** / **2페이즈에 붉게 변함** → 아트에 "붉어질 수 있는 균열/코어"가 있어야 페이즈 연출이 산다.

```text
[5-1 Veilwarden · A-포즈] Full body dark fantasy BOSS concept, single towering creature: the Veilwarden, a colossal sentinel twice the height of a man, ancient blackened ceremonial armor fused with hardened ash, a tattered gray funeral veil shrouding the helm and shoulders like a hooded curtain, deep ember-orange core glowing through cracks in the chest plate (turns red in its enraged phase), a massive two-handed cleaver blade strapped across the back (not held in hands), heavy deliberate presence, gritty painted oil-paint texture, muted charcoal palette with one strong ember core accent. Front-facing A-pose: arms raised slightly away from the body at 45 degrees, legs apart and firmly planted, entire body visible head to feet, centered, flat solid neutral gray background, no ground shadow, no text. Square format, 1024x1024.
Avoid: photorealism, visible face, skeletal fantasy cliche, bright colors, drawn weapon, action pose, cropped body, multiple creatures, text, watermark.
```

---

## 6. (참고) 광전사 스케일 기준 — 이미지 요청 아님

오너 3D 렌더링 작업물이 이 기준과 맞으면 몬스터와 크기가 정합된다.

- 인게임 영웅 = **2.0월드유닛** 높이 (512² 프레임, 캐릭터 실높이 ~350px 기준, PPU 256, 발 피벗 Bottom Center)
- 몬스터 체감 크기는 §4 표 참조 (예: Grave Brute는 영웅의 1.2배, 보스는 1.6배)
- 애니메이션 세트(데모 필수): Idle / Walk / Attack / Death — 기존 `BerserkerAnimationBuilder` 파이프라인 그대로 재사용 가능(같은 그리드 규격으로 주면 재슬라이스만 하면 됨)

### 6.1 광전사 8방향 Walk 재렌더 요청 스펙 (2026-07-11 오너 결정 — 납품·적용 완료)

> **완료**: 32프레임 @24fps 재렌더가 2026-07-11 같은 날 납품·적용되었고, 2026-07-12 광전사 애니메이션 풀 세트(Idle/Walk/Attack/Death/Q/E/R)가 오너 최종 수용됨 (`Docs/17` 기록). 아래 스펙은 이력 보존용.

2026-07-11 통합한 24프레임 납품본(`Unity_Walk_8Dir_24Frames`)의 Play Mode 실측 결과 두 가지 문제 확인 → **재렌더 결정**. 프레임 자체는 깨끗함(모션 블러/프레임 블렌딩/누끼 잔여물 없음 — 픽셀 분석으로 확인). 문제는 렌더 세팅 두 가지:

| 문제 | 원인 (측정값) | 요청 스펙 |
|---|---|---|
| 걷기만 뿌옇게 보임 | 카메라가 멀어서 몸통이 512 캔버스에 ~215px (2026-07-07 납품본은 ~313px) → PPU를 176으로 낮춰 월드 크기를 맞추면서 화면 확대율 ~1.45배 증가 | 카메라를 당겨 **몸통(정수리~지면) 310~330px** — PPU 256 복귀 |
| 재생 중 잔상(judder) | 24프레임 @ 18fps = 포즈당 55.6ms 유지 (이전 32 @ 24fps = 41.7ms) → 프레임 간 이동량 33% 증가 | **방향당 32프레임**, 재생 24fps — 보행 주기 1.33초 유지 |

원본 `.blend`(`warrior_unarmed_walk_retargeted_v2.blend`, 42프레임 @30fps 루프)가 납품 폴더에 있으므로 재출력만 하면 된다. 렌더 파이프라인에 복붙할 요청 블록:

```text
Re-render the 8-direction walk cycle (warrior_unarmed_walk_retargeted_v2.blend, source loop frames 1-42 @ 30fps) with everything identical to the Unity_Walk_8Dir_24Frames delivery EXCEPT the two changes below.

CHANGE 1 - framing (fixes blurriness in engine):
- Move the camera closer so the character's body height (top of head to the ground line, weapon excluded) is 310-330 px in the 512x512 canvas. The previous 24-frame delivery had only ~215 px.
- Keep the ground line on the SAME pixel row across all frames and all 8 directions, roughly 105-125 px above the bottom canvas edge.
- Nothing may clip the canvas in ANY frame of ANY direction - watch the axe head, which dips below the feet on some frames. If it cannot fit, keep the ground line consistent and reduce the scale slightly rather than letting anything clip.

CHANGE 2 - sampling (fixes ghosting/judder in playback):
- 32 frames per direction instead of 24, evenly sampled over the full 42-frame loop (same resampling rule as before, f00 = source frame 1.0). Recommended Unity playback: Samples 24 (exact period value is 23.41 fps; 24 keeps the 1.33 s stride cadence).

KEEP IDENTICAL to the previous delivery:
- 512x512 transparent PNG per frame, straight (non-premultiplied) alpha, clean anti-aliased edges, no white fringe, no ground shadow, no baked motion blur.
- Same camera elevation/angle, same lighting, same character look.
- Walk in place: forward root motion removed, vertical bob and lateral sway kept.
- Same folder layout and naming: individual_512/direction_XX_YYYdeg/walk_dXX_fNN.png (f00-f31), plus metadata.json (direction degrees, sample times, recommended fps) and an all-directions preview sheet. The 256 px variant is not needed.
- State the direction order explicitly in metadata.json. The 24-frame delivery was dir00..dir07 = SE, E, NE, N, NW, W, SW, S (45-degree counter-clockwise steps); keeping that order is preferred but not required - it will be verified frame by frame on receipt either way.
```

> **수령 후 처리(내 작업, 이번 24프레임 통합과 동일한 방식)**: 방향 매핑 육안 재검증 → 8×4/32프레임 시트(4096×2048) 합성 → 같은 파일 자리 교체(GUID 보존, controller/prefab 무수정) → `CharacterSheetSlicer` 상수를 8×4/32/PPU 256으로, `BerserkerAnimationBuilder.Walk8Fps`를 24로 복귀 → 지면선 재측정으로 발 피벗 갱신 → `Docs/17` 기록. 비압축 텍스처 메모리는 ~201MB → ~268MB로 되돌아감(2026-07-07에 오너 수용했던 수준).

---

## 7. 후순위 목록 (지금 안 뽑아도 되지만 잊지 않기 위해 기록)

| 항목 | 규격 | 비고 |
|---|---|---|
| 광전사 스킬 아이콘 4종 (기본/Q/E/R) | 128² 투명 PNG | 스킬바가 현재 텍스트 라벨 |
| 아이템 아이콘 ~12종 | 128² 투명 PNG | 기존 12아이템, 슬롯 UI가 현재 무아이콘 |
| 블롭 그림자 | 타원 PNG 1장 | 단순해서 내가 직접 생성 가능 |
| 보스 텔레그래프 마커 | 현 `AreaTelegraph` 사각 placeholder | 절차적 유지 가능, 급하지 않음 |
| 벽 앞면 타일 (B안) | 256² 벽 수직면 텍스처 + RuleTile 세팅 | 디아블로식 유사 입체 — A안 화면 확인 후 필요 시 |
| ja/zh 폰트 폴백 | - | 아트 아님, 로컬라이제이션 후속 |

---

## 8. 납품/수령 체크리스트 (내가 받으면 하는 일)

1. 수령 에셋 전부 `Docs/17_AI_GENERATED_ASSETS.md`에 생성 도구/날짜/프롬프트 기록 (Steam AI 고지)
2. 타일: 1024² 심리스 → 256px 16변형 슬라이스 → Tile 에셋 교체 (기존 Tile GUID 유지, 씬 재베이크 불필요)
3. 프롭: 누끼 확인(흰 테두리 프린지 주의 — 기존 파이프라인 이슈) → PPU 256, Pivot Bottom Center 임포트
4. 몬스터/보스: A-포즈 마스터는 애니메이션 파이프라인 입력으로 오너에게 반환; 최종 시트가 오면 슬라이스 → 클립 → `EnemyData` tint를 흰색으로 리셋
5. 웨이포인트 비석 2상태는 슬라이스 4 구현 시 꺼짐/켜짐 스프라이트로 연결

---

## 9. 마을 블록아웃 플레이스홀더 범례 (2026-07-14 추가)

`01_Town` 씬에 아트가 들어갈 자리를 색 박스로 미리 배치해뒀다(`AshenVeil > Setup > Build Town Scene`이 생성, `ArtPlaceholders` 루트 아래). **아트를 하나 납품할 때마다 "몇 번 항목"인지 말해주면, 해당 박스의 스프라이트만 교체한다** — 위치/크기는 이미 잡혀 있으므로 다른 작업이 필요 없다.

| 씬 오브젝트 이름 | 아트 항목 | 색 | 형태/크기(월드유닛) | 위치 |
|---|---|---|---|---|
| ~~`PH_2.5_Road`~~ | §2.5 자갈길 텍스처 | **납품 완료 2026-07-14** (TownRoad 타일 16변형, Road 타일맵 스탬프) | - | 광장→웨이스톤 (y=0) |
| `PH_3.2-3_Campfire` | §3.2-3 모닥불 | **납품 완료 2026-07-14** (Campfire.png 16프레임 애니메이션) | - | 광장 중앙 (-6, 1) |
| `PH_3.2-4_Tent_A/B/C` | §3.2-4 천막 | **납품 완료 2026-07-14** (Tent.png) | - | 캠프 클러스터 (A는 2026-07-15 오두막 자리 확보로 동쪽 이동) |
| `EmberkeeperHut` | 오두막 (2026-07-15 신규, 목록 외 납품) | **납품 완료** (구조물 밑선 피벗, 앞마당 보행 가능, 몸체만 차단) | - | 북서 (-12.8, 2.2 기준선) |
| `PH_3.2-5_Fence_A/B/C` | §3.2-5 울타리 | **납품 완료 2026-07-14** (Fence.png) | - | 캠프 북쪽 경계 |
| `PH_3.2-6_Crates_A/B` | §3.2-6 상자/통 | **납품 완료 2026-07-14** (CrateBarrel.png) | - | 천막 옆 |
| `PH_3.2-7_Lantern_A/B` | §3.2-7 랜턴 기둥 | **납품 완료 2026-07-14** (LanternPost.png) | - | 길가 1/3, 2/3 지점 |
| `Emberkeeper` | §3.2-1 잿불지기 NPC | **납품 완료 2026-07-15** (EmberWarden 96프레임 8fps 아이들, 12초 루프) | - | 광장 서쪽 (-10, 0) |
| `Waystone_To_Dungeon01` | §3.2-2 웨이스톤 포탈 | 파랑 | 1.8×2.6 | 동쪽 끝 (12, 0) |

### 교체 절차 (내 작업)

1. PNG 수령 → 누끼/프린지 확인 → PPU 256, Pivot Bottom Center로 임포트
2. 해당 플레이스홀더의 SpriteRenderer에 스프라이트 할당, **tint를 흰색으로**, scale을 1로 복원 (크기는 PPU가 결정)
3. `Docs/17`에 생성 기록 (Steam AI 고지)
4. 길(§2.5)만 예외: 텍스처를 타일로 슬라이스해서 Tilemap 교체 — 박스는 자리 표시용

### 참고

- 타일 텍스처(§2.1/2.2/2.4)는 씬에 자리 표시가 필요 없다 — 기존 Tile 에셋 내용만 교체(GUID 유지, 재베이크 불필요).
- 던전 프롭(§3.1 기둥/화로/뼈/잔해/항아리/석상/웨이포인트 비석/제단/차단막)의 블록아웃은 별도 패스로 `04_Test_Combat`에 배치 예정 — 마을 방식과 동일한 규칙을 쓴다.
- 마을 재빌드(메뉴 재실행)는 플레이스홀더 위치를 이 문서 기준으로 되돌린다. 에디터에서 손으로 위치를 옮겼다면 확정 좌표를 알려줄 것 — 빌더에 반영해서 재빌드에도 유지되게 한다.
