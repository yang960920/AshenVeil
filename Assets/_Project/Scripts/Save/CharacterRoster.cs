using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using AshenVeil.Capture;

namespace AshenVeil.Save
{
    /// <summary>Machine-readable outcome of a roster operation. The UI layer maps these to player-facing text; the save layer never hardcodes any.</summary>
    public enum CharacterRosterResult
    {
        Success = 0,
        RosterFull,
        InvalidName,
        InvalidClass,
        InvalidCharacterId,
        UnknownCharacter,
        SaveDataInvalid,
        DuplicateImport,
        NothingToImport,
        IoError,
    }

    /// <summary>What a legacy single-save import would produce - returned so the (future) UI can ask the player for a name first.</summary>
    [Serializable]
    public class LegacyImportCandidate
    {
        /// <summary>PlayerClassData.ClassNameKey stored in the legacy save.</summary>
        public string classKey = "";

        public int level = 1;
    }

    /// <summary>
    /// Multi-character save store (owner request 2026-07-29, foundation slice - the character
    /// list/create UI is a LATER step). Owns the character index metadata and the per-character
    /// SaveData files:
    ///   &lt;root&gt;/AshenVeil/character_index.json
    ///   &lt;root&gt;/AshenVeil/characters/character_&lt;id&gt;.json (+ .bak recovery copies)
    /// while the legacy single save &lt;root&gt;/ashenveil_save.json stays untouched where it is.
    ///
    /// Safety contract: ids are internally generated 32-hex strings and every external id is
    /// re-validated (no path traversal, no user text in file names); every write is atomic with
    /// a .bak of the previous good content (AtomicJsonFile); a broken index NEVER deletes
    /// character files - the list is rebuilt from the files instead; a broken character file
    /// never hides the others; deletes remove exactly the one target's files. All paths live
    /// under the injected root (Application.persistentDataPath in production, a temp folder in
    /// tests). Legacy import copies - the original is never deleted here - and a content
    /// signature stops the same legacy state from being imported twice.
    /// Plain C# service (no MonoBehaviour); SaveSystem holds the production instance.
    /// </summary>
    public class CharacterRoster
    {
        /// <summary>Demo cap (owner request 2026-07-29).</summary>
        public const int MaxCharacters = 3;

        private const string FolderName = "AshenVeil";
        private const string CharactersFolderName = "characters";
        private const string IndexFileName = "character_index.json";
        private const string CharacterFilePrefix = "character_";
        private const string LegacyFileName = "ashenveil_save.json";

        // A delete first MOVES the target aside under this suffix, commits the index, and only
        // then purges - an interrupted delete is restored from here on the next load.
        private const string DeletingSuffix = ".deleting";

        private readonly string rootPath;
        private readonly Func<string, bool> classValidator;
        private readonly Func<DateTime> utcNow;
        private CharacterIndexData index = new CharacterIndexData();

        /// <summary>
        /// Production instance rooted at persistentDataPath, validating classes through the
        /// SaveRegistry (only registered classes - the two demo classes - pass).
        /// </summary>
        public static CharacterRoster CreateDefault(SaveRegistry registry)
        {
            return new CharacterRoster(
                AIReferenceCaptureSession.PersistentDataPath,
                classKey => registry != null && registry.FindClass(classKey) != null);
        }

        /// <summary>
        /// Root, class validator and clock are injected so tests run in a temp folder with a
        /// fixed allowlist/clock and never touch the real save location.
        /// </summary>
        public CharacterRoster(string rootPath, Func<string, bool> classValidator, Func<DateTime> utcNow = null)
        {
            this.rootPath = rootPath;
            this.classValidator = classValidator ?? (_ => false);
            this.utcNow = utcNow ?? (() => DateTime.UtcNow);
            LoadIndex();
        }

        private string BasePath => Path.Combine(rootPath, FolderName);
        private string CharactersPath => Path.Combine(BasePath, CharactersFolderName);
        private string IndexPath => Path.Combine(BasePath, IndexFileName);

        /// <summary>The legacy single-save file this root would migrate from.</summary>
        public string LegacySavePath => Path.Combine(rootPath, LegacyFileName);

