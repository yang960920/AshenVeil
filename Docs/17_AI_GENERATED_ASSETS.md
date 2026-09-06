# AI-Generated Assets

Record every AI-generated or AI-assisted asset used in AshenVeil.

## Format

```text
Asset Name:
File Path:
AI Tool:
Prompt Summary:
Generated Date:
Edited By:
Used In:
Risk Notes:
Approved for Demo: Yes/No
```

### 잿빛 포효 6부위 착용 후광 (수령·적용 2026-09-06)

```text
Asset Name: Ashen Roar Full-Set Halo
File Path: Assets/_Project/Art/VFX/AshenRoar/VFX_AshenRoar_Halo_Loop32_8x4_256.png
AI Tool: 소유자가 ChatGPT Image 이름의 완성 PNG를 제공함. 실제 생성 모델·설정은 미제공.
Prompt Summary: Docs/Planning/ASHENVEIL_ASHEN_ROAR_HALO_SPRITESHEET_GPT_PROMPT_KO.md.
      에메랄드·금빛의 몸 뒤 후광, 열린 중앙, 8열 4행 32프레임.
Generated Date: 미제공. 수령·적용 승인일 2026-09-06.
Source SHA-256: b5c7626e3771493d4ad23bbe93b6e300dfe2892910f55346975e406873a287c1
Edited By: Codex / AshenRoarHaloBuilder. 실제 1774x887 원본의 경계를 반올림하여
      221/222px 셀을 분리하고 256px 셀의 공통 (17,17)에 배치. 개별 프레임 확대·
      재중앙정렬 없이 2048x1024로 패딩. alpha <= 8/255 잔여 픽셀만 제거.
      원본은 보존. 실제 디테일 해상도를 늘린 것으로 간주하지 않음.
Used In: Set_AshenRoar.fullSetHaloFrames, AshenRoarHaloVfx. 16fps / 2초 반복,
      PPU 128, Pivot (0.5,0.1875), Full Rect, Bilinear, Clamp, mipmaps/read-write off,
      uncompressed. 6부위 실제 착용 시 표시하며 업적 수령 조건과 독립.
      캐릭터 뒤에서 alpha 0.8로 표시, 기존 금빛 업적 장식과 함께 사용 가능.
Risk Notes: 기존 Steam AI 아트 고지 대상에 포함. 최종 던전 시야·루프 인상은
      실제 전투 검수 대상. 셀을 패딩한 것으로 생성 원본의 동작을 새로 그리지 않음.
Approved for Demo: 소유자 검토 후 적용 승인. 기술 검증 결과는 대화에 보고.
```

### 잿빛 포효 세트 장비 아이콘 6종 (수령·적용 2026-09-06)

```text
Asset Name: Ashen Roar 세트 전용 장비 아이콘 6종
File Path: Assets/_Project/Art/UI/Icons/Equipment/
      UI_EquipmentIcon_Weapon_AshenRoarBlade_01.png
      UI_EquipmentIcon_Armor_AshenRoarArmor_01.png
      UI_EquipmentIcon_Gloves_AshenRoarGauntlets_01.png
      UI_EquipmentIcon_Boots_AshenRoarBoots_01.png
      UI_EquipmentIcon_Amulet_AshenRoarAmulet_01.png
      UI_EquipmentIcon_Ring_AshenRoarRing_01.png
SHA-256:
      Blade bf1637eba69517d639c17331b23c74d1699d62cda62e976163de80830bd6e746
      Armor 65fc9502b2e8b1697c7a2065bacbb45dbea177a6e477cb370ba8a95be049a0e2
      Gauntlets c237cfc28c25240483251f9cb0dd6216bb8d5cbd6e405d3fd289d661405f9593
      Boots 27a44906af361d9ffee347976722f2254173f2d5652217045b47dcb9bea9cf58
      Amulet 90655a16cdba3f90816f08f3f2eca6ce56a2338f21e3a1dd85e89a409bfc08ef
      Ring 03277f6cbb1362798a952a80a62fd71a63aeeccde6673fe7e2cf8c6cb1b74176
AI Tool: GPT 전달용 프롬프트에 이어 소유자가 완성 이미지를 제공함.
      실제 사용 모델·생성 설정·정확한 생성 시각은 별도 제공되지 않음.
Prompt Summary: Docs/Planning/ASHENVEIL_ASHEN_ROAR_SET_6_ICON_GPT_PROMPTS_KO.md.
      64x64 RGBA, 검은 금속·금빛 장식·에메랄드 발광의 종결급 세트 콘셉트.
      Amulet은 소유자가 목걸이 대신 세로로 긴 부적 형태로 다시 제작하여
      해당 파일을 적용하도록 명시함. 부적 재제작의 정확한 추가 프롬프트는 미제공.
Generated Date: 미제공. 수령·검수·Unity 적용일은 2026-09-06.
Edited By: Codex는 픽셀 편집 없이 복사. 원본/적용본 6개 SHA-256 모두 일치.
      Unity import: Sprite/Single, Full Rect, PPU 100, Bilinear, Clamp,
      alpha transparency, no mipmaps, Read/Write Off, uncompressed, max size 64.
Used In: Item_AshenRoar_{blade,armor,gauntlets,boots,amulet,ring}.asset의 icon.
      기존 ItemId와 GUID, 세트 효과와 저장 구조 유지. 한국어 Amulet 이름은
      기존 현지화 키 item.ashen_roar_amulet.name에서 '잿빛 포효의 부적'으로 수정.
Risk Notes: 새 AI 생성 플레이어 노출 아트 6종을 기존 Steam AI 고지 범위에 포함.
      6개 모두 실제 64x64 RGBA, 완전 투명 가장자리, 주요 경계 56px 높이 확인.
      몸 주변 후광은 이 아이콘에 합성되지 않았으며 별도 제작 프롬프트만 제공함.
Approved for Demo: 소유자가 검수 후 적용을 요청함. 원본 시각 검수와 기술 연결 완료.
      실제 던전의 전체 인벤토리 배치·바닥 드롭 확대 가독성은 최종 Play Mode 검수 대상.
```

### Equipment inventory icons - 12-item GPT production set (2026-08-30)

```text
Asset Name: ASHENVEIL equipment inventory icon set (12 transparent PNGs)
File Path: Assets/_Project/Art/UI/Icons/Equipment/
      UI_EquipmentIcon_Weapon_AshPracticeBlade_01.png
      UI_EquipmentIcon_Armor_CinderhideVest_01.png
      UI_EquipmentIcon_Boots_WanderersBoots_01.png
      UI_EquipmentIcon_Weapon_EmberforgedBlade_01.png
      UI_EquipmentIcon_Armor_VeilstitchedCloak_01.png
      UI_EquipmentIcon_Boots_GravewalkerBoots_01.png
      UI_EquipmentIcon_Gloves_AshenKnuckles_01.png
      UI_EquipmentIcon_Weapon_PyrewardenEdge_01.png
      UI_EquipmentIcon_Amulet_HollowboneAmulet_01.png
      UI_EquipmentIcon_Ring_CharredSealRing_01.png
      UI_EquipmentIcon_Amulet_HeartOfTheVeil_01.png
      UI_EquipmentIcon_Ring_KingsbaneEmber_01.png
AI Tool: ChatGPT image generation, produced by the owner from the prompts in
      Docs/Planning/ASHENVEIL_EQUIPMENT_ICON_GPT_WORK_PROMPTS_KO.md.
Prompt Summary: Generate exactly one original 64x64 transparent RGBA inventory
      icon per numbered equipment item, with no text, border, watermark, or
      alternate version; preserve one locked camera, scale, margin, palette,
      and lighting system while differentiating each item's silhouette and
      rarity-specific material/effect treatment.
Generated Date: 2026-08-30.
Edited By: Codex copied the owner-delivered PNGs without pixel edits; every
      source/destination SHA-256 matched. Unity import only: Sprite/Single,
      Full Rect, PPU 100, RGBA transparency, Bilinear, Clamp, no mipmaps,
      uncompressed, max size 64.
Used In: The matching 12 ItemData assets under
      Assets/_Project/ScriptableObjects/Items/ (icon references use each
      Sprite sub-asset, fileID 21300000).
Risk Notes: Player-facing AI-generated art; include it in the Steam AI content
      disclosure. ChatGPT account/plan and applicable generation terms should
      remain with the owner's production records. No text, watermark, baked
      checkerboard, duplicate image, or oversized source was imported.
Approved for Demo: Technical art review passed for all 12 files: exact 64x64
      RGBA, real alpha, transparent corners, consistent 52-56px visible bounds,
      distinct silhouettes, and complete ItemData wiring. Equipment/tooltip/
      localization EditMode regression suite passed 18/18; final in-scene hover
      composition visual pass remains owner QA.
```

### Equipment inventory icons - 12-item expansion set (2026-08-30)

```text
Asset Name: ASHENVEIL equipment inventory expansion set (12 transparent PNGs)
File Path: Assets/_Project/Art/UI/Icons/Equipment/
      UI_EquipmentIcon_Weapon_LastCindersVerdict_01.png
      UI_EquipmentIcon_Armor_GravetitheBrigandine_01.png
      UI_EquipmentIcon_Armor_FurnaceSaintsCarapace_01.png
      UI_EquipmentIcon_Gloves_SootboundHandwraps_01.png
      UI_EquipmentIcon_Gloves_GallowsmithGauntlets_01.png
      UI_EquipmentIcon_Gloves_HandsOfTheDyingForge_01.png
      UI_EquipmentIcon_Boots_HoundstepGreaves_01.png
      UI_EquipmentIcon_Boots_MarchOfTheUnburied_01.png
      UI_EquipmentIcon_Amulet_BlackcordTalisman_01.png
      UI_EquipmentIcon_Amulet_EmberglassPendant_01.png
      UI_EquipmentIcon_Ring_GravenailBand_01.png
      UI_EquipmentIcon_Ring_WraithglassLoop_01.png
SHA-256:
      LastCindersVerdict 9ddc9c776607433017cabdbb29392488ebb917561812274ff15534cd4f258adc
      GravetitheBrigandine 380aaab16ad2c4dc3d70e9d97dad707a5f7733ce7fdc3adac96370645b170f2e
      FurnaceSaintsCarapace 82d8e9b5d266dba3c569de1dd126e23c62aab3c517c218583d15d1e8645b2a5e
      SootboundHandwraps ae3020eca2fbcc623f3ba0c8cac5ffa83ab0e02c6fad9c52693387d7a861e18d
      GallowsmithGauntlets d9ee3cbae236f24f5e42501f6d3012c44b6d7a7644422e3fc87ce7267a13fc9e
      HandsOfTheDyingForge 7b728aa186b45ecf3b1081fb5d00eeba554281fdc7a6b456a8ca0184ef381442
      HoundstepGreaves 18c4784b24ad457c114a6b3d4543c97af7bc2f820226ce4c31363a2399796148
      MarchOfTheUnburied 5569f0f7bf48cc7000684f6d8726072280ea08a322cc9e2d5c4233127c64f7df
      BlackcordTalisman 4817d6a55daa522913a86a9e01206ce5cd7592c09a56a192c0a6795a35d9f039
      EmberglassPendant 53d66ba83570712b342e9f7c41e1d9cb4b5ac612cf5bab9dab98e8d231271c37
      GravenailBand 6247c2c8e34a74ca3c22285ce6b2248137cd393e231961339abc28257dcca5a7
      WraithglassLoop 81dcdd91b17f35289ee92614a9a152df54132bea14f63d867d25c5ee33fd836e
AI Tool: ChatGPT Work image generation, produced by the owner from
      Docs/Planning/ASHENVEIL_NEW_EQUIPMENT_12_ICON_GPT_WORK_PROMPTS_KO.md.
Prompt Summary: Produce one original 64x64 transparent RGBA icon for each of
      the twelve approved EN-source/KO-localized equipment concepts, with a
      locked camera, scale, safe margin, HUD palette and rarity treatment;
      avoid every silhouette already used by the first twelve-item set.
Generated Date: 2026-08-30.
Edited By: Codex copied the owner-delivered PNGs without pixel edits and
      verified source/destination SHA-256. Unity import only: Sprite/Single,
      PPU 100, alpha transparency, Bilinear, Clamp, no mipmaps, uncompressed,
      max size 64.
Used In: Item_LastCindersVerdict through Item_WraithglassLoop under
      Assets/_Project/ScriptableObjects/Items/. The expanded SaveRegistry
      contains 24 equipment items and 18 runes.
Risk Notes: Player-facing AI-generated art; include this set in the Steam AI
      content disclosure and preserve the owner's ChatGPT generation terms.
      No text, watermark, baked checkerboard, alternate image, or oversized
      source was imported.
Approved for Demo: Technical integration review passed: all 12 are exact
      64x64 RGBA with real transparency and distinct silhouettes; all icon,
      ItemData, EN/KO localization, drop-catalog and save references are set.
      Full EditMode 462/462 and PlayMode 5/5 passed. Final in-inventory visual
      hover/comparison and the two-hour balance run remain owner QA.
```

### BurningWarden Walk art - elbow-corrected 8-direction set (2026-08-25)

```text
Asset Name: BurningWarden 8-direction Walk sprite sheets
File Path: Assets/_Project/Art/Enemies/BurningWarden/Walk/
      BurningWarden_Walk8_{SE,S,SW,W,NW,N,NE,E}.png
      (SHA-256:
      SE 477e1e1b9de6d747abeb2f411458fe891728f9902ddc52bc25398ebf053bdfbf,
      S f12ed6dcf5f1d98218d7d2fbb639ce148cecb40f7e0035befe470e017caf0505,
      SW ad2d63117f30dd71dbb5778878e9065212ec408d2170fea00501b1598d32eeca,
      W f03be9e0614017d3a91af4723a3b989548c26c3b25e034d4fa045992c14bba34,
      NW 066de9be15f43ab3b4bfc385d0f3f89c9380c6184e97c449d3f2e5a67e914328,
      N 50f2702be1828a89230c07d58d4653e5eb3cd09dbce3f804986d5bc25f65566d,
      NE 9934a1f6ac5bf6c85ce3142526a1e99e7fca6542f07c1c24071651f9bedc4020,
      E 123ed63aca0d5cc10d05cc415594731ef177d1b642a255fb4c031ed8266975de.)
AI Tool: Established BurningWarden character chain (GPT source image ->
      Tripo image-to-model -> Blender rig/retarget/render). Exact Tripo
      job mapping and license evidence remain Pending/TBD; do not guess.
      Input motion: `Walking (2).fbx`; its exact marketplace/source,
      account, plan and license evidence are also Pending/TBD. Source
      frames 1..43 were used with the duplicate loop closure excluded and
      evenly sampled to 32 production frames. Forward root travel was
      removed; authored lateral weight shift and vertical stride motion
      were preserved.
Generated Date: 2026-08-25.
Edited By: Codex inspected the FBX/model deformation in Blender and
      corrected only `L_Upperarm`, `L_Forearm`, `R_Upperarm`, and
      `R_Forearm`; all other bone basis transforms and the 969,304-vertex /
      1,938,671-polygon mesh topology were unchanged. Codex rendered eight
      transparent fixed-camera directions (orthographic scale
      1.8891289234), composed 4096x2048 RGBA 8x4 sheets with 32 512x512
      cells, then sliced them in Unity at PPU 128, Bilinear/Clamp/no
      mipmaps/alpha transparency, CompressedHQ, shared pivot (0.5, 0.342).
Used In: `BurningWarden_Idle.controller` (existing asset retained): eight
      looping `BurningWarden_Walk8_*` clips at 24fps, direct-mapped
      SimpleDirectional2D Walk state, `LocomotionPlayback` speed scaling,
      Idle <-> Walk on Speed 0.1, and Walk -> Attack. Existing Idle,
      Attack, Death, EnemyData stats and timing remain unchanged.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. Tripo job/license evidence and the source Walk FBX license
      remain Pending/TBD. The correction is a local retarget edit saved as
      a separate working result; the owner-provided FBX was not modified.
Approved for Demo: Owner approved the corrected single-direction preview
      and requested 8-direction application. Unity builder completed;
      full EditMode suite passed 331/331 and PlayMode passed 3/3, both
      with 0 failures. Final in-game visual pass remains a manual owner
      check.
```

## Assets

### Item_EmberPotion — HUD 포션 아이콘 (2026-06-20)

