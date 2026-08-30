using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using AshenVeil.Player;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the character creation screen contracts (owner request 2026-07-29, slice 3):
    /// the public catalog exposes only the owner-approved Berserker while legacy Arcanist
    /// identities remain valid in save-model tests, the carousel wraps both synthetic test
    /// directions, browsing/typing never creates anything, creation happens exactly once (a
    /// double confirm or a failed transition can never mint a duplicate), invalid input and
    /// a full roster are blocked with the roster's own result codes, Back modifies nothing,
    /// the one-shot PendingSelectionId handoff selects - but never activates - the new slot
    /// on the roster, and every localization key resolves. The visual layout, video loop,
    /// preview animation and scene loads are Play-Mode concerns left to the manual checklist.
    /// Runs in temp folders - the real save location is never touched.
    /// </summary>
    public class CharacterCreateTests
    {
        private const string Berserker = "class.ashbound_berserker.name";
        private const string Arcanist = "class.ember_arcanist.name";
        private const string CatalogAssetPath = "Assets/_Project/ScriptableObjects/Characters/CharacterCreateCatalog.asset";
        private static readonly HashSet<string> ApprovedClasses = new HashSet<string> { Berserker, Arcanist };

        private string root;
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), "AshenVeilCreateTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            ActiveCharacter.Deactivate();
            CharacterRosterNavigation.ConsumePendingSelection(); // drain any leftover one-shot
        }

        [TearDown]
        public void TearDown()
        {
            ActiveCharacter.Deactivate();
            CharacterRosterNavigation.ConsumePendingSelection();
            try
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, recursive: true);
                }
            }
            catch (IOException)
            {
            }
            TestAssetFactory.DestroyAll(created);
        }

        // ---- helpers ----

        private CharacterRoster NewRoster()
        {
            return new CharacterRoster(root, key => ApprovedClasses.Contains(key));
        }

        private PlayerClassData NewClassData(string nameKey)
        {
            var data = ScriptableObject.CreateInstance<PlayerClassData>();
            typeof(PlayerClassData).GetField("classNameKey", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(data, nameKey);
            typeof(PlayerClassData).GetField("classDescKey", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(data, nameKey.Replace(".name", ".desc"));
            created.Add(data);
            return data;
        }

        private CharacterCreateClassCatalog NewCatalog(params string[] classKeys)
        {
            var catalog = ScriptableObject.CreateInstance<CharacterCreateClassCatalog>();
            var entries = new List<CharacterCreateClassCatalog.Entry>();
            foreach (string key in classKeys)
            {
                entries.Add(new CharacterCreateClassCatalog.Entry { classData = NewClassData(key) });
            }
            typeof(CharacterCreateClassCatalog).GetField("entries", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(catalog, entries);
            created.Add(catalog);
            return catalog;
        }

        private CharacterCreateUI NewUi(CharacterRoster roster, CharacterCreateClassCatalog catalog)
        {
            var go = new GameObject("CharacterCreateUI_Test");
            created.Add(go);
            var ui = go.AddComponent<CharacterCreateUI>();
            typeof(CharacterCreateUI).GetField("roster", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(ui, roster);
            typeof(CharacterCreateUI).GetField("catalog", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(ui, catalog);
            return ui;
        }

        private string CharacterFilePath(string id)
        {
            return Path.Combine(root, "AshenVeil", "characters", $"character_{id}.json");
        }

        private int CharacterFileCount()
        {
            string dir = Path.Combine(root, "AshenVeil", "characters");
            return Directory.Exists(dir) ? Directory.GetFiles(dir, "character_*.json").Length : 0;
        }

        // ---- approved class scope ----

        [Test]
        public void CatalogAsset_ExposesOnlyBerserkerForFirstPublicDemo()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CharacterCreateClassCatalog>(CatalogAssetPath);
            Assert.IsNotNull(catalog,
                $"CharacterCreateCatalog.asset missing at {CatalogAssetPath}; run AshenVeil > Setup > Build Character Create Scene.");
            Assert.AreEqual(1, catalog.Entries.Count,
                "First public demo must expose Berserker only; keep other class identities out of the selectable catalog.");
            Assert.AreEqual(Berserker, catalog.Entries[0].ClassKey);
        }

        // ---- carousel ----

        [Test]
        public void WrapIndex_WrapsBothDirections()
        {
            Assert.AreEqual(0, CharacterCreateUI.WrapIndex(0, 2));
            Assert.AreEqual(1, CharacterCreateUI.WrapIndex(1, 2));
            Assert.AreEqual(0, CharacterCreateUI.WrapIndex(2, 2), "Forward past the end wraps to the first entry.");
            Assert.AreEqual(1, CharacterCreateUI.WrapIndex(-1, 2), "Backward past the start wraps to the last entry.");
            Assert.AreEqual(1, CharacterCreateUI.WrapIndex(5, 2));
            Assert.AreEqual(1, CharacterCreateUI.WrapIndex(-3, 2));
            Assert.AreEqual(0, CharacterCreateUI.WrapIndex(3, 0), "An empty catalog can never produce an index out of 0.");
        }

        [Test]
        public void CycleClass_WrapsAndTracksTheSelectedKey()
        {
            CharacterCreateUI ui = NewUi(NewRoster(), NewCatalog(Berserker, Arcanist));

            Assert.AreEqual(0, ui.SelectedIndex);
            Assert.AreEqual(Berserker, ui.SelectedClassKey);

            ui.CycleClass(+1);
            Assert.AreEqual(1, ui.SelectedIndex);
            Assert.AreEqual(Arcanist, ui.SelectedClassKey);

            ui.CycleClass(+1);
            Assert.AreEqual(0, ui.SelectedIndex, "Next past the last entry wraps to the first.");

            ui.CycleClass(-1);
            Assert.AreEqual(1, ui.SelectedIndex, "Previous past the first entry wraps to the last.");
        }

        // ---- browsing never creates ----

        [Test]
        public void BrowsingClasses_NeverCreatesASaveOrActivates()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            ui.EnterScreen();
            for (int i = 0; i < 7; i++)
            {
                ui.CycleClass(i % 2 == 0 ? +1 : -1);
            }

            Assert.AreEqual(0, roster.Characters.Count, "Class browsing alone must never create a character.");
            Assert.AreEqual(0, CharacterFileCount(), "No file may appear before the Create confirmation.");
            Assert.IsFalse(ActiveCharacter.HasActive);
            Assert.IsNull(CharacterRosterNavigation.PendingSelectionId);
        }

        [Test]
        public void EnterScreen_DeactivatesAnyPreviousSession()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Previous", Berserker, out string previousId);
            Assert.IsTrue(ActiveCharacter.Activate(previousId, roster));

            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));
            ui.EnterScreen();

            Assert.IsFalse(ActiveCharacter.HasActive,
                "Entering the creation screen must clear the active character session.");
        }

        // ---- creation ----

        [Test]
        public void ValidCreate_CreatesExactlyOneFile_WithoutActivating()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            CharacterRosterResult result = ui.TryCreate("Hero");

            Assert.AreEqual(CharacterRosterResult.Success, result);
            Assert.AreEqual(1, roster.Characters.Count);
            Assert.AreEqual(1, CharacterFileCount(), "A valid create writes exactly one character file.");
            Assert.IsNotNull(ui.CreatedCharacterId);
            Assert.IsTrue(File.Exists(CharacterFilePath(ui.CreatedCharacterId)));
            Assert.AreEqual(Berserker, roster.Characters[0].classKey);
            Assert.AreEqual("Hero", roster.Characters[0].displayName);
            Assert.IsFalse(ActiveCharacter.HasActive,
                "Creation must never activate - activation stays exclusive to the roster's Play confirmation.");
        }

        [Test]
        public void DoubleConfirm_NeverCreatesASecondCharacter()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            Assert.AreEqual(CharacterRosterResult.Success, ui.TryCreate("Hero"));
            string firstId = ui.CreatedCharacterId;

            // Rapid second confirm (and a confirm after a failed transition) land here.
            Assert.AreEqual(CharacterRosterResult.Success, ui.TryCreate("Hero"));
            ui.ConfirmCreate();

            Assert.AreEqual(1, roster.Characters.Count, "The screen is create-locked after the first success.");
            Assert.AreEqual(1, CharacterFileCount());
            Assert.AreEqual(firstId, ui.CreatedCharacterId);
        }

        [Test]
        public void InvalidName_IsBlockedAndCreatesNothing()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            Assert.AreEqual(CharacterRosterResult.InvalidName, ui.TryCreate(""));
            Assert.AreEqual(CharacterRosterResult.InvalidName, ui.TryCreate("   "));
            Assert.AreEqual(CharacterRosterResult.InvalidName, ui.TryCreate(null));
            Assert.AreEqual(0, roster.Characters.Count);
            Assert.AreEqual(0, CharacterFileCount());
            Assert.IsNull(ui.CreatedCharacterId, "A failed create must keep the screen unlocked for a fix-up.");
            Assert.IsNull(CharacterRosterNavigation.PendingSelectionId);
        }

        [Test]
        public void UnapprovedClass_IsBlockedByTheRosterValidator()
        {
            CharacterRoster roster = NewRoster();
            // A catalog entry outside the approved demo scope must die at the roster's validator.
            CharacterCreateUI ui = NewUi(roster, NewCatalog("class.veil_huntress.name"));

            Assert.AreEqual(CharacterRosterResult.InvalidClass, ui.TryCreate("Hero"));
            Assert.AreEqual(0, roster.Characters.Count);
            Assert.AreEqual(0, CharacterFileCount());
        }

        [Test]
        public void FullRoster_BlocksCreation()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("A", Berserker, out _);
            roster.CreateCharacter("B", Arcanist, out _);
            roster.CreateCharacter("C", Berserker, out _);
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            Assert.AreEqual(CharacterRosterResult.RosterFull, ui.TryCreate("Overflow"));
            Assert.AreEqual(3, roster.Characters.Count);
            Assert.AreEqual(3, CharacterFileCount());
            Assert.IsNull(ui.CreatedCharacterId);
        }

        [Test]
        public void Back_CreatesAndModifiesNothing()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Existing", Berserker, out string existingId);
            string before = File.ReadAllText(CharacterFilePath(existingId));
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            ui.GoBack();

            Assert.AreEqual(1, roster.Characters.Count);
            Assert.AreEqual(1, CharacterFileCount());
            Assert.AreEqual(before, File.ReadAllText(CharacterFilePath(existingId)),
                "Back must leave every save byte-identical.");
            Assert.IsFalse(ActiveCharacter.HasActive);
        }

        // ---- pending-selection handoff ----

        [Test]
        public void SuccessfulCreate_StagesThePendingSelectionId()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            ui.TryCreate("Hero");

            Assert.AreEqual(ui.CreatedCharacterId, CharacterRosterNavigation.PendingSelectionId);
        }

        [Test]
        public void PendingSelection_RejectsForeignIds()
        {
            Assert.IsFalse(CharacterRosterNavigation.SetPendingSelection(null));
            Assert.IsFalse(CharacterRosterNavigation.SetPendingSelection(""));
            Assert.IsFalse(CharacterRosterNavigation.SetPendingSelection("not-a-hex-id"));
            Assert.IsFalse(CharacterRosterNavigation.SetPendingSelection("ABCDEF0123456789ABCDEF0123456789"),
                "Uppercase hex is not an internally-generated id.");
            Assert.IsFalse(CharacterRosterNavigation.SetPendingSelection(new string('a', 31)));
            Assert.IsNull(CharacterRosterNavigation.PendingSelectionId,
                "Rejected ids must never be staged.");
            Assert.IsTrue(CharacterRosterNavigation.SetPendingSelection(new string('a', 32)));
        }

        [Test]
        public void PendingSelection_IsConsumedExactlyOnce()
        {
            string id = new string('b', 32);
            Assert.IsTrue(CharacterRosterNavigation.SetPendingSelection(id));

            Assert.AreEqual(id, CharacterRosterNavigation.ConsumePendingSelection());
            Assert.IsNull(CharacterRosterNavigation.ConsumePendingSelection(), "The handoff is strictly one-shot.");
            Assert.IsNull(CharacterRosterNavigation.PendingSelectionId);
        }

        [Test]
        public void RosterAutoSelect_SelectsTheNewSlot_WithoutActivating()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("First", Berserker, out _);
            roster.CreateCharacter("New", Arcanist, out string newId);
            Assert.IsTrue(CharacterRosterNavigation.SetPendingSelection(newId));

            var go = new GameObject("CharacterRosterUI_Test");
            created.Add(go);
            var rosterUi = go.AddComponent<CharacterRosterUI>();
            typeof(CharacterRosterUI).GetField("roster", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(rosterUi, roster);

            rosterUi.RefreshList();
            rosterUi.ApplyPendingSelection();

            Assert.AreEqual(1, rosterUi.SelectedIndex, "The new character's slot is auto-selected.");
            Assert.IsFalse(ActiveCharacter.HasActive,
                "Auto-selection must never activate - Play still validates and activates.");
            Assert.IsNull(CharacterRosterNavigation.PendingSelectionId, "The id is consumed by the selection.");

            // A second refresh/apply cycle finds nothing pending and changes nothing.
            rosterUi.ApplyPendingSelection();
            Assert.AreEqual(1, rosterUi.SelectedIndex);
        }

        [Test]
        public void FailedTransitionThenRetry_KeepsTheSingleCreatedCharacter()
        {
            CharacterRoster roster = NewRoster();
            CharacterCreateUI ui = NewUi(roster, NewCatalog(Berserker, Arcanist));

            // Creation succeeds, but the departure cannot start here (EditMode) - exactly the
            // failed-transition shape. Every further Create press is a retry that must not
            // create again, and the staged handoff id must survive for the eventual arrival.
            Assert.AreEqual(CharacterRosterResult.Success, ui.TryCreate("Hero"));
            Assert.AreEqual(1, roster.Characters.Count);
            string firstId = ui.CreatedCharacterId;

            ui.ConfirmCreate();
            ui.ConfirmCreate();

            Assert.AreEqual(1, roster.Characters.Count, "Retrying the transition must never duplicate the character.");
            Assert.AreEqual(1, CharacterFileCount());
            Assert.AreEqual(firstId, ui.CreatedCharacterId);
            Assert.AreEqual(firstId, CharacterRosterNavigation.PendingSelectionId,
                "The one-shot handoff stays staged until the roster consumes it.");
        }

        // ---- localization ----

        [Test]
        public void CreateLocalizationKeys_ResolveFromTheSourceTable()
        {
            string[] keys =
            {
                "ui.character_create.title", "ui.character_create.name", "ui.character_create.select_class",
                "ui.character_create.create", "ui.character_create.back",
                "ui.character_create.previous", "ui.character_create.next",
                "ui.character_create.preview_unavailable",
                "ui.character_create.error.roster_full", "ui.character_create.error.invalid_name",
                "ui.character_create.error.invalid_class", "ui.character_create.error.io_error",
                "ui.character_create.error.transition_failed", "ui.character_create.error.unknown",
            };
            foreach (string key in keys)
            {
                string value = UiTextSource.Get(key);
                Assert.IsFalse(string.IsNullOrEmpty(value) || value == key,
                    $"Key '{key}' must resolve to English source text.");
            }

            // Every roster result code the create screen can surface has a localized line.
            foreach (CharacterRosterResult result in (CharacterRosterResult[])Enum.GetValues(typeof(CharacterRosterResult)))
            {
                if (result == CharacterRosterResult.Success)
                {
                    continue;
                }
                string key = CharacterCreateUI.ErrorKey(result);
                string value = UiTextSource.Get(key);
                Assert.IsFalse(string.IsNullOrEmpty(value) || value == key,
                    $"Error key '{key}' for {result} must resolve.");
            }
        }
    }
}
