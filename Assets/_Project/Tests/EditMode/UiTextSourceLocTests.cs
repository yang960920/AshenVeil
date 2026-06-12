using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.UI;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the localization-key-to-table routing and the English fallback contract of
    /// UiTextSource after the Phase 4 Unity Localization foundation.
    /// </summary>
    public class UiTextSourceLocTests
    {
        // The nine Docs/10 string table collections built by AshenVeil > Setup > Build Localization Tables.
        private static readonly HashSet<string> KnownTables = new HashSet<string>
        {
            "UI_Text", "Tutorial_Text", "Class_Text", "Skill_Text", "Item_Text",
            "Stat_Text", "Enemy_Text", "Boss_Text", "Demo_Text",
        };

        [Test]
        public void GetTableName_RoutesEachDocs10PrefixToItsCollection()
        {
            Assert.AreEqual("Item_Text", UiTextSource.GetTableName("item.emberforged_blade.name"));
            Assert.AreEqual("Skill_Text", UiTextSource.GetTableName("skill.ash_cleave.name"));
            Assert.AreEqual("Skill_Text", UiTextSource.GetTableName("skilltree.ash_cleave.damage"));
            Assert.AreEqual("Class_Text", UiTextSource.GetTableName("class.ember_arcanist.name"));
            Assert.AreEqual("Boss_Text", UiTextSource.GetTableName("boss.veilwarden.name"));
            Assert.AreEqual("Enemy_Text", UiTextSource.GetTableName("enemy.hollow_thrall.name"));
            Assert.AreEqual("Tutorial_Text", UiTextSource.GetTableName("tutorial.move"));
            Assert.AreEqual("Stat_Text", UiTextSource.GetTableName("stat.attack_power"));
            Assert.AreEqual("Demo_Text", UiTextSource.GetTableName("demo.end.title"));
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName("ui.inventory.title"));
        }

        [Test]
        public void GetTableName_UnknownPrefix_FallsBackToUiText()
        {
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName("menu.continue"));
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName("no_dot_key"));
        }

        [Test]
        public void GetTableName_NullOrEmpty_FallsBackToUiText()
        {
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName(null));
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName(string.Empty));
        }

        [Test]
        public void GetTableName_PrefixMustEndWithDot_BareWordIsNotACategory()
        {
            // "itemize" must not be mistaken for the "item." category.
            Assert.AreEqual("UI_Text", UiTextSource.GetTableName("itemize.something"));
        }

        [Test]
        public void SourceEntries_EveryKeyRoutesToAKnownTable()
        {
            foreach (KeyValuePair<string, string> pair in UiTextSource.SourceEntries)
            {
                string table = UiTextSource.GetTableName(pair.Key);
                Assert.IsTrue(KnownTables.Contains(table),
                    $"Key '{pair.Key}' routes to unknown table '{table}'.");
            }
        }

        [Test]
        public void SourceEntries_AllValuesNonEmpty()
        {
            foreach (KeyValuePair<string, string> pair in UiTextSource.SourceEntries)
            {
                Assert.IsFalse(string.IsNullOrEmpty(pair.Value),
                    $"English source for '{pair.Key}' is empty.");
            }
        }

        [Test]
        public void Get_NullOrEmptyKey_ReturnsEmptyString()
        {
            Assert.AreEqual(string.Empty, UiTextSource.Get(null));
            Assert.AreEqual(string.Empty, UiTextSource.Get(string.Empty));
        }

        [Test]
        public void Get_UnknownKey_ReturnsKeyItselfAsVisibleFallback()
        {
            Assert.AreEqual("ui.does_not_exist", UiTextSource.Get("ui.does_not_exist"));
        }

        [Test]
        public void Get_KnownKey_ReturnsNonEmptyText()
        {
            // Localized tables may or may not be initialized in EditMode; either way the
            // contract is a non-empty player-facing string, never the raw key.
            string text = UiTextSource.Get("boss.veilwarden.name");
            Assert.IsFalse(string.IsNullOrEmpty(text));
            Assert.AreNotEqual("boss.veilwarden.name", text);
        }
    }
}
