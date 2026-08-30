using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Passives
{
    /// <summary>
    /// Deterministic definition of the Ashbound Berserker 120-node passive graph, ported from
    /// the approved Claude Design wireframe (Docs/Planning passive plan section 5): three
    /// regions at angles -90/150/30, one free entry node per region, three 13-node branches per
    /// region (majors at steps 3/7/10, keystone at 12), and three dashed cross links at step 5.
    /// Design-id mapping: r0=ember, r1=iron, r2=pursuit; r{i}e = entry, r{i}a{j}n{k} = b{j}.n{k}.
    /// The editor builder materializes this into PassiveTree_AshboundBerserker.asset; EditMode
    /// tests validate counts, reachability, and the all-cost-1 demo rule directly on the output.
    /// Effect numbers are stage-1 prototype values - balance passes happen in stage 5.
    /// </summary>
    public static class PassiveTreeGenerator
    {
        public const string TreeKey = "berserker";
        public const int ExpectedTotalNodes = 120;
        public const int ExpectedSmallNodes = 84;
        public const int ExpectedMajorNodes = 27;
        public const int ExpectedKeystoneNodes = 9;
        public const int ExpectedCrossLinks = 3;
        public const int RegionCount = 3;
        public const int BranchesPerRegion = 3;
        public const int BranchLength = 13;

        /// <summary>Low-health keystones activate at or below this HP percent.</summary>
        public const float LowHealthThresholdPercent = 35f;

        private static readonly int[] MajorSteps = { 3, 7, 10 };
        private const int KeystoneStep = 12;
        private const int CrossStep = 5;

        private struct Region
        {
            public string Key;
            public float Angle;
            public int DesignIndex;
        }

        private static readonly Region[] Regions =
        {
            new Region { Key = "ember", Angle = -90f, DesignIndex = 0 },
            new Region { Key = "iron", Angle = 150f, DesignIndex = 1 },
            new Region { Key = "pursuit", Angle = 30f, DesignIndex = 2 },
        };

        /// <summary>Builds the full berserker graph into fresh lists.</summary>
        public static void Generate(out List<PassiveNodeData> nodes, out List<PassiveEdgeData> edges,
            out List<string> startNodeIds)
        {
            nodes = new List<PassiveNodeData>(ExpectedTotalNodes);
            edges = new List<PassiveEdgeData>();
            startNodeIds = new List<string>(RegionCount);

            foreach (Region region in Regions)
            {
                string entryId = $"berserker.passive.{region.Key}.entry";
                nodes.Add(new PassiveNodeData(
                    entryId,
                    $"passive.berserker.{region.Key}.entry",
                    PassiveNodeKind.Small,
                    region.Key,
                    cost: 0,
                    DesignPosition(210f, region.Angle),
                    effects: null));
                startNodeIds.Add(entryId);

                for (int branch = 0; branch < BranchesPerRegion; branch++)
                {
                    string previousId = entryId;
                    for (int step = 0; step < BranchLength; step++)
                    {
                        PassiveNodeKind kind = KindForStep(step);
                        string nodeId = $"berserker.passive.{region.Key}.b{branch}.n{step:D2}";
                        float angle = region.Angle + (branch - 1) * 36f
                            + Mathf.Sin(step * 1.9f + region.DesignIndex * 2.1f + branch * 3.7f) * 8f;
                        float radius = 275f + step * 50f + Mathf.Cos(step * 2.3f + branch) * 10f;

                        nodes.Add(new PassiveNodeData(
                            nodeId,
                            $"passive.berserker.{region.Key}.b{branch}_n{step:D2}",
                            kind,
                            region.Key,
                            cost: 1,
                            DesignPosition(radius, angle),
                            EffectsFor(region.Key, branch, step, kind)));
                        edges.Add(new PassiveEdgeData(previousId, nodeId));
                        previousId = nodeId;
                    }
                }
            }

            // Between-region shortcuts at step 5, exactly as in the approved wireframe.
            edges.Add(new PassiveEdgeData(CrossId("ember", 2), CrossId("pursuit", 0), isCross: true));
            edges.Add(new PassiveEdgeData(CrossId("pursuit", 2), CrossId("iron", 0), isCross: true));
            edges.Add(new PassiveEdgeData(CrossId("iron", 2), CrossId("ember", 0), isCross: true));
        }

        /// <summary>Convenience for tests/builder: a fresh in-memory PassiveTreeData instance.</summary>
        public static PassiveTreeData CreateInstance()
        {
            Generate(out List<PassiveNodeData> nodes, out List<PassiveEdgeData> edges, out List<string> startIds);
            var tree = ScriptableObject.CreateInstance<PassiveTreeData>();
            tree.name = "PassiveTree_AshboundBerserker";
            tree.SetGraph(TreeKey, nodes, edges, startIds);
            return tree;
        }

        private static string CrossId(string regionKey, int branch)
        {
            return $"berserker.passive.{regionKey}.b{branch}.n{CrossStep:D2}";
        }

        private static PassiveNodeKind KindForStep(int step)
        {
            if (step == KeystoneStep)
            {
                return PassiveNodeKind.Keystone;
            }
            for (int i = 0; i < MajorSteps.Length; i++)
            {
                if (MajorSteps[i] == step)
                {
                    return PassiveNodeKind.Major;
                }
            }
            return PassiveNodeKind.Small;
        }

        private static Vector2 DesignPosition(float radius, float angleDeg)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            return new Vector2(
                Mathf.Round(Mathf.Cos(rad) * radius * 10f) / 10f,
                Mathf.Round(Mathf.Sin(rad) * radius * 10f) / 10f);
        }

        private static PassiveStatModifier Flat(StatType stat, float value)
        {
            return new PassiveStatModifier(stat, PassiveModifierOperation.Flat, value);
        }

        private static PassiveStatModifier Percent(StatType stat, float value)
        {
            return new PassiveStatModifier(stat, PassiveModifierOperation.PercentAdd, value);
        }

        private static PassiveStatModifier LowHealth(StatType stat, PassiveModifierOperation op, float value)
        {
            return new PassiveStatModifier(stat, op, value,
                PassiveConditionKind.LowHealth, LowHealthThresholdPercent, 0f);
        }

        private static PassiveStatModifier OnDamaged(StatType stat, PassiveModifierOperation op, float value, float seconds)
        {
            return new PassiveStatModifier(stat, op, value,
                PassiveConditionKind.OnDamagedTimed, 0f, seconds);
        }

        private static PassiveStatModifier OnKill(StatType stat, PassiveModifierOperation op, float value, float seconds)
        {
            return new PassiveStatModifier(stat, op, value,
                PassiveConditionKind.OnKillTimed, 0f, seconds);
        }

        // Stage-1 prototype effect table. Only stats with live consumption paths are used
        // (AttackPower/MaxHP/MoveSpeed/AttackSpeed/Defense plus the newly wired
        // CriticalChance/CriticalDamage/LifeSteal/SkillCooldownReduction and the
        // low-health / on-damaged / on-kill conditional hooks) - no fake passives.
        private static List<PassiveStatModifier> EffectsFor(string regionKey, int branch, int step, PassiveNodeKind kind)
        {
            var effects = new List<PassiveStatModifier>();
            switch (regionKey)
            {
                case "ember":
                    switch (branch)
                    {
                        case 0: // raw fury: attack power
                            if (kind == PassiveNodeKind.Small) effects.Add(Percent(StatType.AttackPower, 3f));
                            else if (kind == PassiveNodeKind.Major) effects.Add(Percent(StatType.AttackPower, 6f));
                            else
                            {
                                effects.Add(Percent(StatType.AttackPower, 25f));
                                effects.Add(Flat(StatType.Defense, -6f));
                            }
                            break;
                        case 1: // burning tempo: attack speed
                            if (kind == PassiveNodeKind.Small) effects.Add(Flat(StatType.AttackSpeed, 2f));
                            else if (kind == PassiveNodeKind.Major)
                            {
                                effects.Add(Flat(StatType.AttackSpeed, 4f));
                                effects.Add(Percent(StatType.AttackPower, 2f));
                            }
                            else
                            {
                                effects.Add(LowHealth(StatType.AttackPower, PassiveModifierOperation.PercentAdd, 20f));
                                effects.Add(Percent(StatType.MaxHP, -10f));
                            }
                            break;
                        default: // searing edge: critical
                            if (kind == PassiveNodeKind.Small) effects.Add(Flat(StatType.CriticalChance, 1f));
                            else if (kind == PassiveNodeKind.Major) effects.Add(Flat(StatType.CriticalDamage, 10f));
                            else
                            {
                                effects.Add(Flat(StatType.CriticalChance, 10f));
                                effects.Add(Flat(StatType.CriticalDamage, 30f));
                                effects.Add(Flat(StatType.AttackSpeed, -8f));
                            }
                            break;
                    }
                    break;

                case "iron":
                    switch (branch)
                    {
                        case 0: // vitality: max HP
                            if (kind == PassiveNodeKind.Small) effects.Add(Percent(StatType.MaxHP, 4f));
                            else if (kind == PassiveNodeKind.Major) effects.Add(Percent(StatType.MaxHP, 8f));
                            else
                            {
                                effects.Add(Percent(StatType.MaxHP, 20f));
                                effects.Add(Percent(StatType.MoveSpeed, -8f));
                            }
                            break;
                        case 1: // bulwark: defense (step 7 major exercises the on-damaged hook)
                            if (kind == PassiveNodeKind.Small) effects.Add(Flat(StatType.Defense, 2f));
                            else if (kind == PassiveNodeKind.Major)
                            {
                                if (step == 7)
                                {
                                    effects.Add(OnDamaged(StatType.Defense, PassiveModifierOperation.Flat, 8f, 3f));
                                }
                                else
                                {
                                    effects.Add(Flat(StatType.Defense, 4f));
                                    effects.Add(Percent(StatType.MaxHP, 2f));
                                }
                            }
                            else
                            {
                                effects.Add(LowHealth(StatType.Defense, PassiveModifierOperation.Flat, 12f));
                                effects.Add(Percent(StatType.AttackPower, -8f));
                            }
                            break;
                        default: // leeching iron: life steal
                            if (kind == PassiveNodeKind.Small) effects.Add(Flat(StatType.LifeSteal, 0.5f));
                            else if (kind == PassiveNodeKind.Major) effects.Add(Flat(StatType.LifeSteal, 1.5f));
                            else
                            {
                                effects.Add(Flat(StatType.LifeSteal, 3f));
                                effects.Add(Flat(StatType.Defense, 6f));
                                effects.Add(Flat(StatType.AttackSpeed, -8f));
                            }
                            break;
                    }
                    break;

                default: // pursuit
                    switch (branch)
                    {
                        case 0: // hunt speed: movement
                            if (kind == PassiveNodeKind.Small) effects.Add(Percent(StatType.MoveSpeed, 2f));
                            else if (kind == PassiveNodeKind.Major)
                            {
                                effects.Add(Percent(StatType.MoveSpeed, 4f));
                                effects.Add(Flat(StatType.AttackSpeed, 2f));
                            }
                            else
                            {
                                effects.Add(OnKill(StatType.AttackSpeed, PassiveModifierOperation.Flat, 15f, 3f));
                                effects.Add(OnKill(StatType.MoveSpeed, PassiveModifierOperation.PercentAdd, 10f, 3f));
                                effects.Add(Percent(StatType.MaxHP, -10f));
                            }
                            break;
                        case 1: // relentless casts: cooldown reduction
                            if (kind == PassiveNodeKind.Small) effects.Add(Flat(StatType.SkillCooldownReduction, 1f));
                            else if (kind == PassiveNodeKind.Major) effects.Add(Flat(StatType.SkillCooldownReduction, 3f));
                            else
                            {
                                effects.Add(Flat(StatType.SkillCooldownReduction, 10f));
                                effects.Add(Percent(StatType.MaxHP, -10f));
                            }
                            break;
                        default: // predator: hybrid offense (majors exercise the on-kill hook)
                            if (kind == PassiveNodeKind.Small) effects.Add(Percent(StatType.AttackPower, 2f));
                            else if (kind == PassiveNodeKind.Major)
                            {
                                effects.Add(OnKill(StatType.MoveSpeed, PassiveModifierOperation.PercentAdd, 10f, 2f));
                            }
                            else
                            {
                                effects.Add(Percent(StatType.AttackPower, 15f));
                                effects.Add(Percent(StatType.MoveSpeed, 5f));
                                effects.Add(Percent(StatType.MaxHP, -12f));
                            }
                            break;
                    }
                    break;
            }
            return effects;
        }
    }
}
