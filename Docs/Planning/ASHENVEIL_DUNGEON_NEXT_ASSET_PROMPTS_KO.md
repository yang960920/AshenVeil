# ASHENVEIL 던전 다음 에셋 제작 프롬프트

기준 폴더: `C:\Users\YangHyeonJoon\Downloads\NEW_Dengeon Asset`

이 문서는 현재 보유한 던전 에셋을 검수한 뒤, 첫 번째 교체 던전 씬을 모듈 방식으로 완성하는 데 부족한 항목만 우선순위대로 정리한 제작 큐입니다. 각 영문 코드 블록은 서로 독립적입니다. ChatGPT 이미지 생성 화면에서 안내된 참고 이미지만 첨부하고 코드 블록 하나만 복사해 사용합니다.

## 1. 현재 세트 판정

### 이미 충분한 항목

- 기본 바닥 1종
- 뒷벽 1종, 옆벽 1종, 낮은 전경 가림벽 1종
- 부서진 출입구 아치 1종
- 화로, 종유석, 낮은 돌무더기 각 1종
- 대표 장식용 무너진 아치 잔해 1종

이 구성만으로 작은 분위기 검증용 전투실은 만들 수 있습니다.

### 첫 교체 씬 전에 반드시 필요한 항목

1. 기존 바닥의 완전한 이음선 보정
2. 반복 무늬를 줄일 두 번째 바닥 변형
3. 현재 폴더에서 누락된 부서진 기둥
4. 반대 방향 옆벽
5. 안쪽 모서리, 바깥쪽 모서리, 벽 끝마감

이 부품들이 없으면 벽을 겹쳐 숨겨야 하므로 방이 다시 네모나게 보이거나 접합부가 눈에 띕니다. 특히 현재 옆벽을 단순 좌우 반전하면 돌의 조명 방향까지 반전되어 부자연스럽습니다.

### 첫 씬 검증 뒤 필요한 변형

- 자연 동굴 비중이 높은 뒷벽 2번
- 전투 시야를 덜 가리는 낮은 전경 벽 2번
- 낮은 종유석 2번과 돌무더기 2번
- 온전한 출입구, 뼈·항아리·제단·신단·보스 관문

마지막 항목들은 기존 통합 문서 `ASHENVEIL_DUNGEON_VISION_HUD_AI_PROMPTS_EN.md`에도 준비되어 있습니다.

## 2. 공통 제작 규칙

- 아래 번호대로 한 장씩 생성하고 검수합니다.
- 참고 이미지를 여러 장 붙이라는 항목만 여러 장을 첨부합니다.
- 투명 에셋은 검은색 배경 그림이 아니라 실제 알파 투명 PNG여야 합니다.
- 카메라, 픽셀 밀도, 물체 크기, 좌상단 조명은 첨부한 승인 에셋과 일치해야 합니다.
- 벽과 소품에는 바닥 평면이나 넓은 바닥 그림자를 합성하지 않습니다.
- 주황 균열광은 모든 에셋에 강하게 넣지 않습니다. 일반 연결 부품은 무발광 또는 매우 약한 균열만 사용합니다.
- 상용 게임의 고유 문양, UI, 캐릭터, 로고를 복제하지 않습니다.
- 생성 후 Unity용 최종 규격화와 크기 조정은 코드 및 임포트 설정에서 할 수 있지만, 카메라 각도와 실루엣 불일치는 코드로 고칠 수 없습니다.

---

## 3. P0 — 첫 교체 씬 필수 제작

### 01. `ENV_DungeonFloor_Master_01_SeamFix.png`

**한글 용도:** 현재 바닥 원본의 좌우·상하 이음선을 제거하는 교정본입니다. 새 디자인을 만들지 말고 기존 질감을 유지해야 합니다.

**첨부 이미지:** `01_Environment_Core/ENV_DungeonFloor_Master_01.png` 한 장

**생성 후 확인:** 결과 이미지를 2×2로 붙였을 때 가로와 세로 경계가 모두 보이지 않아야 합니다. 승인 후 기존 파일을 대체할 최종본으로 사용합니다.

