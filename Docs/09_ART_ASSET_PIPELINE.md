# Art and Asset Pipeline

## Direction

Art will use:

- Open-source assets
- Asset packs with allowed commercial licenses
- AI-generated images
- AI-assisted editing
- Manual consistency editing

No external art outsourcing is assumed.

## Main Risk

The biggest art risk is not low resolution.  
The biggest risk is **inconsistent style**.

## Art Style Target

Recommended:

> Dark fantasy 2D with readable silhouettes, muted backgrounds, high-contrast attacks, and ember/ash visual effects.

## Asset Categories

| Category | Source |
|---|---|
| Player sprite | Open-source base or generated/edit-assisted |
| Enemy sprites | Open-source + AI-assisted edits |
| Boss sprite | AI-generated concept + sprite adaptation |
| Tilesets | Open-source tile packs |
| UI frames | Open-source UI pack or AI-assisted |
| Item icons | AI-generated + edited |
| Skill icons | AI-generated + edited |
| VFX | Open-source particles/sprites + recolor |
| Music/SFX | Open-source audio or AI-generated with license records |

## Required License Records

Create and maintain:

- `Docs/16_ASSET_LICENSES.md`
- `Docs/17_AI_GENERATED_ASSETS.md`
- `Docs/ATTRIBUTION.md`

Every asset should record:

- File name
- Source URL or local origin
- License
- Author if applicable
- Modified or unmodified
- Used in which scene/system
- AI-generated: yes/no
- Tool used
- Prompt summary if AI-generated
- Date added

## AI Asset Rule

For Steam readiness, separate:

- Pre-generated AI content
- Live-generated AI content

For this project:

> Runtime live AI content should not be included in the Next Fest demo.

All AI content should be generated before release and reviewed manually.
