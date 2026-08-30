# ASHENVEIL 장비 아이콘 GPT Work 64×64 직접 제작 프롬프트

작성일: 2026-08-30  
대상: ChatGPT 웹사이트 `Work` 모드의 이미지 생성  
현재 인벤토리 규격: `72×72` UI 슬롯, 실제 아이콘 표시 영역 약 `64×64` UI px  
제작·Unity 적용 규격: `64×64` RGBA PNG  
제작 대상: 현재 프로젝트에 등록된 장비 12종

## 1. 권장 사용 방법

이 작업은 참고 이미지와 규격 문서를 유지하면서 12개의 파일을 같은 미술 방향으로 완성해야 하므로 `Chat`보다 `Work` 모드를 권장한다.

1. 새 Work 작업을 만들고 이 문서를 첨부한다.
2. 현재 인벤토리 스크린샷과 아래 HUD 팔레트 참고 이미지를 함께 첨부한다.
   - `Assets/_Project/Art/UI/HUDRework/Incoming/UI_HUD_Plinth_NoPotion_01.png`
3. “이 문서의 공통 규격을 고정하고 1번부터 12번까지 순서대로 모두 생성해 주세요”라고 요청한다.
4. 1번을 만든 직후 승인 대기 없이 2번으로 넘어가고, 같은 방식으로 12번까지 계속한다. 한 번에 합쳐 만들지 않고 매 단계에서 개별 PNG 한 장만 출력한다.
5. 첫 번째 64×64 아이콘의 구도·재질·픽셀 밀도를 작업 내부 기준으로 유지해 이후 11개에 동일하게 적용한다.
6. 아이콘은 장비당 정확히 한 번, 한 장만 생성한다. 대체 시안, 두 번째 디자인, 원본·최종본 쌍, 스프라이트 시트는 만들지 않는다.
7. GPT가 처음부터 정확한 `64×64` RGBA PNG를 출력하게 한다. 큰 이미지를 만든 뒤 축소하지 않는다.
8. 각 결과를 매핑 표의 영문 파일명으로 저장하고 곧바로 다음 번호를 생성한다. 이미지 안에는 파일명이나 아이템 이름을 그리지 않는다.
9. 12개 파일 생성이 모두 끝난 뒤에만 작업을 종료한다.

처음 보낼 짧은 지시문:

```text
Read the attached ASHENVEIL equipment-icon prompt document and treat its common production rules as locked art direction for this entire Work task. Use the attached inventory screenshot only for slot scale and readability, and use the attached ASHENVEIL HUD image only for palette, material, contrast, and lighting. Generate prompts 1 through 12 sequentially in numbered order. For each numbered item, return exactly one downloadable 64×64 true transparent RGBA PNG whose actual canvas and file dimensions are 64 by 64 pixels, then immediately continue to the next numbered item without waiting for approval. Finish all twelve items before stopping. Do not generate a larger master, a second design, alternatives, variations, a resized duplicate, or a contact sheet. Do not place any text, letters, numbers, symbols, logo, item name, border, frame, checkerboard, or background inside the image.
```

## 2. 모든 아이콘에 고정할 공통 규격