```text
Edit the attached approved ASHENVEIL dungeon-floor texture into a production-ready seamless tile. Preserve its exact dark fractured basalt material, stone scale, subdued ash deposits, restrained warm mineral specks, neutral color balance, and straight top-down orthographic view. Remove every visible left-to-right and top-to-bottom seam so all four edges wrap perfectly. Redistribute any unique large stones or recognizable clusters that would expose repetition, while keeping the center visually quiet for combat readability. Keep lighting flat and direction-neutral. Output only the square floor texture, edge to edge. No perspective, no wall, no object, no character, no border, no vignette, no directional shadow, no text, no watermark. Square 1024x1024 opaque PNG.
```

### 02. `ENV_DungeonFloor_Master_02.png`

**한글 용도:** 같은 재질이지만 돌 배치가 다른 두 번째 바닥입니다. 첫 바닥과 섞어 반복 패턴을 줄입니다.

**첨부 이미지:** 승인된 `ENV_DungeonFloor_Master_01_SeamFix.png` 한 장

```text
Create a second production floor tile that is fully compatible with the attached approved ASHENVEIL seamless dungeon-floor texture. Match the exact top-down orthographic camera, stone scale, pixel density, palette, roughness, and edge colors, but use a genuinely different arrangement of fractured basalt slabs, small gravel, and faint ash deposits. The new image must tile seamlessly on all four edges by itself and must also blend naturally beside the reference tile. Avoid any large landmark stone, circular motif, obvious diagonal line, bright crack, or repeated center feature. Keep the surface dark and direction-neutral for action-RPG combat readability. Output only the square floor texture, edge to edge. No perspective, no wall, no object, no character, no border, no vignette, no directional shadow, no text, no watermark. Square 1024x1024 opaque PNG.
```

### 03. `ENV_Pillar_Broken_01.png`

**한글 용도:** 현재 폴더에서 빠진 실제 충돌 장애물입니다. 전투실의 시야와 이동 경로를 나눕니다.

**첨부 이미지:** `ENV_BackWall_Segment_01.png`와 `ENV_DoorArch_Broken_01.png` 두 장

```text
Using the two attached approved ASHENVEIL environment assets only as material, camera, scale, and lighting references, create one isolated broken load-bearing dungeon pillar. Use a compact square blackened-basalt core, chipped layered masonry, scorched iron braces, sparse worn brass inlay, deep age cracks, and gray ash on ledges. The upper third is jaggedly broken, and the base forms a compact clearly readable collision footprint. Match the exact fixed high-angle three-quarter top-down camera tilted approximately 40 degrees, pixel density, and upper-left lighting of the references. Place the base at bottom center and show the entire object with comfortable transparent margin. Actual transparent alpha background; black or checkerboard background is not acceptable. No ground plane, no baked ground shadow, no fire, no large orange glow, no character, no readable symbol, no text, no watermark. Square 1024x1024 transparent PNG.
```

### 04. `ENV_SideWall_Segment_Opposite_01.png`

**한글 용도:** 기존 옆벽과 반대 대각선 방향을 담당하는 별도 에셋입니다. 기존 이미지를 좌우 반전해서 사용하지 않습니다.

**첨부 이미지:** `ENV_SideWall_Segment_01.png`와 `ENV_BackWall_Segment_01.png` 두 장

```text
Create the opposite-orientation companion to the attached approved ASHENVEIL side-wall segment. It must turn in the opposite diagonal screen direction, but it must be newly rendered rather than horizontally mirrored: preserve the same world-space upper-left lighting, matching camera, pixel density, ground-contact height, blackened basalt material, sparse ancient masonry, and restrained worn brass details. Use a different but compatible rock rhythm with simple overlap-safe ends and a continuous clear walkable-floor boundary. Keep orange fissures extremely sparse and dim. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees. Show the entire modular wall segment with actual transparent alpha background. No ground plane, no props, no doorway, no baked cast shadow, no text, no runes, no watermark. Square 1024x1024 transparent PNG.
```

### 05. `ENV_WallCorner_Inner_01.png`

**한글 용도:** 복도와 방이 안쪽으로 꺾이는 오목한 90도 접합부입니다. 두 벽이 자연스럽게 만나는 전용 부품입니다.

**첨부 이미지:** `ENV_BackWall_Segment_01.png`, `ENV_SideWall_Segment_01.png`, `ENV_SideWall_Segment_Opposite_01.png` 세 장

