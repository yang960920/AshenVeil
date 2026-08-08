using UnityEngine;
using UnityEngine.UI;

namespace AshenVeil.UI
{
    /// <summary>
    /// AshenVeil Unified UI Design System tokens (Claude Design R1 import, owner request
    /// 2026-08-08). Single source of truth for every UI color, button state block and type-size
    /// role - editor builders and runtime screens both read from here so the whole game keeps one
    /// visual language. Values come from the design prototype's token sheet
    /// (Downloads/Claude_Design/AshenVeil UI.dc.html section 01); gradients are flattened to
    /// their midpoint because the UGUI reproduction uses plain Image fills per the owner's
    /// constraint (Image/Button/TMP/Outline/CanvasGroup only, no new shader or sprite work).
    /// Static class (no GameObject attachment).
    /// </summary>
    public static class UiTheme
    {
        // ---- core surfaces ----

        /// <summary>Screen base / letterbox (#121113).</summary>
        public static readonly Color BgBase = new Color32(0x12, 0x11, 0x13, 0xFF);

        /// <summary>Raised panel fill (#1C1918). Windows use this with the panel alpha below.</summary>
        public static readonly Color Panel1 = new Color32(0x1C, 0x19, 0x18, 0xFF);

        /// <summary>Hover fill / key-hint chip fill (#242020).</summary>
        public static readonly Color Panel2 = new Color32(0x24, 0x20, 0x20, 0xFF);

        /// <summary>Deep panel / tooltip / skill-node fill (#171412).</summary>
        public static readonly Color PanelDeep = new Color32(0x17, 0x14, 0x12, 0xFF);

        /// <summary>Inset "well" fill for slots, tracks and inputs (#141210).</summary>
        public static readonly Color WellFill = new Color32(0x14, 0x12, 0x10, 0xFF);

        // ---- lines and frames ----

        /// <summary>Oxidized 1px frame line (#453A31).</summary>
        public static readonly Color FrameLine = new Color32(0x45, 0x3A, 0x31, 0xFF);

        /// <summary>Softer border for slots/tracks/chips (#37302A).</summary>
        public static readonly Color FrameLineSoft = new Color32(0x37, 0x30, 0x2A, 0xFF);

        /// <summary>Tooltip frame border (#4A3E33).</summary>
        public static readonly Color TooltipFrame = new Color32(0x4A, 0x3E, 0x33, 0xFF);

        /// <summary>Header divider peak color (#8A6A3A); the divider fades to transparent at both ends.</summary>
        public static readonly Color DividerGold = new Color32(0x8A, 0x6A, 0x3A, 0xFF);

        // ---- text ----

        /// <summary>Primary ash text (#DED6CA).</summary>
        public static readonly Color TextPrimary = new Color32(0xDE, 0xD6, 0xCA, 0xFF);

        /// <summary>Muted secondary text (#A79E92).</summary>
        public static readonly Color TextMuted = new Color32(0xA7, 0x9E, 0x92, 0xFF);

        /// <summary>Disabled text / captions (#6E665C).</summary>
        public static readonly Color TextDisabled = new Color32(0x6E, 0x66, 0x5C, 0xFF);

        // ---- accents ----

        /// <summary>Ember gold: selection, focus, highlight, skill points, Rare (#E0A04B).</summary>
        public static readonly Color EmberGold = new Color32(0xE0, 0xA0, 0x4B, 0xFF);

        /// <summary>Darker ember for fill gradients' low stop (#A87B3C).</summary>
        public static readonly Color EmberGoldDeep = new Color32(0xA8, 0x7B, 0x3C, 0xFF);

        /// <summary>Muted blood red: destructive actions, danger, HP (#8D3832).</summary>
        public static readonly Color BloodRed = new Color32(0x8D, 0x38, 0x32, 0xFF);

        /// <summary>Veil violet accent (#6D5C91).</summary>
        public static readonly Color VeilViolet = new Color32(0x6D, 0x5C, 0x91, 0xFF);

        /// <summary>Positive stat comparison (#7FA36B) - always paired with a + / ▲ glyph.</summary>
        public static readonly Color StatPositive = new Color32(0x7F, 0xA3, 0x6B, 0xFF);

        /// <summary>Negative stat comparison (#B25E52) - always paired with a - / ▼ glyph.</summary>
        public static readonly Color StatNegative = new Color32(0xB2, 0x5E, 0x52, 0xFF);

        /// <summary>Keyboard/gamepad focus ring color (= ember gold).</summary>
        public static readonly Color FocusRing = new Color32(0xE0, 0xA0, 0x4B, 0xFF);

