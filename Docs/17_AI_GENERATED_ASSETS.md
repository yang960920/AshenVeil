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
