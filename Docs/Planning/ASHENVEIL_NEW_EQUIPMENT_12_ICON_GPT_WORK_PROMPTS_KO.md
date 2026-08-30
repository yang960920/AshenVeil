# ASHENVEIL 신규 장비 12종 — GPT Work 64×64 아이콘 제작 프롬프트

작성일: 2026-08-30  
대상: ChatGPT 웹사이트 `Work` 모드의 이미지 생성  
영어 원문 언어: 영어(EN)  
한국어: 자연스러운 게임 표시명(KO)  
제작·Unity 적용 규격: 정확히 `64×64` RGBA PNG  
제작 대상: 기존 장비 12종에 추가할 신규 장비 12종

## 0. 이 문서에서 확정하는 범위

- 기존 장비 12종의 이름, 파일, 아이콘은 수정하지 않는다.
- 신규 장비는 계획서에 확정된 슬롯·희귀도 빈칸을 정확히 채운다.
- 아래 영문 이름을 원문(source)으로 사용하고 한국어 이름은 그 번역으로 사용한다.
- 아래 `ItemData` 이름과 아이콘 파일명은 Unity 적용 시 식별자로 사용할 수 있도록 영문 ASCII로 고정한다.
- 이 문서는 이름과 아이콘 시각 콘셉트를 확정하지만, 능력치 수치와 요구 레벨은 5단계 밸런스 검수 전에 별도로 정한다.
- 기존 직검, 가죽 조끼, 망토, 너클, 여행화, 장송 장화, 뼈 부적, 심장 부적, 인장 반지, 화염 보석 반지와 실루엣이 겹치지 않도록 신규 장비의 형태를 분리한다.

## 1. GPT 웹사이트 권장 사용 방법

이 작업은 12개 아이콘의 구도와 픽셀 밀도를 고정하면서 기존 12종과도 시각적으로 구별해야 하므로 `Chat`보다 `Work` 모드를 권장한다.

1. 새 Work 작업을 만들고 이 문서를 첨부한다.
2. 현재 완성된 기존 장비 아이콘 12개를 참고 이미지로 함께 첨부한다. 가능하면 12개를 모두 첨부하고, 업로드 제한이 있다면 최소한 아래 6개는 첨부한다.
   - `UI_EquipmentIcon_Weapon_AshPracticeBlade_01.png`
   - `UI_EquipmentIcon_Armor_CinderhideVest_01.png`
   - `UI_EquipmentIcon_Gloves_AshenKnuckles_01.png`
   - `UI_EquipmentIcon_Boots_WanderersBoots_01.png`
   - `UI_EquipmentIcon_Amulet_HollowboneAmulet_01.png`
   - `UI_EquipmentIcon_Ring_CharredSealRing_01.png`
3. 현재 인벤토리 스크린샷과 `UI_HUD_Plinth_NoPotion_01.png`를 함께 첨부한다.
4. 아래의 “처음 보낼 지시문”을 한 번 전송한다.
5. GPT가 신규 세트 1번부터 12번까지 순서대로 생성하게 한다. 각 번호마다 개별 PNG 한 장만 출력하고 승인 대기 없이 다음 번호로 진행한다.
6. 장비당 정확히 한 이미지와 한 파일만 생성한다. 대체 시안, 두 번째 디자인, 원본·축소본 쌍, 스프라이트 시트는 만들지 않는다.
7. 큰 이미지를 만든 뒤 축소하지 않고 처음부터 실제 파일과 캔버스를 정확히 `64×64`로 생성한다.
8. 생성된 파일은 아래 매핑 표의 영문 파일명으로 저장한다. 이미지 안에는 이름이나 파일명을 그리지 않는다.

### 처음 보낼 지시문

```text
Read the attached ASHENVEIL new-equipment prompt document and treat all common production rules, item names, silhouettes, compositions, and filenames as locked for this Work task. The attached existing equipment icons are style and non-duplication references only: do not redraw, remix, or reuse their silhouettes. Use the attached inventory screenshot only for slot scale and 64-pixel readability, and use the attached ASHENVEIL HUD image only for palette, material, contrast, and lighting.

Generate new-set prompts 1 through 12 sequentially in numbered order. For each numbered item, return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels, then immediately continue to the next numbered item without asking for approval. Complete all twelve items before stopping.

Do not generate a larger master, resized copy, second design, alternative, variation, comparison pair, contact sheet, or sprite sheet. Do not place text, letters, numbers, item names, readable runes, logos, watermarks, frames, borders, cards, checkerboards, painted backgrounds, hands, characters, or extra equipment inside any image. Preserve the locked camera, scale, safe margin, lighting, and slot-specific composition across the entire set.
```