- 제작 파일과 Unity 적용 파일은 동일한 단일 `64×64` RGBA PNG
- 캔버스와 실제 파일 크기가 정확히 `64×64`여야 하며 더 큰 해상도 파일을 별도로 만들지 않음
- 장비당 한 이미지와 한 파일만 존재함. 대체 시안이나 원본·최종본 쌍을 생성하지 않음
- 모서리와 빈 공간은 alpha 0인 진짜 투명 배경. 체크무늬를 이미지에 그려 넣는 가짜 투명 배경 금지
- 한 캔버스에 정확히 장비 아이콘 한 개만 배치
- 장비 본체와 밀착 효과의 가장 긴 경계는 약 `54~56px`로 통일
- 강하게 보이는 장비 픽셀 기준 사방 최소 `3~5px` 투명 여백을 유지하고 어느 부분도 잘리지 않음
- 무기는 좌하단에서 우상단으로 향하는 동일한 대각선 구도
- 갑옷·장갑·장화·부적·반지는 정면에 가까운 동일한 약한 3/4 구도
- 카메라 거리, 피사체 크기, 좌상단 냉색광, 우하단 깊은 그림자를 전 세트에 고정
- 1픽셀보다 얇은 홈, 실밥, 체인 고리, 입자와 장식 금지. 굵고 단순한 실루엣과 2픽셀 이상 폭의 핵심 재질 구분을 우선
- 외곽 알파 안티앨리어싱은 1픽셀 이내로 깨끗하게 유지하며 가장자리 밖의 고립된 반투명 픽셀 금지
- 장비 외곽의 흰색 halo, 서리처럼 보이는 fringe, 둥근 잔여 픽셀과 거친 누끼 테두리 금지
- 검게 그을린 철, 낡은 가죽, 재, 뼈, 절제된 황동, 잿불 주황, 장막 보라를 사용
- 희귀도는 인벤토리 슬롯 테두리에서 표시하므로 아이콘 자체에 색 테두리나 큰 후광을 넣지 않음
- `Common`은 무발광, `Magic`은 한 가지 절제된 내부 발광, `Rare`는 더 정교한 재질과 두 가지 이하의 작은 강조, `Relic`은 독특한 실루엣과 강하지만 장비에 밀착된 핵심 발광으로 구별
- 프레임, 버튼판, 카드, 배경 장면, 바닥, 받침대, 큰 원형 오라, 외곽 사각 그림자 금지
- 아이템 이름, 설명, 숫자, 문자, 알파벳, 한글, 한자, 읽을 수 있는 룬, 로고, 워터마크 금지
- 특정 상용 게임의 아이콘·UI·로고를 복제하지 않고 ASHENVEIL 고유 디자인으로 제작

## 3. 파일 매핑

| 번호 | 현재 ItemData | 슬롯 | 희귀도 | 단일 64×64 파일 |
|---:|---|---|---|---|
| 1 | `Item_AshPracticeBlade.asset` | Weapon | Common | `UI_EquipmentIcon_Weapon_AshPracticeBlade_01.png` |
| 2 | `Item_CinderhideVest.asset` | Armor | Common | `UI_EquipmentIcon_Armor_CinderhideVest_01.png` |
| 3 | `Item_WanderersBoots.asset` | Boots | Common | `UI_EquipmentIcon_Boots_WanderersBoots_01.png` |
| 4 | `Item_EmberforgedBlade.asset` | Weapon | Magic | `UI_EquipmentIcon_Weapon_EmberforgedBlade_01.png` |
| 5 | `Item_VeilstitchedCloak.asset` | Armor | Magic | `UI_EquipmentIcon_Armor_VeilstitchedCloak_01.png` |
| 6 | `Item_GravewalkerBoots.asset` | Boots | Magic | `UI_EquipmentIcon_Boots_GravewalkerBoots_01.png` |
| 7 | `Item_AshenKnuckles.asset` | Gloves | Magic | `UI_EquipmentIcon_Gloves_AshenKnuckles_01.png` |
| 8 | `Item_PyrewardenEdge.asset` | Weapon | Rare | `UI_EquipmentIcon_Weapon_PyrewardenEdge_01.png` |
| 9 | `Item_HollowboneAmulet.asset` | Amulet | Rare | `UI_EquipmentIcon_Amulet_HollowboneAmulet_01.png` |
| 10 | `Item_CharredSealRing.asset` | Ring | Rare | `UI_EquipmentIcon_Ring_CharredSealRing_01.png` |
| 11 | `Item_HeartOfTheVeil.asset` | Amulet | Relic | `UI_EquipmentIcon_Amulet_HeartOfTheVeil_01.png` |
| 12 | `Item_KingsbaneEmber.asset` | Ring | Relic | `UI_EquipmentIcon_Ring_KingsbaneEmber_01.png` |