        // ---- class accents (skill tree theming only - layout stays shared) ----

        /// <summary>Ashbound Berserker accent (#E0A04B).</summary>
        public static readonly Color BerserkerAccent = new Color32(0xE0, 0xA0, 0x4B, 0xFF);

        /// <summary>Ember Arcanist accent (#8B79B8).</summary>
        public static readonly Color ArcanistAccent = new Color32(0x8B, 0x79, 0xB8, 0xFF);

        /// <summary>Berserker available-node border (#8A6A3A).</summary>
        public static readonly Color BerserkerNodeBorder = new Color32(0x8A, 0x6A, 0x3A, 0xFF);

        /// <summary>Arcanist available-node border (#6D5C91).</summary>
        public static readonly Color ArcanistNodeBorder = new Color32(0x6D, 0x5C, 0x91, 0xFF);

        /// <summary>Berserker owned-node fill (midpoint of #3A2A17..#241A0E).</summary>
        public static readonly Color BerserkerNodeFill = new Color32(0x2F, 0x22, 0x13, 0xFF);

        /// <summary>Arcanist owned-node fill (midpoint of #2A2338..#1D1828).</summary>
        public static readonly Color ArcanistNodeFill = new Color32(0x24, 0x1E, 0x30, 0xFF);

        /// <summary>Locked skill-node border (#3A332C; the design's dashed border, flattened).</summary>
        public static readonly Color NodeLockedBorder = new Color32(0x3A, 0x33, 0x2C, 0xFF);

        // ---- button variants ----
        // The framed-button reproduction keeps the existing frame+fill structure: the FRAME image
        // is the Button's target graphic, authored at the variant's brightest (hover) border color,
        // and the shared ColorBlock below darkens it per state. Fill and label stay constant, so
        // hover/press read as the design's border-color change without sprite swaps.

        public enum ButtonVariant
        {
            Primary,      // Play, Create, Confirm, Wishlist, class picks
            Secondary,    // Settings, Back, Close, rows
            Destructive,  // Delete, Quit, Reset Dungeon, Main Menu leave
            Ghost,        // carousel arrows, window close
        }

        /// <summary>Primary frame at hover brightness (#D8A85C); ColorBlock normal darkens to ~#8A6A3A.</summary>
        public static readonly Color PrimaryFrame = new Color32(0xD8, 0xA8, 0x5C, 0xFF);
        /// <summary>Primary fill (midpoint of the #463523..#33261A gradient).</summary>
        public static readonly Color PrimaryFill = new Color32(0x3D, 0x2D, 0x1F, 0xFF);
        /// <summary>Primary label (#F0E2C8).</summary>
        public static readonly Color PrimaryLabel = new Color32(0xF0, 0xE2, 0xC8, 0xFF);

        /// <summary>Secondary frame at hover brightness (#7A6A52).</summary>
        public static readonly Color SecondaryFrame = new Color32(0x7A, 0x6A, 0x52, 0xFF);
        /// <summary>Secondary fill (midpoint of #232020..#1B1917).</summary>
        public static readonly Color SecondaryFill = new Color32(0x1F, 0x1C, 0x1B, 0xFF);
        /// <summary>Secondary label (#CFC7BB).</summary>
        public static readonly Color SecondaryLabel = new Color32(0xCF, 0xC7, 0xBB, 0xFF);

        /// <summary>Destructive frame at hover brightness (#A44A42).</summary>
        public static readonly Color DestructiveFrame = new Color32(0xA4, 0x4A, 0x42, 0xFF);
        /// <summary>Destructive fill (midpoint of #331D1B..#251715).</summary>
        public static readonly Color DestructiveFill = new Color32(0x2C, 0x1A, 0x18, 0xFF);
        /// <summary>Destructive label (#DDB9B1).</summary>
        public static readonly Color DestructiveLabel = new Color32(0xDD, 0xB9, 0xB1, 0xFF);

        /// <summary>Ghost/icon label (#A79E92); background is transparent until hover.</summary>
        public static readonly Color GhostLabel = new Color32(0xA7, 0x9E, 0x92, 0xFF);
        /// <summary>Ghost hover wash at full state alpha; the ColorBlock's alpha reveals it.</summary>
        public static readonly Color GhostHoverFill = new Color(0.87f, 0.84f, 0.79f, 0.10f);