```text
Asset Name: Ember Potion icon
File Path: Assets/_Project/Art/UI/Icons/Items/Item_EmberPotion.png
AI Tool: ComfyUI (local); background removal via InSPyReNet (MIT). Source master 1024x1024 RGBA.
Prompt Summary: dark fantasy game item icon - ornate red/ember health potion bottle, single object, centered, transparent background. (Exact prompt/seed/workflow are embedded in the source ComfyUI PNG metadata; export to Docs/Concept/ComfyUI/ per the ComfyUI pipeline doc.)
Generated Date: 2026-06-20
Edited By: imported to Unity as a Sprite by Claude Code; used as the HUD potion flask icon.
Used In: HUD potion flask widget (PotionHudUI / AshenVeil > Setup > Build Potion HUD).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies. CONFIRM the base model/LoRA permitted commercial use; InSPyReNet rembg is MIT (ship-safe).
Approved for Demo: Yes (owner-generated and selected) - pending base-model license + prompt/seed record.
```

### Berserker character sprite sheets — Idle/Walk/Attack/Death (2026-06-28)

```text
Asset Name: Ashbound Berserker animation sheets (Idle, Walk, Attack, Death)
File Path: Assets/_Project/Art/Characters/Berserker_{Idle,Walk,Attack,Death}.png (game-ready recomposed). Source masters in Character Reference/광전사_시트/ (gitignored).
AI Tool: GPT/ChatGPT image generation for the multi-frame sheets; background removal + edge decontamination in ComfyUI (InSPyReNet-based누끼 with an added defringe/decontaminate step). Game-side recompose (uniform-grid alignment, feet baseline, 350px size normalization, bilinear rescale) by Claude Code via System.Drawing.
Prompt Summary: dark crimson-and-black armored berserker with a tattered cloak and a large double-bladed axe, Diablo-style high-angle 3/4 view, full body, consistent character/size across frames; idle/walk/attack/death sequences laid out on a grid. (Owner holds the exact generation prompts/seeds.)
Generated Date: 2026-06-28
Edited By: owner누끼 (ComfyUI) + Claude Code recompose/slice/animate (Idle 4x3/12, Walk 4x4/16, Attack first 12 of a 4x4, Death 6x2/12; PPU 256, feet pivot 0.5/0.134).
Used In: player character animation (Berserker) — Berserker_Locomotion.controller + PlayerAnimator on Player.prefab.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies. CONFIRM the base image model's commercial-use license. The ComfyUI decontamination punched ~6k interior transparent holes (erased highlights) per sheet; owner accepts (no visible in-game impact). Source masters are hand-arranged reference grids kept out of git.
Approved for Demo: Yes (owner-generated and selected) - pending base-model license + prompt record.
```

### Dungeon floor tileset — seamless flagstone texture (2026-07-06)

```text
Asset Name: Dungeon floor tiles (16-piece pattern set)
File Path: Assets/_Project/Art/Tilesets/DungeonFloor/DungeonFloor_r{0-3}_c{0-3}.png (game-ready 256px slices). Source master ArtSource/tile.png (1254x1254, gitignored - ArtSource/ holds AI masters).
AI Tool: GPT/ChatGPT image generation (owner-run). Game-side processing by Claude Code via System.Drawing: bicubic resize 1254->1024, 4x4 slice into 16x 256px pieces ordered bottom-left row-major.
Prompt Summary: Docs/Planning/ArtRequest_DemoAssets_PromptList.md section 2.1 (seamless tileable dungeon floor, cracked ash-dusted flagstones, ember flecks, strict top-down, painted dark fantasy). Seam check passed: 2x2 tiled composite shows no visible cross seams.
Generated Date: 2026-07-06
Edited By: Claude Code (resize/slice/import metas PPU 256 Bilinear; new PatternTile TileBase spreads the 4x4 grid across cells so the seamless continuity survives - Tile_DungeonGround.asset converted in place, same GUID, no scene re-bake).
Used In: 04_Test_Combat dungeon Ground tilemap (all floor cells referencing Tile_DungeonGround, including the corridor).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies. CONFIRM the base image model's commercial-use license. Old placeholder dark tint (0.16/0.14/0.18) removed - PatternTile locks color to white.
Approved for Demo: Pending owner Play Mode pass of the applied floor.
```

### Dungeon wall tileset — seamless dark stone-block texture (2026-07-06)

```text
Asset Name: Dungeon wall-top tiles (16-piece pattern set)
File Path: Assets/_Project/Art/Tilesets/DungeonWall/DungeonWall_r{0-3}_c{0-3}.png (game-ready 256px slices). Source master ArtSource/wall.png (1254x1254, gitignored).
AI Tool: GPT/ChatGPT image generation (owner-run). Game-side processing by Claude Code via System.Drawing: bicubic resize 1254->1024, 4x4 slice.
Prompt Summary: Docs/Planning/ArtRequest_DemoAssets_PromptList.md section 2.2 (seamless wall-top texture, blackened fitted stone blocks, strict top-down, painted dark fantasy).
Generated Date: 2026-07-06
Edited By: Claude Code (slice/import metas PPU 256 Bilinear; Tile_DungeonWall.asset converted in place to PatternTile, same GUID, colliderType Grid = full cell, geometrically identical to the old square-sprite collider - no scene re-bake).
Used In: 04_Test_Combat dungeon Walls tilemap (all wall/pillar cells referencing Tile_DungeonWall).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies. CONFIRM the base image model's commercial-use license. This texture is the wall TOP; the plan-B front-face texture (ArtRequest section 2.6) will pair with it for the pseudo-3D wall look and REUSES this asset unchanged.
Approved for Demo: Pending owner Play Mode pass.
```

### Dungeon wall front-face — interim synthesized band (2026-07-06)

```text
Asset Name: Dungeon wall front-face tiles (4 interim variants)
File Path: Assets/_Project/Art/Tilesets/DungeonWallFace/DungeonWallFace_c{0-3}.png
AI Tool: Derived from the AI-generated ArtSource/wall.png (see the wall-top entry above) - NOT a separate generation. Claude Code cut a 1024x256 band and baked top-lit shading (top highlight, vertical falloff, floor contact shadow) via System.Drawing.
Prompt Summary: interim stand-in for ArtRequest section 2.6 (wall front face); the real generated face texture will REPLACE these 4 files in place (same filenames/GUIDs, no code or asset change).
Generated Date: 2026-07-06
Edited By: Claude Code (band cut + gradient shading + 4x 256px slices, PPU 256; consumed by the new WallFaceTile on floor-adjacent wall cells).
Used In: 04_Test_Combat dungeon Walls tilemap - wall cells bordering open ground to the south (plan-B pseudo-3D walls).
Risk Notes: Same provenance/disclosure status as ArtSource/wall.png. Interim quality accepted until the section 2.6 texture lands.
Approved for Demo: Interim - to be replaced by the real section 2.6 face texture.
```

### Berserker 8-direction walk sheets (2026-07-07)

```text
Asset Name: Ashbound Berserker 8-direction walk cycle (SE/S/SW/W/NW/N/NE/E)
File Path: Assets/_Project/Art/Characters/Walk8/Berserker_Walk8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 4096x2048, 8x4 grid of 512px cells, 32 frames per direction). Source masters in Downloads/sprite_out/walk_8dir (owner-side, not in git; per-direction frames_dirN folders verified pixel-identical to the packed sheets).
AI Tool: owner-run generation (quarter-view 8-heading turnaround render of the Berserker, delivered as dir0..dir7 = SE,S,SW,W,NW,N,NE,E at a uniform 45-degree step and consistent camera elevation). Tool/prompt/seed record held by owner - TO FILL IN. Game-side verification and import by Claude Code (sheet-vs-frames pixel compare, bbox/feet-baseline measurement via System.Drawing).
Prompt Summary: same crimson-and-black armored berserker as the 2026-06-28 sheets, full 32-frame walk cycle rendered from 8 camera headings; clean alpha (no white fringe), figure height ~344px vs the legacy sheets' ~347px so PPU 256 carries over unchanged.
Generated Date: 2026-07-06 (delivered), integrated 2026-07-07
Edited By: Claude Code (slice 8x4/32 @512px per sheet, PPU 256, feet pivot 0.5/0.205 from the measured median ground line; 8 looping clips @24fps - same cadence as the legacy 16 @ 12fps walk - on a SimpleDirectional2D blend tree over DirX/DirY replacing the side-view Walk state motion).
Used In: player walk animation (Berserker) - Berserker_Locomotion.controller Walk state + PlayerAnimator DirX/DirY. Idle/Attack/Death stay on the 2026-06-28 side-view sheets (owner decision 2026-07-07: walk-first; the side-view snap on stop/attack is accepted until 8-dir sets exist).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies. CONFIRM the generating tool/model's commercial-use license and record prompts/seeds. Uncompressed import costs ~268MB texture memory across the 8 sheets (owner accepted for the first Play Mode pass; trim later via 16-frame subsample or a BC7 compression test - the dark figure + clean alpha may not reproduce the white-fringe problem that forced Uncompressed on the legacy sheets). Feet pivot 0.205 is a measured starting point; the stride makes the baseline wobble, so watch for vertical pop on the Walk <-> Idle switch.
Approved for Demo: Pending owner Play Mode pass (and pending tool/license record).
```

### Berserker 8-direction walk resample - 24 frames @ 18fps (2026-07-11)

```text
Asset Name: Ashbound Berserker 8-direction walk cycle, 24-frame resample (replaces the 2026-07-07 32-frame sheets IN PLACE - same filenames and GUIDs, so the controller/prefab references carry over untouched)
File Path: Assets/_Project/Art/Characters/Walk8/Berserker_Walk8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 4096x1536, 8x3 grid of 512px cells, 24 frames per direction). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_Walk_8Dir_24Frames (owner-side, not in git; individual_512 frames verified pixel-identical to the packed sheets via alpha-bbox compare).
AI Tool: owner-run Blender retarget render (warrior_unarmed_walk_retargeted_v2.blend, 42-frame source cycle at 30fps resampled to 24 frames = exact 17.56fps playback, delivered with metadata.json). Tool/prompt/seed record of the base model generation held by owner - TO FILL IN. Composition, slicing data and clip authoring by Claude Code.
Prompt Summary: same crimson-and-black armored berserker walk as the 2026-07-07 delivery, re-rendered at 24 samples per direction. DIRECTION ORDER DIFFERS from the old delivery: dir00..dir07 = SE,E,NE,N,NW,W,SW,S (counter-clockwise; the old one was SE,S,SW,W,NW,N,NE,E clockwise) - verified frame by frame before mapping onto the compass-named sheets.
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x3/24 sheets @512px cells from individual_512; PPU 176 because the new camera frames the body at ~215px vs the old ~313px, keeping the same world-space size; feet pivot 0.5/0.23 from the measured median ground line at row 394; sprite internalIDs of frames 00-23 preserved so Player.prefab's default sprite and the clip references stay valid; 8 looping clips rebuilt at 24 keys @ 18fps - same 1.33s cadence as before).
Used In: unchanged - Berserker_Locomotion.controller Walk blend tree (SimpleDirectional2D over DirX/DirY) + PlayerAnimator. Idle/Attack/Death untouched (still the 2026-06-28 side-view sheets).
Risk Notes: Steam AI content disclosure still applies; tool/license record still pending. Texture memory drops to ~201MB uncompressed (4096x1536 vs 4096x2048). PPU 176 and pivot 0.23 are measured starting points - fine-tune after the owner's Play Mode pass if the Walk <-> Idle swap pops in size or height.
Approved for Demo: INTERIM ONLY - owner Play Mode pass done 2026-07-11: mapping/size/loop all correct, but two render-setting issues (body only ~215px in canvas -> soft look at PPU 176; 24 frames @ 18fps -> perceptible judder/ghosting on fast parts; frames themselves verified clean - no baked motion blur, no frame blending, no matte residue). Owner decided a re-render: 32 frames per direction @ 24fps playback with the camera pulled in to a 310-330px body. Request spec: Docs/Planning/ArtRequest_DemoAssets_PromptList.md section 6.1. SUPERSEDED same day by the 32-frame re-render below.
```

### Berserker 8-direction walk re-render - 32 frames @ 24fps (2026-07-11)

```text
Asset Name: Ashbound Berserker 8-direction walk cycle, 32-frame re-render per the section 6.1 spec (replaces the same-day 24-frame sheets IN PLACE - same filenames and GUIDs, so controller/prefab/clip references carry over untouched; the 24-frame state is preserved in git history at commit e168a46)
File Path: Assets/_Project/Art/Characters/Walk8/Berserker_Walk8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 4096x2048, 8x4 grid of 512px cells, 32 frames per direction). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_Walk_8Dir_32Frames (owner-side, not in git; 256 individual 512x512 straight-alpha PNGs verified pixel-identical to the packed sheets via alpha-bbox compare).
AI Tool: owner-run Blender retarget render (warrior_unarmed_walk_retargeted_32f_framed.blend from warrior_unarmed_walk_retargeted_v2.blend; 42-frame source loop @ 30fps, 32 uniform samples = exact 23.414634fps playback; camera pulled in per spec, angle/lighting unchanged; no motion blur, no frame blending, no ground shadow - stated in metadata.json and consistent with receipt checks). Tool/prompt/seed record of the base model generation held by owner - TO FILL IN.
Prompt Summary: fixes the two Play Mode findings of the 24-frame pass: median body height now ~324.86px in the 512 canvas (was ~215px) so PPU returns to the project-standard 256 with no upscale blur; 32 frames @ 24fps (was 24 @ 18fps) removes the perceptible judder. Ground line at row 397 (115px above the cell bottom) -> feet pivot (0.5, 0.224609375). Zero clipped frames (delivery QA + spot checks). Direction order dir00..dir07 = SE,E,NE,N,NW,W,SW,S, same as the 24-frame drop, re-verified frame by frame on receipt.
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x4/32 sheets @512px cells - pixel-exact copy, no resize/filter/color conversion; sprite internalIDs of frames 00-23 preserved so Player.prefab's default sprite and old references stay valid, frames 24-31 got new IDs; 8 looping clips rebuilt at 32 keys @ 24fps, 1.33s cycle - stride cadence unchanged; slicer constants back to 8x4/32/PPU 256, Walk8Fps back to 24).
Used In: unchanged - Berserker_Locomotion.controller Walk blend tree (SimpleDirectional2D over DirX/DirY) + PlayerAnimator. Idle/Attack/Death untouched this pass (still the 2026-06-28 side-view sheets; no interim Idle delivery was ever imported, so nothing to remove).
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. Uncompressed texture memory back to ~268MB across the 8 sheets (4096x2048; owner previously accepted this level on 2026-07-07 - BC7 compression test remains a later option). Pivot 0.224609375 comes from the delivery's measured ground line; fine-tune only if the Walk <-> Idle swap still pops vertically.
Approved for Demo: Owner Play Mode pass DONE 2026-07-11 (sharpness and judder both fixed) - pending tool/license record only.
```

### Berserker 8-direction idle - 32 frames @ 17fps (2026-07-11)

```text
Asset Name: Ashbound Berserker 8-direction idle cycle, 32 frames per direction (NEW asset set - the first directional idle; the 2026-06-28 side-view Berserker_Idle stays on disk as a fallback but is no longer wired into the controller)
File Path: Assets/_Project/Art/Characters/Idle8/Berserker_Idle8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 4096x2048, 8x4 grid of 512px cells, 32 frames per direction) + Assets/_Project/Animation/Berserker/Berserker_Idle8_*.anim (8 looping clips). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_Idle_8Dir_32Frames (owner-side, not in git; 256 individual 512x512 straight-alpha PNGs verified pixel-identical to the packed sheets via alpha-bbox compare; supersedes the never-imported 24-frame idle delivery).
AI Tool: owner-run Blender retarget render (berserker_walk32_idle32_retargeted.blend, source "Unarmed Idle.fbx" loop frames 1-58 @ 30fps, 32 uniform samples = exact 16.842105fps playback; camera/lighting/ground line IDENTICAL to the walk 32-frame delivery per metadata "matches_walk_32frame_delivery"; no motion blur, no frame blending, no ground shadow). Tool/prompt/seed record of the base model generation held by owner - TO FILL IN.
Prompt Summary: standing idle with breathing and lateral weight shift, in place, same crimson-and-black berserker. PPU 256, feet pivot (0.5, 0.224609375) from the shared ground line (row 397, 115px above the cell bottom), body median ~337px, zero clipped frames. Direction order dir00..dir07 = SE,E,NE,N,NW,W,SW,S - same as the walk drops, re-verified frame by frame on receipt. Clips at 32 keys @ 17fps (~1.88s loop vs the 1.9s source period).
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x4/32 sheets, pixel-exact; NEW GUIDs for the Idle8 folder/sheets/clips - nothing referenced them before; Berserker_Locomotion.controller minimally edited: the existing Idle state's m_Motion swapped from the side-view clip to a new Idle8 SimpleDirectional2D blend tree over DirX/DirY - states, parameters and every transition untouched, so Attack/Death priority is preserved; PlayerAnimator now excludes the Idle state from flipX like Walk since the directional idle sprites face their heading; slicer menu 'Slice Berserker Idle 8-Dir' and builder Idle8 tree added so a rebuild reproduces this).
Used In: player idle (Berserker) - Idle state of Berserker_Locomotion.controller; the DirX/DirY values latched by PlayerAnimator while moving carry into Idle, so stopping keeps the last facing. Walk (32f @ 24fps) / Attack / Death untouched this pass.
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. Adds ~268MB uncompressed texture memory on top of the walk sheets (total ~536MB before the later BC7 pass). 17fps vs the exact 16.84fps runs the loop ~0.9% fast - imperceptible. The later Attack8/Death8 integrations removed the former side-view transition mismatch.
Approved for Demo: Owner final Play Mode pass DONE 2026-07-12 (8-direction facing, Walk <-> Idle continuity and transitions to Attack/Death verified) - pending tool/license record only.
```

