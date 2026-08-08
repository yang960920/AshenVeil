# Asset Licenses

Record every open-source, free, paid, or third-party asset used in AshenVeil.

## Format

```text
Asset Name:
File Path:
Source:
Author:
License:
Commercial Use Allowed: Yes/No/Unknown
Modification Allowed: Yes/No/Unknown
Attribution Required: Yes/No
Used In:
Date Added:
Notes:
```

## Assets

### LiberationSans SDF (TextMesh Pro Essential Resources)

```text
Asset Name: LiberationSans SDF
File Path: Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset
Source: Unity TextMesh Pro Essential Resources
Author: Red Hat / Ascender Corp. (LiberationSans typeface)
License: SIL Open Font License 1.1
Commercial Use Allowed: Yes
Modification Allowed: Yes (font may be modified under SIL OFL 1.1 terms)
Attribution Required: No
Used In: Assets/_Project/Prefabs/UI/DamageText.prefab (floating damage numbers)
Date Added: 2026-05-27
Notes: Imported via Window > TextMeshPro > Import TMP Essential Resources.
       Lives under Assets/TextMesh Pro/, which is a Unity-managed import folder
       and not part of Assets/_Project/. License record retained even though
       attribution is not required.
```

### Noto Sans KR Regular

```text
Asset Name: Noto Sans KR Regular (Korean subset OTF)
File Path: Assets/_Project/Art/Fonts/NotoSansKR-Regular.otf
Source: https://github.com/notofonts/noto-cjk (Sans/SubsetOTF/KR/NotoSansKR-Regular.otf)
Author: Google / Adobe (Noto CJK project)
License: SIL Open Font License 1.1
Commercial Use Allowed: Yes
Modification Allowed: Yes (under SIL OFL 1.1 terms)
Attribution Required: No
Used In: NotoSansKR-Regular SDF dynamic TMP font asset, registered as a global
         TMP Settings fallback so all UI text can render Hangul (Korean locale).
Date Added: 2026-06-12
Notes: Added for the Phase 4 localization foundation after Korean rendered as
       tofu boxes (LiberationSans has no CJK glyphs). Created as a Dynamic TMP
       font asset via AshenVeil > Setup > Build Korean Font Fallback. Japanese
       and Chinese will need their own Noto subset fonts in a later pass.
```

### Cinzel Regular / Bold

```text
Asset Name: Cinzel Regular + Bold (Latin display serif, static instances)
File Path: Assets/_Project/Art/Fonts/Cinzel-Regular.ttf,
           Assets/_Project/Art/Fonts/Cinzel-Bold.ttf
Source: https://github.com/NDISCOVER/Cinzel (fonts/ttf/, upstream of the
        Google Fonts 'Cinzel' family)
Author: Natanael Gama (The Cinzel Project Authors)
License: SIL Open Font License 1.1 (license text archived at
         Docs/Compliance/Fonts/Cinzel-OFL.txt)
Commercial Use Allowed: Yes
Modification Allowed: Yes (under SIL OFL 1.1 terms)
Attribution Required: No
Used In: Unified UI design system (2026-08-08 Claude Design import): titles,
         window headers and button labels. Latin glyphs only - CJK falls back
         to Noto Serif KR (titles) / Noto Sans KR (body).
Date Added: 2026-08-08
Notes: Static Regular/Bold instances chosen over the variable font because
       TMP loads a variable font only at its default instance. The design's
       600-weight roles use Bold via the TMP font weight table.
```

### Noto Serif KR SemiBold

```text
Asset Name: Noto Serif KR SemiBold (Korean subset OTF)
File Path: Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold.otf
Source: https://github.com/notofonts/noto-cjk
        (Serif/SubsetOTF/KR/NotoSerifKR-SemiBold.otf)
Author: Google / Adobe (Noto CJK project)
License: SIL Open Font License 1.1 (license texts archived at
         Docs/Compliance/Fonts/NotoSerifKR-NotoCJK-LICENSE.txt and
         Docs/Compliance/Fonts/NotoSerifKR-GoogleFonts-OFL.txt)
Commercial Use Allowed: Yes
Modification Allowed: Yes (under SIL OFL 1.1 terms)
Attribution Required: No
Used In: Korean fallback for the Cinzel title/button typography in the
         unified UI design system, so Korean titles keep a serif look that
         visually matches the English display font (owner request 2026-08-08).
Date Added: 2026-08-08
Notes: Same source repository and subset convention as the existing
       NotoSansKR-Regular.otf body font. SemiBold instance matches the
       design's 600-weight title roles.
```

### Caves and Dungeons (Sonus Novum)

```text
Asset Name: Caves and Dungeons (dark ambient music pack)
File Path: Assets/_Project/Audio/BGM/Ancient_Wilderness_Loop_A.wav
           Assets/_Project/Audio/BGM/Ethereal_Rites_Loop_A.wav
           Assets/_Project/Audio/BGM/Ash_and_Dust_Loop_A.wav
Source: Unity Asset Store (My Assets), publisher Sonus Novum
Author: Sonus Novum
License: Unity Asset Store EULA (standard Extension Asset terms)
Commercial Use Allowed: Yes (embedded in the game build)
Modification Allowed: Yes
Attribution Required: No
Used In: AudioManager.prefab ambience slots - town (Ancient Wilderness),
         dungeon-safe arrival space (Ethereal Rites), dungeon (Ash and Dust);
         zone switching via AmbienceZoneTrigger in 04_Test_Combat.
Date Added: 2026-07-14
Notes: Only the three Loop A tracks are imported into the repo; the full pack
       (1.5GB, 13 track sets with full/Loop A/Loop B versions) stays in the
       local Asset Store cache and can be imported later if more tracks are
       needed. Raw audio files must never be redistributed outside game builds
       per the Asset Store EULA. Track-to-zone assignment is a title-based
       placeholder pending the owner's listening pass - swap clips on
       AudioManager.prefab to change it. Import settings: Streaming load type,
       Vorbis quality 0.7 (publisher default was DecompressOnLoad / quality 1;
       changed for long-loop memory use and build size).
```