## 2. 모든 신규 아이콘에 고정할 공통 규격

- 파일과 캔버스의 실제 크기가 정확히 `64×64`인 단일 RGBA PNG
- 배경은 alpha 0인 진짜 완전 투명 배경이며 체크무늬를 이미지에 그려 넣지 않음
- 한 캔버스에 정확히 한 장비 아이콘만 배치
- 장비 본체와 장비에 밀착된 효과의 가장 긴 경계는 약 `54~56px`
- 강하게 보이는 픽셀을 기준으로 사방 최소 `3~5px`의 완전 투명 여백 유지
- 장비의 어떤 부분도 캔버스에 잘리지 않음
- 무기는 손잡이가 좌하단, 무기 머리가 우상단을 향하는 동일한 대각선 구도
- 갑옷·장갑·장화·부적·반지는 정면에 가까운 약한 3/4 제품 아이콘 구도
- 카메라 거리와 피사체 크기를 전 세트에 고정
- 좌상단 냉색광, 우하단 깊은 그림자, 어두운 중간톤의 ASHENVEIL HUD 대비 유지
- 굵고 단순한 실루엣과 2픽셀 이상 폭의 핵심 재질 구분을 우선
- 1픽셀보다 얇은 홈, 실밥, 체인 고리, 입자, 장식은 만들지 않음
- 외곽 알파 안티앨리어싱은 1픽셀 이내로 깨끗하게 유지
- 외곽의 흰색 halo, 서리 fringe, 거친 누끼 테두리, 고립된 반투명 픽셀 금지
- 검게 그을린 철, 낡은 가죽, 재, 뼈, 절제된 황동, 잿불 주황, 장막 청회색을 주 재질로 사용
- 희귀도는 게임 슬롯 테두리에서 표시하므로 아이콘 자체에 희귀도 색 테두리를 넣지 않음
- `Common`: 무발광, 단순한 재질과 실용적인 실루엣
- `Magic`: 한 가지 절제된 내부 발광만 사용
- `Rare`: 정교한 재질과 두 가지 이하의 작은 비발광 강조를 사용하며 큰 오라 금지
- `Relic`: 독특한 실루엣과 장비 표면에 밀착된 핵심 발광을 사용하되 외곽 후광 금지
- 프레임, 버튼판, 카드, 배경 장면, 바닥, 받침대, 원형 오라, 외곽 사각 그림자 금지
- 문자, 숫자, 알파벳, 한글, 한자, 읽을 수 있는 룬, 로고, 워터마크 금지
- 특정 상용 게임의 아이콘, 프레임, 문양을 복제하지 않고 ASHENVEIL 고유 디자인으로 제작

## 3. 신규 장비 이름 및 파일 매핑

