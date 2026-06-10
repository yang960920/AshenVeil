using System;
using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.Skills
{
    /// <summary>Which resolved skill value an enhancement node multiplies. Append only; values are serialized.</summary>
    public enum SkillEnhancementEffect
    {
        DamagePercent = 0,
        CooldownReductionPercent = 1,
        RangePercent = 2,
        WidthPercent = 3,
        RadiusPercent = 4,
        DashDistancePercent = 5,
        BuffPowerPercent = 6,
        BuffDurationPercent = 7
    }

    /// <summary>
    /// Per-class skill tree definition for the demo: one node per active skill (unlock) plus a
    /// small set of enhancement nodes per skill. Purchase state lives in SkillTreeModel at runtime,
    /// never on this asset.
    /// Create instances via Create > AshenVeil > Skill Tree and save them under
    /// Assets/_Project/ScriptableObjects/Skills/.
    /// </summary>
    [CreateAssetMenu(fileName = "SkillTree_", menuName = "AshenVeil/Skill Tree", order = 4)]
    public class SkillTreeData : ScriptableObject
    {
        /// <summary>One purchasable upgrade under a skill node.</summary>
        [Serializable]
        public class Enhancement
        {
            [Tooltip("Stable unique id used by save data and purchase state, e.g. berserker.ash_cleave.damage.")]
            [SerializeField] private string nodeId;

            [Tooltip("Localization key for the node name, e.g. skilltree.ash_cleave.damage. Never visible text.")]
            [SerializeField] private string nameKey;

            [Tooltip("Which resolved skill value this node multiplies.")]
            [SerializeField] private SkillEnhancementEffect effect;

            [Tooltip("Percent applied by the effect, e.g. 25 = +25% (or -25% for cooldown reduction).")]
            [SerializeField] private float percentValue = 25f;

            [Tooltip("Skill point cost.")]
            [SerializeField] private int cost = 1;

            public string NodeId => nodeId;
            public string NameKey => nameKey;
            public SkillEnhancementEffect Effect => effect;
            public float PercentValue => percentValue;
            public int Cost => cost;
        }

        /// <summary>One active skill plus its enhancement nodes.</summary>
        [Serializable]
        public class SkillNode
        {
            [Tooltip("Stable unique id used by save data and purchase state, e.g. berserker.ruin_leap.")]
            [SerializeField] private string nodeId;

            [Tooltip("Skill unlocked by this node.")]
            [SerializeField] private SkillData skill;

            [Tooltip("Skill point cost to unlock. Ignored when Unlocked By Default is set.")]
            [SerializeField] private int unlockCost = 1;

            [Tooltip("True for the class basic attack: usable from level 1 without spending points.")]
            [SerializeField] private bool unlockedByDefault;

            [Tooltip("Enhancement nodes purchasable after this skill is unlocked.")]
            [SerializeField] private List<Enhancement> enhancements = new List<Enhancement>();

            public string NodeId => nodeId;
            public SkillData Skill => skill;
            public int UnlockCost => unlockCost;
            public bool UnlockedByDefault => unlockedByDefault;
            public IReadOnlyList<Enhancement> Enhancements => enhancements;
        }

        [Tooltip("Tree nodes in display order. Node 0 should be the class basic attack (unlocked by default).")]
        [SerializeField] private List<SkillNode> nodes = new List<SkillNode>();

        /// <summary>Tree nodes in display order.</summary>
        public IReadOnlyList<SkillNode> Nodes => nodes;
    }
}
