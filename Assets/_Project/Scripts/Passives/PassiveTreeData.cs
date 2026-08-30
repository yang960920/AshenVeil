using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.Passives
{
    /// <summary>
    /// The whole passive graph for one class: nodes, undirected edges, and the free start nodes
    /// (auto-granted region entries). Purchase state NEVER lives on this asset - it lives in
    /// PassiveTreeModel at runtime and in SaveData.purchasedPassiveIds on disk.
    /// Generated/updated by AshenVeil > Setup > Build Berserker Passive Tree (PassiveTreeSetupBuilder,
    /// which ports the approved wireframe layout); saved under Assets/_Project/ScriptableObjects/Passives/.
    /// </summary>
    [CreateAssetMenu(fileName = "PassiveTree_", menuName = "AshenVeil/Passive Tree", order = 6)]
    public class PassiveTreeData : ScriptableObject
    {
        [Tooltip("Stable tree identity, e.g. berserker. Not shown to the player.")]
        [SerializeField] private string treeKey;

        [Tooltip("Every node of the graph. Filled by the builder; do not edit by hand.")]
        [SerializeField] private List<PassiveNodeData> nodes = new List<PassiveNodeData>();

        [Tooltip("Every connection of the graph. Filled by the builder; do not edit by hand.")]
        [SerializeField] private List<PassiveEdgeData> edges = new List<PassiveEdgeData>();

        [Tooltip("NodeIds granted for free at run start (the three region entry nodes).")]
        [SerializeField] private List<string> startNodeIds = new List<string>();

        public string TreeKey => treeKey;
        public IReadOnlyList<PassiveNodeData> Nodes => nodes;
        public IReadOnlyList<PassiveEdgeData> Edges => edges;
        public IReadOnlyList<string> StartNodeIds => startNodeIds;

        /// <summary>Linear scan resolve; models build their own dictionary for hot paths.</summary>
        public PassiveNodeData FindNode(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId))
            {
                return null;
            }
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] != null && nodes[i].NodeId == nodeId)
                {
                    return nodes[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Replaces the whole graph. Editor builder / test use ONLY - never call from gameplay
        /// code (node ids are save identity and must stay stable).
        /// </summary>
        public void SetGraph(string newTreeKey, List<PassiveNodeData> newNodes,
            List<PassiveEdgeData> newEdges, List<string> newStartNodeIds)
        {
            treeKey = newTreeKey;
            nodes = newNodes ?? new List<PassiveNodeData>();
            edges = newEdges ?? new List<PassiveEdgeData>();
            startNodeIds = newStartNodeIds ?? new List<string>();
        }

        /// <summary>
        /// Structural validation used by OnValidate and EditMode tests: duplicate/empty node ids,
        /// dangling or self-loop edges, missing start nodes, negative costs, and nodes that can
        /// never be reached from the start set. Returns human-readable problem strings.
        /// </summary>
        public List<string> Validate()
        {
            var problems = new List<string>();
            var byId = new Dictionary<string, PassiveNodeData>();

            foreach (PassiveNodeData node in nodes)
            {
                if (node == null || string.IsNullOrEmpty(node.NodeId))
                {
                    problems.Add("A node has a null/empty nodeId.");
                    continue;
                }
                if (byId.ContainsKey(node.NodeId))
                {
                    problems.Add($"Duplicate nodeId '{node.NodeId}'.");
                    continue;
                }
                if (node.Cost < 0)
                {
                    problems.Add($"Node '{node.NodeId}' has a negative cost.");
                }
                byId.Add(node.NodeId, node);
            }

            var adjacency = new Dictionary<string, List<string>>();
            foreach (PassiveEdgeData edge in edges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.NodeA) || string.IsNullOrEmpty(edge.NodeB))
                {
                    problems.Add("An edge has a null/empty endpoint.");
                    continue;
                }
                if (edge.NodeA == edge.NodeB)
                {
                    problems.Add($"Edge '{edge.NodeA}' loops onto itself.");
                    continue;
                }
                if (!byId.ContainsKey(edge.NodeA) || !byId.ContainsKey(edge.NodeB))
                {
                    problems.Add($"Edge '{edge.NodeA}' - '{edge.NodeB}' references a missing node.");
                    continue;
                }
                Link(adjacency, edge.NodeA, edge.NodeB);
                Link(adjacency, edge.NodeB, edge.NodeA);
            }

            var reachable = new HashSet<string>();
            var frontier = new Queue<string>();
            foreach (string startId in startNodeIds)
            {
                if (string.IsNullOrEmpty(startId) || !byId.ContainsKey(startId))
                {
                    problems.Add($"Start node '{startId}' does not exist in the node list.");
                    continue;
                }
                if (reachable.Add(startId))
                {
                    frontier.Enqueue(startId);
                }
            }

            while (frontier.Count > 0)
            {
                string current = frontier.Dequeue();
                if (!adjacency.TryGetValue(current, out List<string> neighbors))
                {
                    continue;
                }
                foreach (string neighbor in neighbors)
                {
                    if (reachable.Add(neighbor))
                    {
                        frontier.Enqueue(neighbor);
                    }
                }
            }

            if (startNodeIds.Count > 0)
            {
                foreach (string nodeId in byId.Keys)
                {
                    if (!reachable.Contains(nodeId))
                    {
                        problems.Add($"Node '{nodeId}' is unreachable from the start nodes.");
                    }
                }
            }

            return problems;
        }

        private static void Link(Dictionary<string, List<string>> adjacency, string from, string to)
        {
            if (!adjacency.TryGetValue(from, out List<string> list))
            {
                list = new List<string>();
                adjacency.Add(from, list);
            }
            list.Add(to);
        }

        // Surfaces graph corruption in the editor the moment the asset changes.
        private void OnValidate()
        {
            if (nodes.Count == 0)
            {
                return; // freshly created, builder not run yet
            }
            foreach (string problem in Validate())
            {
                Debug.LogWarning($"PassiveTreeData '{name}': {problem}", this);
            }
        }
    }
}