```text
Using the attached approved ASHENVEIL wall assets as strict production references, create one isolated modular inner 90-degree concave wall-corner connector. The two short arms must meet cleanly around a readable inside corner while leaving the adjacent walkable floor open. Match the exact camera, pixel density, ground-contact height, upper-left lighting, blackened fractured basalt, sparse ruined masonry, gray ash, and restrained worn brass remnants. Both outer ends must be simple and overlap-safe so they can connect to the straight wall sprites. Keep the silhouette low enough for combat readability and use no prominent landmark pillar. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees. Actual transparent alpha background, entire connector visible. No full room, no floor plane, no props, no doorway, no baked ground shadow, no text, no runes, no watermark. Square 1024x1024 transparent PNG.
```

### 06. `ENV_WallCorner_Outer_01.png`

**한글 용도:** 벽이 바깥쪽으로 돌출되어 꺾이는 볼록한 90도 모서리입니다. 직선 벽만 이어지는 네모난 인상을 줄입니다.

**첨부 이미지:** `ENV_BackWall_Segment_01.png`, `ENV_SideWall_Segment_01.png`, `ENV_SideWall_Segment_Opposite_01.png` 세 장

```text
Using the attached approved ASHENVEIL wall assets as strict production references, create one isolated modular outer 90-degree convex wall-corner connector. Form a clear projecting broken-rock corner with two short compatible wall arms and a compact collision silhouette. Match the exact camera, pixel density, ground-contact height, upper-left lighting, blackened fractured basalt, sparse ruined masonry, gray ash, and restrained worn brass remnants. Both ends must remain simple and overlap-safe for connection to straight wall sprites. Avoid a large central pillar and keep orange fissures minimal. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees. Actual transparent alpha background, entire connector visible. No full room, no floor plane, no props, no doorway, no baked ground shadow, no text, no runes, no watermark. Square 1024x1024 transparent PNG.
```

### 07. `ENV_Wall_EndCap_01.png`

**한글 용도:** 벽이 끊기는 지점의 단면을 자연스럽게 닫는 짧은 끝마감입니다. 출입구 옆이나 붕괴 구역에 사용합니다.

**첨부 이미지:** `ENV_BackWall_Segment_01.png`와 `ENV_SideWall_Segment_01.png` 두 장

```text
Using the attached approved ASHENVEIL wall assets as strict production references, create one isolated short wall end-cap module. One side must have a simple overlap-safe connection edge compatible with the straight wall, while the exposed terminating side ends in a believable jagged broken-basalt face with a few low rubble fragments at its base. Match the exact camera, pixel density, ground-contact height, upper-left lighting, material palette, and restrained ancient brass remnants. Keep the module compact and visually subordinate so it can be reused frequently. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees. Actual transparent alpha background, entire object visible. No full wall, no floor plane, no prop, no doorway, no baked ground shadow, no bright glow, no text, no runes, no watermark. Square 1024x1024 transparent PNG.
```

---

## 4. P1 — 첫 씬의 반복 감소용 다음 제작

P0 일곱 장을 먼저 검수한 다음 아래 항목을 생성합니다.

### 08. `ENV_BackWall_Segment_02.png`

**한글 용도:** 기존 뒷벽보다 인공 석조 흔적이 적은 자연 동굴형 변형입니다.

**첨부 이미지:** `ENV_BackWall_Segment_01.png` 한 장

```text
Create a production variant of the attached approved ASHENVEIL far-wall asset. Keep the exact camera, pixel density, lighting direction, palette, scale, and ground-contact height. Make this version predominantly natural fractured basalt cave rock with much less fitted masonry and no central architectural landmark. Preserve an irregular upper ledge, a deep readable vertical face, simple overlap-safe broken ends, and a clear bottom contact line. Add restrained ash deposits and only one tiny worn brass remnant. Keep orange fissures absent or extremely dim. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees, actual transparent alpha background, no doorway, no props, no ground plane, no baked cast shadow, no text, no runes, no watermark. Wide 2048x1024 transparent PNG.
```

### 09. `ENV_ForegroundOccluder_02.png`

**한글 용도:** 몬스터와 공격 예고를 덜 가리는 낮은 전투용 전경 벽입니다.

**첨부 이미지:** `ENV_ForegroundOccluder_01.png` 한 장

