using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using AshenVeil.Save;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the multi-character save foundation contracts (owner request 2026-07-29):
    /// roster CRUD with the demo cap and class allowlist, internally-generated ids with path
    /// traversal rejection, per-character file isolation, index/file corruption resilience
    /// (nothing is ever deleted by a broken index), the copy-based legacy import with
    /// duplicate protection, active-character session rules, and the SaveSystem path
    /// selection fail-safe. Every test runs in its own temp folder - the real
    /// Application.persistentDataPath saves are never touched.
    /// </summary>
    public class CharacterRosterTests
    {
        private const string Berserker = "class.ashbound_berserker.name";
        private const string Arcanist = "class.ember_arcanist.name";

        private static readonly HashSet<string> ApprovedClasses = new HashSet<string> { Berserker, Arcanist };
        private static readonly DateTime FixedNow = new DateTime(2026, 7, 29, 12, 0, 0, DateTimeKind.Utc);

        private string root;
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), "AshenVeilRosterTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            ActiveCharacter.Deactivate();
        }

        [TearDown]
        public void TearDown()
        {
            ActiveCharacter.Deactivate();
            try
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, recursive: true);
                }
            }
            catch (IOException)
            {
                // Leftover temp files are harmless; never fail a test on cleanup.
            }
            foreach (UnityEngine.Object obj in created)
            {
                if (obj != null)
                {
                    UnityEngine.Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        private CharacterRoster NewRoster()
        {
            return new CharacterRoster(root, key => ApprovedClasses.Contains(key), () => FixedNow);
        }

        private string CharacterFilePath(string id)
        {
            return Path.Combine(root, "AshenVeil", "characters", $"character_{id}.json");
        }

        private string IndexPath => Path.Combine(root, "AshenVeil", "character_index.json");

        private string LegacyPath => Path.Combine(root, "ashenveil_save.json");

        private void WriteLegacySave(string classKey = Berserker, int level = 7)
        {
            var data = new SaveData { classKey = classKey, level = level };
            data.clearedBossIds.Add("veilwarden");
            data.unlockedWaypointIds.Add("dungeon01_entrance");
            File.WriteAllText(LegacyPath, JsonUtility.ToJson(data, prettyPrint: true));
        }

        // ---- 1) empty store ----

        [Test]
        public void EmptyStore_ListsNoCharacters()
        {
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(0, roster.Characters.Count);
            Assert.IsFalse(roster.IsFull);
        }

        // ---- 2) creation ----

        [Test]
        public void CreateCharacter_AddsIndexEntryAndSaveFile()
        {
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("Ash", Berserker, out string id));

            Assert.IsTrue(CharacterRoster.IsValidCharacterId(id));
            Assert.IsTrue(File.Exists(CharacterFilePath(id)), "The character's own save file must exist.");
            Assert.IsTrue(File.Exists(IndexPath), "The index must be persisted.");
            Assert.AreEqual(1, roster.Characters.Count);
            CharacterIndexEntry entry = roster.Characters[0];
            Assert.AreEqual("Ash", entry.displayName);
            Assert.AreEqual(Berserker, entry.classKey);
            Assert.AreEqual(1, entry.level);
            Assert.AreEqual(FixedNow.ToString("o"), entry.createdUtc);
        }

        // ---- 3) demo cap ----

        [Test]
        public void CreateCharacter_FourthIsRejected_RosterFull()
        {
            CharacterRoster roster = NewRoster();
            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("A", Berserker, out _));
            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("B", Arcanist, out _));
            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("C", Berserker, out _));
            Assert.IsTrue(roster.IsFull);

            Assert.AreEqual(CharacterRosterResult.RosterFull, roster.CreateCharacter("D", Arcanist, out string id));
            Assert.IsNull(id);
            Assert.AreEqual(3, roster.Characters.Count);
        }

        // ---- 4) same class twice ----

        [Test]
        public void CreateCharacter_SameClassTwice_BothExist()
        {
            CharacterRoster roster = NewRoster();
            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("First", Berserker, out string a));
            Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter("Second", Berserker, out string b));

            Assert.AreNotEqual(a, b);
            Assert.IsTrue(File.Exists(CharacterFilePath(a)));
            Assert.IsTrue(File.Exists(CharacterFilePath(b)));
        }

        // ---- 5) unique ids ----

        [Test]
        public void GeneratedIds_AreUniqueAndWellFormed()
        {
            CharacterRoster roster = NewRoster();
            var ids = new HashSet<string>();
            for (int i = 0; i < CharacterRoster.MaxCharacters; i++)
            {
                Assert.AreEqual(CharacterRosterResult.Success, roster.CreateCharacter($"C{i}", Arcanist, out string id));
                Assert.IsTrue(CharacterRoster.IsValidCharacterId(id), "Ids must be 32 lowercase hex chars.");
                Assert.IsTrue(ids.Add(id), "Ids must never repeat.");
            }
        }

        // ---- 6) class allowlist ----

        [Test]
        public void CreateCharacter_UnapprovedClass_Rejected()
        {
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(CharacterRosterResult.InvalidClass,
                roster.CreateCharacter("Nope", "class.veil_huntress.name", out string id));
            Assert.IsNull(id);
            Assert.AreEqual(0, roster.Characters.Count);
        }

        // ---- 7) name validation ----

        [Test]
        public void CreateCharacter_EmptyOrWhitespaceName_Rejected()
        {
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(CharacterRosterResult.InvalidName, roster.CreateCharacter("", Berserker, out _));
            Assert.AreEqual(CharacterRosterResult.InvalidName, roster.CreateCharacter("   ", Berserker, out _));
            Assert.AreEqual(CharacterRosterResult.InvalidName, roster.CreateCharacter(null, Berserker, out _));
            Assert.AreEqual(0, roster.Characters.Count);
        }

        // ---- 8) per-character isolation ----

        [Test]
        public void WriteCharacterData_ForA_DoesNotChangeB()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("A", Berserker, out string a);
            roster.CreateCharacter("B", Arcanist, out string b);
            string bContentBefore = File.ReadAllText(CharacterFilePath(b));

            var richData = new SaveData { classKey = Berserker, level = 9 };
            richData.bagItemIds.Add("item.emberforged_blade.name");
            Assert.AreEqual(CharacterRosterResult.Success, roster.WriteCharacterData(a, richData));

            Assert.AreEqual(bContentBefore, File.ReadAllText(CharacterFilePath(b)),
                "Saving character A must leave character B's file byte-identical.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ReadCharacterData(a, out SaveData readBack));
            Assert.AreEqual(9, readBack.level);
        }

        // ---- 9) one corrupt file must not hide the others ----

        [Test]
        public void OneCorruptCharacterFile_OthersStayReadable()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Broken", Berserker, out string broken);
            roster.CreateCharacter("Fine", Arcanist, out string fine);
            File.WriteAllText(CharacterFilePath(broken), "{ this is not json !!!");
            File.Delete(CharacterFilePath(broken) + ".bak");

            CharacterRoster reloaded = NewRoster();

            Assert.AreEqual(2, reloaded.Characters.Count, "The listing comes from the index and must show both.");
            Assert.AreEqual(CharacterRosterResult.SaveDataInvalid, reloaded.ValidateCharacterSave(broken));
            Assert.AreEqual(CharacterRosterResult.Success, reloaded.ValidateCharacterSave(fine));
            Assert.AreEqual(CharacterRosterResult.Success, reloaded.ReadCharacterData(fine, out SaveData data));
            Assert.AreEqual(Arcanist, data.classKey);
        }

        // ---- 10) corrupt index deletes nothing ----

        [Test]
        public void CorruptIndex_NeverDeletesCharacterFiles_AndRebuildsTheList()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Kept", Berserker, out string a);
            roster.CreateCharacter("Also Kept", Arcanist, out string b);
            File.WriteAllText(IndexPath, "corrupted index ###");
            File.Delete(IndexPath + ".bak");

            CharacterRoster reloaded = NewRoster();

            Assert.IsTrue(File.Exists(CharacterFilePath(a)), "A broken index must never cost a character file.");
            Assert.IsTrue(File.Exists(CharacterFilePath(b)));
            Assert.AreEqual(2, reloaded.Characters.Count, "The list must be rebuilt from the character files.");
            Assert.IsTrue(reloaded.TryGetEntry(a, out CharacterIndexEntry entry));
            Assert.AreEqual("Kept", entry.displayName, "The in-file name duplicate makes the rebuild lossless.");
        }

        // ---- 11) delete removes exactly the target ----

        [Test]
        public void Delete_RemovesOnlyTheTargetsFiles()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Doomed", Berserker, out string doomed);
            roster.CreateCharacter("Survivor", Arcanist, out string survivor);

            Assert.AreEqual(CharacterRosterResult.Success, roster.DeleteCharacter(doomed));

            Assert.IsFalse(File.Exists(CharacterFilePath(doomed)));
            Assert.IsTrue(File.Exists(CharacterFilePath(survivor)), "The other character's file must be untouched.");
            Assert.AreEqual(1, roster.Characters.Count);
            Assert.AreEqual(survivor, roster.Characters[0].characterId);
        }

        // ---- 12) deleting the active character clears the session ----

        [Test]
        public void DeleteActiveCharacter_ClearsActiveId()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Active", Berserker, out string id);
            Assert.IsTrue(ActiveCharacter.Activate(id, roster));
            Assert.AreEqual(id, ActiveCharacter.CurrentId);

            roster.DeleteCharacter(id);

            Assert.IsFalse(ActiveCharacter.HasActive, "A deleted character must never stay active.");
        }

        // ---- 13) invalid activation ----

        [Test]
        public void Activate_InvalidOrUnknownId_Rejected()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Real", Berserker, out string real);

            Assert.IsFalse(ActiveCharacter.Activate(null, roster));
            Assert.IsFalse(ActiveCharacter.Activate("not-a-real-id", roster));
            Assert.IsFalse(ActiveCharacter.Activate(new string('a', 32), roster), "Well-formed but unknown ids must be rejected.");
            Assert.IsFalse(ActiveCharacter.HasActive);

            Assert.IsTrue(ActiveCharacter.Activate(real, roster));
            Assert.AreEqual(real, ActiveCharacter.CurrentId);
        }

        // ---- 14) path traversal ----

        [Test]
        public void PathTraversalIds_AreRejectedEverywhere()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Innocent", Berserker, out _);
            string[] evil = { "../evil", "..\\evil", "characters/../../evil", "C:/evil", "a/b", "..", "" };

            foreach (string id in evil)
            {
                Assert.AreEqual(CharacterRosterResult.InvalidCharacterId, roster.DeleteCharacter(id), $"Delete must reject '{id}'.");
                Assert.AreEqual(CharacterRosterResult.InvalidCharacterId, roster.ValidateCharacterSave(id));
                Assert.AreEqual(CharacterRosterResult.InvalidCharacterId, roster.ReadCharacterData(id, out _));
                Assert.IsNull(roster.GetCharacterSavePath(id), $"No path may ever be built from '{id}'.");
                Assert.IsFalse(ActiveCharacter.Activate(id, roster));
            }
            Assert.IsFalse(File.Exists(Path.Combine(root, "evil")), "Nothing may be written outside the store.");
        }

        // ---- 15) progression round-trip ----

        [Test]
        public void SaveData_ProgressFields_RoundTripThroughCharacterFile()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Full", Arcanist, out string id);

            var data = new SaveData { classKey = Arcanist, level = 12, xpIntoLevel = 340, skillPoints = 2, currentHealth = 55.5f, potionCharges = 2 };
            data.purchasedNodes.Add("skilltree.ember_bolt.damage");
            data.bagItemIds.Add("item.hollowbone_amulet.name");
            data.equipped.Add(new EquippedEntry { slot = 1, itemId = "item.cinderhide_vest.name" });
            data.clearedBossIds.Add("veilwarden");
            data.unlockedWaypointIds.Add("dungeon01_entrance");
            data.unlockedWaypointIds.Add("dungeon01_depths");
            Assert.AreEqual(CharacterRosterResult.Success, roster.WriteCharacterData(id, data));

            Assert.AreEqual(CharacterRosterResult.Success, roster.ReadCharacterData(id, out SaveData r));
            Assert.AreEqual(12, r.level);
            Assert.AreEqual(340, r.xpIntoLevel);
            Assert.AreEqual(2, r.skillPoints);
            Assert.AreEqual(55.5f, r.currentHealth);
            Assert.AreEqual(2, r.potionCharges);
            CollectionAssert.AreEqual(data.purchasedNodes, r.purchasedNodes);
            CollectionAssert.AreEqual(data.bagItemIds, r.bagItemIds);
            CollectionAssert.AreEqual(data.clearedBossIds, r.clearedBossIds);
            CollectionAssert.AreEqual(data.unlockedWaypointIds, r.unlockedWaypointIds);
            Assert.AreEqual(1, r.equipped.Count);
            Assert.AreEqual("item.cinderhide_vest.name", r.equipped[0].itemId);
            Assert.AreEqual(id, r.characterId, "The file must be stamped with its owner id.");
        }

        // ---- 16) legacy version-1 saves stay readable ----

        [Test]
        public void LegacyVersion1Save_IsAValidImportCandidate()
        {
            WriteLegacySave(Berserker, level: 7);
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(CharacterRosterResult.Success, roster.GetLegacyImportCandidate(out LegacyImportCandidate candidate));
            Assert.AreEqual(Berserker, candidate.classKey, "The UI needs the class to show while asking for a name.");
            Assert.AreEqual(7, candidate.level);
        }

        // ---- 17) import keeps the original ----

        [Test]
        public void ImportLegacySave_CopiesAndKeepsTheOriginal()
        {
            WriteLegacySave(Berserker, level: 7);
            string originalContent = File.ReadAllText(LegacyPath);
            CharacterRoster roster = NewRoster();

            Assert.AreEqual(CharacterRosterResult.Success, roster.ImportLegacySave("Veteran", out string id));

            Assert.IsTrue(File.Exists(LegacyPath), "The legacy file must survive the import.");
            Assert.AreEqual(originalContent, File.ReadAllText(LegacyPath), "The legacy file must be byte-identical.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ReadCharacterData(id, out SaveData imported));
            Assert.AreEqual(7, imported.level);
            CollectionAssert.Contains(imported.unlockedWaypointIds, "dungeon01_entrance");
            Assert.AreEqual(7, roster.Characters[0].level, "The list metadata must carry the imported level.");
        }

        // ---- 18) failed import changes nothing ----

        [Test]
        public void ImportFailure_KeepsOriginalAndCreatesNoFiles()
        {
            WriteLegacySave();
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("A", Berserker, out _);
            roster.CreateCharacter("B", Arcanist, out _);
            roster.CreateCharacter("C", Berserker, out _);
            string originalContent = File.ReadAllText(LegacyPath);
            int filesBefore = Directory.GetFiles(Path.Combine(root, "AshenVeil", "characters")).Length;

            Assert.AreEqual(CharacterRosterResult.RosterFull, roster.ImportLegacySave("Overflow", out string id));

            Assert.IsNull(id);
            Assert.AreEqual(originalContent, File.ReadAllText(LegacyPath));
            Assert.AreEqual(filesBefore, Directory.GetFiles(Path.Combine(root, "AshenVeil", "characters")).Length,
                "A failed import must not leave a partial character file behind.");
            Assert.AreEqual(CharacterRosterResult.InvalidName, roster.ImportLegacySave("   ", out _));
        }

        // ---- 19) duplicate import blocked ----

        [Test]
        public void ImportSameLegacySaveTwice_Blocked()
        {
            WriteLegacySave();
            CharacterRoster roster = NewRoster();
            Assert.AreEqual(CharacterRosterResult.Success, roster.ImportLegacySave("Once", out _));

            Assert.AreEqual(CharacterRosterResult.DuplicateImport, roster.GetLegacyImportCandidate(out _));
            Assert.AreEqual(CharacterRosterResult.DuplicateImport, roster.ImportLegacySave("Twice", out string second));
            Assert.IsNull(second);
            Assert.AreEqual(1, roster.Characters.Count);

            // The signature also survives a reload.
            CharacterRoster reloaded = NewRoster();
            Assert.AreEqual(CharacterRosterResult.DuplicateImport, reloaded.GetLegacyImportCandidate(out _));
        }

        // ---- 20) SaveSystem path selection ----

        [Test]
        public void SaveSystem_NoActiveCharacter_KeepsLegacyPath_AndBadActiveFailsSafe()
        {
            var go = new GameObject("SaveSystem_Test");
            created.Add(go);
            var saveSystem = go.AddComponent<SaveSystem>();
            CharacterRoster roster = NewRoster();
            typeof(SaveSystem).GetField("roster", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(saveSystem, roster);
            MethodInfo resolve = typeof(SaveSystem).GetMethod("ResolveSaveFilePath", BindingFlags.Instance | BindingFlags.NonPublic);

            // No active character: the legacy single-save path, exactly as before.
            ActiveCharacter.Deactivate();
            var legacy = (string)resolve.Invoke(saveSystem, null);
            Assert.IsTrue(legacy.EndsWith("ashenveil_save.json"), "The legacy flow must be untouched while no character is active.");

            // Valid active character: that character's own file.
            roster.CreateCharacter("Hero", Berserker, out string id);
            Assert.IsTrue(ActiveCharacter.Activate(id, roster));
            var characterPath = (string)resolve.Invoke(saveSystem, null);
            Assert.AreEqual(CharacterFilePath(id), characterPath);

            // Active id that no longer resolves (store wiped underneath the session): null =
            // fail safe - never the legacy file, never another character's file.
            Directory.Delete(Path.Combine(root, "AshenVeil"), recursive: true);
            typeof(SaveSystem).GetField("roster", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(saveSystem, NewRoster());
            LogAssert.Expect(LogType.Error,
                $"Active character id '{id}' cannot be resolved; saving and loading stay disabled to protect the other save files.");
            Assert.IsNull((string)resolve.Invoke(saveSystem, null));
        }

        // ---- 2026-07-29 hardening: validated .bak recovery ----

        [Test]
        public void CorruptMainCharacterFile_RecoversFromBak()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out string id);
            Assert.AreEqual(CharacterRosterResult.Success,
                roster.WriteCharacterData(id, new SaveData { classKey = Berserker, level = 5 })); // .bak = level-1 initial
            File.WriteAllText(CharacterFilePath(id), "{ corrupted main !!!");

            LogAssert.Expect(LogType.Warning,
                $"Save file 'character_{id}.json' was unreadable or invalid; recovered from its .bak backup copy.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ReadCharacterData(id, out SaveData recovered),
                "A corrupt main file with a good .bak must recover, not fail.");
            Assert.AreEqual(1, recovered.level, "The .bak holds the previous good write.");
        }

        [Test]
        public void WrongVersionMainCharacterFile_RecoversFromBak()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out string id);
            Assert.AreEqual(CharacterRosterResult.Success,
                roster.WriteCharacterData(id, new SaveData { classKey = Berserker, level = 3 }));
            // Valid JSON, wrong version: previously this "readable" main file would have won.
            File.WriteAllText(CharacterFilePath(id), "{\"version\":99,\"classKey\":\"x\"}");

            LogAssert.Expect(LogType.Warning,
                $"Save file 'character_{id}.json' was unreadable or invalid; recovered from its .bak backup copy.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ReadCharacterData(id, out SaveData recovered));
            Assert.AreEqual(1, recovered.level, "Version-mismatched main content must fall back to the .bak.");
        }

        [Test]
        public void CorruptMainIndex_RecoversFromBak_AndMergesNewestCharacter()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("First", Berserker, out string first);   // index v1 (no bak yet)
            roster.CreateCharacter("Second", Arcanist, out string second);  // index v2, bak = v1 (First only)
            File.WriteAllText(IndexPath, "{ corrupted index !!!");

            LogAssert.Expect(LogType.Warning, "Character index was unreadable or invalid; recovered from its .bak backup copy.");
            CharacterRoster reloaded = NewRoster();

            Assert.AreEqual(2, reloaded.Characters.Count,
                "The .bak restores the older list and the merge scan re-adds the newest character file.");
            Assert.IsTrue(reloaded.TryGetEntry(first, out _));
            Assert.IsTrue(reloaded.TryGetEntry(second, out _));
        }

        [Test]
        public void BothMainAndBakCorrupt_FailSafely_WithoutHidingOthers()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Broken", Berserker, out string broken);
            roster.CreateCharacter("Fine", Arcanist, out string fine);
            File.WriteAllText(CharacterFilePath(broken), "{ bad main");
            File.WriteAllText(CharacterFilePath(broken) + ".bak", "{ bad bak");

            Assert.AreEqual(CharacterRosterResult.SaveDataInvalid, roster.ReadCharacterData(broken, out _),
                "Only both copies failing may fail the read.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ValidateCharacterSave(fine));
        }

        [Test]
        public void BakOnlyCharacter_StaysListedAndReadable()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Ghosty", Berserker, out string id);
            roster.WriteCharacterData(id, new SaveData { classKey = Berserker, level = 4 }); // creates .bak
            File.Delete(CharacterFilePath(id)); // main gone, .bak remains

            CharacterRoster reloaded = NewRoster();
            Assert.IsTrue(reloaded.TryGetEntry(id, out _), "An indexed .bak-only character must stay listed.");
            Assert.AreEqual(CharacterRosterResult.Success, reloaded.ReadCharacterData(id, out SaveData data));
            Assert.AreEqual(1, data.level, "The read recovers the .bak content (the previous good write).");
        }

        // ---- 2026-07-29 hardening: transactional delete / rename / update / import ----

        private static void BlockWrites(string targetPath)
        {
            // AtomicJsonFile writes <target>.tmp first; a directory squatting there makes the
            // write fail without touching the target - a clean failure-injection point.
            Directory.CreateDirectory(targetPath + ".tmp");
        }

        private static void UnblockWrites(string targetPath)
        {
            if (Directory.Exists(targetPath + ".tmp"))
            {
                Directory.Delete(targetPath + ".tmp", recursive: true);
            }
        }

        [Test]
        public void Delete_IndexSaveFailure_RollsBackFileAndEntry()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Keeper", Berserker, out string keeper);
            roster.CreateCharacter("Other", Arcanist, out string other);
            BlockWrites(IndexPath);
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.DeleteCharacter(keeper),
                    "An index-save failure must never report a successful delete.");
            }
            finally
            {
                UnblockWrites(IndexPath);
            }

            Assert.IsTrue(File.Exists(CharacterFilePath(keeper)), "The save file must be restored on rollback.");
            Assert.IsTrue(File.Exists(CharacterFilePath(other)), "Other characters' files must be untouched.");
            Assert.AreEqual(2, roster.Characters.Count, "The entry must be restored on rollback.");
            Assert.IsTrue(roster.TryGetEntry(keeper, out _));

            Assert.AreEqual(CharacterRosterResult.Success, roster.DeleteCharacter(keeper),
                "The rolled-back state must still delete cleanly once writes work again.");
            Assert.IsFalse(File.Exists(CharacterFilePath(keeper)));
            Assert.IsFalse(File.Exists(CharacterFilePath(keeper) + ".deleting"), "No trash residue after a committed delete.");
        }

        [Test]
        public void Delete_Failure_KeepsActiveCharacterActive()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Active", Berserker, out string id);
            Assert.IsTrue(ActiveCharacter.Activate(id, roster));
            BlockWrites(IndexPath);
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.DeleteCharacter(id));
            }
            finally
            {
                UnblockWrites(IndexPath);
            }
            Assert.AreEqual(id, ActiveCharacter.CurrentId, "Only a SUCCESSFUL delete may clear the active session.");

            Assert.AreEqual(CharacterRosterResult.Success, roster.DeleteCharacter(id));
            Assert.IsFalse(ActiveCharacter.HasActive);
        }

        [Test]
        public void Rename_IndexSaveFailure_RestoresPreviousName()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Before", Berserker, out string id);
            BlockWrites(IndexPath);
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.RenameCharacter(id, "After"));
            }
            finally
            {
                UnblockWrites(IndexPath);
            }
            Assert.IsTrue(roster.TryGetEntry(id, out CharacterIndexEntry entry));
            Assert.AreEqual("Before", entry.displayName, "A failed rename must leave memory matching the disk.");
        }

        [Test]
        public void Rename_CharacterFileWriteFailure_RollsBackIndexName()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Before", Berserker, out string id);
            BlockWrites(CharacterFilePath(id));
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.RenameCharacter(id, "After"),
                    "A failed in-file name write must not report success.");
            }
            finally
            {
                UnblockWrites(CharacterFilePath(id));
            }
            Assert.IsTrue(roster.TryGetEntry(id, out CharacterIndexEntry entry));
            Assert.AreEqual("Before", entry.displayName, "The index name must be rolled back too.");
        }

        [Test]
        public void UpdateLastPlayed_Failure_RevertsMemory()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out string id);
            BlockWrites(IndexPath);
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.UpdateLastPlayed(id, 9, "01_Town"));
            }
            finally
            {
                UnblockWrites(IndexPath);
            }
            Assert.IsTrue(roster.TryGetEntry(id, out CharacterIndexEntry entry));
            Assert.AreEqual(1, entry.level, "Memory must match the disk that refused the write.");
            Assert.AreEqual("", entry.lastSceneName);
        }

        [Test]
        public void Import_FinalIndexSaveFailure_RollsBackEverything()
        {
            WriteLegacySave();
            CharacterRoster roster = NewRoster();
            string charactersDir = Path.Combine(root, "AshenVeil", "characters");
            BlockWrites(IndexPath);
            try
            {
                Assert.AreEqual(CharacterRosterResult.IoError, roster.ImportLegacySave("Veteran", out string id));
                Assert.IsNull(id);
            }
            finally
            {
                UnblockWrites(IndexPath);
            }

            Assert.AreEqual(0, roster.Characters.Count, "The half-imported entry must be rolled back.");
            bool leftoverFiles = Directory.Exists(charactersDir)
                && Directory.GetFiles(charactersDir, "character_*.json").Length > 0;
            Assert.IsFalse(leftoverFiles, "The half-imported character file must be rolled back.");
            Assert.IsTrue(File.Exists(LegacyPath), "The legacy original must survive a failed import.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.GetLegacyImportCandidate(out _),
                "A failed import must NOT count as done - no false DuplicateImport.");
            Assert.AreEqual(CharacterRosterResult.Success, roster.ImportLegacySave("Veteran", out string retryId),
                "The import must succeed once writes work again.");
            Assert.IsNotNull(retryId);
        }

        // ---- 2026-07-29 hardening: index input validation ----

        [Test]
        public void MalformedIndexEntries_AreDroppedWithoutBlockingTheList()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Good A", Berserker, out string a);
            roster.CreateCharacter("Good B", Arcanist, out string b);

            // Hand-craft a hostile index: duplicate id, traversal id, empty id/class, and two
            // well-formed ghosts (no file anywhere). The two real entries must survive.
            string hostile = "{\"version\":1,\"characters\":[" +
                $"{{\"characterId\":\"{a}\",\"displayName\":\"Good A\",\"classKey\":\"{Berserker}\",\"level\":1}}," +
                $"{{\"characterId\":\"{a}\",\"displayName\":\"Dupe\",\"classKey\":\"{Berserker}\",\"level\":1}}," +
                "{\"characterId\":\"../evil\",\"displayName\":\"Evil\",\"classKey\":\"x\",\"level\":1}," +
                "{\"characterId\":\"\",\"displayName\":\"NoId\",\"classKey\":\"x\",\"level\":1}," +
                $"{{\"characterId\":\"{new string('0', 32)}\",\"displayName\":\"Ghost1\",\"classKey\":\"x\",\"level\":1}}," +
                $"{{\"characterId\":\"{new string('1', 32)}\",\"displayName\":\"Ghost2\",\"classKey\":\"x\",\"level\":1}}," +
                $"{{\"characterId\":\"{b}\",\"displayName\":\"Good B\",\"classKey\":\"{Arcanist}\",\"level\":1}}]}}";
            File.WriteAllText(IndexPath, hostile);
            File.Delete(IndexPath + ".bak"); // force the sanitizer to work on the hostile main copy

            CharacterRoster reloaded = NewRoster();

            Assert.AreEqual(2, reloaded.Characters.Count, "Bad entries must be dropped, good ones kept.");
            Assert.IsTrue(reloaded.TryGetEntry(a, out _));
            Assert.IsTrue(reloaded.TryGetEntry(b, out _));
            Assert.IsTrue(File.Exists(CharacterFilePath(a)) && File.Exists(CharacterFilePath(b)),
                "Sanitizing the index must never delete character files.");
        }

        [Test]
        public void OversizedIndex_IsClampedToTheCharacterCap()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("A", Berserker, out string a);
            roster.CreateCharacter("B", Arcanist, out string b);
            roster.CreateCharacter("C", Berserker, out string c);
            // A fourth valid-looking file smuggled in past the API.
            string extraId = new string('a', 31) + "b";
            var extraData = new SaveData { classKey = Berserker, characterId = extraId, characterName = "Smuggled" };
            File.WriteAllText(CharacterFilePath(extraId), JsonUtility.ToJson(extraData));
            string indexJson = File.ReadAllText(IndexPath);
            indexJson = indexJson.Replace("\"characters\": [",
                $"\"characters\": [{{\"characterId\":\"{extraId}\",\"displayName\":\"Smuggled\",\"classKey\":\"{Berserker}\",\"level\":1}},");
            File.WriteAllText(IndexPath, indexJson);
            File.Delete(IndexPath + ".bak");

            CharacterRoster reloaded = NewRoster();

            Assert.AreEqual(CharacterRoster.MaxCharacters, reloaded.Characters.Count,
                "A tampered index must never exceed the demo cap.");
            Assert.IsTrue(File.Exists(CharacterFilePath(a)) && File.Exists(CharacterFilePath(b)) && File.Exists(CharacterFilePath(c)),
                "Clamping must not delete anything.");
        }
    }
}