        /// <summary>True when the demo's character cap is reached.</summary>
        public bool IsFull => index.characters.Count >= MaxCharacters;

        /// <summary>Snapshot of the character list (deep copies - mutating them never touches the roster).</summary>
        public ReadOnlyCollection<CharacterIndexEntry> Characters
        {
            get
            {
                var copies = new List<CharacterIndexEntry>(index.characters.Count);
                foreach (CharacterIndexEntry entry in index.characters)
                {
                    copies.Add(entry.Clone());
                }
                return copies.AsReadOnly();
            }
        }

        // ---- id safety ----

        /// <summary>
        /// True only for internally-generated ids: exactly 32 lowercase hex chars. Everything
        /// else - including any path-traversal attempt - is rejected before touching the
        /// file system, and file names are always built from a validated id.
        /// </summary>
        public static bool IsValidCharacterId(string characterId)
        {
            if (string.IsNullOrEmpty(characterId) || characterId.Length != 32)
            {
                return false;
            }
            foreach (char c in characterId)
            {
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f');
                if (!hex)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Save file path for a character, or null when the id is invalid or unknown (SaveSystem's fail-safe).</summary>
        public string GetCharacterSavePath(string characterId)
        {
            if (!IsValidCharacterId(characterId) || FindEntry(characterId) == null)
            {
                return null;
            }
            return CharacterFilePath(characterId);
        }

        private string CharacterFilePath(string validatedId)
        {
            return Path.Combine(CharactersPath, CharacterFilePrefix + validatedId + ".json");
        }

        // ---- queries ----

        /// <summary>Copies the entry for the id into <paramref name="entry"/>. False when invalid/unknown.</summary>
        public bool TryGetEntry(string characterId, out CharacterIndexEntry entry)
        {
            CharacterIndexEntry found = IsValidCharacterId(characterId) ? FindEntry(characterId) : null;
            entry = found?.Clone();
            return entry != null;
        }

        /// <summary>True when the character exists in the index and its save file is on disk.</summary>
        public bool HasCharacterSave(string characterId)
        {
            string path = GetCharacterSavePath(characterId);
            return path != null && File.Exists(path);
        }

        /// <summary>
        /// Deep-validates one character's save file: readable (with .bak fallback), version 1,
        /// and a class the registry still resolves. A broken file reports SaveDataInvalid
        /// without affecting any other character.
        /// </summary>
        public CharacterRosterResult ValidateCharacterSave(string characterId)
        {
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            if (FindEntry(characterId) == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }
            SaveData data = ReadSaveDataAt(CharacterFilePath(characterId));
            if (data == null)
            {
                return CharacterRosterResult.SaveDataInvalid;
            }
            return classValidator(data.classKey)
                ? CharacterRosterResult.Success
                : CharacterRosterResult.InvalidClass;
        }

        // ---- creation / deletion / rename ----

        /// <summary>
        /// Creates a new character (fresh level-1 SaveData file + index entry). The id is
        /// generated internally; several characters may share a class. Name rule here is only
        /// "not empty/whitespace" - anything stricter belongs to the UI layer.
        /// </summary>
        public CharacterRosterResult CreateCharacter(string displayName, string classKey, out string characterId)
        {
            characterId = null;
            string trimmedName = displayName?.Trim();
            if (string.IsNullOrEmpty(trimmedName))
            {
                return CharacterRosterResult.InvalidName;
            }
            if (!classValidator(classKey))
            {
                return CharacterRosterResult.InvalidClass;
            }
            if (IsFull)
            {
                return CharacterRosterResult.RosterFull;
            }

            var initialData = new SaveData { classKey = classKey };
            return AddCharacterInternal(trimmedName, initialData, out characterId);
        }

        /// <summary>
        /// Transactional delete of exactly one character. Order: (1) the save file is MOVED
        /// aside to a recoverable .deleting name, (2) the index without the entry is committed,
        /// (3) only then are the target's .deleting/.bak/.tmp files purged. An index-save
        /// failure rolls everything back (entry restored, file moved back) and reports IoError -
        /// the list and the files can never end up disagreeing, and no other character's files
        /// are ever touched. The active session is cleared only on a SUCCESSFUL delete of the
        /// active character.
        /// </summary>
        public CharacterRosterResult DeleteCharacter(string characterId)
        {
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            CharacterIndexEntry entry = FindEntry(characterId);
            if (entry == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }

            string path = CharacterFilePath(characterId);
            string trashPath = path + DeletingSuffix;
            bool movedAside = false;
            try
            {
                if (File.Exists(path))
                {
                    DeleteIfExists(trashPath); // stale leftover from an old interrupted delete
                    File.Move(path, trashPath);
                    movedAside = true;
                }
            }
            catch (Exception)
            {
                return CharacterRosterResult.IoError; // nothing changed yet
            }

            int entryPosition = index.characters.IndexOf(entry);
            index.characters.Remove(entry);
            if (!SaveIndex())
            {
                // Roll back: the character must stay fully intact in BOTH the list and on disk.
                index.characters.Insert(Mathf.Clamp(entryPosition, 0, index.characters.Count), entry);
                if (movedAside)
                {
                    try
                    {
                        File.Move(trashPath, path);
                    }
                    catch (Exception)
                    {
                        // The next LoadIndex restores an indexed .deleting file automatically.
                    }
                }
                return CharacterRosterResult.IoError;
            }

            // Index committed - purge exactly this character's leftovers (best effort).
            try
            {
                DeleteIfExists(trashPath);
                DeleteIfExists(path + ".bak");
                DeleteIfExists(path + ".tmp");
            }
            catch (Exception)
            {
                // Residue is harmless: unindexed .deleting/.bak files are ignored on load.
            }
            ActiveCharacter.OnCharacterDeleted(characterId);
            return CharacterRosterResult.Success;
        }

        /// <summary>
        /// Renames the character. Transactional: an index-save failure restores the previous
        /// name in memory; a failed WRITE of the in-file name duplicate rolls the index back
        /// too and reports IoError (an unreadable/corrupt file merely skips the in-file sync -
        /// the index is the display-name authority and that file has no name to protect).
        /// </summary>
        public CharacterRosterResult RenameCharacter(string characterId, string newDisplayName)
        {
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            string trimmedName = newDisplayName?.Trim();
            if (string.IsNullOrEmpty(trimmedName))
            {
                return CharacterRosterResult.InvalidName;
            }
            CharacterIndexEntry entry = FindEntry(characterId);
            if (entry == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }

            string previousName = entry.displayName;
            entry.displayName = trimmedName;
            if (!SaveIndex())
            {
                entry.displayName = previousName; // memory must match the disk that refused us
                return CharacterRosterResult.IoError;
            }

            SaveData data = ReadSaveDataAt(CharacterFilePath(characterId));
            if (data != null)
            {
                data.characterName = trimmedName;
                if (!AtomicJsonFile.Write(CharacterFilePath(characterId), JsonUtility.ToJson(data, prettyPrint: true)))
                {
                    entry.displayName = previousName;
                    SaveIndex(); // best-effort revert of the just-written index
                    return CharacterRosterResult.IoError;
                }
            }
            return CharacterRosterResult.Success;
        }

        // ---- per-character save data ----

        /// <summary>Reads a character's SaveData (with .bak recovery). Null result maps to SaveDataInvalid.</summary>
        public CharacterRosterResult ReadCharacterData(string characterId, out SaveData data)
        {
            data = null;
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            if (FindEntry(characterId) == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }
            data = ReadSaveDataAt(CharacterFilePath(characterId));
            return data != null ? CharacterRosterResult.Success : CharacterRosterResult.SaveDataInvalid;
        }

        /// <summary>
        /// Atomically writes a character's SaveData - only that character's own file can ever
        /// be touched (the id is validated and must exist in the index).
        /// </summary>
        public CharacterRosterResult WriteCharacterData(string characterId, SaveData data)
        {
            if (data == null)
            {
                return CharacterRosterResult.SaveDataInvalid;
            }
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            CharacterIndexEntry entry = FindEntry(characterId);
            if (entry == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }

            data.characterId = characterId; // stamp ownership for index recovery
            if (string.IsNullOrEmpty(data.characterName))
            {
                data.characterName = entry.displayName;
            }
            return AtomicJsonFile.Write(CharacterFilePath(characterId), JsonUtility.ToJson(data, prettyPrint: true))
                ? CharacterRosterResult.Success
                : CharacterRosterResult.IoError;
        }

        /// <summary>
        /// Updates the list metadata after a play/save: level, scene, last-played time.
        /// A failed index save restores the previous in-memory values, so memory and disk
        /// never drift apart.
        /// </summary>
        public CharacterRosterResult UpdateLastPlayed(string characterId, int level, string lastSceneName)
        {
            if (!IsValidCharacterId(characterId))
            {
                return CharacterRosterResult.InvalidCharacterId;
            }
            CharacterIndexEntry entry = FindEntry(characterId);
            if (entry == null)
            {
                return CharacterRosterResult.UnknownCharacter;
            }

            int previousLevel = entry.level;
            string previousScene = entry.lastSceneName;
            string previousPlayed = entry.lastPlayedUtc;
            entry.level = level;
            entry.lastSceneName = lastSceneName ?? "";
            entry.lastPlayedUtc = utcNow().ToString("o");
            if (!SaveIndex())
            {
                entry.level = previousLevel;
                entry.lastSceneName = previousScene;
                entry.lastPlayedUtc = previousPlayed;
                return CharacterRosterResult.IoError;
            }
            return CharacterRosterResult.Success;
        }

        // ---- legacy single-save import ----

        /// <summary>True when the legacy single save file exists (says nothing about validity).</summary>
        public bool HasLegacySave()
        {
            return File.Exists(LegacySavePath);
        }

        /// <summary>
        /// Checks whether the legacy single save is a valid, not-yet-imported import source.
        /// Success fills <paramref name="candidate"/> with the class/level the (future) UI
        /// shows while asking the player to name the imported character - legacy saves carry
        /// no name of their own.
        /// </summary>
        public CharacterRosterResult GetLegacyImportCandidate(out LegacyImportCandidate candidate)
        {
            candidate = null;
            if (!HasLegacySave())
            {
                return CharacterRosterResult.NothingToImport;
            }
            SaveData data = ReadSaveDataAt(LegacySavePath);
            if (data == null)
            {
                return CharacterRosterResult.SaveDataInvalid;
            }
            if (!classValidator(data.classKey))
            {
                return CharacterRosterResult.InvalidClass;
            }
            if (!string.IsNullOrEmpty(index.importedLegacySignature)
                && index.importedLegacySignature == ComputeLegacySignature())
            {
                return CharacterRosterResult.DuplicateImport;
            }
            candidate = new LegacyImportCandidate { classKey = data.classKey, level = data.level };
            return CharacterRosterResult.Success;
        }

        /// <summary>
        /// Imports the legacy single save as a NEW character by copy: the original
        /// ashenveil_save.json is never deleted or moved here (removing it is a later,
        /// explicitly user-confirmed step). Re-importing the same legacy content is blocked
        /// by the stored signature; a changed legacy file may be imported again.
        /// </summary>
        public CharacterRosterResult ImportLegacySave(string displayName, out string characterId)
        {
            characterId = null;
            string trimmedName = displayName?.Trim();
            if (string.IsNullOrEmpty(trimmedName))
            {
                return CharacterRosterResult.InvalidName;
            }
            CharacterRosterResult candidateResult = GetLegacyImportCandidate(out _);
            if (candidateResult != CharacterRosterResult.Success)
            {
                return candidateResult;
            }
            if (IsFull)
            {
                return CharacterRosterResult.RosterFull;
            }

            SaveData legacyCopy = ReadSaveDataAt(LegacySavePath);
            if (legacyCopy == null)
            {
                return CharacterRosterResult.SaveDataInvalid; // raced away between checks
            }

            // The signature is staged BEFORE the create so the single index commit inside
            // AddCharacterInternal persists the entry and the duplicate-guard atomically. On
            // ANY failure the create path rolls its file/entry back and the signature reverts
            // here - a failed import can therefore never count as done (no false
            // DuplicateImport) and never leaves a partial character behind. The original
            // legacy file is read-only throughout.
            string previousSignature = index.importedLegacySignature;
            index.importedLegacySignature = ComputeLegacySignature();
            CharacterRosterResult result = AddCharacterInternal(trimmedName, legacyCopy, out characterId);
            if (result != CharacterRosterResult.Success)
            {
                index.importedLegacySignature = previousSignature;
                return result;
            }
            return CharacterRosterResult.Success;
        }

        // ---- internals ----

        private CharacterIndexEntry FindEntry(string characterId)
        {
            foreach (CharacterIndexEntry entry in index.characters)
            {
                if (entry.characterId == characterId)
                {
                    return entry;
                }
            }
            return null;
        }

        /// <summary>Writes the character file FIRST, then the index entry - so a failure can never index a save that does not exist.</summary>
        private CharacterRosterResult AddCharacterInternal(string trimmedName, SaveData data, out string characterId)
        {
            characterId = NewUniqueId();
            data.characterId = characterId;
            data.characterName = trimmedName;

            string path = CharacterFilePath(characterId);
            if (!AtomicJsonFile.Write(path, JsonUtility.ToJson(data, prettyPrint: true)))
            {
                characterId = null;
                return CharacterRosterResult.IoError;
            }

            string now = utcNow().ToString("o");
            index.characters.Add(new CharacterIndexEntry
            {
                characterId = characterId,
                displayName = trimmedName,
                classKey = data.classKey,
                level = data.level,
                lastSceneName = "",
                createdUtc = now,
                lastPlayedUtc = now,
            });

            if (!SaveIndex())
            {
                // Roll the half-created character back completely (the file was created by us
                // seconds ago - deleting it can never harm pre-existing data).
                index.characters.RemoveAt(index.characters.Count - 1);
                try
                {
                    DeleteIfExists(path);
                    DeleteIfExists(path + ".bak");
                }
                catch (Exception)
                {
                    // Best effort; the rebuild-on-load path would resurrect it harmlessly.
                }
                characterId = null;
                return CharacterRosterResult.IoError;
            }
            return CharacterRosterResult.Success;
        }

        private string NewUniqueId()
        {
            while (true)
            {
                string id = Guid.NewGuid().ToString("N"); // 32 lowercase hex
                if (FindEntry(id) == null && !File.Exists(CharacterFilePath(id)))
                {
                    return id;
                }
            }
        }

        private SaveData ReadSaveDataAt(string path)
        {
            // Content-validated fallback (1-1): a main file that OPENS but fails parsing or
            // the version check no longer wins - the .bak (the previous good write) is tried
            // and re-validated, and only both failing fails the read.
            string json = AtomicJsonFile.ReadValidatedWithBackupFallback(
                path, candidate => ParseSaveData(candidate) != null, out bool fromBackup);
            if (json == null)
            {
                return null;
            }
            if (fromBackup)
            {
                Debug.LogWarning($"Save file '{Path.GetFileName(path)}' was unreadable or invalid; recovered from its .bak backup copy.");
            }
            return ParseSaveData(json);
        }

        private static SaveData ParseSaveData(string json)
        {
            try
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                return data != null && data.version == SaveData.CurrentVersion ? data : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string ComputeLegacySignature()
        {
            try
            {
                using (var sha = SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(File.ReadAllBytes(LegacySavePath));
                    var builder = new System.Text.StringBuilder(hash.Length * 2);
                    foreach (byte b in hash)
                    {
                        builder.Append(b.ToString("x2"));
                    }
                    return builder.ToString();
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void LoadIndex()
        {
            // Content-validated fallback (1-1): a corrupt or wrong-version main index falls
            // back to the .bak (the previous good write) instead of being trusted or nuked.
            string json = AtomicJsonFile.ReadValidatedWithBackupFallback(
                IndexPath, candidate => ParseIndex(candidate) != null, out bool fromBackup);
            if (fromBackup)
            {
                Debug.LogWarning("Character index was unreadable or invalid; recovered from its .bak backup copy.");
            }

            // A missing or corrupt index must NEVER cost the player their characters: nothing
            // is deleted, and the merge scan below re-lists every valid character file that the
            // loaded (possibly empty or slightly stale .bak) index does not know about.
            index = (json != null ? ParseIndex(json) : null) ?? new CharacterIndexData();

            bool changed = SanitizeIndex();
            changed |= MergeScanCharacterFiles();
            if (changed)
            {
                SaveIndex(); // persist the cleaned/recovered list (the old file survives as .bak)
            }
        }

        private static CharacterIndexData ParseIndex(string json)
        {
            try
            {
                CharacterIndexData parsed = JsonUtility.FromJson<CharacterIndexData>(json);
                return parsed != null && parsed.version == CharacterIndexData.CurrentVersion ? parsed : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Index input validation (1-4): drops null entries, malformed/duplicate ids, empty
        /// class keys and true ghosts (no file, no .bak), restores interrupted deletes from
        /// their .deleting file, keeps .bak-only entries (their reads recover), and enforces
        /// the character cap - one bad entry can never block the whole list from opening.
        /// Returns true when anything was repaired.
        /// </summary>
        private bool SanitizeIndex()
        {
            bool changed = false;
            if (index.characters == null)
            {
                index.characters = new List<CharacterIndexEntry>();
                changed = true;
            }
            if (index.importedLegacySignature == null)
            {
                index.importedLegacySignature = "";
                changed = true;
            }

            var seen = new HashSet<string>();
            var cleaned = new List<CharacterIndexEntry>();
            foreach (CharacterIndexEntry entry in index.characters)
            {
                if (entry == null || !IsValidCharacterId(entry.characterId)
                    || string.IsNullOrEmpty(entry.classKey) || seen.Contains(entry.characterId))
                {
                    changed = true;
                    continue;
                }

                string path = CharacterFilePath(entry.characterId);
                if (!File.Exists(path))
                {
                    string trashPath = path + DeletingSuffix;
                    if (File.Exists(trashPath))
                    {
                        // Interrupted delete whose index commit never landed: restore the file.
                        try
                        {
                            File.Move(trashPath, path);
                            changed = true;
                        }
                        catch (Exception)
                        {
                            // Restore failed; fall through to the .bak / ghost checks below.
                        }
                    }
                    if (!File.Exists(path) && !File.Exists(path + ".bak"))
                    {
                        changed = true; // true ghost - no data anywhere for this entry
                        continue;
                    }
                    // .bak-only entries stay listed: their reads recover from the backup.
                }

                if (cleaned.Count >= MaxCharacters)
                {
                    changed = true; // never let a tampered index exceed the demo cap
                    continue;
                }
                seen.Add(entry.characterId);
                cleaned.Add(entry);
            }

            if (cleaned.Count != index.characters.Count)
            {
                changed = true;
            }
            index.characters = cleaned;
            return changed;
        }

        /// <summary>
        /// Re-lists valid character files the loaded index does not know about (corrupt index
        /// rebuilt from scratch, or a slightly stale .bak recovery missing the newest
        /// character), using the name/class stamped inside each save. Never exceeds the cap
        /// and never deletes anything. Returns true when entries were added.
        /// </summary>
        private bool MergeScanCharacterFiles()
        {
            if (!Directory.Exists(CharactersPath))
            {
                return false;
            }
            bool changed = false;
            foreach (string file in Directory.GetFiles(CharactersPath, CharacterFilePrefix + "*.json"))
            {
                if (index.characters.Count >= MaxCharacters)
                {
                    break;
                }
                string fileName = Path.GetFileNameWithoutExtension(file);
                string id = fileName.Substring(CharacterFilePrefix.Length);
                if (!IsValidCharacterId(id) || FindEntry(id) != null)
                {
                    continue;
                }
                SaveData data = ReadSaveDataAt(file);
                if (data == null)
                {
                    continue; // one broken file must not hide the others
                }
                index.characters.Add(new CharacterIndexEntry
                {
                    characterId = id,
                    displayName = data.characterName ?? "",
                    classKey = data.classKey,
                    level = data.level,
                    lastSceneName = "",
                    createdUtc = "",
                    lastPlayedUtc = "",
                });
                changed = true;
            }
            return changed;
        }

        private bool SaveIndex()
        {
            return AtomicJsonFile.Write(IndexPath, JsonUtility.ToJson(index, prettyPrint: true));
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