### Berserker 8-direction horizontal melee attack - 32 frames @ 13fps (2026-07-11)

```text
Asset Name: Ashbound Berserker "Standing Melee Attack Horizontal", 8 directions x 32 frames, one-shot (NEW asset set; the 2026-06-28 side-view Berserker_Attack stays on disk as a fallback but is no longer wired into the controller)
File Path: Assets/_Project/Art/Characters/Attack8/Berserker_Attack8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 6144x3072, 8x4 grid of 768px cells) + Assets/_Project/Animation/Berserker/Berserker_Attack8_*.anim (8 one-shot clips, 32 keys @ 13fps, exact source rate 12.916667fps, 2.46s). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_AttackHorizontal_8Dir_32Frames (owner-side, not in git; 256 individual 768x768 straight-alpha PNGs verified pixel-identical to the packed sheets).
AI Tool: owner-run Blender retarget render (source "Standing Melee Attack Horizontal.fbx", loop frames 1-73 @ 30fps, 32 uniform samples; pixel density matches the walk/idle deliveries per metadata; no motion blur/frame blending/ground shadow). Tool/prompt/seed record held by owner - TO FILL IN.
Prompt Summary: 768px cells instead of 512 ONLY because the horizontal axe sweep spans ~725px - the character is NOT scaled (same pixel density, same PPU 256, same world size; body median ~319px vs idle ~337px is pose lean, not scale). Ground line stays 115px above the cell bottom -> pivot (0.5, 0.14973958333333334) = same world feet point as walk/idle. Wind-up and full recovery included; delivery suggests hit frames f09-f12. Direction order dir00..07 = SE,E,NE,N,NW,W,SW,S (same as walk/idle, re-verified on receipt). Zero clipped frames.
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x4/32 sheets @768px cells, pixel-exact; NEW GUIDs - nothing referenced them before; Default platform max texture size 8192 for the 6144-wide sheets; controller minimally edited: the existing Attack state's m_Motion swapped to a new Attack8 SimpleDirectional2D tree over DirX/DirY - states/params/transitions untouched, Attack->Idle exit time 0.95 and Any State->Death priority preserved. GAMEPLAY (owner request 2026-07-11): the melee swing is now a committed action - PlayerAttack locks the direction at the click, fires the hit box after an inspector-tunable meleeHitDelay (default f10 = 10/13s, the axe-contact frame, mid of the suggested f09-f12), and exposes IsAttacking for its 2.46s duration; PlayerMovement drops movement input while IsAttacking; PlayerAnimator aims DirX/DirY at the cursor on the swing and freezes heading updates during it. Projectile basic attack (Arcanist) unchanged.)
Used In: player basic attack (Berserker) - Attack state of Berserker_Locomotion.controller + PlayerAttack/PlayerMovement/PlayerAnimator. Walk (32f@24fps) / Idle (32f@17fps) / Death untouched this pass.
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. TEXTURE MEMORY: +~604MB uncompressed (6144x3072x4 x8) on top of walk+idle ~536MB = ~1.14GB total for the Berserker sets - a BC7 compression pass before the demo build is now strongly recommended. GAMEPLAY: the skill cooldown (Skill_AshCleave 0.5s) is now shorter than the committed swing (2.46s), so the effective attack period is ~2.46s / AttackSpeed - a large pace change vs the old instant-hit 0.5s loop. 2026-07-11 (owner-approved, after the attack Play Mode pass): the previously dormant StatType.AttackSpeed stat is now wired end to end - PlayerController pushes the equipment percent bonus into PlayerAttack (scales swing lock, hit delay and cooldown), PlayerAnimator mirrors the final multiplier into the new AttackSpeed animator parameter, and the Attack state's speed-multiplier parameter plays the animation at the same rate, so attack-speed items speed everything up in lockstep. PlayerAttack.baseAttackSpeed (Inspector) is the class-level pace tuning knob; a shorter re-render stays the fallback option. Owner tuning 2026-07-11: baseAttackSpeed default set to 1.37 -> base swing ~1.80s (hit lands ~0.56s, animation plays 1.37x - all in lockstep). The three blade items now carry the AttackSpeed percent stat for in-game testing: AshPracticeBlade +8, EmberforgedBlade +15, PyrewardenEdge +25 (e.g. Pyrewarden equipped -> 1.71x -> ~1.44s swing). Max texture size 8192 required (fine on desktop targets).
Approved for Demo: Owner Play Mode pass DONE 2026-07-11 (attack pace + attack-speed pipeline verified) - pending tool/license record only.
```

### Berserker 8-direction falling-forward death - 32 frames @ 12fps (2026-07-11)

```text
Asset Name: Ashbound Berserker "Falling Forward Death", 8 directions x 32 frames, one-shot with the final f31 pose held (NEW asset set; the 2026-06-28 side-view Berserker_Death stays on disk as a fallback but is no longer wired into the controller). Completes the directional set: all four states (walk/idle/attack/death) are now 8-direction.
File Path: Assets/_Project/Art/Characters/Death8/Berserker_Death8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 6144x3072, 8x4 grid of 768px cells) + Assets/_Project/Animation/Berserker/Berserker_Death8_*.anim (8 one-shot clips, 32 keys @ 12fps, exact source rate 12.077922fps, 2.67s). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_DeathFallingForward_8Dir_32Frames (owner-side, not in git; 256 individual 768x768 straight-alpha PNGs verified pixel-identical to the packed sheets).
AI Tool: owner-run Blender retarget render (source "Falling Forward Death.fbx", frames 1-78 @ 30fps, 32 uniform samples; same pixel density/camera family as the other 32f deliveries; no motion blur/frame blending/ground shadow). Tool/prompt/seed record held by owner - TO FILL IN.
Prompt Summary: f00 = standing, f31 = collapsed on the ground. DEATH-SPECIFIC PIVOT (0.5, 0.3776041666666667) - the fallen body and axe project below the ground line on screen, so the delivery raises the baseline to 290px above the cell bottom (vs 115px on walk/idle/attack); same PPU 256, so the character's world position does not shift when the death starts. Direction order dir00..07 = SE,E,NE,N,NW,W,SW,S (same as the other drops, re-verified on receipt). Zero clipped frames.
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x4/32 sheets @768px cells, pixel-exact; NEW GUIDs; Default platform max texture size 8192; controller minimally edited: the existing Death state's m_Motion swapped to a new Death8 SimpleDirectional2D tree over DirX/DirY - Any State -> Death on Dead (duration 0, no self-transition) and Death -> Idle on !Dead (revive) both preserved, no exit-time transition exists so the non-looping clip holds f31 for as long as Dead stays true. Direction locks naturally at death: HandleDeath disables PlayerMovement/PlayerAttack, so DirX/DirY stop changing. PlayerAnimator adds Death to the flipX exclusion (no side-view state remains); PlayerAttack.OnDisable now drops a mid-swing commit so a revived player is not movement-locked by a stale timer.)
Used In: player death (Berserker) - Death state of Berserker_Locomotion.controller. Walk (24fps) / Idle (17fps) / Attack (13fps @ AttackSpeed) untouched this pass.
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. TEXTURE MEMORY: +~604MB uncompressed -> ~1.75GB total for the four Berserker sets - the BC7 compression pass is now urgent before any build. Death ignores AttackSpeed (plays at 1x always, intended).
Approved for Demo: Owner Play Mode pass DONE 2026-07-11 (death + hitbox fit verified) - pending tool/license record only.
```

### Berserker Q skill (Ruin Leap) run-jump-attack - 8 dir x 48 frames @ 13fps (2026-07-11)

```text
Asset Name: Ashbound Berserker "Standing Melee Run Jump Attack" for the Q skill (Ruin Leap), 8 directions x 48 frames, one-shot. FINAL package used (Unity_QSkill_RunJumpAttack_8Dir_48Frames_FINAL - supersedes the non-FINAL drop, which was NOT used; weapon_motion_correction smoothing applied by the render pipeline on source frames 44-60).
File Path: Assets/_Project/Art/Characters/Q8/Berserker_Q8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 8192x6144, 8x6 grid of 1024px cells) + Assets/_Project/Animation/Berserker/Berserker_Q8_*.anim (8 one-shot clips, 48 keys @ 13fps, exact source rate 12.818182fps, 3.69s). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_QSkill_RunJumpAttack_8Dir_48Frames_FINAL (owner-side, not in git; 384 individual 1024x1024 straight-alpha PNGs verified pixel-identical to the packed sheets).
AI Tool: owner-run Blender retarget render (source "Standing Melee Run Jump Attack (1).fbx", Mixamo; 48 uniform samples; no motion blur/frame blending/ground shadow; zero clipped frames). Tool/prompt/seed record held by owner - TO FILL IN.
Prompt Summary: 1024px cells (jump height + axe-slam reach at the same pixel density - canvas padding, not scaling). Ground line 219px above the cell bottom -> pivot (0.5, 0.2138671875), PPU 256 - same world feet point as the other sets. Delivery hit window f22-f24, primary hit f23. Forward root motion removed; jump arc, landing and weight shift kept in-frame. Direction order dir00..07 = SE,E,NE,N,NW,W,SW,S (verified on receipt).
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x6/48 sheets @1024px cells, pixel-exact; NEW GUIDs; Default platform max size 8192. Controller ADDITIVE edit: new QSkill trigger + QSkill state (Q8 SimpleDirectional2D tree over DirX/DirY) + Idle->QSkill / Walk->QSkill trigger transitions + QSkill->Idle exit-time 0.95 - existing states/transitions untouched, Any State->Death still overrides Q. GAMEPLAY: SkillCaster's Dash kind (Ruin Leap) reworked from instant teleport to a committed leap - aim direction locked at cast, flight interpolates via MovePosition from the cast point to the wall-swept destination over the run+jump frames, landing snap + existing DamageCircle AoE fire at leapHitTime (default f23 = 23/13s, Inspector-tunable; timer pattern like the basic attack, NO AnimationEvents added), movement input and basic attacks locked for leapDuration (3.69s), death cancels the leap. E/R skills and the Arcanist unchanged.)
Used In: player Q skill (Berserker) - QSkill state of Berserker_Locomotion.controller + SkillCaster/PlayerAttack/PlayerMovement/PlayerAnimator. Walk/Idle/Attack/Death untouched this pass (hash-verified).
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. TEXTURE MEMORY: resolved by the same-day BC7 pass (below). Q commits the player for 3.69s (impact at 1.77s) - pace tuning knobs: leapHitTime/leapDuration on SkillCaster, or a QSkill state speed parameter later. Flight is a straight-line lerp over the run+jump window (uniform speed; retune if the run phase reads too floaty). Enemies in the flight path can be nudged by solver contacts (leap passes through them; pre-existing behavior class).
Approved for Demo: Owner Play Mode pass DONE 2026-07-11 - pending tool/license record only.
```

### Berserker battlecry buff cast (E slot) - 8 dir x 32 frames @ 11fps (2026-07-11)

```text
Asset Name: Ashbound Berserker "Standing Taunt Battlecry", 8 directions x 32 frames, one-shot buff-cast animation. The delivery is labeled "W skill", but this project deliberately reserves W for WASD movement (SkillCaster comment) - the animation is wired to the EXISTING E-slot SelfBuff skill (Skill_BloodRoar: +10 attack power for 6s, 12s cooldown).
File Path: Assets/_Project/Art/Characters/Buff8/Berserker_Buff8_{SE,S,SW,W,NW,N,NE,E}.png (8 sheets, 6144x3072, 8x4 grid of 768px cells, BC7) + Assets/_Project/Animation/Berserker/Berserker_Buff8_*.anim (8 one-shot clips, 32 keys @ 11fps, exact source rate 10.941176fps, 2.91s). Source masters in Documents/Codex/2026-07-11/ww/outputs/Unity_WSkill_Battlecry_8Dir_32Frames (owner-side, not in git; 256 individual 768x768 straight-alpha PNGs verified pixel-identical to the packed sheets).
AI Tool: owner-run Blender retarget render (Mixamo "Standing Taunt Battlecry"); no motion blur/frame blending/ground shadow; zero clipped frames. Tool/prompt/seed record held by owner - TO FILL IN.
Prompt Summary: buff-cast expression only - the buff duration is decoupled from the clip. Ground line 203px above the cell bottom -> pivot (0.5, 0.2643229166666667), PPU 256, no net root motion. Delivery buff-apply window f07-f09, primary f08, shout hold f08-f17. Direction order dir00..07 = SE,E,NE,N,NW,W,SW,S (verified on receipt).
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Claude Code (composed 8x4/32 sheets @768px, pixel-exact, BC7; NEW GUIDs. Controller ADDITIVE edit: BuffSkill trigger + BuffSkill state (Buff8 tree over DirX/DirY) + Idle/Walk->BuffSkill + BuffSkill->Idle exit 0.95; Any State->Death overrides. GAMEPLAY: SkillCaster's SelfBuff kind reworked from instant apply to a committed cast - clip plays toward the LAST facing (no aim redirect; DirX/DirY latched), the existing PlayerStats.AddTimedModifier buff lands exactly once at buffApplyTime (default f08 = 8/11s, Inspector-tunable; timer pattern, no AnimationEvents), buff values/duration keep coming from the SkillData asset (nothing hardcoded), movement/basic attacks/other commits locked for buffCastDuration (2.91s) via the new SkillCaster.IsBusy, re-entry blocked so the buff cannot double-apply, dying before f08 cancels the unlanded buff while a landed buff persists on the stat timer.)
Used In: player E skill (Blood Roar) - BuffSkill state of Berserker_Locomotion.controller + SkillCaster/PlayerAttack/PlayerMovement/PlayerAnimator. Walk/Idle/Attack/Death/Q8 untouched this pass (hash-verified).
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. +~151MB BC7 (~604MB uncompressed avoided). Owner pace decision 2026-07-11: the BuffSkill state plays at 3x speed (m_Speed 3) so the visual cast finishes in ~0.97s with the buff landing at ~0.24s (f08); SkillCaster.buffApplyTime (8/33s) and buffCastDuration (30/33s, ~0.91s input lock) are authored against that speed - retune both together if the state speed changes. Re-cast stacking follows the existing AddTimedModifier policy (additive list), but the 12s cooldown > 6s duration makes overlap impossible in practice.
Approved for Demo: Owner final Play Mode pass DONE 2026-07-12 (cast animation, buff timing, input recovery and direction lock verified) - pending tool/license record only.
```

### Berserker R skill - 360 Low radial melee, 8 dir x 32-frame clip @ 12fps / state 2x (2026-07-11, tuned 2026-07-12)

