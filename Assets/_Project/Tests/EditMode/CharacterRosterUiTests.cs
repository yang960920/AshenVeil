using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the character roster screen contracts (owner request 2026-07-29, slice 2):
    /// always exactly 3 slot models (empty / occupied / corrupt), selection NEVER activating
    /// a character, activation happening only through the Play confirmation (and never for a
    /// corrupt save), delete-cancel leaving everything untouched, and the localization keys
    /// resolving. The visual layout, video loop and scene wiring are Play-Mode concerns left
    /// to the manual checklist. Runs in temp folders - the real save location is never touched.
    /// </summary>
    public class CharacterRosterUiTests
    {
        private const string Berserker = "class.ashbound_berserker.name";
        private const string Arcanist = "class.ember_arcanist.name";
        private static readonly HashSet<string> ApprovedClasses = new HashSet<string> { Berserker, Arcanist };

        private string root;
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), "AshenVeilRosterUiTests", Guid.NewGuid().ToString("N"));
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
            return new CharacterRoster(root, key => ApprovedClasses.Contains(key));
        }

        private CharacterRosterUI NewUi(CharacterRoster roster)
        {
            var go = new GameObject("CharacterRosterUI_Test");
            created.Add(go);
            var ui = go.AddComponent<CharacterRosterUI>();
            typeof(CharacterRosterUI).GetField("roster", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(ui, roster);
            return ui;
        }

        private string CharacterFilePath(string id)
        {
            return Path.Combine(root, "AshenVeil", "characters", $"character_{id}.json");
        }

        // ---- slot models ----

        [Test]
        public void BuildSlotModels_AlwaysProducesExactlyThreeSlots()
        {
            Assert.AreEqual(CharacterRosterUI.SlotCount, CharacterRosterUI.BuildSlotModels(null, null).Count);
            Assert.AreEqual(CharacterRosterUI.SlotCount,
                CharacterRosterUI.BuildSlotModels(new List<CharacterIndexEntry>(), null).Count);

            var one = new List<CharacterIndexEntry> { new CharacterIndexEntry { characterId = "a", displayName = "A" } };
            Assert.AreEqual(CharacterRosterUI.SlotCount, CharacterRosterUI.BuildSlotModels(one, null).Count);
        }

        [Test]
        public void BuildSlotModels_MarksEmptyAndOccupiedSlots()
        {
            var entries = new List<CharacterIndexEntry>
            {
                new CharacterIndexEntry { characterId = "id_a", displayName = "Ash", classKey = Berserker, level = 7, lastSceneName = "01_Town" },
            };

            List<RosterSlotModel> models = CharacterRosterUI.BuildSlotModels(entries, _ => CharacterRosterResult.Success);

            Assert.IsTrue(models[0].occupied);
            Assert.IsFalse(models[0].corrupt);
            Assert.AreEqual("Ash", models[0].displayName);
            Assert.AreEqual(Berserker, models[0].classKey);
            Assert.AreEqual(7, models[0].level);
            Assert.IsFalse(models[1].occupied, "Unused slots stay empty (create) slots.");
            Assert.IsFalse(models[2].occupied);
        }

        [Test]
        public void BuildSlotModels_FlagsCorruptSavesWithoutHidingOthers()
        {
            var entries = new List<CharacterIndexEntry>
            {
                new CharacterIndexEntry { characterId = "broken", displayName = "Broken", classKey = Berserker },
                new CharacterIndexEntry { characterId = "fine", displayName = "Fine", classKey = Arcanist },
            };

            List<RosterSlotModel> models = CharacterRosterUI.BuildSlotModels(entries,
                id => id == "broken" ? CharacterRosterResult.SaveDataInvalid : CharacterRosterResult.Success);

            Assert.IsTrue(models[0].corrupt, "A failed validation marks the slot corrupt (disabled for play).");
            Assert.IsFalse(models[1].corrupt, "One corrupt save must not affect the other slots.");
        }

        // ---- selection vs activation ----

        [Test]
        public void SelectingASlot_NeverActivatesTheCharacter()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out _);
            CharacterRosterUI ui = NewUi(roster);

            ui.RefreshList();
            ui.SelectSlot(0);

            Assert.AreEqual(0, ui.SelectedIndex);
            Assert.IsFalse(ActiveCharacter.HasActive,
                "Clicking a list entry must only SELECT it; activation belongs to the Play confirmation.");
        }

        [Test]
        public void PlayConfirmation_IsTheOnlyPathThatActivates()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out string id);
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();
            ui.SelectSlot(0);
            Assert.IsFalse(ActiveCharacter.HasActive);

            Assert.IsTrue(ui.TryActivateSelected(), "A valid selected save must activate on confirmation.");
            Assert.AreEqual(id, ActiveCharacter.CurrentId);
        }

        [Test]
        public void CorruptSelection_CanNeverActivate()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Broken", Berserker, out string id);
            File.WriteAllText(CharacterFilePath(id), "{ corrupted !!!");
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();

            ui.SelectSlot(0); // corrupt slots stay selectable so they can still be deleted
            Assert.AreEqual(0, ui.SelectedIndex);
            Assert.IsFalse(ui.TryActivateSelected(), "A corrupt save must never start.");
            Assert.IsFalse(ActiveCharacter.HasActive);
        }

        [Test]
        public void TryActivate_WithNoSelection_Fails()
        {
            CharacterRoster roster = NewRoster();
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();

            Assert.IsFalse(ui.TryActivateSelected());
            Assert.IsFalse(ActiveCharacter.HasActive);
        }

        [Test]
        public void InvalidPlayAttempt_ClearsAnyStaleActiveCharacter()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Previous", Berserker, out string previousId);
            Assert.IsTrue(ActiveCharacter.Activate(previousId, roster));

            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList(); // no slot selected

            Assert.IsFalse(ui.TryActivateSelected());
            Assert.IsFalse(ActiveCharacter.HasActive,
                "A roster play attempt without a valid selection must not preserve an older gameplay session.");
        }

        // ---- delete flow ----

        [Test]
        public void DeleteCancel_KeepsDataAndSelection()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Hero", Berserker, out string id);
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();
            ui.SelectSlot(0);

            ui.RequestDelete();
            ui.CancelDelete();

            Assert.AreEqual(1, roster.Characters.Count, "Cancelling the confirmation must delete nothing.");
            Assert.IsTrue(File.Exists(CharacterFilePath(id)));
            Assert.AreEqual(0, ui.SelectedIndex, "The selection must survive a cancelled delete.");
        }

        [Test]
        public void ConfirmedDelete_RemovesTheSlotFromTheList()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("Doomed", Berserker, out string id);
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();
            ui.SelectSlot(0);

            ui.RequestDelete();
            ui.ConfirmDelete();

            Assert.AreEqual(0, roster.Characters.Count);
            Assert.IsFalse(File.Exists(CharacterFilePath(id)));
            Assert.AreEqual(-1, ui.SelectedIndex, "A successful delete clears the selection.");
        }

        // ---- localization ----

        [Test]
        public void RosterLocalizationKeys_ResolveFromTheSourceTable()
        {
            string[] keys =
            {
                "ui.character_roster.title", "ui.character_roster.play", "ui.character_roster.back",
                "ui.character_roster.create", "ui.character_roster.delete", "ui.character_roster.import",
                "ui.character_roster.empty_slot", "ui.character_roster.level", "ui.character_roster.last_location",
                "ui.character_roster.corrupt_save", "ui.character_roster.delete_confirm",
                "ui.character_roster.import_name", "ui.character_roster.confirm", "ui.character_roster.cancel",
                "ui.character_roster.location.dungeon01", "ui.character_roster.location.unknown",
            };
            foreach (string key in keys)
            {
                string value = UiTextSource.Get(key);
                Assert.IsFalse(string.IsNullOrEmpty(value) || value == key,
                    $"Key '{key}' must resolve to English source text.");
            }

            // Every roster result code the UI can surface has a localized error line.
            foreach (CharacterRosterResult result in (CharacterRosterResult[])Enum.GetValues(typeof(CharacterRosterResult)))
            {
                if (result == CharacterRosterResult.Success)
                {
                    continue;
                }
                string key = CharacterRosterUI.ErrorKey(result);
                string value = UiTextSource.Get(key);
                Assert.IsFalse(string.IsNullOrEmpty(value) || value == key,
                    $"Error key '{key}' for {result} must resolve.");
            }
        }

        [Test]
        public void LocationKeys_MapKnownScenesAndFallBack()
        {
            Assert.AreEqual("ui.waypoint.town", CharacterRosterUI.LocationKey("01_Town"));
            Assert.AreEqual("ui.character_roster.location.dungeon01", CharacterRosterUI.LocationKey("02_Dungeon01_RuinedOutskirts"));
            Assert.AreEqual("ui.character_roster.location.unknown", CharacterRosterUI.LocationKey(""));
            Assert.AreEqual("ui.character_roster.location.unknown", CharacterRosterUI.LocationKey("03_Future"));
        }
    }
}
