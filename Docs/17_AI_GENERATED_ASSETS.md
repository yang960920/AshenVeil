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
Approved for Demo: INTERIM ONLY - owner Play Mode pass done 2026-07-11: mapping/size/loop all correct, but two render-setting issues (body only ~215px in canvas -> soft look at PPU 176; 24 frames @ 18fps -> perceptible judder/ghosting on fast parts; frames themselves verified clean - no baked motion blur, no frame blending, no matte residue). Owner decided a re-render: 32 frames per direction @ 24fps playback with the camera pulled in to a 310-330px body. Request spec: Docs/Planning/ArtRequest_DemoAssets_PromptList.md section 6.1. These sheets stay in until that delivery lands (replace in place, same GUIDs).
```