| 신규 번호 | 전체 번호 | ItemData | 슬롯 | 희귀도 | EN 원문 이름 | KO 표시 이름 | 단일 64×64 파일 |
|---:|---:|---|---|---|---|---|---|
| 1 | 13 | `Item_LastCindersVerdict.asset` | Weapon | Relic | Last Cinder's Verdict | 마지막 잉걸불의 판결 | `UI_EquipmentIcon_Weapon_LastCindersVerdict_01.png` |
| 2 | 14 | `Item_GravetitheBrigandine.asset` | Armor | Rare | Gravetithe Brigandine | 무덤 공물 갑주 | `UI_EquipmentIcon_Armor_GravetitheBrigandine_01.png` |
| 3 | 15 | `Item_FurnaceSaintsCarapace.asset` | Armor | Relic | Furnace Saint's Carapace | 화로 성자의 갑각 | `UI_EquipmentIcon_Armor_FurnaceSaintsCarapace_01.png` |
| 4 | 16 | `Item_SootboundHandwraps.asset` | Gloves | Common | Sootbound Handwraps | 검댕매듭 손붕대 | `UI_EquipmentIcon_Gloves_SootboundHandwraps_01.png` |
| 5 | 17 | `Item_GallowsmithGauntlets.asset` | Gloves | Rare | Gallowsmith Gauntlets | 교수대 대장장이의 건틀릿 | `UI_EquipmentIcon_Gloves_GallowsmithGauntlets_01.png` |
| 6 | 18 | `Item_HandsOfTheDyingForge.asset` | Gloves | Relic | Hands of the Dying Forge | 꺼져가는 대장간의 손 | `UI_EquipmentIcon_Gloves_HandsOfTheDyingForge_01.png` |
| 7 | 19 | `Item_HoundstepGreaves.asset` | Boots | Rare | Houndstep Greaves | 사냥개 발걸음 각반 | `UI_EquipmentIcon_Boots_HoundstepGreaves_01.png` |
| 8 | 20 | `Item_MarchOfTheUnburied.asset` | Boots | Relic | March of the Unburied | 묻히지 못한 자의 행군 | `UI_EquipmentIcon_Boots_MarchOfTheUnburied_01.png` |
| 9 | 21 | `Item_BlackcordTalisman.asset` | Amulet | Common | Blackcord Talisman | 검은끈 부적 | `UI_EquipmentIcon_Amulet_BlackcordTalisman_01.png` |
| 10 | 22 | `Item_EmberglassPendant.asset` | Amulet | Magic | Emberglass Pendant | 잉걸유리 펜던트 | `UI_EquipmentIcon_Amulet_EmberglassPendant_01.png` |
| 11 | 23 | `Item_GravenailBand.asset` | Ring | Common | Gravenail Band | 묘못 반지 | `UI_EquipmentIcon_Ring_GravenailBand_01.png` |
| 12 | 24 | `Item_WraithglassLoop.asset` | Ring | Magic | Wraithglass Loop | 망령유리 고리 | `UI_EquipmentIcon_Ring_WraithglassLoop_01.png` |

## 4. 기존 아이콘과의 중복 방지 기준

| 신규 장비 | 기존 장비와 구별할 핵심 실루엣 |
|---|---|
| Last Cinder's Verdict | 기존 무기 3종은 모두 검이다. 신규 무기는 넓은 단날의 한손 수염도끼로 고정한다. |
| Gravetithe Brigandine | 기존 Cinderhide Vest의 큰 가죽판과 달리 작은 사각 금속판이 촘촘한 브리건딘 흉갑이다. |
| Furnace Saint's Carapace | 기존 Veilstitched Cloak의 천과 달리 넓은 어깨·갈비판·화로문 흉부를 가진 중판금 갑옷이다. |
| Sootbound Handwraps | 기존 Ashen Knuckles의 둥근 철제 너클과 달리 천과 가죽을 감은 손붕대형 장갑이다. |
| Gallowsmith Gauntlets | 짧고 뭉툭한 너클이 아니라 긴 손가락 마디와 벌어진 소매를 가진 관절 건틀릿이다. |
| Hands of the Dying Forge | 손등과 손바닥에 작은 도가니 구조가 있는 비대칭 유물 건틀릿이며 단순 너클 형태를 금지한다. |
| Houndstep Greaves | 기존 Wanderer's Boots의 부드러운 가죽 발목화와 달리 발가락 판과 뒤쪽 박차가 있는 중형 각반이다. |
| March of the Unburied | 기존 Gravewalker Boots의 가늘고 청보라색인 장송 장화와 달리 넓은 사각 발과 장례못 띠를 가진 중장 각반이다. |
| Blackcord Talisman | 기존 Hollowbone Amulet의 뼈·가지 형태 대신 평평한 각진 철제 패와 굵은 검은 끈을 사용한다. |
| Emberglass Pendant | 기존 Heart of the Veil의 보라색 심장 형태 대신 길쭉한 주황색 유리 파편을 사용한다. |
| Gravenail Band | 기존 Charred Seal Ring의 큰 인장면 없이 휘어진 굵은 못 한 개로 만든 열린 밴드다. |
| Wraithglass Loop | 기존 Kingsbane Ember의 붉은 보석·화염 장식 대신 가느다란 밴드와 청회색 타원 유리를 사용한다. |

## 5. 장비별 이미지 생성 프롬프트

### 5.1 마지막 잉걸불의 판결 — Last Cinder's Verdict

