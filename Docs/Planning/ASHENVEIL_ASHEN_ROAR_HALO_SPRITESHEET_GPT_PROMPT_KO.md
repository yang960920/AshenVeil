# ASHENVEIL 잿빛 포효 — 6세트 완성 후광 스프라이트 시트 제작 프롬프트

이 파일을 GPT에 첨부해 아래 영문 프롬프트로 제작하세요. 완성한 잿빛 포효 장비 아이콘을 함께 첨부하면 에메랄드색과 금빛 강조의 통일에 도움이 됩니다. 제작 대상은 **캐릭터 뒤에서 몸을 감싸는 지속 후광 애니메이션 한 종류**입니다.

장비 아이콘의 64×64 규격과 달리, 후광은 몸 전체 크기로 표시되므로 **프레임 256×256, 총 32프레임, 8열×4행, 전체 2048×1024 RGBA PNG 한 장**으로 제작합니다. **16fps·2초 무한 반복**을 목표로 합니다. 방향 전환과 무관한 후광이므로 8방향 시트를 만들지 않습니다.

## 그대로 전달할 제작용 프롬프트

```text
Create one original production-ready animated VFX sprite sheet for the ASHENVEIL dark fantasy action RPG: Ashen Roar Full-Set Halo. This is the persistent body-surrounding halo awarded visually when all six pieces of a prestigious near-endgame equipment set are equipped. Produce a real sequential animation, not a grid of alternative designs or unrelated illustrations.

ART DIRECTION
Create a luxurious emerald-green spectral corona behind an unseen armored warrior. Form an open, upright, slightly irregular oval of curved spectral flame ribbons and rising ash-light wisps. The upper outline should suggest a regal crown of six broad fang-like flame crests, echoing the open-jaw and fang shapes of the Ashen Roar equipment. Keep these shapes magical and translucent, not physical horns or a solid metal crown. Use deep emerald outer ribbons, vivid green inner bands, small pale-jade light cores, and sparse warm antique-gold sparks that stay close to the ribbons. It must feel like concentrated endgame power: elegant, ominous, luminous, and clearly visible against a dark dungeon, without becoming a white explosion or a saturated neon cloud.

The center must remain transparent so the character's torso, face, weapon, and animation will stay readable. Put most brightness along the outer ribbons, especially the shoulders and upper crown. Fade the lower tips into a few small ash wisps near the unseen feet. This is a rear body halo, not a head-only ring, flat floor decal, rotating magic circle, shield bubble, damaging area indicator, attack burst, or full-screen effect. Do not include a character, body silhouette, equipment icon, floor, environment, shadow, letters, readable runes, symbols, labels, UI, border, or frame. If equipment references are attached, use them only to match the emerald, jade, antique-gold palette and dark fantasy material mood; never draw the equipment inside the halo.

EXACT FILE AND GRID
Return exactly ONE downloadable true-transparent RGBA PNG named VFX_AshenRoar_Halo_Loop32_8x4_256.png.
The actual PNG file and canvas must be exactly 2048 pixels wide by 1024 pixels high.
Divide it into exactly 8 columns and 4 rows of fixed 256-by-256-pixel cells, with no gutters, outer sheet padding, borders, labels, grid lines, or irregular packing.
There must be exactly 32 animation frames, one per cell. The first frame is the top-left cell. Read left to right across each row, then top to bottom: first row frames 00-07, second row 08-15, third row 16-23, fourth row 24-31. Do not draw these numbers in the image.
Every frame uses the exact same canvas, camera, anchor, overall scale, and registration. Never trim, auto-center, independently resize, or shift individual frames. No effect pixel may cross into another cell.

FIXED ANCHOR AND COMPOSITION
Within every 256-by-256 frame, the invisible character-foot anchor is at x=128, y=208 measured from the TOP-LEFT corner of the cell. This is x=128, y=48 measured from the BOTTOM-LEFT, equivalent to normalized Unity pivot (0.5, 0.1875). Do not draw an anchor marker.
Align the vertical halo axis to x=128. Center the upper body opening approximately around x=128, y=115 measured from the top. Let the crown extend upward and the lower wisps approach the foot anchor. Keep all nonzero-alpha effect pixels inside x=16..239 and y=16..239 of every cell, leaving at least 16 completely transparent pixels on all four sides. The glow must also respect this margin. Keep a broad clear central opening for the unseen torso; do not fill the center with opaque smoke. Keep the same body-scale registration in every frame.

ANIMATION: 32 FRAMES, 16 FPS, TWO-SECOND SEAMLESS LOOP
Show one continuous two-second cycle sampled at 32 equal time steps: frame i represents t=i/32 for i=0 through 31. Frame 31 must flow naturally into frame 00; do not duplicate frame 00 as the last frame, add a blank ending, fade the whole effect out, or reset the shape suddenly.
Keep the overall upright corona fixed in place. Animate the energy FLOW along its ribbons, slow upward curling at the outer flame tips, and a small number of gold-green motes following smooth closed paths near the outer contour. Use one gentle brightness breath over the full cycle: about 85 percent intensity at frame 00, gradually rising to full intensity near frame 16, then returning smoothly toward 85 percent as the loop closes. Keep the overall silhouette scale variation within about 3 percent. Brightness changes must be smooth, never flashing.
The crown crests should subtly flex with the circulating energy while preserving their count, position, and identity. Maintain consistent ribbon shapes and gradually evolving motion between neighboring frames. Do not rotate the entire oval, change the camera, alter the palette between frames, randomly redraw the flame pattern, or generate 32 nearly identical stills with no animation. Motes must fade in and out smoothly at their cycle boundaries instead of teleporting. There should be no start-up burst: this is an already-active continuous halo.

TRANSPARENCY AND RENDERING
Use true straight-alpha RGBA with alpha zero in all empty areas, including the central opening and cell margins. The preview background must not be baked into the PNG. Use colored semitransparent edge falloff that remains clean when composited over both dark and light backgrounds. No black matte, white fringe, painted checkerboard, opaque rectangular glow, gray background, or premultiplied dark edge. Bright highlights should stay colored jade-green rather than blowing out to white. Use crisp readable flame ribbons with soft alpha falloff, not a blocky 64-pixel inventory-icon treatment.

DELIVERY CHECK
Verify the actual file is 2048 by 1024 pixels, has RGBA transparency, and contains exactly 32 correctly aligned 256-by-256 frames in the specified order. The 32 frames must form a smoothly looping animation at 16 fps with a fixed foot anchor. Return only the final PNG, not a GIF, video, alternate design, larger master, reference character, preview montage, or second sprite sheet. If the required dimensions or animation consistency cannot be produced, state that limitation rather than claiming a nonconforming image is ready for use.
```

