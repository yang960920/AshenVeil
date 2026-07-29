using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Player;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the roster preview contracts (owner request 2026-07-29, after the slice-3
    /// 실측 pass): catalog lookup by class key, and the roster's open-on-first-character
    /// selection - which must stay selection-only (never activation). The actual sprite/
    /// camera rendering and the southwest idle facing are Play-Mode concerns covered by the
    /// QA smoke test and the owner's visual pass. Runs in temp folders - the real save
    /// location is never touched.
    /// </summary>
    public class CharacterRosterPreviewTests
    {
        private const string Berserker = "class.ashbound_berserker.name";
        private const string Arcanist = "class.ember_arcanist.name";
        private static readonly HashSet<string> ApprovedClasses = new HashSet<string> { Berserker, Arcanist };

        private string root;
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), "AshenVeilRosterPreviewTests", Guid.NewGuid().ToString("N"));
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
            TestAssetFactory.DestroyAll(created);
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

        private List<CharacterCreateClassCatalog.Entry> NewEntries(params string[] classKeys)
        {
            var entries = new List<CharacterCreateClassCatalog.Entry>();
            foreach (string key in classKeys)
            {
                var classData = ScriptableObject.CreateInstance<PlayerClassData>();
                typeof(PlayerClassData).GetField("classNameKey", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(classData, key);
                created.Add(classData);
                entries.Add(new CharacterCreateClassCatalog.Entry { classData = classData });
            }
            return entries;
        }

        // ---- catalog lookup ----

        [Test]
        public void FindEntryIndex_MatchesByClassKey()
        {
            List<CharacterCreateClassCatalog.Entry> entries = NewEntries(Berserker, Arcanist);

            Assert.AreEqual(0, CharacterRosterPreview.FindEntryIndex(entries, Berserker));
            Assert.AreEqual(1, CharacterRosterPreview.FindEntryIndex(entries, Arcanist));
        }

        [Test]
        public void FindEntryIndex_RejectsUnknownAndEmptyKeys()
        {
            List<CharacterCreateClassCatalog.Entry> entries = NewEntries(Berserker, Arcanist);

            Assert.AreEqual(-1, CharacterRosterPreview.FindEntryIndex(entries, "class.veil_huntress.name"));
            Assert.AreEqual(-1, CharacterRosterPreview.FindEntryIndex(entries, ""));
            Assert.AreEqual(-1, CharacterRosterPreview.FindEntryIndex(entries, null));
            Assert.AreEqual(-1, CharacterRosterPreview.FindEntryIndex(null, Berserker));
        }

        // ---- open-on-first-character selection ----

        [Test]
        public void SelectFirstOccupiedIfNone_SelectsTheFirstCharacter_WithoutActivating()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("First", Berserker, out _);
            roster.CreateCharacter("Second", Berserker, out _);
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();
            Assert.AreEqual(-1, ui.SelectedIndex);

            ui.SelectFirstOccupiedIfNone();

            Assert.AreEqual(0, ui.SelectedIndex, "Screen entry lands on the first character.");
            Assert.IsFalse(ActiveCharacter.HasActive,
                "The entry selection must never activate - Play still validates and activates.");
        }

        [Test]
        public void SelectFirstOccupiedIfNone_KeepsAnExistingSelection()
        {
            CharacterRoster roster = NewRoster();
            roster.CreateCharacter("First", Berserker, out _);
            roster.CreateCharacter("Second", Berserker, out _);
            CharacterRosterUI ui = NewUi(roster);
            ui.RefreshList();
            ui.SelectSlot(1);

            ui.SelectFirstOccupiedIfNone();

            Assert.AreEqual(1, ui.SelectedIndex, "An existing selection (e.g. the pending-create auto-select) survives.");
        }

        [Test]
        public void SelectFirstOccupiedIfNone_DoesNothingOnAnEmptyRoster()
        {
            CharacterRosterUI ui = NewUi(NewRoster());
            ui.RefreshList();

            ui.SelectFirstOccupiedIfNone();

            Assert.AreEqual(-1, ui.SelectedIndex, "No character - nothing to select, no preview shown.");
            Assert.IsFalse(ActiveCharacter.HasActive);
        }
    }
}
