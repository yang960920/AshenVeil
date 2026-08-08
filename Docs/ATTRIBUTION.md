# Attribution

Public-facing credits for third-party assets and tools used in AshenVeil.

This file lists assets whose licenses **require attribution** in the shipped
demo (typically in an in-game credits screen or a `CREDITS.txt` next to the
build), and also keeps a short voluntary credit list for assets that do not
require attribution but that the project chooses to acknowledge.

For the full license records (license name, commercial-use flag, file paths,
modification status, date added), see `Docs/16_ASSET_LICENSES.md`.
For AI-generated assets, see `Docs/17_AI_GENERATED_ASSETS.md`.

## Format

```text
Asset Name:
Author:
Source:
License:
Attribution Required: Yes/No
Credit Line:
Used In:
Date Added:
Notes:
```

The `Credit Line` field is the exact text that should appear in the in-game
credits screen or the shipped `CREDITS.txt`.

## Required Attributions

Assets whose licenses require attribution in the demo.

_None yet._

## Voluntary Credits

Assets that do not require attribution but that the project chooses to credit.

### LiberationSans (TextMesh Pro Essential Resources)

```text
Asset Name: LiberationSans SDF
Author: Red Hat / Ascender Corp. (LiberationSans typeface)
Source: Unity TextMesh Pro Essential Resources (imported into Assets/TextMesh Pro/)
License: SIL Open Font License 1.1
Attribution Required: No
Credit Line: Font "LiberationSans" licensed under the SIL Open Font License 1.1.
Used In: DamageText.prefab (floating damage numbers)
Date Added: 2026-05-27
Notes: Imported via TMP Essential Resources to render the floating damage text.
       License record kept even though attribution is not required.
```

### Noto Sans KR

```text
Asset Name: Noto Sans KR Regular
Author: Google / Adobe (Noto CJK project)
Source: https://github.com/notofonts/noto-cjk
License: SIL Open Font License 1.1
Attribution Required: No
Credit Line: Font "Noto Sans KR" licensed under the SIL Open Font License 1.1.
Used In: Global TMP fallback font for Korean (Hangul) UI text.
Date Added: 2026-06-12
Notes: Voluntary credit; OFL 1.1 does not require attribution in the demo.
```

### Cinzel

```text
Asset Name: Cinzel Regular + Bold
Author: Natanael Gama (The Cinzel Project Authors)
Source: https://github.com/NDISCOVER/Cinzel
License: SIL Open Font License 1.1
Attribution Required: No
Credit Line: Font "Cinzel" licensed under the SIL Open Font License 1.1.
Used In: Unified UI titles, window headers and button labels (Latin).
Date Added: 2026-08-08
Notes: Voluntary credit; OFL 1.1 does not require attribution in the demo.
```

### Noto Serif KR

```text
Asset Name: Noto Serif KR SemiBold
Author: Google / Adobe (Noto CJK project)
Source: https://github.com/notofonts/noto-cjk
License: SIL Open Font License 1.1
Attribution Required: No
Credit Line: Font "Noto Serif KR" licensed under the SIL Open Font License 1.1.
Used In: Korean serif fallback for Cinzel title/button typography.
Date Added: 2026-08-08
Notes: Voluntary credit; OFL 1.1 does not require attribution in the demo.
```

## Tool Acknowledgements

Optional, public-facing acknowledgements for tools used in production.
Not a license requirement — kept for transparency.

- Unity Engine (game engine and editor).
- TextMesh Pro (Unity-provided text rendering package).