## Unity 수령 후 적용 기준

아래는 후광 이미지가 도착한 뒤 적용할 설정과 연결 방향이며, 후광 런타임 구현이 완료됐다는 의미는 아닙니다.

- Texture Type: `Sprite (2D and UI)`, Sprite Mode: `Multiple`.
- 고정 셀 `256×256`으로 32개 슬라이스. 이름은 `AshenRoar_Halo_00`~`AshenRoar_Halo_31`, 순서는 시트 좌상단부터 행 우선.
- 모든 프레임 공통 Pivot: `(0.5, 0.1875)`. `Pixels Per Unit: 128`은 초기 제안값으로, 프레임 전체가 2×2 월드 유닛이 됩니다. 실제 캐릭터 발 위치와 시각 크기를 보고 최종 조정합니다.
- `Bilinear`, `Clamp`, `Alpha Is Transparency: On`, `Mip Maps: Off`, `Read/Write: Off`, `Compression: None`, `Max Size: 2048`, `Mesh Type: Full Rect`, 물리 모양 생성 불필요.
- 클립 `16fps`, `Loop Time: On`. 플레이어 발 기준 자식 오브젝트의 `SpriteRenderer`로 표시하고 기존 캐릭터 Animator는 교체하지 않습니다.
- 후광은 플레이어와 같은 정렬 체계에서 캐릭터 뒤에 두고, 벽 가림과 적의 공격 예고 표시를 실제 던전에서 확인합니다.
- 서로 다른 세트 6부위 착용 시 활성화하고, 5부위 이하·사망·캐릭터 전환 시 비활성화하는 방향입니다. 새 능력치나 피해 판정은 추가하지 않습니다.
- 렌더러와 애니메이션 오브젝트는 한 번 생성해 재사용합니다. 매 프레임 인벤토리 전체 검사나 `Instantiate/Destroy`를 하지 않습니다.

프레임 해상도와 PPU는 후광용 제안입니다. 확인한 현재 광전사 Idle은 프레임 512×512, PPU 256이며, 그 실제 발 Pivot을 후광에 그대로 복사하는 대신 두 오브젝트의 발 기준을 맞춥니다. 생성 결과의 루프 연속성·투명도·정렬·전투 시야 방해 여부는 수령 후 검증합니다.