```text
Asset Name: Ashbound Berserker "Standing Melee Attack 360 Low" for the R skill (Execution Spin), 8 directions x 32 frames, one-shot radial melee animation.
File Path: Assets/_Project/Art/Characters/RSkill360Low8/direction_XX_YYYdeg/rskill_360low_dXX_f00..f31.png (256 individual 768x768 straight-alpha PNG Sprites, BC7/CompressedHQ) + Assets/_Project/Animation/Berserker/Berserker_R_360Low_{SE,E,NE,N,NW,W,SW,S}.anim (8 one-shot clips, 32 keys @ 12fps; exact source correspondence 12.4fps, Unity-recommended rate 12fps). Source package: Documents/Codex/2026-07-11/ww/outputs/Unity_RSkill_360Low_8Dir_32Frames (metadata.json and README_KO.txt are the authority).
AI Tool: owner-run Blender retarget render (Mixamo "Standing Melee Attack 360 Low.fbx", source frames 1-76 @ 30fps sampled to 32 frames; action MIXAMO_StandingMeleeAttack360Low_RSKILL). Tool/prompt/seed record of the base model generation held by owner - TO FILL IN.
Prompt Summary: standing low 360-degree melee spin with no net root movement. Direction order is PACKAGE-SPECIFIC and preserved exactly: dir00=SE, dir01=E, dir02=NE, dir03=N, dir04=NW, dir05=W, dir06=SW, dir07=S. The full turn is contained inside each directional clip; the starting heading stays latched in gameplay. Canvas 768x768, PPU 256, ground line 172px above bottom, pivot (0.5, 0.22395833333333334), zero empty/clipped/edge-touching frames. Active contact f10-f18; single radial AoE authored at f14.
Generated Date: 2026-07-11 (delivered and integrated)
Edited By: Codex (copied all 256 PNGs byte-for-byte without crop/resize/reorder; imported as individual Single/FullRect Sprites with no mipmaps, Clamp, Bilinear, alpha transparency, NPOT scaling disabled and CompressedHQ. Created 8 stable .anim assets and added RSkill trigger/state + RSkill360Low8 SimpleDirectional2D tree to the existing controller asset. Existing controller/prefab/ExecutionSpin asset GUIDs preserved.)
Used In: player R skill (Skill_ExecutionSpin, existing 8s cooldown / 2.2 radius / damage values). The clips remain authored at 12fps, while the RSkill Animator state plays at 2x (effective 24fps; owner pacing adjustment 2026-07-12). SkillKind.RadialMelee commits the player for 32/24s, applies the existing DamageCircle exactly once at f14 (14/24s), and uses the existing HashSet<Health> collider de-duplication. PlayerMovement/PlayerAttack gate through SkillCaster.IsBusy; PlayerAnimator triggers RSkill without changing DirX/DirY or Transform rotation; Any State -> Death remains the only interruption.
Risk Notes: Steam AI content disclosure and generating-tool commercial-use record remain required. Adds ~58.9MiB of PNG source data plus 256 .meta files; Git LFS policy must be decided before staging. Individual BC7 imports add runtime texture memory and many asset files. Automated EditMode/PlayMode validation covers 256 import contracts, 8 clips, Animator transitions, f14 one-hit gameplay logic and Transform stability; the owner completed the final visual/timing pass after the 2x pace adjustment on 2026-07-12.
Approved for Demo: Owner final Play Mode pass DONE 2026-07-12 (8 directions, 2x playback, f14 hit timing, input lock/recovery, axe motion and start/end position verified) - pending tool/license and Git LFS records only.
```

### Berserker directional sets: BC7 compression pass (2026-07-11)

```text
Asset Name: Texture compression switch for all five Berserker 8-direction sets (Walk8/Idle8/Attack8/Death8/Q8 - 40 sheets)
File Path: Assets/_Project/Art/Characters/{Walk8,Idle8,Attack8,Death8,Q8}/*.png.meta (DefaultTexturePlatform textureCompression 0 -> 2 = CompressedHQ = BC7 on desktop, quality 50; resolution, PPU, pivots, sprite rects and GUIDs untouched - meta setting only).
AI Tool: not an asset generation - import-setting pass by Claude Code, owner-approved 2026-07-11 after the Q-skill Play Mode pass.
Prompt Summary: uncompressed RGBA32 had grown to ~3.35GB across the five sets (walk/idle 268MB each, attack/death 604MB each, Q 1.6GB); BC7 is 4:1 -> ~840MB. The original Uncompressed rule existed for the legacy GPT sheets, whose matte residue makes block compression bleed a white fringe; the Blender renders have clean straight alpha, so BC7 was always the plan (noted in the 2026-07-07 walk entry). All sheet dimensions are multiples of 4 (BC requirement). Legacy side-view sheets stay Uncompressed.
Generated Date: 2026-07-11
Edited By: Claude Code (40 metas + CharacterSheetSlicer.SliceGrid gained a compression parameter - legacy menus keep Uncompressed, the five 8-dir menus pass CompressedHQ so re-slices preserve BC7).
Used In: all Berserker animation sheets.
Risk Notes: first Unity focus re-imports 40 large textures with BC7 encode - expect several minutes and Library growth. The owner completed the final compressed-sprite Play Mode pass on 2026-07-12 with no animation blocker reported. If a future target GPU shows artifacts, revert remains possible per sheet (textureCompression 2 -> 0) or per set via the slicer parameter.
Approved for Demo: Owner final visual Play Mode pass DONE 2026-07-12 for Walk/Idle/Attack/Death and skill animation states - pending tool/license record only.
```

### Berserker player animation suite - final owner acceptance (2026-07-12)

```text
Status: GAMEPLAY / ANIMATION INTEGRATION COMPLETE.
Owner Verification: Final Play Mode measurement completed 2026-07-12.
Verified Core States: Walk, Idle, basic Attack, Death.
Verified Skill States: QSkill (Ruin Leap), BuffSkill (Blood Roar, E slot), RSkill (Execution Spin, final 2x state playback).
Verified Transitions: Walk <-> Idle; locomotion -> Attack/Q/Buff/R; one-shot recovery to locomotion; Any State -> Death priority; Death -> Idle on revive.
Verified Runtime Behavior: 8-direction mapping and facing locks, hit/apply timing, committed input locks and recovery, no duplicate R hit, and no visible Transform/root-motion jump.
Remaining Records Only: generating-tool/model commercial-use documentation, Steam AI disclosure alignment and Git LFS policy. These are administrative/repository tasks, not unfinished animation implementation.
```

### Berserker sprite-sheet AI source clarification (owner confirmation 2026-07-29)

```text
Owner Attestation: The AI-generation source of the Ashbound Berserker sprite
                   sheets is GPT.
Authoritative Recording Rule:
  - Record GPT as the AI-generation source for the Berserker sprite sheets.
  - Do not substitute Blender, Mixamo or ComfyUI for GPT in the generating-tool
    field. If evidence confirms their use, record them separately as retargeting,
    animation, rendering, composition or post-processing stages.
  - Do not add Tripo to a Berserker asset record unless an asset-specific Job ID
    or source-to-final mapping proves that it contributed to that asset.
Evidence Status: Source family confirmed by the owner. Exact GPT product/service,
                 model/version, plan, generation date, prompt, seed/workflow and
                 commercial-use terms still require evidence and remain open.
Scope: This clarification applies to the nine Berserker sprite-sheet records
       marked TO FILL IN above. It does not by itself clear those records.
Steam Survey Rule: Disclose the GPT-generated source and separately describe any
                   verified downstream processing for assets included in the
                   submitted build. Keep superseded and non-shipping assets
                   distinguished from current release assets.
```

### Tripo paid-plan provenance evidence (2026-07-19)

```text
Provider / Plan: Tripo Studio Pro (owner account).
Owner Attestation: The owner confirms Tripo was paid for before production use.
Evidence: Docs/Compliance/AI/Tripo/Evidence/ contains the supplied Pro membership
          screen and all four usage-history pages. Original PNGs are indexed and
          SHA-256 hashed in Docs/Compliance/AI/Tripo/EVIDENCE_INDEX.md.
Verified Facts: Pro shown; expiry 2026-08-06; +3000 credit event at
                2026-07-06 19:57:32; completed image-to-model, retopology and
                rigging operations shown through 2026-07-18.
Commercial-Use Status: Supported for paid-plan generations under the current
                       Tripo Paid Users terms. This clears the former generic
                       "generating tool commercial-use license unknown" risk
                       for jobs verified as paid-plan generations.
Open Mapping Work: Each shipped Tripo base model still needs a gallery/detail
                   capture connecting its generation timestamp or Job ID to
                   the GPT input, Blender source and Unity final asset. See
                   Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Timing Note: One image-to-model operation at 2026-07-06 19:52:38 and one
             retopology operation at 19:54:44 appear before the +3000 event.
             Do not treat those two specific jobs as cleared solely from this
             ledger; identify them as unused tests or attach evidence showing
             paid coverage if they contributed to a shipped asset.
Audit Risk: Medium until per-asset mapping is complete; target Low after the
            Required Completion Condition in the Tripo evidence README passes.
```

### HollowThrall enemy - first real monster art, idle/walk 8-direction sets (2026-07-19)

```text
Tool: Owner pipeline for 3D-required characters (owner confirmation
      2026-07-19): GPT source image -> Tripo Studio image-to-model (paid
      Pro plan; see the Tripo provenance evidence section above) ->
      Blender 8-direction render -> GPT-assisted sheet composition.
      Owner rule recorded the same day: deliveries that are plain image
      sheets are GPT-only; monsters, characters and projectiles that
      need 3D go through the GPT -> Tripo -> Blender pipeline.
Delivered: 17 PNGs under Assets/_Project/Art/Enemies/HollowThrall/ -
      Idle8/ and Walk8/ (8 direction sheets each, 4096x2048, 8x4 grid of
      512px cells, 32 frames per sheet) plus Idle/HollowThrall_Idle_S.png
      (byte-identical duplicate of the Idle8 south sheet, kept as
      delivered).
Integrated As: re-sliced to the project sprite convention (uniform
      512x512 cells, PPU 256, feet pivot 0.5/0.224609375, BC7
      CompressedHQ on the Default platform, deterministic internal IDs)
      and wired to Enemy_Base.prefab through EnemyData_HollowThrall:
      HollowThrall_Locomotion.controller + EnemyAnimator drive Idle8/
      Walk8 blend trees from movement velocity.
Direction Note: the delivery's east/west axis is MIRRORED against its
      file names (verified frame-by-frame on 2026-07-19): *_E sheets
      face west and vice versa, including both diagonals; N and S are
      correct. The animation clips map gameplay direction to the
      mirrored source sheet, so in-game facing is correct. Every future
      drop must be re-verified visually before wiring.
Commercial-Use Status: covered by the Tripo Terms of User Agreement -
      Paid Users for paid-plan generations (evidence section above).
      Per-job mapping (generation timestamp / Job ID -> this asset) is
      still Pending in Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: all PNGs stored as Git LFS objects under the 2026-07-19
      Assets/_Project/Art PNG rule.
```

### HollowThrall attack set - 8-direction contact swing (2026-07-19)

```text
Tool: same owner pipeline as the HollowThrall idle/walk sets (GPT source
      image -> Tripo Studio image-to-model, paid Pro -> Blender
      8-direction render -> GPT sheet composition; owner confirmation
      2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/HollowThrall/Attack/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet).
Integrated As: re-sliced to the project sprite convention (uniform
      512x512 cells, PPU 256, feet pivot 0.5/0.224609375, BC7
      CompressedHQ Default platform, internal IDs 81000000000000+frame)
      and wired as the Attack state of HollowThrall_Locomotion: one-shot
      32fps clips (exactly 1.0s, matching the default contact cooldown),
      triggered by EnemyController.OnContactAttack when a contact hit
      actually lands - presentation only, damage timing unchanged.
Direction Note: same E/W mirror as the idle/walk delivery (verified
      frame-by-frame 2026-07-19; N/S correct, E/W and both diagonal
      pairs swapped). Clips map gameplay direction to the mirrored
      source sheet.
Size Check (owner request): render framing matches the idle/walk sets;
      bounding-box differences are pose-driven (attack crouch ~264px
      vs idle stand ~322px, in line with walk ~258px), so the shared
      import convention keeps the in-game scale identical.
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### Main menu theme - AI-generated BGM via Google Gemini (2026-07-19)

```text
Tool: Google Gemini music generation service, PAID subscription (owner
      confirmation 2026-07-19).
Delivered: 메인메뉴.m4a (AAC 48kHz stereo, 30.85s), kept outside the
      repo; converted offline (ffmpeg) to
      Assets/_Project/Audio/BGM/MainMenu_Theme_Loop.wav (PCM 48kHz,
      Vorbis-streamed at build like the other BGM).
Integrated As: MenuBgm AudioSource in 00_MainMenu, looping on its own
      clock - deliberately independent of the background video's
      crossfade cycle (owner request); the video clip's embedded audio
      is muted so nothing double-plays or cuts at handoffs. Settings
      master volume covers it via AudioListener.volume.
Commercial-Use Status: owner attests paid-plan generation; capturing
      the applicable Google terms into the compliance evidence pack is
      pending (alongside the Tripo records).
Steam AI disclosure: yes, include in the AI-generated content notice
      (music).
Git LFS: stored via the audio LFS rules (*.wav).
```

### RotHound death set - 8-direction collapse for the corpse-linger flow (2026-07-19)

```text
Tool: same owner pipeline (GPT source image -> Tripo Studio
      image-to-model, paid Pro -> Blender 8-direction render -> GPT
      sheet composition; owner confirmation 2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/RotHound/Death/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet;
      hash-verified distinct from the attack set). Final frames leave
      the hound lying on its side in direction-appropriate poses.
Integrated As: re-sliced to the project sprite convention and wired as
      the Death state of RotHound_Locomotion (one-shot 24fps clips =
      1.33s collapse, the HollowThrall death rhythm; Any State -> Dead
      bool, no exit transitions so the last frame holds as the corpse).
      EnemyDeathPresentation's gray fall-over fallback automatically
      yields to the real animation now that the controller exposes
      'Dead' - no code change.
Direction Note: DIRECT mapping, not mirrored (verified frame-by-frame
      2026-07-19, consistent with the whole RotHound batch).
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### RotHound attack set - 8-direction bite (2026-07-19)

```text
Tool: same owner pipeline (GPT source image -> Tripo Studio
      image-to-model, paid Pro -> Blender 8-direction render -> GPT
      sheet composition; owner confirmation 2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/RotHound/Attack/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet;
      content hash-verified distinct from the idle set).
Integrated As: re-sliced to the project sprite convention and wired as
      the Attack state of RotHound_Locomotion: one-shot 40fps clips
      (exactly 0.8s = RotHound's attackCooldown, so a bite completes
      just as the next hit can land), triggered by
      EnemyController.OnContactAttack on landed melee hits. Death set
      still pending (gray fall-over fallback remains).
Direction Note: DIRECT mapping, not mirrored (verified frame-by-frame
      2026-07-19, consistent with the whole RotHound batch).
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### RotHound idle set - replaces the interim 1-frame stance (2026-07-19)

```text
Tool: same owner pipeline (GPT source image -> Tripo Studio
      image-to-model, paid Pro -> Blender 8-direction render -> GPT
      sheet composition; owner confirmation 2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/RotHound/Idle/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet).
Integrated As: re-sliced to the project sprite convention (uniform 512
      cells, PPU 256, feet pivot, BC7, internal IDs
      81000000000000+frame). The 8 interim 1-frame RotHound_Idle8_*
      clips were REWRITTEN IN PLACE as full 32-frame 17fps loops
      (project idle rhythm) - same clip files and guids, so
      RotHound_Locomotion needed no change.
Direction Note: DIRECT mapping, not mirrored (verified frame-by-frame
      2026-07-19, consistent with the Run set from the same batch).
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### RotHound run set - first quadruped enemy art (2026-07-19)

```text
Tool: same owner pipeline as the HollowThrall sets (GPT source image ->
      Tripo Studio image-to-model, paid Pro -> Blender 8-direction
      render -> GPT sheet composition; owner confirmation 2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/RotHound/Run/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet).
      Run only - idle and death sets pending.
Integrated As: re-sliced to the project sprite convention (uniform
      512x512 cells, PPU 256, feet pivot 0.5/0.224609375, BC7
      CompressedHQ Default platform, internal IDs 81000000000000+frame)
      and wired as RotHound_Locomotion: Run8 blend tree (32f @ 24fps,
      looping) as the Walk state, plus interim 1-frame Idle8 clips cut
      from run frame 0 (a stable standing stance) until a real idle
      sheet arrives - swapping later touches only the 8 idle clips.
Direction Note: this delivery is NOT mirrored - all 8 sheets face their
      file-name direction (verified frame-by-frame 2026-07-19), unlike
      the HollowThrall series. Clips map directions DIRECTLY. Every
      drop must keep being verified visually; the orientation is not
      stable across deliveries.
Size Decision (owner request 2026-07-19: max height about 2/3 of the
      player): measured screen heights at scale 1 - player idle ~305px,
      hound S 307 / E 330-333 / N 396 (max). Target 2/3 x 305 = ~203px
      -> EnemyData_RotHound.scale set to 0.5 (203/396 = 0.513, rounded
      down so every direction stays under the cap). Uniform scale, no
      art distortion; tune the single scale field in Play Mode if
      needed. meleeRange set to 1.1 for the smaller body.
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### HollowThrall death set - 8-direction collapse for the corpse-linger flow (2026-07-19)

```text
Tool: same owner pipeline as the other HollowThrall sets (GPT source
      image -> Tripo Studio image-to-model, paid Pro -> Blender
      8-direction render -> GPT sheet composition; owner confirmation
      2026-07-19).
