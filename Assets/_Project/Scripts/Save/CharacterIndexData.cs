using System;
using System.Collections.Generic;

namespace AshenVeil.Save
{
    /// <summary>
    /// JSON-serializable character roster index (multi-character foundation, owner request
    /// 2026-07-29): the list-screen metadata for every created character, stored at
    /// AshenVeil/character_index.json under the save root. JsonUtility-friendly: public
    /// fields, lists only, no dictionaries. Per-character progression lives in the separate
    /// character_&lt;id&gt;.json files (plain SaveData), so a broken index can never take the
    /// actual saves with it. Plain C# so EditMode tests round-trip it.
    /// </summary>
    [Serializable]
    public class CharacterIndexData
    {
        /// <summary>Format version for forward compatibility. Bump on breaking layout changes.</summary>
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        /// <summary>Every created character, in creation order.</summary>
        public List<CharacterIndexEntry> characters = new List<CharacterIndexEntry>();

        /// <summary>
        /// SHA-256 of the legacy ashenveil_save.json content at the moment it was imported as a
        /// character. Empty until an import happens. Blocks re-importing the SAME legacy state
        /// while still allowing an import after the legacy file genuinely changed.
        /// </summary>
        public string importedLegacySignature = "";
    }

    /// <summary>One character's list metadata. The id doubles as the save file identity.</summary>
    [Serializable]
    public class CharacterIndexEntry
    {
        /// <summary>Internally generated stable id (32 lowercase hex chars) - never user input.</summary>
        public string characterId = "";

        /// <summary>Player-chosen display name. NEVER used for file names.</summary>
        public string displayName = "";

        /// <summary>PlayerClassData.ClassNameKey of the character's class.</summary>
        public string classKey = "";

        public int level = 1;

        /// <summary>Scene the character was last saved in (empty until first play).</summary>
        public string lastSceneName = "";

        /// <summary>Creation timestamp, UTC ISO-8601 round-trip ("o") string.</summary>
        public string createdUtc = "";

        /// <summary>Last play/save timestamp, UTC ISO-8601 round-trip ("o") string.</summary>
        public string lastPlayedUtc = "";

        /// <summary>Deep copy, so callers can never mutate roster internals through a returned entry.</summary>
        public CharacterIndexEntry Clone()
        {
            return new CharacterIndexEntry
            {
                characterId = characterId,
                displayName = displayName,
                classKey = classKey,
                level = level,
                lastSceneName = lastSceneName,
                createdUtc = createdUtc,
                lastPlayedUtc = lastPlayedUtc,
            };
        }
    }
}
