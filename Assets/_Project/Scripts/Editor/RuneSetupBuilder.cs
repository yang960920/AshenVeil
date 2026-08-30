using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Runes;
using AshenVeil.Skills;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click berserker rune + drop profile data (plan stage 1, sections 6-7).
    /// Menu: AshenVeil > Setup > Build Berserker Runes And Drop Profiles.
    /// Creates/refreshes the 18 SkillRuneData assets (6 per Q/E/R skill, 2 per family) under
    /// ScriptableObjects/Runes/ and the five DropProfileData tier assets under
    /// ScriptableObjects/Balance/DropProfiles/. Rune ids are stable save identity - re-running
    /// only refreshes values. Effect numbers are stage-1 prototype values (stage 5 rebalances).
    /// Re-run AshenVeil > Setup > Build Save System afterwards so the registry lists the runes.
    /// </summary>
    public static class RuneSetupBuilder
    {
        private const string RunesFolder = "Assets/_Project/ScriptableObjects/Runes";
        private const string ProfilesFolder = "Assets/_Project/ScriptableObjects/Balance/DropProfiles";
        private const string RuinLeapPath = "Assets/_Project/ScriptableObjects/Skills/Skill_RuinLeap.asset";
        private const string BloodRoarPath = "Assets/_Project/ScriptableObjects/Skills/Skill_BloodRoar.asset";
        private const string ExecutionSpinPath = "Assets/_Project/ScriptableObjects/Skills/Skill_ExecutionSpin.asset";

        private struct RuneSpec
        {
            public string AssetName;
            public string Slug;
            public string SkillKey;
            public RuneSlotFamily Family;
            public RuneEffect[] Effects;
        }

        [MenuItem("AshenVeil/Setup/Build Berserker Runes And Drop Profiles")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Berserker Runes And Drop Profiles must run in Edit Mode, not Play Mode.");
                return;
            }

            var ruinLeap = AssetDatabase.LoadAssetAtPath<SkillData>(RuinLeapPath);
            var bloodRoar = AssetDatabase.LoadAssetAtPath<SkillData>(BloodRoarPath);
            var executionSpin = AssetDatabase.LoadAssetAtPath<SkillData>(ExecutionSpinPath);
            if (ruinLeap == null || bloodRoar == null || executionSpin == null)
            {
                Debug.LogError("Q/E/R skill assets not found under ScriptableObjects/Skills; cannot build runes.");
                return;
            }
            var skillsByKey = new Dictionary<string, SkillData>
            {
                { "ruinleap", ruinLeap },
                { "bloodroar", bloodRoar },
                { "executionspin", executionSpin },
            };

            EnsureFolder("Assets/_Project/ScriptableObjects", "Runes");
            EnsureFolder("Assets/_Project/ScriptableObjects/Balance", "DropProfiles");

            int runeCount = 0;
            foreach (RuneSpec spec in RuneSpecs())
            {
                string path = $"{RunesFolder}/Rune_{spec.AssetName}.asset";
                SkillRuneData rune = AssetDatabase.LoadAssetAtPath<SkillRuneData>(path);
                if (rune == null)
                {
                    rune = ScriptableObject.CreateInstance<SkillRuneData>();
                    AssetDatabase.CreateAsset(rune, path);
                }

                string runeId = $"berserker.rune.{spec.SkillKey}.{spec.Slug}";
                rune.Configure(
                    runeId,
                    $"rune.berserker.{spec.SkillKey}.{spec.Slug}.name",
                    $"rune.berserker.{spec.SkillKey}.{spec.Slug}.desc",
                    skillsByKey[spec.SkillKey],
                    spec.Family,
                    ItemRarity.Rare,
                    new List<RuneEffect>(spec.Effects));
                EditorUtility.SetDirty(rune);
                runeCount++;
            }

            int profileCount = 0;
            foreach ((string name, float gate, int c, int m, int r, int rl, float runeChance) in ProfileSpecs())
            {
                string path = $"{ProfilesFolder}/DropProfile_{name}.asset";
                DropProfileData profile = AssetDatabase.LoadAssetAtPath<DropProfileData>(path);
                if (profile == null)
                {
                    profile = ScriptableObject.CreateInstance<DropProfileData>();
                    AssetDatabase.CreateAsset(profile, path);
                }
                profile.Configure(gate, c, m, r, rl, runeChance);
                EditorUtility.SetDirty(profile);
                profileCount++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Berserker rune data built: {runeCount} runes, {profileCount} drop profiles. " +
                "Re-run AshenVeil > Setup > Build Save System so the registry lists the runes.");
        }

        private static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static RuneEffect Fx(RuneEffectKind kind, float value, float duration = 0f)
        {
            return new RuneEffect(kind, value, duration);
        }

        // Plan section 6 example table, one rune per row. Strong upsides always carry an
        // explicit downside; behavioral kinds (CastTime/Charge/Elite/Spin/buff payloads)
        // carry data now and get their SkillCaster/Animator wiring in stage 4.
        private static IEnumerable<RuneSpec> RuneSpecs()
        {
            // --- Q Ruin Leap ---
            yield return new RuneSpec { AssetName = "RuinLeap_WideImpact", Slug = "wide_impact", SkillKey = "ruinleap", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.RadiusPercent, 40f), Fx(RuneEffectKind.DamagePercent, -20f) } };
            yield return new RuneSpec { AssetName = "RuinLeap_FocusedWrath", Slug = "focused_wrath", SkillKey = "ruinleap", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.RadiusPercent, -25f), Fx(RuneEffectKind.EliteDamagePercent, 30f) } };
            yield return new RuneSpec { AssetName = "RuinLeap_SwiftLeap", Slug = "swift_leap", SkillKey = "ruinleap", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.CastTimePercent, -20f), Fx(RuneEffectKind.CooldownFlatSeconds, 2f) } };
            yield return new RuneSpec { AssetName = "RuinLeap_Relentless", Slug = "relentless_leap", SkillKey = "ruinleap", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.CooldownPercent, -25f), Fx(RuneEffectKind.CastTimePercent, 15f) } };
            yield return new RuneSpec { AssetName = "RuinLeap_CrushingVerdict", Slug = "crushing_verdict", SkillKey = "ruinleap", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.FinalDamagePercent, 30f), Fx(RuneEffectKind.CastTimePercent, 20f) } };
            yield return new RuneSpec { AssetName = "RuinLeap_EchoingRuin", Slug = "echoing_ruin", SkillKey = "ruinleap", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.ChargeCount, 1f), Fx(RuneEffectKind.FinalDamagePercent, -25f) } };

            // --- E Blood Roar ---
            yield return new RuneSpec { AssetName = "BloodRoar_SwiftHowl", Slug = "swift_howl", SkillKey = "bloodroar", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.MoveSpeedBuffPercent, 10f) } };
            yield return new RuneSpec { AssetName = "BloodRoar_FrenziedHowl", Slug = "frenzied_howl", SkillKey = "bloodroar", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.AttackSpeedBuffPercent, 12f) } };
            yield return new RuneSpec { AssetName = "BloodRoar_EnduringRoar", Slug = "enduring_roar", SkillKey = "bloodroar", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.BuffDurationPercent, 40f), Fx(RuneEffectKind.CooldownPercent, 25f) } };
            yield return new RuneSpec { AssetName = "BloodRoar_RapidRoar", Slug = "rapid_roar", SkillKey = "bloodroar", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.BuffDurationPercent, -30f), Fx(RuneEffectKind.CooldownPercent, -30f) } };
            yield return new RuneSpec { AssetName = "BloodRoar_Overwhelming", Slug = "overwhelming_roar", SkillKey = "bloodroar", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.BuffPowerPercent, 50f), Fx(RuneEffectKind.BuffDurationPercent, -25f) } };
            yield return new RuneSpec { AssetName = "BloodRoar_WardingRoar", Slug = "warding_roar", SkillKey = "bloodroar", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.DefenseBuffFlat, 10f), Fx(RuneEffectKind.BuffPowerPercent, -20f) } };

            // --- R Execution Spin ---
            yield return new RuneSpec { AssetName = "ExecutionSpin_WideArc", Slug = "wide_arc", SkillKey = "executionspin", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.RadiusPercent, 30f), Fx(RuneEffectKind.DamagePercent, -15f) } };
            yield return new RuneSpec { AssetName = "ExecutionSpin_TightArc", Slug = "tight_arc", SkillKey = "executionspin", Family = RuneSlotFamily.Transform,
                Effects = new[] { Fx(RuneEffectKind.RadiusPercent, -20f), Fx(RuneEffectKind.DamagePercent, 20f) } };
            yield return new RuneSpec { AssetName = "ExecutionSpin_RapidCycle", Slug = "rapid_cycle", SkillKey = "executionspin", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.SpinPeriodPercent, -20f), Fx(RuneEffectKind.SpinDurationPercent, -25f) } };
            yield return new RuneSpec { AssetName = "ExecutionSpin_EnduringCycle", Slug = "enduring_cycle", SkillKey = "executionspin", Family = RuneSlotFamily.Operation,
                Effects = new[] { Fx(RuneEffectKind.SpinDurationPercent, 30f), Fx(RuneEffectKind.MoveWhileSpinPercent, -30f) } };
            yield return new RuneSpec { AssetName = "ExecutionSpin_ExecutionersEdge", Slug = "executioners_edge", SkillKey = "executionspin", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.FinalDamagePercent, 35f), Fx(RuneEffectKind.CooldownPercent, 30f) } };
            yield return new RuneSpec { AssetName = "ExecutionSpin_EliteHunter", Slug = "elite_hunter", SkillKey = "executionspin", Family = RuneSlotFamily.Amplify,
                Effects = new[] { Fx(RuneEffectKind.EliteDamagePercent, 40f), Fx(RuneEffectKind.FinalDamagePercent, -15f) } };
        }

        // Plan sections 6-7 starting values: (name, equipment gate, C/M/R/Relic weights, rune gate).
        private static IEnumerable<(string, float, int, int, int, int, float)> ProfileSpecs()
        {
            yield return ("EarlyNormal", 0.010f, 800, 180, 18, 2, 0.0010f);
            yield return ("MidNormal", 0.015f, 650, 300, 45, 5, 0.0020f);
            yield return ("LateNormal", 0.025f, 500, 350, 130, 20, 0.0040f);
            yield return ("Elite", 0.120f, 200, 420, 330, 50, 0.0400f);
            yield return ("Boss", 1.000f, 0, 0, 850, 150, 0.2000f);
        }
    }
}