        /// <summary>
        /// Shared state block for FRAMED buttons (target graphic = frame image authored at the
        /// variant's hover color): hover shows the full border color, normal darkens it to the
        /// resting border, press darkens further, disabled almost extinguishes it. Selected stays
        /// bright because UiButtonFocusOutline adds the non-color second signal (focus outline).
        /// 120ms fade per the design's hover timing.
        /// </summary>
        public static ColorBlock FrameButtonColors()
        {
            var block = ColorBlock.defaultColorBlock;
            block.normalColor = new Color(0.62f, 0.62f, 0.62f, 1f);
            block.highlightedColor = Color.white;
            block.pressedColor = new Color(0.42f, 0.42f, 0.42f, 1f);
            block.selectedColor = Color.white;
            block.disabledColor = new Color(0.34f, 0.34f, 0.34f, 0.9f);
            block.colorMultiplier = 1f;
            block.fadeDuration = 0.12f;
            return block;
        }

        /// <summary>
        /// State block for FLAT single-image buttons (main menu stack, language rows, roster
        /// slots): image authored at the hover fill brightness, normal darkens 20%.
        /// </summary>
        public static ColorBlock FlatButtonColors()
        {
            var block = ColorBlock.defaultColorBlock;
            block.normalColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            block.highlightedColor = Color.white;
            block.pressedColor = new Color(0.55f, 0.55f, 0.55f, 1f);
            block.selectedColor = Color.white;
            block.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.85f);
            block.colorMultiplier = 1f;
            block.fadeDuration = 0.12f;
            return block;
        }

        /// <summary>
        /// State block for GHOST buttons: the image is the hover wash itself, and the alpha of
        /// each state color reveals or hides it (a ColorBlock multiplies alpha too).
        /// </summary>
        public static ColorBlock GhostButtonColors()
        {
            var block = ColorBlock.defaultColorBlock;
            block.normalColor = new Color(1f, 1f, 1f, 0f);
            block.highlightedColor = Color.white;
            block.pressedColor = new Color(1f, 1f, 1f, 0.7f);
            block.selectedColor = new Color(1f, 1f, 1f, 0.6f);
            block.disabledColor = new Color(1f, 1f, 1f, 0f);
            block.colorMultiplier = 1f;
            block.fadeDuration = 0.12f;
            return block;
        }

        /// <summary>
        /// State block for skill-tree node buttons: the node's fill/border/label colors already
        /// carry the design state (owned/available/insufficient/locked), so the ColorBlock only
        /// adds a slight hover brighten and press dip - disabled stays white to avoid dimming an
        /// already-dimmed state fill twice.
        /// </summary>
        public static ColorBlock NodeButtonColors()
        {
            var block = ColorBlock.defaultColorBlock;
            block.normalColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            block.highlightedColor = Color.white;
            block.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            block.selectedColor = Color.white;
            block.disabledColor = Color.white;
            block.colorMultiplier = 1f;
            block.fadeDuration = 0.12f;
            return block;
        }

        /// <summary>Frame (hover-bright border) color of a variant.</summary>
        public static Color FrameOf(ButtonVariant variant)
        {
            switch (variant)
            {
                case ButtonVariant.Primary: return PrimaryFrame;
                case ButtonVariant.Destructive: return DestructiveFrame;
                case ButtonVariant.Ghost: return GhostHoverFill;
                default: return SecondaryFrame;
            }
        }

        /// <summary>Fill color of a variant.</summary>
        public static Color FillOf(ButtonVariant variant)
        {
            switch (variant)
            {
                case ButtonVariant.Primary: return PrimaryFill;
                case ButtonVariant.Destructive: return DestructiveFill;
                case ButtonVariant.Ghost: return Color.clear;
                default: return SecondaryFill;
            }
        }

        /// <summary>Label color of a variant.</summary>
        public static Color LabelOf(ButtonVariant variant)
        {
            switch (variant)
            {
                case ButtonVariant.Primary: return PrimaryLabel;
                case ButtonVariant.Destructive: return DestructiveLabel;
                case ButtonVariant.Ghost: return GhostLabel;
                default: return SecondaryLabel;
            }
        }

        // ---- shared numbers ----

        /// <summary>Panel window fill alpha (windows keep a hint of translucency like today).</summary>
        public const float WindowFillAlpha = 0.98f;

        /// <summary>Gameplay dim behind the pause panel (design: 70%).</summary>
        public const float PauseDimAlpha = 0.70f;

        /// <summary>Dim behind dialogue windows (healer/waypoint - kept at the current 65%).</summary>
        public const float DialogDimAlpha = 0.65f;

        /// <summary>Focus outline thickness in pixels (design: 2px ring).</summary>
        public const float FocusOutlineSize = 2f;
    }
}
