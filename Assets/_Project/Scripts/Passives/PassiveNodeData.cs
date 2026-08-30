using System;
using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.Passives
{
    /// <summary>Visual/cost tier of a passive node. Append only; serialized.</summary>
    public enum PassiveNodeKind
    {
        Small = 0,
        Major = 1,
        Keystone = 2
    }

    /// <summary>
    /// One node of the passive graph. Serializable payload inside PassiveTreeData (never a
    /// standalone asset). The nodeId is the save identity - stable forever once shipped.
    /// Constructed by PassiveTreeGenerator/the editor builder; runtime code only reads it.
    /// </summary>
    [Serializable]
    public class PassiveNodeData
    {
        [Tooltip("Stable unique id used by save data, e.g. berserker.passive.ember.b0.n03. NEVER change after release.")]
        [SerializeField] private string nodeId;

        [Tooltip("Localization key for the node name, e.g. passive.berserker.ember.b0_n03. Never visible text.")]
        [SerializeField] private string nameKey;

        [Tooltip("Node tier: Small (single small stat), Major (combo/large), Keystone (upside + downside).")]
        [SerializeField] private PassiveNodeKind kind;

        [Tooltip("Region grouping key (ember / iron / pursuit for the Berserker tree).")]
        [SerializeField] private string regionKey;

        [Tooltip("Passive point cost. Demo rule: 1 for every purchasable node, 0 for free start nodes.")]
        [SerializeField] private int cost = 1;

        [Tooltip("Layout position in design-space units (matches the approved wireframe coordinates; +Y is down).")]
        [SerializeField] private Vector2 position;

        [Tooltip("Stat effects granted while this node is owned. Empty on region entry nodes.")]
        [SerializeField] private List<PassiveStatModifier> effects = new List<PassiveStatModifier>();

        public PassiveNodeData(string nodeId, string nameKey, PassiveNodeKind kind, string regionKey,
            int cost, Vector2 position, List<PassiveStatModifier> effects)
        {
            this.nodeId = nodeId;
            this.nameKey = nameKey;
            this.kind = kind;
            this.regionKey = regionKey;
            this.cost = cost;
            this.position = position;
            this.effects = effects ?? new List<PassiveStatModifier>();
        }

        public string NodeId => nodeId;
        public string NameKey => nameKey;
        public PassiveNodeKind Kind => kind;
        public string RegionKey => regionKey;
        public int Cost => cost;
        public Vector2 Position => position;
        public IReadOnlyList<PassiveStatModifier> Effects => effects;
    }
}