현재 데모 장비 슬롯에는 Gloves 아이템이 1종뿐이며, 추가 클래스나 데모 범위 밖 장비는 이 문서에서 만들지 않는다.

## 4. 장비별 생성 프롬프트

### 4.1 잿빛 수련검 — Ash Practice Blade

저장 파일명: `UI_EquipmentIcon_Weapon_AshPracticeBlade_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Ash Practice Blade, a Common one-handed weapon. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one modest, worn iron training sword with a slightly chipped straight blade, a plain dark-leather grip, a small dull-brass crossguard, and dry ash dust caught along the edge. No magical glow. Keep the silhouette simple, practical, and less impressive than every higher-rarity weapon. Present the sword in the locked set composition, diagonally from lower left to upper right, centered, with the complete object and any tight particles occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. The camera distance, weak three-quarter product view, cool upper-left light, and deep lower-right shadow must match the rest of this equipment-icon set. It must remain recognizable at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No environment, floor, pedestal, border, frame, button plate, rarity-colored outline, large aura, text, item name, letters, numbers, readable runes, logo, watermark, contact sheet, extra weapon, hand, or character.
```

### 4.2 잿불가죽 조끼 — Cinderhide Vest

저장 파일명: `UI_EquipmentIcon_Armor_CinderhideVest_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Cinderhide Vest, a Common body-armor item. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one sleeveless, heat-cured dark hide vest with a broad chest silhouette, rough overlapping leather panels, simple iron buckles, soot-dark edges, and restrained worn-brass rivets. The leather should look hardened above cinder pits, but there is no active flame and no magical glow. Present it alone in a near-front, weak three-quarter product view, centered and vertically balanced, with the complete item occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. It must read clearly as torso armor at 64 by 64 pixels and remain visibly plainer than higher-rarity armor. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No mannequin, body, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.3 방랑자의 장화 — Wanderer's Boots

저장 파일명: `UI_EquipmentIcon_Boots_WanderersBoots_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Wanderer's Boots, a Common pair of boots. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one matched pair of well-worn ankle-high travel boots as a single equipment item, one boot slightly forward and the other slightly behind, with cracked dark-brown leather, wrapped cloth at the ankles, repaired soles, dull iron buckles, road dust, and ash. No magical glow. Use a compact, bold boot silhouette, near-front weak three-quarter product view, centered, with both boots together occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. The pair must remain recognizable at 64 by 64 pixels and must look ordinary but durable. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No legs, feet, character, environment, floor, pedestal, border, frame, button plate, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.4 잉걸불로 벼린 검 — Emberforged Blade

저장 파일명: `UI_EquipmentIcon_Weapon_EmberforgedBlade_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Emberforged Blade, a Magic one-handed weapon. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one blackened forged-steel sword with a broader leaf-shaped blade than the Ash Practice Blade, a heavy charcoal grip, a compact worn-brass guard, and one restrained orange ember seam glowing from inside the metal near the cutting edge. Add only a few tiny embers tightly attached to the blade; no surrounding halo. Present the sword in the locked set composition, diagonally from lower left to upper right, centered, with the complete object and tight effect occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the same camera distance, weak three-quarter product view, cool upper-left light, and deep lower-right shadow used across every weapon icon. The broad blade and internal ember seam must distinguish it from the plain practice sword at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, item name, letters, numbers, readable runes, logo, watermark, contact sheet, extra weapon, hand, or character.
```

### 4.5 장막실 망토 — Veilstitched Cloak