Delivered: 8 PNGs under Assets/_Project/Art/Enemies/HollowThrall/Death/
      (4096x2048 each, 8x4 grid of 512px cells, 32 frames per sheet;
      an earlier single-direction Death_S drop was superseded by this
      full set). The final frames leave the body lying displaced in the
      fall direction - baked into the cells, so uniform slicing
      reproduces the corpse placement exactly.
Integrated As: re-sliced to the project sprite convention (uniform
      512x512 cells, PPU 256, feet pivot 0.5/0.224609375, BC7
      CompressedHQ Default platform, internal IDs 81000000000000+frame)
      and wired as the Death state of HollowThrall_Locomotion: one-shot
      24fps clips (1.33s collapse, snappier than the player's 12fps
      drama on purpose - mobs die in numbers), Any State -> Death on
      the Dead bool, no exit transitions so the last frame holds as the
      corpse for EnemyDeathPresentation's linger/fade flow.
Direction Note: same E/W mirror as every previous delivery in this
      series (verified frame-by-frame 2026-07-19; N/S correct, E/W and
      both diagonal pairs swapped). Clips map gameplay direction to the
      mirrored source sheet.
Size Check: frame-0 bounding boxes differ from Idle only by pose (the
      death starts mid-crumple, height ~202px vs idle stand ~322px at
      comparable width); the 512-grid framing matches, so the shared
      import convention keeps the in-game scale identical.
Commercial-Use Status: Tripo Terms of User Agreement - Paid Users;
      per-job mapping Pending in
      Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Steam AI disclosure: yes, include in the AI-generated content notice.
Git LFS: stored under the Assets/_Project/Art PNG rule.
```

### Town art set - tiles, props, healer portrait (2026-07-14)

```text
Tool: Owner's image-generation pipeline (GPT image gen), prompts from
      Docs/Planning/ArtRequest_DemoAssets_PromptList.md sections 2.4, 2.5,
      3.2-4/5/6/7/8.
Delivered: 마을타일 (town ground, ArtRequest 2.4), 마을_길 (road, 2.5),
      천막 (tent, 3.2-4), 울타리 (fence, 3.2-5), 상자+통 (crate+barrel, 3.2-6),
      랜턴 기둥 (lantern post, 3.2-7), 잿불지기_초상화 (healer portrait, 3.2-8).
Integrated As: Assets/_Project/Art/Town/{TownGround, TownRoad, Fence,
      CrateBarrel, LanternPost, Tent, EmberkeeperPortrait}.png
      - Tiles: resized 1254->1024, sliced 4x4 = 16 variants @ 256px (PPU 256);
        TownSceneBuilder mirrors them into Tile assets under
        Art/Tilesets/Town/ and stamps ground + road with a seeded random.
      - Props: Single sprites, pivot at measured content bottom-center,
        per-asset PPU chosen for the in-game target size (fence 900,
        crate set 740, lantern 760, tent 350); uncompressed (1254px is not
        BC-block aligned, and GPT cutouts carry white-fringe risk).
      - Portrait: UI sprite on the healer dialogue panel.
Replaced: the colored blockout placeholders from the 2026-07-14 town pass
      (campfire and Emberkeeper/waystone bodies still await their art).
Steam AI disclosure: yes, include in the AI-generated content notice.
```

### Town campfire - 16-frame animated sheet (2026-07-14)

```text
Tool: Owner's image-generation pipeline, prompt base ArtRequest 3.2-3.
Delivered: 모닥불_투명.png (1254², RGBA, 4x4 = 16 flicker frames on one
      slightly-perspectived plate).
Integrated As: Assets/_Project/Art/Town/Campfire.png - resized to 1024²,
      grid-bleed below each cell's stone-ring bottom erased (flame tips of
      the row below poked into cell bottoms), sliced 16 x 256px with
      PER-SPRITE measured pivots (ring bottoms drift 188..242px by grid row,
      column centers drift too; per-cell pivots cancel it so the ring stays
      planted during playback). PPU 180 (~1.13 unit ring).
Animation: TownSceneBuilder builds Animation/Town/Campfire_Burn.anim
      (ping-pong 0..15..1 @ 12fps - the sheet ramps small-to-tall, a
      straight loop would snap) + Campfire.controller, Animator wired on
      PH_3.2-3_Campfire at town build.
Steam AI disclosure: yes, include in the AI-generated content notice.
```

### Town palisade wall - top + face (2026-07-15)

```text
Tool: Owner's image-generation pipeline, prompts recorded in ArtRequest 2.7.
Delivered: 벽 상판.png (log-end tops, seamless), 벽 앞면.png (vertical
      sharpened palisade face, top-lit, gray fog above the tips).
Integrated As: Assets/_Project/Art/Town/TownWallTop.png (resized 1254->1024,
      16 x 256px variants) and TownWallFace.png (rows 0-313 band with tips +
      rope resized to 1024x256 = 4 face variants; the fog sky was keyed out
      by per-column top-down scan so the spike silhouette shows the dark
      void, and the bottom 38% got a ground-contact shadow gradient).
      TownSceneBuilder mirrors both into Art/Tilesets/Town/Tile_TownWall.asset
      (WallFaceTile - same pseudo-3D scheme as the dungeon: south-facing
      cells show the face, the rest the top pattern by cell position).
Steam AI disclosure: yes, include in the AI-generated content notice.
```

### Emberkeeper NPC idle set + hut (2026-07-15)

```text
Tool: Owner's Codex 3D render pipeline (EmberWarden idle) + image pipeline (hut).
Delivered: EmberWarden_Idle_Sheet_01/02.png (96 frames total, 512px cells,
      8fps, 12s loop; sheet1 4096x4096 = frames 000-063, sheet2 4096x2048 =
      064-095) and 잿불지기_오두막.png (hut with dirt-patch yard, 1254², RGBA).
Integrated As: Assets/_Project/Art/Town/EmberWarden/ (both sheets, Multiple,
      96 sprites EmberWarden_Idle_000..095, pivot (0.5, 0.134) - matches the
      measured ground line (frame bottoms stable within 1px), PPU 256,
      Full Rect, BC7 CompressedHQ => ~24MB runtime vs 96MB uncompressed) and
      Art/Town/EmberkeeperHut.png (stray gray remnants cleaned, pivot at the
      STRUCTURE base (0.5, 0.26) so the dirt yard stays walk-in-front,
      PPU 256, uncompressed).
Animation: TownSceneBuilder builds Animation/Town/EmberWarden_Idle.anim -
      96 keys @ 8fps PLUS a closing key re-placing frame 000 at exactly 12.0s
      (owner spec: every frame holds a full 1/8s, loop length exactly 12s -
      deliberate departure from the older last-key-ends-clip pattern) +
      EmberWarden.controller, Animator wired on the Emberkeeper marker.
Verification: frames 000/063/064/095 rect math matches the delivery manifest;
      sheet1->sheet2 (063->064) and loop (095->000) junctions visually
      continuous; ground line stable (442-443px, +-1px).
Steam AI disclosure: yes, include in the AI-generated content notice.
```

### Waystone gateway portal - static frame (2026-07-16)

```text
Asset Name: Ember gateway / waystone portal (ArtRequest section 3.2-2)
File Path: Assets/_Project/Art/Town/Gateway.png
AI Tool: Owner's image pipeline. Delivered gateway_sprite.png (1774x887 RGBA),
      an 8x3 = 24-cell hand-arranged sheet of one stone arch portal with an
      ember-orange swirl core; background already alpha-cut.
Generated Date: 2026-07-16
Edited By: Claude Code first tried an animated 24-frame loop but the cells were
      INDEPENDENT generations (stone arch differs ~3-5px in scale/shape per
      cell, not a rigid render sequence), so playback trembled. Owner decision:
      STATIC single frame. Picked the cell with the fullest swirl (r1c4),
      stone-base-centered into a 200x256 canvas, base pivot (0.5, 0.0156).
      Imported Multiple with one sprite Gateway_00, PPU 90 (stone frame reads
      ~2.6 units tall, ~1.9 wide - matches the old 1.8x2.6 portal box).
Used In: 01_Town Waystone_To_Dungeon01 (town -> dungeon) and 04_Test_Combat
      Portal_To_Town (dungeon safe zone -> town), both static SpriteRenderers.
      The dungeon waypoint-room town-return gateways (Gateway_ToTown_R8/R10/R13)
      are still BLUE-BOX placeholders by owner request (art applied after their
      positions pass 실측).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. For future animation, a re-rendered TRUE frame sequence (fixed
      camera/scale, only the portal energy moving) would be needed. CONFIRM the
      base model permitted commercial use.
Approved for Demo: pending owner Play Mode 실측 + base-model license record.
```

### Main menu background video (2026-07-16)

```text
Asset Name: Main menu looping background video
File Path: Assets/_Project/Art/MainMenu/MainMenu_Background.mp4
AI Tool: Kling AI video generation, owner's PAID subscription (owner
      confirmation 2026-07-29: project videos are produced with Kling AI under
      an active subscription; applies to both the v1 and v2 deliveries below).
      Delivered as 메인메뉴.mp4 (~1.1MB, 3836x2160).
      REPLACED 2026-07-17 by owner-delivered 메인메뉴_2.mp4 (~8MB, 1916x1080),
      overwritten in place - same path/GUID, scene reference untouched; re-running
      Build Main Menu Scene resizes the RenderTexture to the new dimensions.
Generated Date: 2026-07-16 (v1), 2026-07-17 (v2)
Edited By: Claude Code copied it into the project unmodified (English filename only).
      Plays via VideoPlayer -> RenderTexture -> RawImage (URP-safe), looping, audio
      routed through an AudioSource so the settings master volume applies.
Used In: 00_MainMenu scene background (built by AshenVeil > Setup > Build Main Menu Scene).
Risk Notes: Player-facing AI-generated content -> Steam AI content disclosure applies.
      Kling AI paid-subscription source attested by the owner 2026-07-29;
      capturing the applicable Kling AI paid-tier terms and the plan/generation
      records into the compliance evidence pack is pending (same follow-up
      pattern as the Tripo/Gemini records; see Docs/16). Codec must be H.264 for
      Windows playback; verify the import shows no transcode warnings.
Approved for Demo: pending owner Play Mode 실측 + Kling AI terms/plan evidence capture.
```

### Main menu logo (2026-07-16)

```text
Asset Name: AshenVeil main menu logo (carved dark-metal lettering, ember cracks)
File Path: Assets/_Project/Art/MainMenu/MainMenu_Logo.png
AI Tool: Owner's image pipeline (delivered as 메인메뉴_로고.png, 1881x836 RGBA,
      transparent background).
Generated Date: 2026-07-16
Edited By: Claude Code copied it into the project unmodified (English filename only).
      Imported as a UI sprite; shown 800x356 top-center with an 80px top margin.
Used In: 00_MainMenu scene header (Diablo-2-style centered logo).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure applies.
      CONFIRM the generation tool permitted commercial use.
Approved for Demo: pending owner Play Mode 실측 + tool license record.
```

### Loading screen background - owner-provided image (2026-07-29)

```text
Asset Name: Loading screen fullscreen background
File Path: Assets/_Project/Art/UI/Loading/Loading_Background.png (byte-identical
      copy of the owner-provided Downloads/loading_Scean.png, 1672x941 RGBA;
      the original file was left in place untouched, English filename only).
AI Tool: GPT image generation (owner confirmation 2026-07-29) - consistent with
      the project rule that plain image deliveries are GPT-only (Docs/17
      2026-07-19 pipeline rule). Exact GPT product/service, model/version,
      plan, prompt and commercial-use terms still require evidence and remain
      open, same as the Berserker sprite-sheet records.
Generated Date: unknown (delivered 2026-07-29).
Edited By: Claude Code copied it into the project unmodified. Imported as a UI
      sprite (Single, Full Rect, no mipmaps, Clamp, Bilinear, max 2048,
      Uncompressed like the other fullscreen menu art). Shown through an
      AspectRatioFitter in Envelope Parent mode, so every display aspect
      center-crops instead of stretching the art.
Used In: Prefabs/UI/LoadingScreen.prefab - the 99_Loading scene transition
      screen and the short start-game overlay in 01_Town /
      02_Dungeon01_RuinedOutskirts (built by AshenVeil > Setup > Build Loading
      Screen).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. CONFIRM the GPT product's commercial-use terms and record the
      prompt/generation evidence (same open item as the Berserker sheets).
Git LFS: stored under the Assets/_Project/Art PNG rule (verified with
      git check-attr: filter/diff/merge = lfs).
Approved for Demo: Pending owner Play Mode pass. GPT source confirmed by the
      owner 2026-07-29; product/plan/prompt/terms evidence still open.
```

### Character roster background video - owner-provided (2026-07-29)

```text
Asset Name: Character roster screen looping background video
File Path: Assets/_Project/Art/UI/Video/CharacterRoster_Background.mp4
      (derived project copy of the owner-provided Downloads/캐릭터 목록.mp4;
      the original file remains untouched. Source SHA-256:
      D40A00747E57E93E8AD5BA488007872E3B1A36BBBE3365B0632831392F9CDD5F.
      Final project SHA-256:
      F2A29516ED4BC21499807246FE9B911DE74E71B11AE0668DED5E59BCD3CFD75E.
      English filename only).
AI Tool: Pending owner confirmation. The video was provided by the owner with
      no provenance record for THIS asset; per the owner's instruction its
      generation method and tool are NOT presumed here. Note: a general
      owner attestation exists that project videos are produced with Kling AI
      under a paid subscription (Docs/16, 2026-07-29) - apply it to this
      asset only after the owner explicitly confirms.
Generated Date: unknown (delivered 2026-07-29).
Edited By: Claude Code copied the delivery into the project. Codex then
      normalized only the project copy with FFmpeg/libx264 after Unity's
      Windows decoder reported non-baseline timestamps and unknown color
      primaries: 1916x1080 Constrained Baseline H.264 level 4.0, yuv420p
      BT.709, constant 24fps, 10.04s, silent, 3,517,636 bytes, fast-start MP4.
      Plays via the shared MainMenuVideoCrossLooper crossfade pair
      (2 VideoPlayers, 2 RenderTextures, 2 RawImages, non-looping, ~1s alpha
      dissolve at the seam) in 00_CharacterRoster; no audio output.
Used In: 00_CharacterRoster scene background
      (built by AshenVeil > Setup > Build Character Roster Scene).
Risk Notes: Treated as potentially AI-generated until confirmed -> keep in
      the Steam AI content disclosure scope for now. Record the tool's
      commercial-use terms once the owner confirms provenance. Final Windows
      Play Mode pass produced zero timestamp/color/VideoPlayer errors and
      remained visible through 3+ crossfade loops; the source and derived
      hashes above must stay paired in the evidence pack.
