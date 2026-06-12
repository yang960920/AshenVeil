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
