using System;
using System.Collections.Generic;

namespace AshenVeil.Skills
{
    /// <summary>
    /// Plain C# purchase state and rules for one SkillTreeData:
    /// - skill unlock nodes can be purchased when affordable
    /// - enhancement nodes require their parent skill to be unlocked first
    /// - nothing can be purchased twice
    /// Point ownership stays in ProgressionModel; callers check CanPurchase with the available
    /// points, spend them, then call Purchase. Unity-free for EditMode tests and save data.
    /// </summary>
    public class SkillTreeModel
    {
        private readonly SkillTreeData tree;
        private readonly HashSet<string> purchased = new HashSet<string>();

        /// <summary>Raised after a successful Purchase.</summary>
        public event Action OnChanged;

        public SkillTreeData Tree => tree;

        public SkillTreeModel(SkillTreeData tree)
        {
            this.tree = tree;
            if (tree == null)
            {
                return;
            }

            foreach (SkillTreeData.SkillNode node in tree.Nodes)
            {
                if (node.UnlockedByDefault && !string.IsNullOrEmpty(node.NodeId))
                {
                    purchased.Add(node.NodeId);
                }
            }
        }

        /// <summary>Every purchased node id, including default-unlocked nodes. For save capture.</summary>
        public IReadOnlyCollection<string> PurchasedNodeIds => purchased;

        public bool IsPurchased(string nodeId)
        {
            return !string.IsNullOrEmpty(nodeId) && purchased.Contains(nodeId);
        }

        /// <summary>
        /// Restores purchased nodes from save data without spending points. Multi-pass so
        /// enhancements restore even when they precede their parent unlock in the list;
        /// ids unknown to this tree are skipped (e.g. a save from another class).
        /// Raises OnChanged once when anything was added. Returns the number restored.
        /// </summary>
        public int LoadPurchased(IEnumerable<string> nodeIds)
        {
            if (tree == null || nodeIds == null)
            {
                return 0;
            }

            var pending = new List<string>(nodeIds);
            int added = 0;
            bool progressed = true;
            while (progressed && pending.Count > 0)
            {
                progressed = false;
                for (int i = pending.Count - 1; i >= 0; i--)
                {
                    string nodeId = pending[i];
                    if (IsPurchased(nodeId))
                    {
                        pending.RemoveAt(i);
                        continue;
                    }
                    // int.MaxValue skips only the affordability check; existence and
                    // dependency rules still apply, which is what makes multi-pass work.
                    if (CanPurchase(nodeId, int.MaxValue))
                    {
                        purchased.Add(nodeId);
                        added++;
                        progressed = true;
                        pending.RemoveAt(i);
                    }
                }
            }

            if (added > 0)
            {
                OnChanged?.Invoke();
            }
            return added;
        }

        /// <summary>True when the skill's unlock node has been purchased (or was unlocked by default).</summary>
        public bool IsSkillUnlocked(SkillData skill)
        {
            SkillTreeData.SkillNode node = FindNodeForSkill(skill);
            return node != null && IsPurchased(node.NodeId);
        }

        /// <summary>Skill point cost of the node id (unlock or enhancement), or -1 when unknown.</summary>
        public int GetCost(string nodeId)
        {
            SkillTreeData.SkillNode skillNode = FindSkillNode(nodeId);
            if (skillNode != null)
            {
                return skillNode.UnlockCost;
            }

            SkillTreeData.Enhancement enhancement = FindEnhancement(nodeId, out _);
            return enhancement != null ? enhancement.Cost : -1;
        }

        /// <summary>True when the node exists, is not yet purchased, its dependency is met, and the cost is affordable.</summary>
        public bool CanPurchase(string nodeId, int availablePoints)
        {
            if (IsPurchased(nodeId))
            {
                return false;
            }

            SkillTreeData.SkillNode skillNode = FindSkillNode(nodeId);
            if (skillNode != null)
            {
                return skillNode.UnlockCost <= availablePoints;
            }

            SkillTreeData.Enhancement enhancement = FindEnhancement(nodeId, out SkillTreeData.SkillNode parent);
            if (enhancement != null)
            {
                return IsPurchased(parent.NodeId) && enhancement.Cost <= availablePoints;
            }

            return false;
        }

