using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AshenVeil.Items;

namespace AshenVeil.Progression
{
    /// <summary>
    /// Development-only run statistics (plan section 4 / stage 0 baseline recording): kills,
    /// XP, level-up timestamps, deaths, potion uses, and drop counts for one run. Collected by
    /// RunTelemetryRecorder and dumped as one readable report for the owner's Play Mode
    /// baseline notes. Plain static state (reset per run); never saved to disk.
    /// Pure C# (clock values are injected) so EditMode tests cover it directly.
    /// </summary>
    public static class RunTelemetry
    {
        private static readonly List<(int level, float time)> levelUps = new List<(int, float)>();
        private static readonly Dictionary<string, int> killsByEnemy = new Dictionary<string, int>();
        private static readonly int[] equipmentByRarity = new int[4];
        private static readonly Dictionary<string, int> runesById = new Dictionary<string, int>();
        private static float runStartTime;
        private static bool runActive;
        private static int frameSamples;
        private static double totalFrameSeconds;
        private static float worstFrameSeconds;

        public static int Kills { get; private set; }
        public static int XpGained { get; private set; }
        public static int Deaths { get; private set; }
        public static int PotionUses { get; private set; }
        public static int EquipmentDrops { get; private set; }
        public static int RuneDrops { get; private set; }
        public static IReadOnlyList<(int level, float time)> LevelUps => levelUps;
        public static IReadOnlyDictionary<string, int> KillsByEnemy => killsByEnemy;
        public static IReadOnlyDictionary<string, int> RunesById => runesById;
        public static float AverageFps => totalFrameSeconds > 0d ? (float)(frameSamples / totalFrameSeconds) : 0f;
        public static float MinimumFps => worstFrameSeconds > 0f ? 1f / worstFrameSeconds : 0f;
        public static bool RunActive => runActive;

        public static int EquipmentDropsOf(ItemRarity rarity)
        {
            int index = (int)rarity;
            return index >= 0 && index < equipmentByRarity.Length ? equipmentByRarity[index] : 0;
        }

        /// <summary>Starts a fresh recording (clears everything). Pass the current game time.</summary>
        public static void BeginRun(float now)
        {
            levelUps.Clear();
            Kills = 0;
            XpGained = 0;
            Deaths = 0;
            PotionUses = 0;
            EquipmentDrops = 0;
            RuneDrops = 0;
            killsByEnemy.Clear();
            runesById.Clear();
            System.Array.Clear(equipmentByRarity, 0, equipmentByRarity.Length);
            frameSamples = 0;
            totalFrameSeconds = 0d;
            worstFrameSeconds = 0f;
            runStartTime = now;
            runActive = true;
        }

        public static void RecordKill(int xpAmount)
        {
            RecordKill(xpAmount, string.Empty);
        }

        public static void RecordKill(int xpAmount, string enemyId)
        {
            if (!runActive)
            {
                return;
            }
            Kills++;
            XpGained += Math.Max(0, xpAmount);
            string key = string.IsNullOrWhiteSpace(enemyId) ? "(unknown)" : enemyId;
            killsByEnemy.TryGetValue(key, out int count);
            killsByEnemy[key] = count + 1;
        }

        public static void RecordLevelUp(int newLevel, float now)
        {
            if (runActive)
            {
                levelUps.Add((newLevel, now - runStartTime));
            }
        }

        public static void RecordDeath()
        {
            if (runActive)
            {
                Deaths++;
            }
        }

        public static void RecordPotionUse()
        {
            if (runActive)
            {
                PotionUses++;
            }
        }

        public static void RecordEquipmentDrop()
        {
            if (runActive)
            {
                EquipmentDrops++;
            }
        }

        public static void RecordEquipmentDrop(ItemRarity rarity)
        {
            if (runActive)
            {
                EquipmentDrops++;
                int index = (int)rarity;
                if (index >= 0 && index < equipmentByRarity.Length)
                {
                    equipmentByRarity[index]++;
                }
            }
        }

        public static void RecordRuneDrop()
        {
            if (runActive)
            {
                RuneDrops++;
            }
        }

        public static void RecordRuneDrop(string runeId)
        {
            if (runActive)
            {
                RuneDrops++;
                string key = string.IsNullOrWhiteSpace(runeId) ? "(unknown)" : runeId;
                runesById.TryGetValue(key, out int count);
                runesById[key] = count + 1;
            }
        }

        public static void RecordFrame(float unscaledDeltaTime)
        {
            if (!runActive || unscaledDeltaTime <= 0f)
            {
                return;
            }
            frameSamples++;
            totalFrameSeconds += unscaledDeltaTime;
            if (unscaledDeltaTime > worstFrameSeconds)
            {
                worstFrameSeconds = unscaledDeltaTime;
            }
        }

        /// <summary>One readable report block for the owner's baseline notes.</summary>
        public static string BuildReport(float now)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== AshenVeil Run Telemetry ===");
            sb.AppendLine($"Elapsed: {(runActive ? now - runStartTime : 0f):F0}s");
            sb.AppendLine($"Kills: {Kills}  XP gained: {XpGained}");
            sb.AppendLine("Kills by enemy: " + FormatCounts(killsByEnemy));
            sb.AppendLine($"Deaths: {Deaths}  Potion uses: {PotionUses}");
            sb.AppendLine($"Drops - equipment: {EquipmentDrops} " +
                $"(C {EquipmentDropsOf(ItemRarity.Common)}, M {EquipmentDropsOf(ItemRarity.Magic)}, " +
                $"R {EquipmentDropsOf(ItemRarity.Rare)}, Relic {EquipmentDropsOf(ItemRarity.Relic)}), " +
                $"runes: {RuneDrops}");
            sb.AppendLine("Runes by id: " + FormatCounts(runesById));
            sb.AppendLine($"Frame sampling - average: {AverageFps:F1} FPS, minimum: {MinimumFps:F1} FPS, " +
                $"samples: {frameSamples}");
            sb.Append("Level-ups:");
            if (levelUps.Count == 0)
            {
                sb.Append(" (none)");
            }
            foreach ((int level, float time) in levelUps)
            {
                sb.Append($" L{level}@{time:F0}s");
            }
            return sb.ToString();
        }

        private static string FormatCounts(Dictionary<string, int> values)
        {
            return values.Count == 0
                ? "(none)"
                : string.Join(", ", values.OrderBy(pair => pair.Key)
                    .Select(pair => $"{pair.Key}={pair.Value}"));
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics.
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            levelUps.Clear();
            Kills = 0;
            XpGained = 0;
            Deaths = 0;
            PotionUses = 0;
            EquipmentDrops = 0;
            RuneDrops = 0;
            killsByEnemy.Clear();
            runesById.Clear();
            System.Array.Clear(equipmentByRarity, 0, equipmentByRarity.Length);
            frameSamples = 0;
            totalFrameSeconds = 0d;
            worstFrameSeconds = 0f;
            runStartTime = 0f;
            runActive = false;
        }
    }
}