```text
Create a production variant of the attached approved ASHENVEIL foreground-occluder asset. Keep the exact camera, pixel density, lighting direction, palette, scale, and ground-contact height. Make a lower, flatter broken basalt ridge intended for combat-heavy rooms, with only two modest rock teeth near the outer thirds and a wide low center that does not hide enemies or telegraphs. Change the silhouette from the first version while retaining simple overlap-safe ends. Use no prominent central pillar and keep orange fissures extremely sparse. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees, actual transparent alpha background, no floor, no characters, no props, no baked shadow, no text, no watermark. Wide 2048x1024 transparent PNG.
```

### 10. `ENV_StalagmiteCluster_02.png`

**한글 용도:** 높은 돌기 없이 넓고 낮게 퍼져 적을 가리지 않는 자연 장애물 변형입니다.

**첨부 이미지:** `ENV_StalagmiteCluster_01.png` 한 장

```text
Create a production variant of the attached approved ASHENVEIL stalagmite-cluster asset. Keep the exact camera, pixel density, lighting direction, palette, scale, and ground-contact height. Make a broad low cluster of seven uneven fractured basalt formations with no tall central spike; the highest point should sit off-center and remain below half the canvas height. Use ash-gray mineral buildup and subtle damp highlights with no magical glow and no orange lava-like cracks. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees, readable low collision footprint, actual transparent alpha background, no ground plane, no baked shadow, no text, no watermark. Square 1024x1024 transparent PNG.
```

### 11. `ENV_RubbleCluster_02.png`

**한글 용도:** 석관 판재와 건축 잔해가 섞인 낮은 장례 구역 장식입니다.

**첨부 이미지:** `ENV_RubbleCluster_01.png`와 `ENV_RubbleHero_CollapsedArch_01.png` 두 장

```text
Create a production variant compatible with the attached approved ASHENVEIL rubble assets. Keep the exact camera, pixel density, lighting direction, palette, scale, and ground-contact height. Build one low pile from two broken coffin-stone slabs, fractured basalt masonry, gray ash, and one bent scorched-iron strap. Use no intact coffin and no remains. Change the silhouette substantially while keeping it low enough not to hide enemies or attack telegraphs. Use no glowing cracks. Fixed high-angle three-quarter top-down camera tilted approximately 40 degrees, actual transparent alpha background, no ground plane, no baked shadow, no readable carving, no text, no watermark. Square 1024x1024 transparent PNG.
```

---

## 5. 생성 결과 공통 검수표

- [ ] 지정된 파일명으로 저장했는가
- [ ] 카메라 각도와 좌상단 조명이 기존 승인본과 같은가
- [ ] 물체가 잘리지 않고 전체가 들어왔는가
- [ ] 투명 PNG가 실제 알파를 가지며 검은 배경이 굳어 있지 않은가
- [ ] 벽의 바닥 접촉 높이와 픽셀 밀도가 기존 세트와 맞는가
- [ ] 연결부 끝이 단순해 서로 겹쳐 배치할 수 있는가
- [ ] 바닥은 2×2 반복에서 가로·세로 이음선이 보이지 않는가
- [ ] 큰 고유 랜드마크나 강한 주황 균열이 반복 부품마다 생기지 않았는가
- [ ] 캐릭터, UI, 글자, 워터마크, 넓은 바닥 그림자가 없는가

## 6. Unity에서 아트 생성 없이 처리할 항목

다음은 이미지 생성으로 만들지 않습니다.

- 시야 제한과 미탐색 영역: 조명·마스크·셰이더 또는 렌더 텍스처로 처리
- 플레이어가 전경 벽 뒤에 들어갈 때의 페이드: 스크립트와 머티리얼로 처리
- 바닥의 불규칙한 방 모양: Tilemap 또는 폴리곤 마스크와 벽 배치로 처리
- 충돌 영역: 수동 `Collider2D`
- 벽 그림자: 수동 `ShadowCaster2D`
- 화로 불꽃, 연기, 빛 번짐: VFX와 `Light2D`
- 미니맵 선과 탐색 표시: 런타임 데이터로 생성

이 구분을 지켜야 AI 이미지에 충돌, 시야, 조명 효과가 구워져 들어가는 문제를 막을 수 있습니다.