저장 파일명: `UI_EquipmentIcon_Armor_VeilstitchedCloak_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Veilstitched Cloak, a Magic body-armor item. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one hooded charcoal-gray cloak displayed alone, with a strong triangular hanging silhouette, layered weathered cloth, blackened iron shoulder clasps, frayed lower edges, and a few thin violet seams that look woven into the fabric. The seams are abstract thread patterns, never letters or readable runes, and emit only a restrained internal veil-violet glow. Present it in a near-front weak three-quarter product view, centered, with the complete cloak occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. It must remain readable as a cloak and clearly different from the leather vest at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No wearer, mannequin, face, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.6 무덤길 장화 — Gravewalker Boots

저장 파일명: `UI_EquipmentIcon_Boots_GravewalkerBoots_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Gravewalker Boots, a Magic pair of boots. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one matched pair of tall funerary boots as a single equipment item, one slightly forward and one slightly behind, with near-black leather, segmented iron shin plates, pale bone heel guards, ash packed into the seams, and one faint cold gray-violet mist held tightly around the soles. The silhouette must be taller, armored, and more ominous than Wanderer's Boots. Use a near-front weak three-quarter product view, centered, with both boots and their tight effect occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. The pair must remain recognizable at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No legs, feet, character, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.7 잿빛 너클 — Ashen Knuckles

저장 파일명: `UI_EquipmentIcon_Gloves_AshenKnuckles_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Ashen Knuckles, a Magic pair of combat gauntlets. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one matched pair of brutal fist gauntlets as a single equipment item, both clenched and angled slightly inward, with thick black-iron knuckle plates, worn leather wrist wraps, blunt chipped studs, caked gray ash, and a restrained ember-red glow leaking from one narrow seam per fist. Keep the paired silhouette compact and heavy so it instantly reads as gloves rather than loose rocks at 64 by 64 pixels. Use a near-front weak three-quarter product view, centered, with the complete pair and tight effect occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No hands, arms, character, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.8 화장불 파수꾼의 날 — Pyrewarden Edge

저장 파일명: `UI_EquipmentIcon_Weapon_PyrewardenEdge_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Pyrewarden Edge, a Rare one-handed weapon carried by wardens of the great pyres. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one authoritative black-steel warden sword with a long tapered blade, a distinctive hooked back edge near the tip, a broad weathered-brass flame-shaped guard, a dark red leather grip, and two controlled orange ember channels inside the blade. Add a small crown of tight sparks near the guard only; no external halo. Present the sword in the locked set composition, diagonally from lower left to upper right, centered, with the complete object and tight effect occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the same camera distance, weak three-quarter product view, cool upper-left light, and deep lower-right shadow used across all weapon icons. Its hooked profile and brass guard must distinguish it from both Ash Practice Blade and Emberforged Blade at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, item name, letters, numbers, readable runes, logo, watermark, contact sheet, extra weapon, hand, or character.
```

### 4.9 공허뼈 부적 — Hollowbone Amulet

저장 파일명: `UI_EquipmentIcon_Amulet_HollowboneAmulet_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Hollowbone Amulet, a Rare amulet carved from whispering bone. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one complete amulet with a short dark iron chain forming a clear inverted loop and a large central pendant carved from aged ivory bone. The pendant has a bold hollow oval opening, three uneven bone prongs, hairline charcoal cracks, two tiny worn-brass bindings, and a very restrained cold violet shadow visible only inside the hollow. The bone opening must be the instantly recognizable silhouette feature at 64 by 64 pixels. Use a near-front weak three-quarter product view, centered, with the chain and pendant together occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No skull, readable carving, text, letters, numbers, runes, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, logo, watermark, or contact sheet.
```

### 4.10 그을린 인장 반지 — Charred Seal Ring

저장 파일명: `UI_EquipmentIcon_Ring_CharredSealRing_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Charred Seal Ring, a Rare signet ring whose original seal has burned away. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one thick blackened signet ring at a near-front weak three-quarter angle, with a broad cracked seal face, warped worn-brass edges, charcoal deposits, one small broken red wax remnant fused to the side, and two tiny dormant ember pinpoints in deep cracks. The seal face is deliberately erased and contains no emblem, letter, number, crest, or readable symbol. Keep the circular band opening and broad signet top unmistakable at 64 by 64 pixels. Center the complete ring at the locked camera distance, occupying about 54 to 56 pixels along its longest visible dimension within the 64×64 canvas with 3 to 5 fully transparent pixels of safe margin, cool upper-left light, and deep lower-right shadow. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No hand, finger, jewelry box, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