저장 파일명: `UI_EquipmentIcon_Weapon_LastCindersVerdict_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Last Cinder's Verdict, a Relic one-handed weapon. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one compact one-handed executioner's axe, never a sword and never a two-handed weapon. Give it one broad asymmetrical bearded blade of smoke-black iron, a short squared hammer-back, a worn brass collar, a dark oxblood-leather grip, and a blunt iron pommel. Cut one bold ember-orange fracture through the inner blade and keep the light embedded tightly inside the metal. The crescent blade, deep beard, and short haft must form a powerful silhouette that remains distinct from all three existing sword icons at 64 pixels.

Present the complete axe in the locked weapon composition with the pommel at lower left and the axe head at upper right, centered, in a weak three-quarter product view. The complete object and its tightly attached effect must occupy about 54 to 56 pixels along the longest visible dimension, leaving 3 to 5 fully transparent pixels of safe margin on every side. Match the existing set's camera distance, cool upper-left light, deep lower-right shadow, pixel density, blackened iron, worn leather, restrained brass, and ember-orange palette.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one design and one file for this item. No larger master, resized duplicate, second axe, alternative, variation, contact sheet, sprite sheet, hand, character, environment, floor, pedestal, border, frame, rarity outline, large aura, floating fire, text, letters, numbers, readable runes, logo, or watermark.
```

### 5.2 무덤 공물 갑주 — Gravetithe Brigandine

저장 파일명: `UI_EquipmentIcon_Armor_GravetitheBrigandine_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Gravetithe Brigandine, a Rare body-armor item. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one short, sleeveless brigandine cuirass displayed without a wearer. Build a strong trapezoid torso silhouette from many broad rectangular smoke-steel plates riveted beneath soot-black cloth, with a raised split collar, a narrow ash-gray waist sash, dull brass rivet rows, and two small bone tally toggles near one shoulder. Keep every plate broad enough to read at 64 pixels. Use no active magic and no glow.

This must look like riveted metal-over-cloth armor, not the existing large-panel leather Cinderhide Vest and not the triangular Veilstitched Cloak. Present it centered in a near-front weak three-quarter product view, vertically balanced, with the complete armor occupying about 54 to 56 pixels along its longest visible dimension and 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, dark HUD contrast, and restrained iron, cloth, bone, and brass materials of the existing set.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one design and one file for this item. No mannequin, body, head, arms, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.3 화로 성자의 갑각 — Furnace Saint's Carapace

저장 파일명: `UI_EquipmentIcon_Armor_FurnaceSaintsCarapace_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Furnace Saint's Carapace, a Relic body-armor item. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one empty, heavy black-iron breastplate with a broad armored shoulder line, layered rib-like side plates, a short plated waist, and an arched sealed furnace-door structure built into the center of the chest. The furnace door has three thick horizontal vent gaps with a controlled ember-orange internal glow, but no letters, emblems, crosses, faces, or readable symbols. Add worn brass hinge blocks and ash fused into the lower plates. Keep the central furnace structure bold and architectural at 64 pixels.

The silhouette must be a rigid heavy carapace, clearly different from both the leather vest and the cloth cloak. Present it centered in a near-front weak three-quarter product view with the complete armor and its embedded glow occupying about 54 to 56 pixels along the longest visible dimension and 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, blackened metal, old brass, ash, and restrained ember palette of the existing set. The relic light must stay inside the armor surface with no surrounding halo.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one design and one file for this item. No wearer, mannequin, character, skull, religious logo, environment, floor, pedestal, border, frame, rarity outline, large aura, floating flame, text, letters, numbers, readable runes, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.4 검댕매듭 손붕대 — Sootbound Handwraps

저장 파일명: `UI_EquipmentIcon_Gloves_SootboundHandwraps_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Sootbound Handwraps, a Common pair of gloves. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one matched pair of empty fighting handwraps as a single equipment item, one slightly forward and the other slightly behind. Form each glove from thick soot-gray cloth bands wrapped over dark cracked leather palms, with broad crossed wrist bindings and one plain rectangular iron reinforcement over the back of each hand. The fingers must read as wrapped flexible digits, not as round metal knuckles. Add dry ash in the folds. No magic and no glow.

Use a compact near-front weak three-quarter product composition, centered, with both gloves together occupying about 54 to 56 pixels along the longest visible dimension and leaving 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, dark leather, coarse cloth, dull iron, and ash palette of the existing set. The flexible crossed-wrap silhouette must remain clearly different from the existing heavy Ashen Knuckles at 64 pixels.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only one pair and one file for this item. No hands, skin, arms, character, metal fist weapon, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.5 교수대 대장장이의 건틀릿 — Gallowsmith Gauntlets

저장 파일명: `UI_EquipmentIcon_Gloves_GallowsmithGauntlets_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Gallowsmith Gauntlets, a Rare pair of gloves. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one matched pair of empty articulated smithing gauntlets as a single equipment item, side by side with the fingers angled slightly inward. Give them long segmented iron fingers, flared soot-black cuffs, a straight rectangular knuckle rail, dark leather joint gaps, and restrained worn-brass thumb guards. Add one short broken chain link fixed tightly to each cuff, using thick readable shapes rather than fine chain detail. No magical glow.