### Berserker Footstep Recording (owner-provided)

```text
Asset Name: 발소리.mp3 (footstep recording, 21s, 19 sliced one-shots)
File Path: Assets/_Project/Audio/SFX/Footsteps/Footstep_01.wav ... Footstep_19.wav
Source: Pixabay (owner download, confirmed 2026-07-15)
Author: Pixabay contributor (uploader)
License: Pixabay Content License
Commercial Use Allowed: Yes (embedded in the game; standalone redistribution
        of the raw audio is not allowed under the Pixabay license)
Modification Allowed: Yes (sliced/normalized for use)
Attribution Required: No
Used In: PlayerFootsteps component on Player.prefab (walk-cycle-synced
         footstep pool, random one-shot per ground contact).
Date Added: 2026-07-14
Notes: The 21.26s stereo 24kHz mp3 was sliced into 19 mono 16-bit wav
       one-shots (50ms pre-roll, peak-normalized to -3dB, 5ms/40ms fades)
       via an offline decode script; the raw mp3 itself is NOT in the repo.
       Source recorded 2026-07-15 - release blocker cleared.
```

### Tripo Studio Pro - AI-generated 3D source models

```text
Asset Name: Tripo Studio AI-generated 3D source models
File Path: Source 3D models and Blender working files are held by the owner
           outside this Unity repository. Derived game assets include the
           Berserker directional sprite sets, EmberWarden idle sheets, and
           the HollowThrall enemy directional sprite sets (Idle8/Walk8);
           exact per-job mapping is pending.
Source: Tripo Studio (owner account)
Author: Project owner using owner-supplied GPT image inputs and Tripo Studio
License: Tripo Terms of User Agreement - Paid Users; Pro plan commercial use
Commercial Use Allowed: Yes for outputs generated under the paid Pro plan
Modification Allowed: Yes (including Blender editing, retargeting, rendering,
                      sprite-sheet composition and inclusion in the game)
Attribution Required: No paid-output attribution requirement identified;
                      retain internal provenance and comply with current terms
Used In: AI-to-3D-to-Blender character pipeline. Exact Tripo job -> Blender
         source -> Unity final asset mapping is tracked in
         Docs/Compliance/AI/Tripo/AssetJobs/README.md.
Date Added: Evidence added 2026-07-19; observed Tripo work 2026-07-06..2026-07-18
Notes: Four supplied screenshots show plan Pro, expiry 2026-08-06, a +3000
       credit event at 2026-07-06 19:57:32, and completed generation/
       retopology/rigging work through 2026-07-18. The owner states payment
       preceded production use. Two displayed operations precede the +3000
       event (19:52:38 generation; 19:54:44 retopology), so those jobs must be
       mapped as unused tests or supported by subscription-start evidence if
       they contributed to the shipped game. Evidence, transcript and SHA-256
       hashes: Docs/Compliance/AI/Tripo/EVIDENCE_INDEX.md.
```

### Google Gemini music generation - main menu theme

```text
Asset Name: Main menu background music (30.85s loop)
File Path: Assets/_Project/Audio/BGM/MainMenu_Theme_Loop.wav (48kHz stereo
           PCM, converted offline from the owner-delivered m4a; the raw
           m4a itself is NOT in the repo)
Source: Google Gemini music generation service (owner account)
Author: Project owner using Gemini's music creation feature
License: Google Gemini paid-tier terms (owner attestation 2026-07-19:
         generated under a PAID subscription)
Commercial Use Allowed: Per Google's paid-tier generative AI terms; owner
         attests paid-plan generation. Capturing the applicable terms
         text into the compliance evidence pack is pending (same
         follow-up pattern as the Tripo records).
Modification Allowed: Yes (format conversion, looping, in-game mixing)
Attribution Required: None identified; retain internal provenance
Used In: 00_MainMenu background music (independent loop; the menu
         video's embedded audio is muted)
Date Added: 2026-07-19
Notes: Steam AI content disclosure applies (AI-generated music).
```

### Kling AI video generation - project videos

```text
Asset Name: AI-generated video source (currently: main menu background video)
File Path: Assets/_Project/Art/MainMenu/MainMenu_Background.mp4 (v1 2026-07-16,
           replaced in place by v2 2026-07-17; the only video asset in the
           project at the time of this record)
Source: Kling AI video generation service (owner account)
Author: Project owner using Kling AI
License: Kling AI paid-tier terms (owner attestation 2026-07-29: project
         videos are produced with Kling AI under an ACTIVE PAID subscription)
Commercial Use Allowed: Per Kling AI's paid-tier terms; owner attests
         paid-subscription generation. Capturing the applicable terms text,
         plan level and generation records into the compliance evidence pack
         is pending (same follow-up pattern as the Tripo/Gemini records).
Modification Allowed: Yes (transcode, crop, RenderTexture playback, crossfade
         looping in-engine)
Attribution Required: None identified; retain internal provenance
Used In: 00_MainMenu looping background video (VideoPlayer -> RenderTexture ->
         RawImage crossfade pair)
Date Added: 2026-07-29 (attestation; asset itself delivered 2026-07-16/17)
Notes: Steam AI content disclosure applies (AI-generated video). Future video
       deliveries fall under this record unless the owner states a different
       tool; per-delivery entries stay in Docs/17.
```
