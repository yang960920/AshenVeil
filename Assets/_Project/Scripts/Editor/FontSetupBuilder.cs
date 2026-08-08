using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Unified UI typography setup (Claude Design R1 import, owner request 2026-08-08). Menu:
    /// AshenVeil > Setup > Build UI Fonts. Creates the title-font TMP assets and pairs the Korean
    /// serif with the English display serif (owner: the Korean font must visually match the
    /// English one and be baked together):
    ///   1. Cinzel-Regular SDF + Cinzel-Bold SDF from the static instances under Art/Fonts
    ///      (SIL OFL; static instances because TMP loads variable fonts at their default weight).
    ///   2. NotoSerifKR-SemiBold SDF (KR subset, SIL OFL) registered as the FALLBACK of both
    ///      Cinzel assets, so Korean titles/button labels keep the serif look. Cinzel has no CJK
    ///      glyphs at all. NotoSansKR-Regular SDF is appended after it as the safety net.
    ///   3. Cinzel-Regular SDF's Bold weight slot points at Cinzel-Bold SDF, so FontStyles.Bold
    ///      uses the true bold cut instead of a faux outline thickening.
    ///   4. Pre-bakes ("baked together") every glyph the game currently ships: printable ASCII +
    ///      all UiTextSource English strings into the Cinzel atlases, and every Korean draft
    ///      string from LocalizationSetupBuilder into the Noto Serif KR atlas. Assets stay
    ///      Dynamic, so anything missed still populates at runtime like the existing Sans KR.
    /// Idempotent: existing assets are reused; fallbacks/weights/glyphs are re-asserted in place.
    /// </summary>
    public static class FontSetupBuilder
    {
        private const string CinzelRegularFontPath = "Assets/_Project/Art/Fonts/Cinzel-Regular.ttf";
        private const string CinzelBoldFontPath = "Assets/_Project/Art/Fonts/Cinzel-Bold.ttf";
        private const string SerifKrFontPath = "Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold.otf";

        internal const string CinzelRegularAssetPath = "Assets/_Project/Art/Fonts/Cinzel-Regular SDF.asset";
        internal const string CinzelBoldAssetPath = "Assets/_Project/Art/Fonts/Cinzel-Bold SDF.asset";
        internal const string SerifKrAssetPath = "Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold SDF.asset";
        internal const string SansKrAssetPath = "Assets/_Project/Art/Fonts/NotoSansKR-Regular SDF.asset";

        [MenuItem("AshenVeil/Setup/Build UI Fonts")]
        public static void BuildUiFonts()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build UI Fonts must run in Edit Mode, not Play Mode.");
                return;
            }

            TMP_FontAsset cinzel = EnsureFontAsset(CinzelRegularFontPath, CinzelRegularAssetPath, "Cinzel-Regular SDF");
            TMP_FontAsset cinzelBold = EnsureFontAsset(CinzelBoldFontPath, CinzelBoldAssetPath, "Cinzel-Bold SDF");
            TMP_FontAsset serifKr = EnsureFontAsset(SerifKrFontPath, SerifKrAssetPath, "NotoSerifKR-SemiBold SDF");
            if (cinzel == null || cinzelBold == null || serifKr == null)
            {
                return;
            }

            var sansKr = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SansKrAssetPath);

            // Korean serif first so Hangul titles resolve to the matching serif; Sans KR after it
            // as the safety net for glyphs the serif subset might miss.
            EnsureFallbacks(cinzel, serifKr, sansKr);
            EnsureFallbacks(cinzelBold, serifKr, sansKr);

            // FontStyles.Bold on the regular asset must use the true bold cut (weight 700).
            if (cinzel.fontWeightTable != null && cinzel.fontWeightTable.Length > 7
                && cinzel.fontWeightTable[7].regularTypeface != cinzelBold)
            {
                TMP_FontWeightPair[] table = cinzel.fontWeightTable;
                table[7].regularTypeface = cinzelBold;
                EditorUtility.SetDirty(cinzel);
            }

            // Pre-bake the glyphs the game ships today; Dynamic population covers the rest.
            string latin = CollectLatinCharacters();
            PopulateGlyphs(cinzel, latin);
            PopulateGlyphs(cinzelBold, latin);
            PopulateGlyphs(serifKr, CollectKoreanCharacters());

            AssetDatabase.SaveAssets();
            Debug.Log("Build UI Fonts done: Cinzel Regular/Bold SDF + NotoSerifKR-SemiBold SDF ready, "
                + "serif KR wired as the Cinzel fallback, bold weight linked, current en/ko glyphs baked.");
        }

        private static TMP_FontAsset EnsureFontAsset(string fontPath, string assetPath, string assetName)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (sourceFont == null)
            {
                Debug.LogError($"Font file missing at {fontPath}. Pull the latest repo and retry.");
                return null;
            }

            // Same creation settings as the proven Korean fallback asset (LocalizationSetupBuilder):
            // dynamic multi-atlas 1024 SDFAA at sampling 90 - CJK sets are too large to pre-bake fully.
            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, enableMultiAtlasSupport: true);
            if (fontAsset == null)
            {
                Debug.LogError($"TMP_FontAsset.CreateFontAsset failed for {fontPath}.");
                return null;
            }

            fontAsset.name = assetName;
            AssetDatabase.CreateAsset(fontAsset, assetPath);
            // The atlas texture and material exist only in memory until parented to the asset.
            fontAsset.atlasTextures[0].name = assetName + " Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
            fontAsset.material.name = assetName + " Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            EditorUtility.SetDirty(fontAsset);
            return fontAsset;
        }

        private static void EnsureFallbacks(TMP_FontAsset host, TMP_FontAsset first, TMP_FontAsset second)
        {
            if (host.fallbackFontAssetTable == null)
            {
                host.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
            }
            bool changed = false;
            if (first != null && !host.fallbackFontAssetTable.Contains(first))
            {
                host.fallbackFontAssetTable.Add(first);
                changed = true;
            }
            if (second != null && !host.fallbackFontAssetTable.Contains(second))
            {
                host.fallbackFontAssetTable.Add(second);
                changed = true;
            }
            if (changed)
            {
                EditorUtility.SetDirty(host);
            }
        }

        /// <summary>Printable ASCII plus every English source string (title/button text universe).</summary>
        private static string CollectLatinCharacters()
        {
            var sb = new StringBuilder();
            for (char c = ' '; c <= '~'; c++)
            {
                sb.Append(c);
            }
            foreach (var pair in UiTextSource.SourceEntries)
            {
                sb.Append(pair.Value);
            }
            return sb.ToString();
        }

        /// <summary>Every Korean draft string - the Hangul universe the demo ships today.</summary>
        private static string CollectKoreanCharacters()
        {
            var sb = new StringBuilder();
            for (char c = ' '; c <= '~'; c++)
            {
                sb.Append(c);
            }
            foreach (var pair in LocalizationSetupBuilder.KoreanDraftEntries)
            {
                sb.Append(pair.Value);
            }
            return sb.ToString();
        }

        private static void PopulateGlyphs(TMP_FontAsset fontAsset, string characters)
        {
            if (fontAsset == null || string.IsNullOrEmpty(characters))
            {
                return;
            }
            if (!fontAsset.TryAddCharacters(characters, out string missing) && !string.IsNullOrEmpty(missing))
            {
                // Missing glyphs are expected (e.g. Hangul against Cinzel); the fallback chain
                // covers them at runtime - log only so coverage stays visible.
                Debug.Log($"{fontAsset.name}: {missing.Length} character(s) not in this font (fallback covers them).");
            }
            EditorUtility.SetDirty(fontAsset);
        }
    }
}
