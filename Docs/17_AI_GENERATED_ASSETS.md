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