### 4.11 장막의 심장 — Heart of the Veil

저장 파일명: `UI_EquipmentIcon_Amulet_HeartOfTheVeil_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Heart of the Veil, a Relic amulet made from a living shard of the Veil. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one complete amulet with a short broken-black chain and a large asymmetrical heart-shaped crystal pendant held inside a cracked black-iron cage. The crystal has a deep violet outer body, a narrow ember-red inner pulse, one pale ash fissure, and a subtle organic beat suggested by two tight concentric highlights contained inside the gem. Give it a unique heavy heart silhouette but keep all glow close to the pendant with no large halo. Use a near-front weak three-quarter product view, centered, with chain, cage, crystal, and tight effect occupying about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, and deep lower-right shadow used across the set. It must remain unmistakable at 64 by 64 pixels. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No anatomical gore, readable inscription, text, letters, numbers, runes, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, logo, watermark, or contact sheet.
```

### 4.12 왕을 멸한 잉걸불 — Kingsbane Ember

저장 파일명: `UI_EquipmentIcon_Ring_KingsbaneEmber_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Kingsbane Ember, a Relic ring said to have unmade a king. Use the attached ASHENVEIL inventory screenshot only for scale and small-icon readability, and use the attached ASHENVEIL HUD only for palette, material, contrast, and lighting; do not reproduce either UI. Show one massive black-iron ring at a near-front weak three-quarter angle, with a bold circular band, four broken-crown-like prongs, and one irregular coal gemstone held at the top. The gemstone has a white-hot orange core under a deep blood-red shell, a thin violet veilfire edge, and only three or four tiny sparks held close to the stone. The prongs suggest a ruined crown silhouette but contain no royal crest, emblem, letter, number, or readable symbol. Keep the ring opening and burning stone instantly legible at 64 by 64 pixels. Center the complete ring at the locked camera distance, occupying about 54 to 56 pixels along its longest visible dimension within the 64×64 canvas with 3 to 5 fully transparent pixels of safe margin, cool upper-left light, and deep lower-right shadow. Return exactly one 64 by 64 true transparent RGBA PNG file for this numbered item. Do not wait for approval between items; continue according to the document sequence. Do not generate a larger version, second design, alternative, variation, resized duplicate, or contact sheet. No hand, finger, jewelry box, environment, floor, pedestal, border, frame, button plate, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, or contact sheet.
```

## 5. 실패 결과 수정용 짧은 프롬프트

투명 배경이 아닌 경우:

```text
Edit this exact 64×64 icon without redesigning the equipment. Remove the entire background and export exactly one true transparent 64×64 RGBA PNG. Preserve a clean one-pixel antialiased alpha edge. Do not replace the background with black, gray, white, a checkerboard pattern, a vignette, or a square shadow. Return one file only; do not generate alternatives or larger versions.
```

글자·룬·문양이 생긴 경우:

```text
Edit this exact 64×64 icon and remove every text-like mark, letter, number, readable rune, crest, logo, and watermark from the equipment. Replace them only with non-linguistic wear, cracks, stitching, or material texture. Keep the silhouette, composition, scale, lighting, and transparent background unchanged. Return exactly one true transparent 64×64 RGBA PNG for this item; do not generate alternatives or larger versions.
```

크기·구도가 다른 경우:

