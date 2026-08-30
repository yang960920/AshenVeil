using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.Skills;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Stage-1 progression expansion: the level-50 curve (20 base / +6 per level = 8,036 total
    /// XP, 49 points), the tuned asset values pinned on disk, Q/E/R unlocked from the start,
    /// the additive save fields (round trip + legacy JSON tolerance), the first-clear ledger,
    /// the kill event channel, run telemetry, and the critical/lifesteal formulas.
    /// </summary>
    public class ProgressionExpansionTests
    {
        [TearDown]
        public void TearDown()
        {
            // Static stores must never leak between tests (domain reload may be disabled).
            FirstClearProgress.ResetAll();
        }

        // --- level 50 curve ---

        [Test]
        public void Level50Curve_TotalXpIs8036()
        {
            var model = new ProgressionModel(50, 20, 6, 1);
            int total = 0;
            for (int level = 1; level < 50; level++)
            {
                total += model.XpToNext(level);
            }
            Assert.AreEqual(8036, total, "Sum of 20 + 6*(L-1) for L = 1..49.");
        }

        [Test]
        public void Level50Curve_ReachesCapWithExactly49Points()
        {
            var model = new ProgressionModel(50, 20, 6, 1);

            model.AddXp(8035);
            Assert.AreEqual(49, model.Level, "One XP short of the cap.");

            model.AddXp(1);
            Assert.AreEqual(50, model.Level);
            Assert.AreEqual(49, model.SkillPoints, "One point per level-up, 49 total.");
            Assert.IsTrue(model.IsMaxLevel);

            model.AddXp(500);
            Assert.AreEqual(0, model.XpIntoLevel, "XP at the cap is discarded.");
            Assert.AreEqual(49, model.SkillPoints);
        }

        [Test]
        public void Level50Curve_CannotCapInsideThreeEarlyRooms()
        {
            // The old 8-cap could be reached with ~350 XP (about three rooms). The new curve
            // needs 8,036 - so even a very generous 600 XP from three rooms stays far below 50.
            var model = new ProgressionModel(50, 20, 6, 1);
            model.AddXp(600);
            Assert.IsFalse(model.IsMaxLevel, "Three early rooms can never hit the level cap.");
            Assert.Less(model.Level, 15);
        }

        // --- asset pins (the tuned values on disk are part of the contract) ---

        [Test]
        public void ProgressionDefaultAsset_CarriesTheLevel50Curve()
        {
            var data = AssetDatabase.LoadAssetAtPath<ProgressionData>(
                "Assets/_Project/ScriptableObjects/Balance/Progression_Default.asset");
            Assert.IsNotNull(data);
            Assert.AreEqual(50, data.MaxLevel);
            Assert.AreEqual(20, data.BaseXpToNext);
            Assert.AreEqual(6, data.XpGrowthPerLevel);
            Assert.AreEqual(1, data.SkillPointsPerLevel);
        }

        [Test]
        public void BerserkerSkillTreeAsset_UnlocksEverySkillFromTheStart()
        {
            var tree = AssetDatabase.LoadAssetAtPath<SkillTreeData>(
                "Assets/_Project/ScriptableObjects/Skills/SkillTree_AshboundBerserker.asset");
            Assert.IsNotNull(tree);
            Assert.GreaterOrEqual(tree.Nodes.Count, 4, "Basic attack + Q/E/R.");
            foreach (SkillTreeData.SkillNode node in tree.Nodes)
            {
                Assert.IsTrue(node.UnlockedByDefault,
                    node.NodeId + " must be usable from level 1 (plan: no active unlocks in the demo).");
            }
        }

        // --- save data: additive fields ---

        [Test]
        public void SaveData_NewFields_RoundTripThroughJson()
        {
            var data = new SaveData
            {
                classKey = "class.test",
                level = 26,
            };
            data.purchasedPassiveIds.Add("berserker.passive.ember.b0.n00");
            data.ownedRunes.Add(new RuneOwnedEntry { runeId = "berserker.rune.ruinleap.swift_leap", count = 2 });
            data.equippedRunes.Add(new RuneSlotEntry { skillSlot = 0, family = 1, runeId = "berserker.rune.ruinleap.swift_leap" });
            data.firstClearRoomIds.Add("room_early_01");

            var restored = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));

            Assert.AreEqual(1, restored.purchasedPassiveIds.Count);
            Assert.AreEqual("berserker.passive.ember.b0.n00", restored.purchasedPassiveIds[0]);
            Assert.AreEqual(2, restored.ownedRunes[0].count);
            Assert.AreEqual(1, restored.equippedRunes[0].family);
            Assert.AreEqual("room_early_01", restored.firstClearRoomIds[0]);
            Assert.AreEqual(SaveData.CurrentVersion, restored.version, "Version stays 1 - additive fields only.");
        }

        [Test]
        public void SaveData_LegacyJsonWithoutNewFields_LoadsWithEmptyLists()
        {
            // A pre-expansion save file: none of the passive/rune/first-clear fields exist.
            const string legacyJson =
                "{\"version\":1,\"classKey\":\"class.ashbound_berserker.name\",\"level\":5," +
                "\"xpIntoLevel\":10,\"skillPoints\":2,\"purchasedNodes\":[\"berserker.ash_cleave\"]," +
                "\"bagItemIds\":[],\"equipped\":[],\"currentHealth\":80.0,\"potionCharges\":3}";

            var restored = JsonUtility.FromJson<SaveData>(legacyJson);

            Assert.IsNotNull(restored.purchasedPassiveIds);
            Assert.AreEqual(0, restored.purchasedPassiveIds.Count, "Absent field -> empty, never null.");
            Assert.IsNotNull(restored.ownedRunes);
            Assert.AreEqual(0, restored.ownedRunes.Count);
            Assert.IsNotNull(restored.equippedRunes);
            Assert.AreEqual(0, restored.equippedRunes.Count);
            Assert.IsNotNull(restored.firstClearRoomIds);
            Assert.AreEqual(0, restored.firstClearRoomIds.Count);
            Assert.AreEqual(5, restored.level, "Legacy fields keep loading untouched.");
        }

        // --- first-clear ledger ---

        [Test]
        public void FirstClear_PaysOncePerRoom()
        {
            Assert.IsTrue(FirstClearProgress.MarkCleared("room_a"), "First clear pays.");
            Assert.IsFalse(FirstClearProgress.MarkCleared("room_a"), "Re-entry never pays again.");
            Assert.IsFalse(FirstClearProgress.MarkCleared(""), "Empty ids are no-ops.");
            Assert.IsTrue(FirstClearProgress.IsCleared("room_a"));
        }

        [Test]
        public void FirstClear_SaveLoad_BlocksDoublePayAfterRestore()
        {
            FirstClearProgress.MarkCleared("room_a");
            FirstClearProgress.MarkCleared("room_b");
            List<string> saved = FirstClearProgress.ClearedIds;

            FirstClearProgress.ResetAll();
            Assert.IsFalse(FirstClearProgress.IsCleared("room_a"));

            FirstClearProgress.LoadCleared(saved);
            Assert.IsFalse(FirstClearProgress.MarkCleared("room_a"),
                "A save/load round trip must never re-pay the bonus.");
            Assert.IsTrue(FirstClearProgress.IsCleared("room_b"));

            FirstClearProgress.LoadCleared(null);
            Assert.IsFalse(FirstClearProgress.IsCleared("room_a"), "Null (legacy save) -> empty ledger.");
        }

        // --- kill events + telemetry ---

        [Test]
        public void KillEvents_ReportsToSubscribers()
        {
            int total = 0;
            string detailedEnemy = null;
            int detailedXp = 0;
            void Handler(int xp) => total += xp;
            void DetailedHandler(string enemy, int xp)
            {
                detailedEnemy = enemy;
                detailedXp = xp;
            }
            KillEvents.OnEnemyKilled += Handler;
            KillEvents.OnEnemyKilledDetailed += DetailedHandler;
            try
            {
                KillEvents.ReportEnemyKilled(6);
                KillEvents.ReportEnemyKilled(28, "EnemyData_CursedCaptain");
            }
            finally
            {
                KillEvents.OnEnemyKilled -= Handler;
                KillEvents.OnEnemyKilledDetailed -= DetailedHandler;
            }
            Assert.AreEqual(34, total);
            Assert.AreEqual("EnemyData_CursedCaptain", detailedEnemy);
            Assert.AreEqual(28, detailedXp);
        }

        [Test]
        public void RunTelemetry_CountsAndReports()
        {
            RunTelemetry.BeginRun(now: 100f);
            RunTelemetry.RecordKill(6, "HollowThrall");
            RunTelemetry.RecordKill(11, "AshCaster");
            RunTelemetry.RecordLevelUp(2, now: 130f);
            RunTelemetry.RecordDeath();
            RunTelemetry.RecordPotionUse();
            RunTelemetry.RecordEquipmentDrop(ItemRarity.Rare);
            RunTelemetry.RecordRuneDrop("berserker.rune.ruinleap.wide_impact");
            RunTelemetry.RecordFrame(1f / 60f);
            RunTelemetry.RecordFrame(1f / 30f);

            Assert.AreEqual(2, RunTelemetry.Kills);
            Assert.AreEqual(17, RunTelemetry.XpGained);
            Assert.AreEqual(1, RunTelemetry.Deaths);
            Assert.AreEqual(1, RunTelemetry.PotionUses);
            Assert.AreEqual(1, RunTelemetry.EquipmentDrops);
            Assert.AreEqual(1, RunTelemetry.RuneDrops);
            Assert.AreEqual(1, RunTelemetry.EquipmentDropsOf(ItemRarity.Rare));
            Assert.AreEqual(1, RunTelemetry.KillsByEnemy["HollowThrall"]);
            Assert.AreEqual(1, RunTelemetry.RunesById["berserker.rune.ruinleap.wide_impact"]);
            Assert.That(RunTelemetry.AverageFps, Is.EqualTo(40f).Within(0.01f));
            Assert.That(RunTelemetry.MinimumFps, Is.EqualTo(30f).Within(0.01f));
            Assert.AreEqual((2, 30f), RunTelemetry.LevelUps[0]);

            string report = RunTelemetry.BuildReport(now: 160f);
            StringAssert.Contains("Kills: 2", report);
            StringAssert.Contains("HollowThrall=1", report);
            StringAssert.Contains("Relic 0", report);
            StringAssert.Contains("average: 40.0 FPS", report);
            StringAssert.Contains("L2@30s", report);

            RunTelemetry.BeginRun(0f);
            Assert.AreEqual(0, RunTelemetry.Kills, "BeginRun clears the previous run.");
        }

        // --- critical / lifesteal formulas ---

        [Test]
        public void RollCritical_RespectsChanceBounds()
        {
            Assert.IsFalse(DamageCalculator.RollCritical(0f, 0.0f), "0% never crits.");
            Assert.IsTrue(DamageCalculator.RollCritical(100f, 0.999f), "100% always crits.");
            Assert.IsTrue(DamageCalculator.RollCritical(25f, 0.24f));
            Assert.IsFalse(DamageCalculator.RollCritical(25f, 0.25f));
            Assert.IsTrue(DamageCalculator.RollCritical(500f, 0.99f), "Chance is clamped to 100.");
        }

        [Test]
        public void ApplyCritical_UsesBase150PlusBonus()
        {
            Assert.AreEqual(150f, DamageCalculator.ApplyCritical(100f, 0f), 0.001f);
            Assert.AreEqual(180f, DamageCalculator.ApplyCritical(100f, 30f), 0.001f);
            Assert.AreEqual(150f, DamageCalculator.ApplyCritical(100f, -50f), 0.001f,
                "Negative bonus never drops below the 150% base.");
        }

        [Test]
        public void LifeStealHeal_IsClampedPercentOfDamage()
        {
            Assert.AreEqual(5f, DamageCalculator.LifeStealHeal(100f, 5f), 0.001f);
            Assert.AreEqual(0f, DamageCalculator.LifeStealHeal(100f, -10f), 0.001f);
            Assert.AreEqual(100f, DamageCalculator.LifeStealHeal(100f, 250f), 0.001f, "Clamped at 100%.");
            Assert.AreEqual(0f, DamageCalculator.LifeStealHeal(-50f, 10f), 0.001f, "No heal from negative damage.");
        }
    }
}