        /// <summary>
        /// Marks the node as purchased. Validates existence, duplication, and dependency, but NOT
        /// affordability - the caller must check CanPurchase and spend the points first.
        /// </summary>
        public bool Purchase(string nodeId)
        {
            // int.MaxValue skips only the affordability part of the validation.
            if (!CanPurchase(nodeId, int.MaxValue))
            {
                return false;
            }

            purchased.Add(nodeId);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>The skill's effective numbers with every purchased enhancement applied.</summary>
        public ResolvedSkill Resolve(SkillData skill)
        {
            ResolvedSkill raw = ResolvedSkill.From(skill);
            SkillTreeData.SkillNode node = FindNodeForSkill(skill);
            if (node == null)
            {
                return raw;
            }

            float damage = raw.Damage;
            float cooldown = raw.Cooldown;
            float range = raw.Range;
            float width = raw.Width;
            float radius = raw.Radius;
            float dashDistance = raw.DashDistance;
            float buffPower = raw.BuffAttackPower;
            float buffDuration = raw.BuffDuration;

            foreach (SkillTreeData.Enhancement enhancement in node.Enhancements)
            {
                if (!IsPurchased(enhancement.NodeId))
                {
                    continue;
                }

                float factor = enhancement.PercentValue / 100f;
                switch (enhancement.Effect)
                {
                    case SkillEnhancementEffect.DamagePercent: damage *= 1f + factor; break;
                    case SkillEnhancementEffect.CooldownReductionPercent: cooldown *= Math.Max(0f, 1f - factor); break;
                    case SkillEnhancementEffect.RangePercent: range *= 1f + factor; break;
                    case SkillEnhancementEffect.WidthPercent: width *= 1f + factor; break;
                    case SkillEnhancementEffect.RadiusPercent: radius *= 1f + factor; break;
                    case SkillEnhancementEffect.DashDistancePercent: dashDistance *= 1f + factor; break;
                    case SkillEnhancementEffect.BuffPowerPercent: buffPower *= 1f + factor; break;
                    case SkillEnhancementEffect.BuffDurationPercent: buffDuration *= 1f + factor; break;
                }
            }

            // Keep a small cooldown floor so stacked reductions can never produce machine-gun skills.
            cooldown = Math.Max(0.05f, cooldown);

            return new ResolvedSkill(skill, damage, raw.DamageMultiplier, cooldown,
                range, width, radius, dashDistance, buffPower, buffDuration);
        }

        private SkillTreeData.SkillNode FindSkillNode(string nodeId)
        {
            if (tree == null || string.IsNullOrEmpty(nodeId))
            {
                return null;
            }

            foreach (SkillTreeData.SkillNode node in tree.Nodes)
            {
                if (node.NodeId == nodeId)
                {
                    return node;
                }
            }
            return null;
        }

        private SkillTreeData.Enhancement FindEnhancement(string nodeId, out SkillTreeData.SkillNode parent)
        {
            parent = null;
            if (tree == null || string.IsNullOrEmpty(nodeId))
            {
                return null;
            }

            foreach (SkillTreeData.SkillNode node in tree.Nodes)
            {
                foreach (SkillTreeData.Enhancement enhancement in node.Enhancements)
                {
                    if (enhancement.NodeId == nodeId)
                    {
                        parent = node;
                        return enhancement;
                    }
                }
            }
            return null;
        }

        private SkillTreeData.SkillNode FindNodeForSkill(SkillData skill)
        {
            if (tree == null || skill == null)
            {
                return null;
            }

            foreach (SkillTreeData.SkillNode node in tree.Nodes)
            {
                if (node.Skill == skill)
                {
                    return node;
                }
            }
            return null;
        }
    }
}