Git LFS: stored under the new Assets/_Project/Art/UI/Video/*.mp4 rule
      (verified with git check-attr: filter/diff/merge = lfs).
Approved for Demo: Technical Play Mode pass complete 2026-07-29; provenance
      confirmation and applicable commercial-use evidence still pending.
```

### Character creation background video - owner-provided (2026-07-29)

```text
Asset Name: Character creation screen looping background video
File Path: Assets/_Project/Art/UI/Video/CharacterCreate_Background.mp4
      (derived project copy of the owner-provided Downloads/캐릭터선택창.mp4;
      the original file remains untouched. Source SHA-256:
      EED162F123E7A430F4AD9333C7A2B10F6404C9122D683381CE2EFC24F5F4ADAE.
      Final project SHA-256:
      30F8C6151DDF795772007750C862829274BEB57A7144151C599D93E3EFF039B3.
      English project filename only).
AI Tool: Pending owner confirmation for THIS asset. A general owner
      attestation exists that project videos are produced with Kling AI under
      a paid subscription (2026-07-29) - apply it to this asset only after
      the owner explicitly confirms.
Generated Date: unknown (delivered 2026-07-29).
Edited By: Claude Code normalized only the project copy with FFmpeg/libx264
      (imageio-ffmpeg 7.1 binary) because the source was H.264 Main profile
      with unspecified color metadata (the Windows Media Foundation warning
      profile): 1916x1080 kept, Constrained Baseline H.264 level 4.0,
      yuv420p, constant 24fps, frame-stamped BT.709 (tv range) via setparams,
      fast-start MP4, audio stripped by spec, 15.04s, 5,046,546 bytes.
      Unity VideoClipImporter transcoding deliberately NOT used (Unity
      6000.3.5f2 Play-entry hang issue). Plays via the shared
      MainMenuVideoCrossLooper crossfade pair (2 non-looping VideoPlayers ->
      CharacterCreate_VideoRT/_B -> RawImages, ~1s dissolve) in
      00_CharacterCreate; no audio output.
Used In: 00_CharacterCreate scene background
      (built by AshenVeil > Setup > Build Character Create Scene).
Risk Notes: Treated as potentially AI-generated until confirmed -> keep in
      the Steam AI content disclosure scope for now; record the tool's
      commercial-use terms once the owner confirms provenance. Unity import
      produced zero timestamp/color warnings for this normalized copy (the
      remaining WMF warnings in the console come from the old
      MainMenu_Background.mp4, not this file). The in-scene 3+ loop
      Play Mode check is still pending one QA smoke-test re-run after the
      preview RenderTexture depth fix; the source and derived hashes above
      must stay paired in the evidence pack.
Git LFS: stored under the Assets/_Project/Art/UI/Video/*.mp4 rule
      (verified with git check-attr: filter/diff/merge = lfs).
Approved for Demo: Pending the video-loop Play Mode re-check and provenance
      confirmation.
```

### Waypoint plate art - closed/open states (2026-08-08)

```text
Asset Name: Waypoint fast-travel floor plate, dormant + lit pair
File Path: Assets/_Project/Art/Environment/Waypoint_Closed.png and
      Assets/_Project/Art/Environment/Waypoint_Open.png
      (byte-identical project copies of the owner-provided
      Downloads/potal_close.png / potal_open.png; the originals remain
      untouched. Closed SHA-256:
      766A8F6CEB80143F7DF408093A4A7D37565F166D874784C912FACE7C8FB63899.
      Open SHA-256:
      177081D4A589A196FD1627038B071EBBEBA8C14AD35AB96453D135BD14CF8D26.
      English project filenames only).
AI Tool: GPT image generation - owner confirmed for THIS asset pair
      2026-08-08, consistent with the standing plain-images-are-GPT-only
      attestation (2026-07-29). Exact product/plan/prompt/terms evidence
      remains open, same as the loading screen background and Berserker
      sheet records.
Generated Date: unknown (delivered 2026-08-08).
Edited By: Claude Code copied the files unmodified (hash-verified) and
      imported them as single sprites: 1024x1024 RGBA with real alpha
      (corners/edges alpha 0 verified), PPU 320, center pivot, no mipmaps -
      the visible stone plate reads ~3.1 world units wide. No pixel edits.
Used In: All four waypoint nodes (01_Town Town_Waypoint,
      02_Dungeon01 Waypoint_Dungeon01_R8/R10/R13), baked by
      AshenVeil > Setup > Build Waypoint System, replacing the teal-box
      blockout. Town bakes the lit plate (default-unlocked); dungeon nodes
      bake dormant and the new WaypointVisual component swaps to the lit
      plate on first discovery (state persists via unlockedWaypointIds).
Risk Notes: Player-facing AI-generated art -> stays in the Steam AI content
      disclosure scope. GPT commercial-use terms evidence still to be
      captured (shared follow-up with the other GPT image entries).
Approved for Demo: owner Play Mode 실측 PASSED 2026-08-08, committed/pushed
      as 9f50541; GPT terms evidence capture is the only open follow-up.
```

### Inventory character mannequin render (2026-08-09)

```text
Asset Name: Inventory window character mannequin (equipment silhouette)
File Path: Assets/_Project/Art/UI/Mannequin_Character.png
      (byte-identical project copy of the owner-provided
      Downloads/ChatGPT Image 2026-08-08 오후 10_08_18.png; original
      untouched. SHA-256:
      88B5DAD59A0D108C4666C0A9960F45B67CC0FCAE7D3B05498CEF0893D2161ED6.
      English project filename only.)
AI Tool: GPT image generation (the source filename is a ChatGPT export and
      the owner directed its use 2026-08-09; consistent with the standing
      plain-images-are-GPT-only attestation 2026-07-29). Exact
      product/plan/prompt/terms evidence remains the shared GPT follow-up.
Generated Date: 2026-08-08 (per source filename).
Edited By: Claude Code copied the file unmodified (hash-verified).
      1024x1536 RGBA with a real transparent background (opaque pixels
      ~15.6% = the figure only; corners/backdrop alpha 0 verified).
      Imported as a single sprite, no mipmaps, displayed 240x360
      (2:3 exact fit) with preserveAspect.
Used In: Inventory + Equipment window equipment zone (01_Town and
      02_Dungeon01 HUD_Canvas > CharacterPanel > Window > EquipmentSlots >
      MannequinImage), baked by AshenVeil > Setup > Build Inventory Window
      Layout; the six equipment slots anchor around it per the revised
      Claude Design section-08 layout.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT commercial-use terms evidence = shared follow-up.
Approved for Demo: owner Play Mode 실측 PASSED 2026-08-10.
```

### Dungeon entrance safe-zone art set (2026-08-10)

```text
Asset Name: Dungeon entrance safe-zone art (floor tile, wall front face,
      ancient magic circle)
File Path: Assets/_Project/Art/Environment/DungeonEntrance_Floor.png
      Assets/_Project/Art/Environment/DungeonEntrance_WallFront.png
      Assets/_Project/Art/Environment/DungeonEntrance_MagicCircle.png
      (byte-identical project copies of the owner-provided
      Downloads/던전입구/던전 입구 타일.png / 던전 입구 벽 앞면.png /
      고대 마법진.png; originals untouched. Floor SHA-256:
      FC1A00DB6AE5E3E73D9FC0DDD9C853701E77AD41A46F9C1CD49F16D8C3586BC5.
      WallFront SHA-256:
      394D319822F77502F3B41862E65DAFF311F583C64BF1712B2E7B8DA29031A768.
      MagicCircle SHA-256:
      FA30269205AD9AE13BC145FA5E31552D9CBD263E66AAFEF9285A1748C64588C5.
      English project filenames only.)
AI Tool: GPT image generation per the standing plain-images-are-GPT-only
      attestation (owner 2026-07-29); per-delivery owner confirmation for
      THIS set still to be captured, same as the exact
      product/plan/prompt/terms evidence (shared GPT follow-up).
Generated Date: unknown (source files dated 2026-07-29, delivered
      2026-08-10).
Edited By: Claude Code copied the files unmodified (hash-verified), no
      pixel edits. Floor 1254x1254 opaque, PPU 209 (6-unit seamless
      repeat). WallFront 1774x887 opaque, PPU 443.5 (2-unit wall height,
      4-unit repeat). MagicCircle 1024x1024 RGBA with real alpha (corner
      alpha 0 verified), PPU 256 (4-unit decal). All imported as single
      FullRect sprites (tiled draw mode contract), no mipmaps,
      Uncompressed (floor/wall dimensions are not 4px-aligned, so block
      compression cannot apply; gold linework keeps clean edges).
Used In: 02_Dungeon01_RuinedOutskirts TutorialField (the enemy-free
      arrival safe zone) via AshenVeil > Setup > Apply Dungeon Entrance
      Art: floor overlay under the whole arena, front-face strips on the
      north/south border walls, magic circle under the portal-arrival
      player spawn (0,0).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT commercial-use terms evidence = shared follow-up. The
      4th file of THIS delivery (던전 입구 벽 상판.png, 1672x941) was a
      perspective gothic-hall SCENE, not a top-down wall-top texture; it
      was never copied into the project. The owner regenerated it same
      day - see the second entrance delivery entry below.
Approved for Demo: owner Play Mode 실측 PASSED 2026-08-10.
```

### Dungeon entrance art, second delivery: wall top, bedrock, pillar (2026-08-10)

```text
Asset Name: Dungeon entrance wall-top texture, bedrock void-fill texture,
      two-piece pillar prop
File Path: Assets/_Project/Art/Environment/DungeonEntrance_WallTop.png
      Assets/_Project/Art/Environment/DungeonEntrance_Bedrock.png
      Assets/_Project/Art/Environment/DungeonEntrance_Pillar.png
      (byte-identical project copies of the owner-provided
      Downloads/던전입구/던전 입구 벽 상판.png (regenerated file, replaces
      the same-named perspective-scene file from the first delivery) /
      암반채움.png / 기둥.png; originals untouched. WallTop SHA-256:
      19F3451745CDB83286A00923800A244B22D071DAC67A102E70F201CCCD537E6E.
      Bedrock SHA-256:
      861960A9FC7FD117CCB3994BC78A6BA331CEB75B0E133FA06AC1405C1C6B9A54.
      Pillar SHA-256:
      E524D0904E8902191C159F56EF33DD0675B964DADC3D7A65B84B55382DB567AB.
      English project filenames only.)
AI Tool: GPT image generation from English prompts written by Claude Code
      2026-08-10 (orthographic top-down / seamless tileable / no-scene
      constraints, after the first wall-top generation came back as a
      perspective hall scene). Per the standing plain-images-are-GPT-only
      attestation (owner 2026-07-29); exact product/plan/prompt/terms
      evidence remains the shared GPT follow-up.
Generated Date: 2026-08-10 (file timestamps 11:01-11:07).
Edited By: Claude Code copied the files unmodified (hash-verified), no
      pixel edits. WallTop 1254x1254 opaque seamless, PPU 209 (6-unit
      repeat, matches the floor scale). Bedrock 1254x1254 opaque seamless
      near-black rock, PPU 125.4 (10-unit repeat). Pillar 1024x1536 RGBA
      with real alpha (corner alpha 0 verified; opaque body measured
      x 84..940 / y 204..1332 image coords, 856px wide), PPU 428 so the
      visible body spans exactly the 2-unit pillar footprint; imported
      as TWO sprites split at the 1060px footprint-top line (Pillar_Base
      / Pillar_Cap, stable GUIDs) for correct over/under player sorting.
      WallTop/Bedrock Uncompressed (1254 not 4px-aligned); Pillar
      CompressedHQ (BC7, clean straight alpha).
Used In: 02_Dungeon01_RuinedOutskirts TutorialField + corridor via
      AshenVeil > Setup > Apply Dungeon Entrance Art: bedrock underlay
      fills all out-of-bounds space (the owner-reported black-void fix),
      wall tops on the west/east border columns, entrance floor + wall
      faces through the corridor, pillar props on the five blockout
      pillars.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT commercial-use terms evidence = shared follow-up.
      Pillar prop UPDATE 2026-08-10: after the owner's Play Mode pass, the
      sprite's ember-glow crack read as an identical bright red mark on
      all five pillars; the bake now covers pillar footprints with the
      wall-top texture instead, and DungeonEntrance_Pillar.png stays in
      the project UNUSED (kept for a possible crack-free regeneration).
Approved for Demo: wall-top/bedrock/corridor 실측 PASSED 2026-08-10;
      pillar wall-top patch re-check pending.
```

### Dungeon entrance pillar, crack-free regeneration (2026-08-10)

```text
Asset Name: Dungeon entrance two-piece pillar prop (crack-free regeneration)
File Path: Assets/_Project/Art/Environment/DungeonEntrance_Pillar.png
      (byte-identical project copy of the owner-provided regenerated
      Downloads/던전입구/기둥.png, replacing the ember-crack first
      generation IN PLACE at the same path - the old file remains
      recoverable from git history, commit 0da4ceb. SHA-256:
      6E10165681E089E501259DD99D08495955B3C1264FB03312ED99DE7F563C9651.)
AI Tool: GPT image generation from the Claude-written English prompt with
      the explicit "no glowing cracks / no ember / no orange or red light"
      constraint (the first generation's ember crack read as an identical
      red mark on all five pillars in the owner's Play Mode pass). Per the
      standing plain-images-are-GPT-only attestation (owner 2026-07-29);
      terms evidence = shared GPT follow-up.
Generated Date: 2026-08-10.
Edited By: Claude Code copied the file unmodified (hash-verified), no
      pixel edits. 1024x1536 RGBA with real alpha; opaque body measured
      x 48..976 / y 116..1420 image coords (928px wide) -> PPU 464 maps
      the visible pillar to the exact 2-unit footprint; imported as TWO
      sprites split at the 1044px footprint-top line (Pillar_Base /
      Pillar_Cap, sprite GUIDs unchanged from the first import).
      CompressedHQ (BC7, clean straight alpha), no mipmaps.
Used In: The five TutorialField blockout pillars in
      02_Dungeon01_RuinedOutskirts via AshenVeil > Setup > Apply Dungeon
      Entrance Art: the pillar stands on the floor-tile overlay
      (owner-requested form), base piece under / cap piece over the
      player for 3/4 occlusion. Replaces the interim wall-top patches.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT commercial-use terms evidence = shared follow-up.
Approved for Demo: pending owner Play Mode 실측 of the restored props.
```

### Unified loot-drop pouch (2026-08-10)

```text
Asset Name: Unified loot-drop pouch (all ground drops)
File Path: Assets/_Project/Art/Items/ItemDrop_Pouch.png
      (processed copy of the owner-provided Downloads/dropItem.png;
      original untouched. Source SHA-256:
      2A6C226B1FDB1988911DB7CB7CAD13105A203EE78800DEFF99B9236C3DBB668F.
      Project copy SHA-256:
      7C94E9DE11E1A9F56DE53FBCCB2AB0FFC8EBB426EB5DEF826834AA913AA92A55.)
AI Tool: GPT image generation per the standing plain-images-are-GPT-only
      attestation (owner 2026-07-29); terms evidence = shared GPT
      follow-up.
Generated Date: unknown (delivered 2026-08-10).
Edited By: Claude Code. The delivered 1254x1254 render was fully OPAQUE
      (flat ~#202121 backdrop), so the project copy had its background
      removed by an edge flood-fill key (background color from corner
      average; alpha ramp over RGB distance 10..48; fill can only reach
      pixels connected to the border, so enclosed dark pouch pixels are
      untouched). Result: corners/backdrop alpha 0, pouch opaque body
      651x901px with soft feathered edges - verified numerically. No
      other pixel edits. PPU 480 -> ~0.75 world units tall under the
      prefab's 0.4 scale. Companion file ItemDrop_RarityGlow.png is
      PROCEDURAL (code-generated 256px radial gradient, not AI).
Used In: ItemDrop.prefab (the single shared prefab for every runtime
      ground drop) via AshenVeil > Setup > Apply Item Drop Art. The
      pouch shows untinted; the new RarityGlow child under it carries
      the rarity color (ItemDrop.ApplyRarityTint), so drops stay
      visually identical until picked up (owner option-B decision).
Risk Notes: Player-facing AI-generated art -> Steam AI content
      disclosure applies. GPT commercial-use terms evidence = shared
      follow-up.
Approved for Demo: pending owner Play Mode 실측 of drop kills.
```

### AshCaster final Idle art - Necromancer 8-direction set (2026-08-10)

```text
Asset Name: AshCaster 8-direction Idle sprite sheets (Necromancer render)
File Path: Assets/_Project/Art/Enemies/AshCaster/Idle/AshCaster_Idle8_{S,SE,E,
      NE,N,NW,W,SW}.png
      (byte-identical copies of the owner-provided ExportedBuilds/
      Necromancer/Idle_8Direction/Necromancer_Idle_{dir}.png, renamed to
      the project's {Enemy}_Idle8_{dir} convention; hash-verified per
      file at copy time. The delivery ZIP, metadata JSON and Blender
      working files were NOT imported.)
AI Tool: GPT source image -> Tripo image-to-model -> Blender rig
      retarget/render -> 8-direction transparent sprite sheets (the
      project's standing 3D-character pipeline, Docs/12 Tripo decision).
      Blender retarget used "Standing Idle 02.fbx". Exact product/plan/
      license/terms evidence: Pending (do not guess; shared follow-up
      with the other Tripo-pipeline records).
Generated Date: Pending (delivered 2026-08-10).
Edited By: Claude Code copied the sheets unmodified (hash-verified), no
      pixel edits. Each sheet 4096x2048 RGBA, 8x4 grid of 512px cells,
      32 frames per direction, row-major. Sliced via the new
      AshenVeil > Sprites > Slice AshCaster Idle 8-Dir menu: PPU 256,
      Bilinear/Clamp/no mipmaps/alpha-is-transparency, max size 4096,
      CompressedHQ (the HollowThrall/RotHound sheet contract), shared
      custom pivot (0.5, 0.237308277) = the Blender world origin
      projected into the cell (NOT bottom-center) so facing swaps never
      hop. Sprites named AshCaster_Idle8_{dir}_{00..31}, stable GUIDs.
Used In: EnemyData_AshCaster (existing variant - NO new enemy type) via
      the new AshCaster_Locomotion.controller: 8 looping clips at
      6.153846 fps (157 source frames / 30 fps sampled to 32 without a
      duplicated end frame), single Idle state on a SimpleDirectional2D
      DirX/DirY tree with DIRECT direction mapping (E faces screen
      right; no HollowThrall E/W mirror), params Speed/DirX/DirY/
      LocomotionPlayback (EnemyAnimator contract), default facing S.
      Tint reset to white; all gameplay values and scale 1.05 untouched.
      Attack is integrated in the separate entry below. Walk/Death art and an
      independent magic VFX are Approved Deferred by owner decision 2026-08-10,
      scheduled after 2026-08-31; moving AshCasters play Idle until that work
      resumes. Audits must track this as planned scope, not a current defect or
      Steam-registration blocker (Docs/12 decision log).
Risk Notes: Player-facing AI-generated art -> Steam AI content
      disclosure applies. Tripo/GPT license evidence = Pending follow-up.
Approved for Demo: EditMode art/controller suite 8/8 passed after the Attack
      movement-lock follow-up; automated and live Play Mode Attack checks passed.
      Owner final visual Play Mode sign-off DONE 2026-08-10.
```

### AshCaster Attack art - Necromancer 8-direction set (2026-08-10)

```text
Asset Name: AshCaster 8-direction Attack sprite sheets (Necromancer render)
File Path: Assets/_Project/Art/Enemies/AshCaster/Attack/
      AshCaster_Attack8_{S,SE,E,NE,N,NW,W,SW}.png
      (byte-identical, SHA-256-verified copies of the owner-provided
      ExportedBuilds/Necromancer/Attack_8Direction/
      Necromancer_Attack_{dir}.png, renamed to the project convention. ZIP,
      metadata JSON, Blender files, preview GIFs and render frames were not
      imported.)
AI Tool: GPT source image -> Tripo image-to-model -> Blender rig
      retarget/render -> Standing 1H Magic Attack 02.fbx -> 8-direction
      transparent Attack sheets. Exact product/plan/license/terms evidence:
      Pending (do not guess).
Generated Date: Pending (delivered 2026-08-10).
Edited By: Claude Code copied the eight PNGs without pixel edits (all source /
      destination hashes matched), then reused CharacterSheetSlicer.SliceGrid.
      Each RGBA sheet is 4096x2048, an 8x4 row-major grid with 32 frames at
      512x512 per cell, PPU 256, Bilinear/Clamp/no mipmaps/
      alpha-is-transparency, max size 4096 and CompressedHQ. Every frame uses
      the shared Blender-origin pivot (0.5, 0.248639205), never bottom-center or
      an alpha-bounds pivot. Sprites are AshCaster_Attack8_{dir}_{00..31}.
Used In: AshCaster_Locomotion.controller (existing GUID retained): 8 one-shot
      AnimationClips at 14.5454545 fps, Loop Time off, 32 keys with no duplicated
      end frame; Attack state uses a SimpleDirectional2D DirX/DirY tree with
      DIRECT direction mapping (E right, W left), entered immediately from Idle
      by the Attack trigger and returned to Idle at exit time 1.0 with zero
      transition duration. Existing Idle sprites/clips and EnemyData controller
      reference remain in place. EnemyRangedAttack.OnProjectileFired is raised
      once immediately after SpawnSpread for a valid volley with its normalized
      direction; EnemyAnimator optionally subscribes while enabled, writes
      DirX/DirY and fires the existing Attack presentation path. Owner follow-up:
      EnemyData_AshCaster now sets a 2.2s rangedAttackMoveLockDuration matching
      the authored source motion; EnemyController stops the Rigidbody2D immediately
      after a valid volley and suppresses chase movement only until that duration
      ends. Damage, speed, range, 3.2s projectile cooldown, projectile count and
      spawn timing remain unchanged. Existing AshCaster_Projectile remains the
      only shot visual. Magic VFX is not included and none was added.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT/Tripo/source-animation license evidence remains Pending.
      Walk, Death and standalone magic VFX are intentionally absent under the
      owner-approved schedule: Approved Deferred, production after 2026-08-31.
      Movement therefore continues to show Idle. This is planned scope, not a
      current defect/regression or Steam-registration blocker; do not synthesize
      interim art or reopen it during an audit without a new owner instruction.
Approved for Demo: EditMode AshCaster art/controller suite 8/8 passed; PlayMode
      ranged-event/movement-lock test 1/1 passed (out of range 0 events, valid
      volley 1 event / 1 projectile, normalized direction, immediate zero velocity,
      lock persistence and duration-based release, cooldown blocks duplication). Live
      Enemy_Base + EnemyData_AshCaster + ProjectilePool probe passed: Attack N
      on first volley, Idle recovery, second Attack after 3.197s, one live
      projectile per volley, stable transform, no Animator parameter warning or
      NullReferenceException. Owner final visual Play Mode sign-off DONE 2026-08-10.
```

### AshCaster exclusive projectile - stone fireball (2026-08-10)

```text
Asset Name: AshCaster-exclusive projectile art (stone fireball / WizardMS)
File Path: Assets/_Project/Art/Enemies/AshCaster/Projectile/
      AshCaster_Projectile.png
      (processed copy of the owner-provided Downloads/Enermy/네크로맨서/
      WizardMS.png; original untouched. Source SHA-256:
      FE007CABE79956D1AC681947B6ACD0036006742C633F1E2AC4BD07CFEF02B7C7.
      Project copy SHA-256:
      2E1AE4A761B0C8C8A7CD04769FFFC2C1FBCDEC313B89C7DA5BF1D32B7E0425FC.)
AI Tool: GPT image generation per the standing plain-images-are-GPT-only
      attestation (owner 2026-07-29); terms evidence = shared follow-up.
Generated Date: Pending (delivered 2026-08-10).
Edited By: Claude Code. The delivered 1254x1254 render was fully OPAQUE
      (flat ~#121211 backdrop), so the project copy had its background
      removed by the same edge flood-fill key as the loot pouch (corner-
      average bg, alpha ramp over RGB distance 8..40; the debris trail
      survives as semi-transparent particles - verified on a test
      composite). No other pixel edits. Imported as a single sprite,
      PPU 225, CUSTOM pivot (0.602073, 0.505582) = the fireball head's
      center, so the pooled projectile's collider and flight rotation
      anchor on the head while the trail sweeps behind; art flies +X.
Used In: EnemyData_AshCaster.projectileSprite via AshenVeil > Sprites >
      Apply AshCaster Projectile Art. New optional per-variant override
      path: EnemyData.projectileSprite -> EnemyRangedAttack ->
      ProjectilePool.SpawnSpread(visualOverride) -> Projectile shows it
      untinted and rotated to the flight direction; the override is
      re-applied per shot so pooled reuse restores the shared orange
      default for every other shooter (player skills, Bone Archer) -
      guarded by the ProjectileArt_IsExclusiveToAshCaster EditMode test.
Risk Notes: Player-facing AI-generated art -> Steam AI content
      disclosure applies. GPT terms evidence = shared follow-up.
Approved for Demo: EditMode exclusivity test passed; automated and live
      AshCaster volley Play Mode checks passed. Owner final visual Play Mode
      sign-off DONE 2026-08-10.
```

### AshCaster Attack scale correction - pivot-centered 18/17 resample (2026-08-13)

```text
Asset Name: AshCaster 8-direction Attack sprite sheets (in-place scale fix)
File Path: Assets/_Project/Art/Enemies/AshCaster/Attack/
      AshCaster_Attack8_{S,SE,E,NE,N,NW,W,SW}.png (same files as the
      2026-08-10 entry above, content corrected in place; .meta files and
      sprite GUIDs untouched)
AI Tool: None for this step - algorithmic edit of the existing AI renders
      (Python/Pillow premultiplied-alpha Lanczos). No new AI generation.
Generated Date: Edit applied 2026-08-13.
Edited By: Claude Code. Cause: the delivered Attack set was rendered with a
      wider orthographic camera than Idle (preview .blend inspection:
      Idle ortho_scale 1.431069613 vs Attack 1.527104497, same 512px ORTHO
      rig, rot X 55.7354deg), so Attack drew the character ~5.5% smaller and
      the zero-duration Idle<->Attack animator swap popped in size. The
      production correction factor was measured from the delivered pixels:
      all 16 frame-0 alpha-bound measurements match 18/17 = 1.058823529
      within 1px. Blender is not installed on this machine, so instead of a
      re-render every 512px cell (8 sheets x 32 frames) was resampled in
      place by exactly 18/17 around the unchanged Blender-origin pivot
      (0.5, 0.248639205) in a single premultiplied-alpha Lanczos pass (float
      source box, pivot is a true fixed point). Frame order, count, timing,
      pose and the 4096x2048 RGBA sheet layout are unchanged.
Used In: Same as the 2026-08-10 Attack entry (AshCaster_Locomotion.controller
      one-shot clips). Post-fix frame-0 W/H vs Idle frame 0: within +/-0.8%
      on all 8 directions; frame-31 return-pose widths on diagonals remain
      up to 1.6% off (authored pose difference, not scale). No alpha touches
      any cell border (min margin 85px across all 256 frames). Guarded by the
      new AshCasterIdleArtTests.AttackFrame0_RendersTheCharacterAtIdleFrame0
      PixelScale EditMode test (PNG-byte based, 2% tolerance).
Risk Notes: Pre-scale originals preserved outside Assets in
      ExportedBuilds/Necromancer/Attack_8Direction_PreScale_Backup_2026-08-13/
      (plus overlay diagnostics in Diagnostics_AttackScale_2026-08-13/); the
      raw delivery in Attack_8Direction/ is untouched. One-time Lanczos
      resample of AI art - re-running the slicer/builder does NOT revert it,
      but re-copying the raw delivery over Assets would; if a corrected-camera
      re-render arrives later, replace the PNGs and the guard test will verify
      the scale. License/terms evidence for the original render remains
      Pending per the 2026-08-10 entry.
Approved for Demo: Compile 0 errors; AshCaster EditMode suite 9/9 passed;
      AshCasterRangedAttackPlayModeTests 1/1 passed; console clean (no
      Animator parameter warning, no NullReferenceException). Owner visual
      Play Mode pass for the transition feel: PENDING.
```

### AshCaster Walk art - Necromancer 8-direction set (2026-08-13)

```text
Asset Name: AshCaster 8-direction Walk sprite sheets (Necromancer render)
File Path: Assets/_Project/Art/Enemies/AshCaster/Walk/
      AshCaster_Walk8_{S,SE,E,NE,N,NW,W,SW}.png
      (byte-identical, SHA-256-verified copies of the owner-provided
      ExportedBuilds/Necromancer/Walk_8Direction/Necromancer_Walk_{dir}.png,
      renamed to the project convention. Frames/Frames_Raw/OrientationCheck,
      GIF, previews, ZIP, metadata JSON and Blender files were not imported.
      SHA-256: SE 79703424bd5742859e4e0972c4ff29ddd0eb8bafda1c20e9240a2df85bfa4618,
      S cd96b5ba1ef34d9f13bf87ac70aaecd3a6b226dc154352f18b1562c5e3825cdc,
      SW 1c6c929ae272d85f848cfd8c5f3c29b03accfaae500dd029eea9a54a436c53a9,
      W 0c395cafeefc157df4859e91df58dca3a19e7a2d1156e6ba0d27c8e88198b43c,
      NW 0633572d2bd4d2cd22ea559f69bff07f93629b59c30f5b6183c09c2439057c8c,
      N 61c2caa4ade4a2d4aff8de40cb1ae0095778d06b0511552d3dad3b361c438f0e,
      NE 9c88d5d3b9c84c39980a7530b0e1fcfe11f145aee4da489188492601d7cb0a70,
      E 0dd0a3322545306211cef3bc2460b2218ea77114af353f28aa9784c24e53021d.)
AI Tool: GPT source image -> Tripo image-to-model -> Blender rig retarget/
      render pipeline (the established Necromancer chain). Input motion:
      "Crouch Walk Forward.fbx" - the FBX internals are Mixamo-format
      (confirmed), but the exact license, download account and plan are NOT
      assumed: Pending (do not guess). Forward root travel removed; lateral
      weight shift and vertical crouch/bob preserved. 34 unique source
      frames at 30 fps resampled evenly to 32. Rendered with the SAME Idle
      camera (metadata ortho_scale 1.4310696 matches
      Necromancer_Idle_Retargeted.blend), so Walk needs no scale correction.
Generated Date: Pending (delivered / owner-approved 2026-08-13; owner
      explicitly restarted Walk early - the Approved-Deferred-after-
      2026-08-31 state is lifted for Walk ONLY, Docs/12).
Edited By: Claude Code copied the eight PNGs without pixel edits (all
      source/destination hashes matched) and sliced them via the new
      AshenVeil > Sprites > Slice AshCaster Walk 8-Dir menu reusing
      CharacterSheetSlicer.SliceGrid: 4096x2048 RGBA, 8x4 row-major grid,
      32 frames of 512x512 per direction, PPU 256, Bilinear/Clamp/
      no mipmaps/alpha-is-transparency, max size 4096, CompressedHQ.
      Pivot: Idle Blender-origin (0.5, 0.237308277) on SE/S/SW/W/NW/N/NE;
      E ONLY (0.4375, 0.237308277) because the delivery shifted the E cell
      content 32px left for filter/compression margin (raw arm silhouette
      reached 1px from the right edge) and the projected world origin moved
      by the same 32/512 - world alignment unchanged, and a 0.5 pivot on E
      would hop the body horizontally on facing changes. Minimum alpha edge
      margin after the shift: 33px (E), all directions >= 33px.
Used In: AshCaster_Locomotion.controller (existing GUID retained): 8 new
      looping AshCaster_Walk8_* clips at 28.235294 fps (~1.1333s loop, all
      32 frames, no duplicated end frame), Walk state on a
      SimpleDirectional2D DirX/DirY tree with DIRECT direction mapping,
      Walk.speedParameter = LocomotionPlayback (stride speed follows
      EnemyAnimator's move-speed ratio), Idle <-> Walk on the Speed 0.1
      threshold (no exit time, duration 0), Walk -> Attack on the Attack
      trigger, Attack -> Idle unchanged at exit time 1.0. Idle sprites/
      clips, corrected Attack sheets/clips, EnemyData_AshCaster gameplay
      values (scale 1.05, 2.2s move lock, projectile timing) and
      EnemyAnimator are untouched. Moving AshCasters no longer slide on
      Idle.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT/Tripo license evidence remains Pending; the Mixamo-format
      motion's license/account evidence is Pending (recorded, not guessed).
      Death and standalone magic VFX stay Approved Deferred (after
      2026-08-31) - do not report their absence as a defect.
Approved for Demo: Owner approved the 8-direction Walk output 2026-08-13.
      AshCaster EditMode suite 11/11 (Walk sheet/pivot incl. the E-only
      0.4375 exception, clip timing, 3-state controller contract; Attack
      pixel-scale guard kept), full EditMode 257/257, full PlayMode 3/3,
      console clean. Owner visual Play Mode pass DONE 2026-08-13.
```

### AshCaster Death art - Necromancer 8-direction set (2026-08-13)

```text
Asset Name: AshCaster 8-direction Death sprite sheets (Necromancer render)
File Path: Assets/_Project/Art/Enemies/AshCaster/Death/
      AshCaster_Death8_{S,SE,E,NE,N,NW,W,SW}.png
      (byte-identical, SHA-256-verified copies of the owner-provided
      ExportedBuilds/Necromancer/Death_8Direction/Necromancer_Death_{dir}.png,
      renamed to the project convention. Frames/RawFrames/RawFrames32/
      Previews, diagnostic PNGs, GIF, ZIP and crop-plan JSONs were not
      imported. SHA-256:
      SE 8476fca447d1b3690a10099864f328e92df44a799d1922d1ec1accab63f4b4ca,
      S e323b5d1d0913296de6c1b077fa136a39be5d4bd761935332ebd0509deeeeb2b,
      SW f3e4d07658a6fcdd76c8a5b5fc3289357aafa95a85665e58d44fd29c10c4553f,
      W 0e16962dc6e503b176f392ddf975a167acf041005becadc3ec8d5bdb45085875,
      NW 56a43f982931c3471026505867a15da5d37da6e66b32c3ee0058f93c81adb782,
      N da6658fe5f63d003f73087db9f831eee49f3b8e05fe6f7ab5500332eeb9307b5,
      NE 731b7444ecbf51921be8f17487b413b1208a17ef97808f258c872f6ff1e8112a,
      E 4f2ab8b53349b128f3653a9906d3652d595c5a155b7b778cd6d984c51ad585f5.)
AI Tool: The established Necromancer chain (GPT source image -> Tripo
      image-to-model -> Blender rig retarget/render). Input motion:
      "Standing React Death Right.fbx"
      (C:/Users/YangHyeonJoon/Downloads/Enermy/네크로맨서/). The motion's
      exact origin/tool, license, download account and plan are NOT
      confirmed: Pending/TBD (do not guess). Blender retarget onto the
      Tripo Necromancer rig completed (delivery metadata: max rotation
      error vs the approved Idle rig 0.056 degrees across all 106 frames).
      Source action frames 1..106 at 30 fps, sampled to 32 production
      frames (1,4,8,11,15,18,21,25,28,31,35,38,42,45,48,52,55,59,62,65,
      69,72,76,79,82,86,89,92,96,99,103,106). Rendered from a wider
      orthographic raw frame (metadata: 1280x1024, ortho_scale 2.8621392),
      then per-direction cropped to 768px cells - the dying body sprawls
      too far for the 512px live-pose cells. CORRECTION 2026-08-14: the
      metadata's "matches Idle pixel density" claim is WRONG - the actual
      render is 1.5x the Idle density (frame-0 alpha bounds vs Idle
      frame 0 measure 1.49..1.51 on all 8 directions, while the retarget
      metadata pins the frame-0 pose to Idle within 0.04 degrees, so the
      ratio is density, not pose). Canceled at import via PPU 384, below.
Generated Date: Pending (delivered 2026-08-13; owner had announced Death
      would arrive separately after the Walk approval the same day).
Edited By: Claude Code copied the eight PNGs without pixel edits (all
      source/destination hashes matched) and sliced them via the new
      AshenVeil > Sprites > Slice AshCaster Death 8-Dir menu reusing
      CharacterSheetSlicer.SliceGrid: 6144x3072 RGBA, 8x4 row-major grid,
      32 frames of 768x768 per direction, PPU 384 (initially wired at the
      shared 256 on the metadata's density claim; owner caught the 1.5x
      body-size pop at death 2026-08-14 and the import was corrected to
      384 = 256 * 1.5 - lossless, pixels and normalized pivots untouched,
      guarded by DeathFrame0_RendersTheCharacterAtIdleFrame0WorldScale),
      Bilinear/Clamp/no mipmaps/alpha-is-transparency, max size 8192 (a
      4096 cap would downscale the sheet), CompressedHQ. Pivot: per-direction fixed
      Blender-origin values from the delivery metadata (SE 0.6636811/
      0.4017159, S 0.7600353/0.3053617, SW 0.7378998/0.2728096,
      W 0.5595144/0.2142159, NW 0.3368582/0.2220284, N 0.2392019/
      0.2597888, NE 0.2626394/0.3704659, E 0.4410248/0.4251534), constant
      across each direction's 32 frames - never Bottom Center, one shared
      value, or alpha bounds. Minimum alpha edge margin: 76px (E).
Used In: AshCaster_Locomotion.controller (existing GUID retained): 8 new
      one-shot AshCaster_Death8_* clips at 9.0566038 fps (~3.533s, all 32
      frames, loop off so frame _31 holds as the corpse), Death state on a
      SimpleDirectional2D DirX/DirY tree with DIRECT direction mapping,
      entered from Any State the instant the Dead bool goes true (works
      mid-Attack; canTransitionToSelf off) with NO outgoing transitions.
      Runtime reuses the existing EnemyDeathPresentation flow (colliders/
      body/AI off, face the player, SetBool Dead, corpse linger + fade).
      Minimal data override: new optional EnemyData.deathPresentationSeconds
      (0 = the shared 1.34s component default) consumed by a new
      EnemyDeathPresentation.Configure call in EnemyController.
      ApplyDefinition; only EnemyData_AshCaster sets 3.5333333 so the
      corpse linger waits for the full authored fall. No balance values
      touched; every other enemy's death timing is unchanged (guarded by
      the DeathPresentationDuration_MatchesTheDeathClip_AndOnlyForAshCaster
      EditMode test).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT/Tripo license evidence remains Pending; the death
      motion's origin/license evidence is Pending/TBD (recorded, not
      guessed). Standalone magic VFX remains Approved Deferred - do not
      report its absence as a defect.
Approved for Demo: AshCaster EditMode suite 15/15 (Death sheet/per-direction
      pivots incl. the PPU 384 density correction, the Death world-scale
      parity guard, clip timing/one-shot/held end, 4-state controller
      contract incl. Any State -> Death and zero Death exits, AshCaster-only
      death duration; Idle/Walk/Attack guards kept), full EditMode 261/261
      (2026-08-14, after the PPU fix), full PlayMode 3/3 (2026-08-13),
      console clean, builder re-run semantically idempotent (clips and
      EnemyData byte-stable; the controller regenerates sub-asset local
      fileIDs each rebuild, contract verified by the suite). Owner visual
      Play Mode pass: PENDING (re-measure after the size fix).
```

### BoneArcher Aim Idle art - SkeletonArcher 8-direction set (2026-08-14)

```text
Asset Name: BoneArcher 8-direction Aim Idle sprite sheets (SkeletonArcher render)
File Path: Assets/_Project/Art/Enemies/BoneArcher/Idle/
      BoneArcher_Idle8_{SE,S,SW,W,NW,N,NE,E}.png
      (byte-identical, SHA-256-verified copies of the owner-provided
      ExportedBuilds/SkeletonArcher/AimIdle_8Direction_QuiverUVRigid/
      SpriteSheets_Final/SkeletonArcher_AimIdle_{dir}.png, renamed to the
      project convention. GIF/Frames/Frames_Final/intermediate
      SpriteSheets/ZIP were not imported. SHA-256:
      SE 1c1ef05548c0bd9097d90e56010e548778f8d61df099f0552d033e81573f2d44,
      S 1113879fe61de141199bd350cc2e96e35e6081197b095c6cfb8787963ad45da3,
      SW df751f6e8c292c7f06b9ed421d53ab0dfc2798b8e72b0e834447fc515770c562,
      W b1c9a31e20771556a820ac1061bba5c602a6abe1958e0d90a0b964cdd805d0ab,
      NW 27758c1c8f9352806b0f4b0243ef5f7233a37fd7605fd2eada9a7409815328d5,
      N 7c7d721ce8cb9252e7899ab61e8a3f5f3d6702002f52bfa29edaf415cd224ee6,
      NE 50136f85dc2ece5df6c2677612dbd0d2d2dacec1ee96e51a9f0581b7288d3ebc,
      E fbb263dd86c9f090738945fd2275abf61dbd2bad119131999d33d19e319edd0e.)
AI Tool: The established enemy chain (GPT source image -> Tripo
      image-to-model -> Blender rig retarget/render; model
      tripo_convert_40a66de9-67ef-49f3-b24b-669a349df57d.fbm, blend
      SkeletonArcher_AimIdle_QuiverUVRigid.blend with the rigid quiver-UV
      fix). Input motion: "Standing Aim Idle 02 Looking.fbx" - exact
      origin/tool, license, download account and plan are NOT confirmed:
      Pending/TBD (do not guess). Source action frames 1..151 at 30 fps,
      sampled to 32 production frames (1,6,10,15,20,24,29,34,38,43,48,53,
      57,62,67,71,76,81,85,90,95,99,104,109,113,118,123,128,132,137,142,
      146). Rendered orthographic ~40-degree quarter view at ortho_scale
      1.72 (widened from the approved single-direction preview's
      1.4310696125 so the bow tips keep an edge margin; min alpha edge
      margin 21px on SW/NE).
Generated Date: Pending (delivered 2026-08-14).
Edited By: Claude Code copied the eight PNGs without pixel edits (all
      source/destination hashes matched) and sliced them via the new
      AshenVeil > Sprites > Slice BoneArcher Idle 8-Dir menu reusing
      CharacterSheetSlicer.SliceGrid: 4096x2048 RGBA, 8x4 row-major grid,
      32 frames of 512x512 per direction, PPU 213 (compensates the 1.72
      camera: 256 * 1.4310696125 / 1.72 - restores the approved world
      size; never the shared 256), Bilinear/Clamp/no mipmaps/
      alpha-is-transparency, max size 4096, CompressedHQ. Pivot: fixed
      Blender world-origin (0.5, 0.275040567) on every frame of every
      direction - never Bottom Center or alpha bounds.
Used In: BoneArcher_Locomotion.controller (new asset, GUID stable across
      builder re-runs): 8 looping BoneArcher_Idle8_* clips at 6.4 fps
      (~5s authored aim-idle loop, all 32 frames row-major), a single
      Idle default state on a SimpleDirectional2D DirX/DirY tree with
      DIRECT direction mapping (no E/W mirror), params Speed/DirX/DirY/
      LocomotionPlayback (DirY default -1 = facing S), no transitions.
      IDLE ONLY by owner contract: no Walk/Attack/Death states, no Attack
      trigger (EnemyAnimator.hasAttackParameter skips the swing), no Dead
      bool (EnemyDeathPresentation keeps its fall-over fallback); the
      enemy holds the directional Aim Idle while moving - intended
      interim state. EnemyData_BoneArcher wired via SerializedObject:
      animatorController + tint white only; all stats/ranged settings/
      scale 0.95/projectileSprite(null) untouched, guarded by the
      BoneArcherIdleArtTests EditMode suite.
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT/Tripo license evidence remains Pending; the aim-idle
      motion's origin/license evidence is Pending/TBD (recorded, not
      guessed). Walk/Attack/Death art for BoneArcher does not exist yet -
      do not report their absence as a defect.
Approved for Demo: BoneArcher EditMode suite 4/4 (sheet/PPU 213/pivot
      contract, 6.4fps loop clips in row-major order, Idle-only 4-float
      controller with all-8 direct blend positions, EnemyData wiring +
      gameplay isolation), full EditMode 265/265, console clean. Builder
      re-run: sheet metas + EnemyData byte-stable; clips re-serialize
      once on the first in-place rebuild then converge (run2 == run3
      byte-identical, the known CreateAsset -> CopySerialized behavior);
      controller regenerates sub-asset local fileIDs per rebuild by
      design (semantics test-guarded). Owner visual Play Mode pass:
      PENDING.
```

### BoneArcher Walk art - SkeletonArcher 8-direction set (2026-08-14)

```text
Asset Name: BoneArcher 8-direction Walk sprite sheets (SkeletonArcher render)
File Path: Assets/_Project/Art/Enemies/BoneArcher/Walk/
      BoneArcher_Walk8_{SE,S,SW,W,NW,N,NE,E}.png
      (byte-identical, SHA-256-verified copies of the owner-provided
      ExportedBuilds/SkeletonArcher/Walk_8Direction_QuiverUVRigid/
      SpriteSheets_Final/SkeletonArcher_Walk_{dir}.png, renamed to the
      project convention. OrientationCheck/Frames_Final/GIF/ZIP
      intermediates were not imported. SHA-256:
      SE 35e6e4dd51ac33052c979d5c95aba3d472a6f0d3889473514125e564a02dcd80,
      S 66d7e4ebd32db35f66647ef59990b178941c88b8c9cf56fd0ce1ce1b1b794fe7,
      SW 9c1aceb5d3d04e1397ca3e03bc906f2b28d5fcda3436a3ceaa0a11beed98aab0,
      W 28ab5657830f7acdae461a35f9b1f40e0f4d714b7441e6e76d33c94697c4c941,
      NW 90a4085a7a94b279c1f6f8bfacb7c886286a437d9759a8aabe08cb0b43b8fbf3,
      N ac42b63d90b0d49520b025a771fd1f36ca6fcc6567aeaf8e0ce7c42f1b0048cb,
      NE 0f4933507891b09284458e171b0dec63eaa993e79f4c9317568cd3dc4fb4178a,
      E 17b864385cbfe375b6e1535c1c07e8893fc6b59ed8943fa4e6f3241e0b098d00.)
AI Tool: The established SkeletonArcher chain (GPT source image -> Tripo
      image-to-model -> Blender rig retarget/render, QuiverUVRigid fix).
      Input motion: "Walking (2).fbx" - exact origin/tool, license,
      download account and plan are NOT confirmed: Pending/TBD (do not
      guess). Source action frames 1..50 at 30 fps; frame 50 duplicates
      the loop-start pose, so the 49 unique frames were resampled evenly
      to 32 production frames (1,3,4,6,7,9,10,12,13,15,16,18,19,21,22,24,
      26,27,29,30,32,33,35,36,38,39,41,42,44,45,47,48). Forward root
      travel removed in the render; lateral weight shift and vertical bob
      preserved (no Unity-side position correction). Same camera as the
      final AimIdle set (ortho_scale 1.72); density spot-checked against
      the AimIdle sheets (no systematic scale drift - bounds deltas are
      pose-driven).
Generated Date: Pending (delivered 2026-08-14).
Edited By: Claude Code copied the eight PNGs without pixel edits (all
      source/destination hashes matched) and sliced them via the new
      AshenVeil > Sprites > Slice BoneArcher Walk 8-Dir menu reusing
      CharacterSheetSlicer.SliceGrid: 4096x2048 RGBA, 8x4 row-major grid,
      32 frames of 512x512 per direction, PPU 213 (the AimIdle camera
      compensation - never the shared 256), Bilinear/Clamp/no mipmaps/
      alpha-is-transparency, max size 4096, CompressedHQ. Pivot: the
      shared fixed Blender world-origin (0.5, 0.275040567) on every frame
      of every direction - identical to AimIdle, so Idle <-> Walk swaps
      never hop.
Used In: BoneArcher_Locomotion.controller (existing GUID
      e1ba8d0e22a874c4580b169d59104fa6 retained; rebuilt in place): 8 new
      looping BoneArcher_Walk8_* clips at 19.5918367 fps (49f/30fps ->
      32f, ~1.633s stride loop, row-major), a Walk state on a
      SimpleDirectional2D DirX/DirY tree with DIRECT direction mapping
      (no E/W mirror), Walk.speedParameter = LocomotionPlayback (stride
      follows EnemyAnimator's move-speed ratio), Idle <-> Walk on the
      Speed 0.1 threshold (no exit time, fixed duration 0). Still NO
      Attack trigger or Dead bool - that art does not exist yet
      (EnemyAnimator skips the swing, EnemyDeathPresentation keeps the
      fall-over fallback). EnemyData_BoneArcher untouched this slice
      (controller reference and white tint already wired; stats/ranged/
      scale 0.95/locomotionPlaybackMultiplier 1/projectileSprite null all
      guarded by tests).
Risk Notes: Player-facing AI-generated art -> Steam AI content disclosure
      applies. GPT/Tripo license evidence remains Pending; the walk
      motion's origin/license evidence is Pending/TBD (recorded, not
      guessed). BoneArcher Attack/Death art does not exist yet - do not
      report their absence as a defect.
Approved for Demo: BoneArcher EditMode suite 6/6 (Idle+Walk sheet/PPU/
      pivot contracts, both clip timings in row-major order, Idle/Walk
      controller contract incl. all-16 direct blend positions, Speed
      transitions, LocomotionPlayback scaling, pinned controller GUID,
      EnemyData isolation), full EditMode 267/267 against the converged
      builder output, console clean. Builder re-run: sheet metas +
      EnemyData byte-stable; new Walk clips re-serialize once on the
      first in-place rebuild then converge (run2 == run3, the known
      CreateAsset -> CopySerialized behavior). Owner visual Play Mode
      pass: PENDING.
```