The silhouette must emphasize long finger articulation and flared cuffs, not the short cylindrical fists of the existing Ashen Knuckles and not the soft crossed cloth of Sootbound Handwraps. Present the pair centered in a near-front weak three-quarter product view. Both gauntlets together must occupy about 54 to 56 pixels along the longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the existing set's camera distance, cool upper-left light, deep lower-right shadow, black iron, worn leather, restrained brass, and ash-heavy contrast.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only one pair and one file for this item. No hands, skin, arms, character, rope, gallows scene, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.6 꺼져가는 대장간의 손 — Hands of the Dying Forge

저장 파일명: `UI_EquipmentIcon_Gloves_HandsOfTheDyingForge_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Hands of the Dying Forge, a Relic pair of gloves. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one asymmetrical matched pair of empty relic gauntlets as a single equipment item. Use long, heavy black-steel finger plates and deep leather joint gaps. The left gauntlet has a broad anvil-like backplate; the right gauntlet has a shallow circular crucible housing in its palm. Connect both with the same squared brass cuffs and one thick ember fracture per glove. A controlled orange glow should live inside the crucible and the two fractures, tightly embedded in the metal with no external halo.

Keep the design recognizable as wearable fingered gauntlets, not detached hands, not round knuckle weapons, and not a second copy of Gallowsmith Gauntlets. Present one gauntlet slightly palm-forward and the other slightly back-of-hand-forward in a centered near-front weak three-quarter product composition. The complete pair and its embedded effects must occupy about 54 to 56 pixels along the longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, blackened steel, worn brass, dark leather, ash, and ember palette of the existing set.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only one pair and one file for this item. No real hands, skin, arms, character, floating fire, environment, floor, pedestal, border, frame, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.7 사냥개 발걸음 각반 — Houndstep Greaves

저장 파일명: `UI_EquipmentIcon_Boots_HoundstepGreaves_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Houndstep Greaves, a Rare pair of boots. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one matched pair of empty mid-calf hunting greaves as a single equipment item, one planted slightly forward and the other slightly behind. Build each boot from smoke-black shin plates, four broad overlapping toe plates, dark red-brown ankle wraps, a narrow worn-brass ankle brace, and one short backward-swept heel spur. Suggest a fast predatory stance through the forward lean only; do not add animal heads, paws, fur, teeth, or literal hound imagery. Use no magical glow.

The armored toes and heel spurs must clearly separate these greaves from the soft ankle-high Wanderer's Boots and the tall narrow Gravewalker Boots. Present the pair centered in a near-front weak three-quarter product view, with both boots together occupying about 54 to 56 pixels along the longest visible dimension and 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, black iron, dark leather, restrained brass, and ash palette of the existing set.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only one pair and one file for this item. No legs, feet, skin, character, animal, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.8 묻히지 못한 자의 행군 — March of the Unburied

저장 파일명: `UI_EquipmentIcon_Boots_MarchOfTheUnburied_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: March of the Unburied, a Relic pair of boots. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one matched pair of empty heavy funerary greaves as a single equipment item, one taking a deliberate step ahead of the other. Give them very broad square sabatons, layered charcoal shin armor, thick bands of blunt grave nails, pale ash-packed seams, and one short broken chain held close between the inner ankle guards. Use a restrained warm ash-white light beneath the tread and inside two broad shin seams, tightly embedded with no surrounding mist or halo.

The broad square feet, funeral-nail bands, and heavy marching silhouette must clearly differ from the existing Gravewalker Boots, which are tall, narrow, and cold violet. Present the pair centered in a near-front weak three-quarter product view, with both greaves and their embedded light occupying about 54 to 56 pixels along the longest visible dimension and leaving 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, blackened iron, old brass, ash, and controlled relic contrast of the existing set.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only one pair and one file for this item. No legs, feet, corpse, character, skeleton, environment, graveyard scene, floor, pedestal, border, frame, rarity outline, large aura, fog, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.9 검은끈 부적 — Blackcord Talisman

저장 파일명: `UI_EquipmentIcon_Amulet_BlackcordTalisman_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Blackcord Talisman, a Common amulet. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one thick loop of braided soot-black cord holding one flat angular iron tally. The tally is a compact broken-shield or rough diamond shape with one large off-center suspension hole, a chipped lower corner, broad hammer dents, and a narrow dull-brass binding strip. Keep the cord broad and simple enough to read at 64 pixels. Use no bone, antlers, heart shape, gemstone, magic, or glow.

