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
Risk Notes: Steam AI content disclosure applies; tool/license record still pending. Adds ~268MB uncompressed texture memory on top of the walk sheets (total ~536MB for the two directional sets - a BC7/subsample pass is now worth scheduling before the demo build). 17fps vs the exact 16.84fps runs the loop ~0.9% fast - imperceptible. Side-view Attack/Death now stand out more against directional idle/walk (known, awaiting their own 8-dir sets).
Approved for Demo: Pending owner Play Mode pass (and pending tool/license record).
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

### Berserker directional sets: BC7 compression pass (2026-07-11)

```text
Asset Name: Texture compression switch for all five Berserker 8-direction sets (Walk8/Idle8/Attack8/Death8/Q8 - 40 sheets)
File Path: Assets/_Project/Art/Characters/{Walk8,Idle8,Attack8,Death8,Q8}/*.png.meta (DefaultTexturePlatform textureCompression 0 -> 2 = CompressedHQ = BC7 on desktop, quality 50; resolution, PPU, pivots, sprite rects and GUIDs untouched - meta setting only).
AI Tool: not an asset generation - import-setting pass by Claude Code, owner-approved 2026-07-11 after the Q-skill Play Mode pass.
Prompt Summary: uncompressed RGBA32 had grown to ~3.35GB across the five sets (walk/idle 268MB each, attack/death 604MB each, Q 1.6GB); BC7 is 4:1 -> ~840MB. The original Uncompressed rule existed for the legacy GPT sheets, whose matte residue makes block compression bleed a white fringe; the Blender renders have clean straight alpha, so BC7 was always the plan (noted in the 2026-07-07 walk entry). All sheet dimensions are multiples of 4 (BC requirement). Legacy side-view sheets stay Uncompressed.
Generated Date: 2026-07-11
Edited By: Claude Code (40 metas + CharacterSheetSlicer.SliceGrid gained a compression parameter - legacy menus keep Uncompressed, the five 8-dir menus pass CompressedHQ so re-slices preserve BC7).
Used In: all Berserker animation sheets.
Risk Notes: first Unity focus re-imports 40 large textures with BC7 encode - expect several minutes and Library growth. VERIFY IN PLAY MODE: axe edges and dark armor gradients for compression artifacts or any faint fringe; if a set shows artifacts, revert is per-sheet (textureCompression 2 -> 0) or per-set via the slicer parameter.
Approved for Demo: Pending owner visual pass on the compressed sprites.
```