```text
Edit this exact icon to match the locked ASHENVEIL equipment-icon set: center the complete equipment, fit its longest visible dimension to about 54 to 56 pixels within the 64×64 canvas, preserve 3 to 5 fully transparent pixels of safe margin on every side, and match the established camera distance, upper-left light, and lower-right shadow. Keep the design and true transparent background unchanged. Return exactly one true transparent 64×64 RGBA PNG for this item; do not generate alternatives or larger versions.
```

64×64에서 뭉개지는 경우:

```text
Simplify this exact 64×64 icon for clear native-size inventory display. Preserve the item's defining silhouette and materials, but remove tiny decorative noise, widen fragile gaps, increase separation between overlapping parts, strengthen the main edge contrast, and keep all magical effects tight to the equipment. Do not add a border, background, text, or oversized glow. Return exactly one true transparent 64×64 RGBA PNG for this item; do not fake transparency with a checkerboard and do not generate variants or larger versions.
```

흰색 테두리·누끼 잔여물이 생긴 경우:

```text
Edit this exact 64×64 icon without redesigning, rotating, or rescaling the equipment. Remove every white halo, frost-like fringe, floating speck, circular artifact, and jagged cutout residue around the silhouette. Restore a clean one-pixel antialiased transparent alpha edge with no luminous outline. Preserve the current materials, composition, 3 to 5 transparent pixels of safe margin, and true transparent RGBA background. Return exactly one 64×64 RGBA PNG for this item; do not generate alternatives or larger versions.
```

## 6. 최종 검수 체크리스트

- [ ] 장비당 파일이 하나뿐이며 전체가 정확히 12개다.
- [ ] 모든 파일의 실제 캔버스가 정확히 `64×64`다.
- [ ] 12개 파일의 이름이 매핑 표의 단일 64×64 파일명과 일치한다.
- [ ] 모든 파일이 RGBA PNG이며 별도의 원본·축소본·대체 시안이 없다.
- [ ] 모서리와 빈 공간의 alpha가 0인 진짜 투명 배경이다.
- [ ] 체크무늬, 흰색, 검은색 배경이 이미지 픽셀에 합쳐져 있지 않다.
- [ ] 장비 외곽에 흰색 halo, 서리 같은 fringe, 둥근 잔여 픽셀과 거친 누끼가 없다.
- [ ] 아이콘 내부에 글자, 숫자, 읽을 수 있는 룬, 로고, 워터마크가 없다.
- [ ] 프레임, 버튼판, 카드 배경, 희귀도 색 테두리가 없다.
- [ ] 가장 긴 장비 경계가 약 54~56px이며 강한 픽셀 기준 3~5px 안전 여백이 있다.
- [ ] 세 무기의 대각선 방향과 카메라 거리가 같다.
- [ ] 두 부츠, 두 방어구, 두 부적, 두 반지가 64×64에서도 서로 구별된다.
- [ ] `Common / Magic / Rare / Relic`의 차이는 과도한 외부 후광 없이 재질과 내부 효과로 읽힌다.
- [ ] 특정 상용 게임의 기존 아이콘을 복제하지 않은 ASHENVEIL 고유 디자인이다.

## 7. Unity 적용 권장값

- 64×64 파일 저장 폴더: `Assets/_Project/Art/UI/Icons/Equipment/`
- Texture Type: `Sprite (2D and UI)`
- Sprite Mode: `Single`
- Mesh Type: `Full Rect`
- Pixels Per Unit: `100`
- Alpha Is Transparency: `On`
- Read/Write: `Off`
- Generate Mip Maps: `Off`
- Wrap Mode: `Clamp`
- Filter Mode: `Bilinear`
- Max Size: `64`
- Compression: `None`
- `ItemSlotUI`의 아이콘 Image: `Preserve Aspect` 활성화 권장

AI 생성 에셋을 실제 데모에 채택하면 각 파일의 도구, 생성일, 원본 프롬프트, 편집 여부, 사용 위치와 승인 상태를 `Docs/17_AI_GENERATED_ASSETS.md`에 기록한다.
