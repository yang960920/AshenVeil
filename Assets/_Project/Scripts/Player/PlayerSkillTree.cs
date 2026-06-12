using System;
using UnityEngine;
using AshenVeil.Progression;
using AshenVeil.Skills;

namespace AshenVeil.Player
{
    /// <summary>
    /// MonoBehaviour wrapper around <see cref="SkillTreeModel"/>: the player's purchased skill
    /// nodes. Coordinates point spending with PlayerProgression so the spend-then-purchase
    /// sequence lives in exactly one place.
    /// Attach to: Player.prefab. Initialized by PlayerController.ApplyClassData with the class tree.
    /// </summary>
    public class PlayerSkillTree : MonoBehaviour
    {
        private SkillTreeModel model;
        private PlayerProgression progression;

        /// <summary>Raised after initialization and after every successful purchase.</summary>
        public event Action OnChanged;

        /// <summary>Underlying model. Null until Initialize has run (or when the class has no tree).</summary>
        public SkillTreeModel Model => model;

        /// <summary>
        /// Injects the class tree and the point source. Called by PlayerController.ApplyClassData,
        /// including again on a runtime class switch - the previous model is unsubscribed and
        /// discarded (purchases reset, which is correct at game start).
        /// </summary>
        public void Initialize(SkillTreeData tree, PlayerProgression pointSource)
        {
            if (model != null)
            {
                model.OnChanged -= HandleModelChanged;
            }

            progression = pointSource;
            model = tree != null ? new SkillTreeModel(tree) : null;
            if (model != null)
            {
                model.OnChanged += HandleModelChanged;
            }
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Spends the node's cost and purchases it. Returns false (and spends nothing) when the
        /// node is unknown, already purchased, its skill dependency is unmet, or points are short.
        /// </summary>
        public bool TryPurchase(string nodeId)
        {
            if (model == null || progression == null)
            {
                return false;
            }

            if (!model.CanPurchase(nodeId, progression.SkillPoints))
            {
                return false;
            }

            int cost = model.GetCost(nodeId);
            if (!progression.Model.TrySpendSkillPoints(cost))
            {
                return false;
            }

            return model.Purchase(nodeId);
        }

        /// <summary>Purchased node ids for save capture. Empty when no tree is initialized.</summary>
        public System.Collections.Generic.IReadOnlyCollection<string> PurchasedNodeIds =>
            model != null ? model.PurchasedNodeIds : Array.Empty<string>();

        /// <summary>Restores purchased nodes from save data (no point spending). No-op without a tree.</summary>
        public void LoadPurchased(System.Collections.Generic.IEnumerable<string> nodeIds)
        {
            model?.LoadPurchased(nodeIds);
        }

        /// <summary>True when the skill is usable (its unlock node purchased or unlocked by default).</summary>
        public bool IsUnlocked(SkillData skill)
        {
            return model != null && model.IsSkillUnlocked(skill);
        }

        /// <summary>Effective skill numbers (base + purchased enhancements). Falls back to raw values without a tree.</summary>
        public ResolvedSkill Resolve(SkillData skill)
        {
            return model != null ? model.Resolve(skill) : ResolvedSkill.From(skill);
        }

        /// <summary>The tree skill at the given node index, or null. Index 0 is the basic attack.</summary>
        public SkillData GetSkillAt(int nodeIndex)
        {
            if (model == null || model.Tree == null)
            {
                return null;
            }

            var nodes = model.Tree.Nodes;
            return nodeIndex >= 0 && nodeIndex < nodes.Count ? nodes[nodeIndex].Skill : null;
        }

        private void HandleModelChanged()
        {
            OnChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (model != null)
            {
                model.OnChanged -= HandleModelChanged;
            }
        }
    }
}