Present the complete cord and tally centered in a near-front weak three-quarter product view with a clean compact pendant silhouette. The complete item must occupy about 54 to 56 pixels along the longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, dark iron, coarse cord, restrained brass, and ash palette of the existing set. It must remain clearly different from the existing branching Hollowbone Amulet and glowing Heart of the Veil.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one design and one file for this item. No second pendant, chain of tiny links, bones, antlers, heart, character, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.10 잉걸유리 펜던트 — Emberglass Pendant

저장 파일명: `UI_EquipmentIcon_Amulet_EmberglassPendant_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Emberglass Pendant, a Magic amulet. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one elongated shard of smoky amber glass held vertically by three thick black-iron prongs beneath a short dark braided neck cord. Shape the glass like a narrow irregular falling ember, never like a heart. Put one restrained ember-orange glow inside the glass core with darker translucent edges and no external halo. Add one simple worn-brass collar where the prongs meet the cord. Keep all parts bold enough for 64-pixel readability.

Present the complete pendant centered in a near-front weak three-quarter product view, with the elongated shard as the dominant silhouette. The item and its embedded glow must occupy about 54 to 56 pixels along the longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, smoky glass, black iron, worn brass, and controlled ember palette of the existing set. It must be clearly different from the branching bone amulet and the purple heart-shaped relic amulet.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one design and one file for this item. No heart shape, bone, antlers, second pendant, large necklace chain, environment, floor, pedestal, border, frame, rarity outline, large aura, floating sparks, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.11 묘못 반지 — Gravenail Band

저장 파일명: `UI_EquipmentIcon_Ring_GravenailBand_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Gravenail Band, a Common ring. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one thick open ring forged from a single bent grave nail. Use a rough square-section smoke-black iron band, two visibly overlapped blunt ends, one flattened nail-head end, broad hammer dents, and a trace of dry ash in the inner curve. The silhouette must be a simple broken circle with no raised signet face, no gemstone, no flame ornament, no magic, and no glow.

Present the complete ring large and centered in a near-front weak three-quarter product view, tilted just enough to show the band thickness and overlapped ends. The complete object must occupy about 54 to 56 pixels along its longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, black iron, ash, and restrained Common-item contrast of the existing set. It must remain clearly different from the existing chunky Charred Seal Ring and ornate Kingsbane Ember ring.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one ring and one file for this item. No second ring, finger, hand, signet face, gem, flame, environment, floor, pedestal, border, frame, rarity outline, aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

### 5.12 망령유리 고리 — Wraithglass Loop

저장 파일명: `UI_EquipmentIcon_Ring_WraithglassLoop_01.png`

```text
Create one original production-ready equipment icon for the ASHENVEIL dark fantasy action RPG: Wraithglass Loop, a Magic ring. The attached existing ASHENVEIL equipment icons are style and non-duplication references only; do not copy or remix them. Show exactly one slim split black-iron ring whose two upward prongs cradle one tall oval of translucent smoke-gray glass. Use a narrow worn-brass bridge below the stone and one restrained cold steel-blue streak trapped inside the glass as the only magical glow. The stone is smooth and vertical, never red, never flame-shaped, never an eye, and never a readable symbol. Keep the prongs and glass silhouette bold enough to survive at 64 pixels.

Present the complete ring large and centered in a near-front weak three-quarter product view, tilted to show the thin band, split shoulders, and vertical glass. The complete item and embedded blue-gray light must occupy about 54 to 56 pixels along the longest visible dimension with 3 to 5 fully transparent pixels of safe margin. Match the locked camera distance, cool upper-left light, deep lower-right shadow, black iron, worn brass, smoky glass, and restrained Magic-item contrast of the existing set. It must remain clearly different from the existing large charred signet and ornate red-orange relic ring.

Return exactly one downloadable true-transparent RGBA PNG whose actual canvas and file dimensions are exactly 64 by 64 pixels. Generate only this one ring and one file for this item. No second ring, finger, hand, red gemstone, flame ornament, eye, environment, floor, pedestal, border, frame, rarity outline, large aura, text, letters, numbers, readable runes, logo, watermark, second design, larger master, resized duplicate, contact sheet, or sprite sheet.
```

