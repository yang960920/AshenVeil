using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Converts the owner-approved EN/KO Markdown table into Unity string-table entries.
    /// The Markdown document remains the reviewable source; builds consume the generated
    /// Unity Localization assets and never read Docs at runtime.
    /// </summary>
    internal static class BerserkerPassiveRuneLocalizationImporter
    {
        internal readonly struct Entry
        {
            public readonly string Key;
            public readonly string English;
            public readonly string Korean;

            public Entry(string key, string english, string korean)
            {
                Key = key;
                English = english;
                Korean = korean;
            }
        }

        private const string SourcePath =
            "Docs/25_BERSERKER_PASSIVE_RUNE_TEXT_VISUAL_DRAFT_2026-08-30.md";

        internal static IEnumerable<Entry> ReadEntries()
        {
            if (!File.Exists(SourcePath))
            {
                Debug.LogError($"Passive/rune localization source is missing: {SourcePath}");
                yield break;
            }

            foreach (string line in File.ReadLines(SourcePath))
            {
                if (!line.StartsWith("| `passive.", System.StringComparison.Ordinal)
                    && !line.StartsWith("| `rune.", System.StringComparison.Ordinal))
                {
                    continue;
                }

                string[] cells = line.Split('|');
                if (cells.Length < 7)
                {
                    Debug.LogWarning($"Skipped malformed passive/rune localization row: {line}");
                    continue;
                }

                string baseKey = cells[1].Trim().Trim('`');
                string englishName = cells[2].Trim();
                string koreanName = cells[3].Trim();
                string englishDescription = cells[4].Trim();
                string koreanDescription = cells[5].Trim();
                if (string.IsNullOrEmpty(baseKey))
                {
                    continue;
                }

                yield return new Entry(baseKey + ".name", englishName, koreanName);
                yield return new Entry(baseKey + ".desc", englishDescription, koreanDescription);
            }
        }
    }
}