## 6. 실패 결과 수정용 짧은 프롬프트

### 실제 파일이 64×64가 아닌 경우

```text
Regenerate this same approved item once. The downloadable PNG file itself and its actual canvas must be exactly 64 by 64 pixels from initial generation, not a large image presented in a 64-pixel preview and not a resized duplicate. Preserve the approved design, composition, scale, lighting, and true alpha transparency. Return exactly one PNG only.
```

### 투명 배경이 아닌 경우

```text
Regenerate this same approved item once on a true alpha-zero transparent background. Do not paint a white, black, gray, or checkerboard background. Preserve the exact approved item design and return exactly one 64 by 64 RGBA PNG only.
```

### 한 장비에 두 이미지나 두 시안이 나온 경우

```text
Return only one final image for this item: one 64 by 64 transparent RGBA PNG containing exactly one equipment icon. Remove every alternate design, duplicate, comparison image, second panel, contact sheet, and sprite sheet. Do not change the approved primary design.
```

### 기존 장비와 너무 비슷한 경우

```text
Regenerate this item once while obeying its locked non-duplication silhouette in Section 4. Do not reuse the attached existing item's outline, parts, ornament layout, or dominant color accent. Preserve the new item's locked name, slot, rarity, camera, 54-to-56-pixel scale, safe margin, lighting, and 64 by 64 true-transparent RGBA output. Return exactly one PNG only.
```

### 피사체 크기나 구도가 다른 경우

```text
Regenerate this same item once using the locked set composition. Keep the full item centered, place its longest visible boundary at about 54 to 56 pixels, leave 3 to 5 fully transparent pixels on every side, and match the established camera distance, weak three-quarter product view, cool upper-left light, and deep lower-right shadow. Return exactly one 64 by 64 true-transparent RGBA PNG only.
```

## 7. 최종 검수 체크리스트

- [ ] 신규 장비 12종이 각각 정확히 한 번씩 생성됨
- [ ] 다운로드한 모든 PNG의 실제 파일 크기가 `64×64`
- [ ] 모든 파일이 RGBA이며 배경 alpha가 실제로 0
- [ ] 파일명이 3절 매핑과 정확히 일치함
- [ ] 무기는 좌하단에서 우상단으로 향함
- [ ] 나머지 장비는 정면에 가까운 약한 3/4 구도임
- [ ] 장비 및 밀착 효과의 긴 경계가 약 `54~56px`
- [ ] 사방에 `3~5px` 투명 여백이 있고 잘린 부분이 없음
- [ ] 기존 장비 12종과 신규 장비의 주 실루엣이 서로 겹치지 않음
- [ ] Common에는 발광이 없음
- [ ] Magic에는 한 가지 절제된 내부 발광만 있음
- [ ] Rare에는 큰 오라나 희귀도 테두리가 없음
- [ ] Relic 발광이 장비 표면에 밀착되어 있고 외곽 후광이 없음
- [ ] 문자, 숫자, 읽을 수 있는 룬, 로고, 워터마크가 없음
- [ ] 흰색 halo, 거친 누끼, 고립된 반투명 픽셀이 없음
- [ ] 대체 시안, 원본·축소본 쌍, 스프라이트 시트가 없음

## 8. Unity 전달 위치와 다음 단계

완성된 12개 PNG를 기존과 동일하게 아래 폴더에 넣어 Codex 검수와 적용을 요청한다.

```text
C:\Users\YangHyeonJoon\Downloads\NEW_Dengeon Asset\04_UI_Inventory
```

아이콘 검수 후 진행할 적용 범위:

1. 신규 `ItemData` 12종 생성
2. EN 원문 이름과 KO 표시 이름 연결
3. 능력치·요구 레벨 초안 적용 및 별도 밸런스 검수
4. 64×64 Sprite Import 설정과 장비 아이콘 연결
5. 구간별 드롭 프로필 및 `SaveRegistry` 등록
6. 장착·해제·저장·불러오기·좌우 비교 툴팁 회귀 테스트

