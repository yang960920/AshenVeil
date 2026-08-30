using System;
using System.Collections.Generic;

namespace AshenVeil.Passives
{
    /// <summary>
    /// Plain C# purchase state and rules for one PassiveTreeData:
    /// - start nodes are granted free at construction (never purchased, never saved)
    /// - a node can be bought only when connected to an owned node and affordable
    /// - points are DERIVED, never stored: available = (level - 1) - spent cost sum,
    ///   which is what makes old saves safe (recalculation instead of trusting a counter)
    /// - the free full reset returns every spent point by construction
    /// Unity-free logic so EditMode tests and save restore cover it directly; the
    /// PlayerPassiveTree MonoBehaviour wraps it on the Player.
    /// </summary>
    public class PassiveTreeModel
    {
        private readonly PassiveTreeData tree;
        private readonly Dictionary<string, PassiveNodeData> nodesById = new Dictionary<string, PassiveNodeData>();
        private readonly Dictionary<string, List<string>> adjacency = new Dictionary<string, List<string>>();
        private readonly HashSet<string> owned = new HashSet<string>();
        private readonly HashSet<string> autoGranted = new HashSet<string>();
        private int spentPoints;

        /// <summary>Raised after any ownership change (purchase, reset, restore).</summary>
        public event Action OnChanged;

        public PassiveTreeData Tree => tree;

        /// <summary>Total point cost of every purchased (non-free) node.</summary>
        public int SpentPoints => spentPoints;

        public PassiveTreeModel(PassiveTreeData tree)
        {
            this.tree = tree;
            if (tree == null)
            {
                return;
            }

            foreach (PassiveNodeData node in tree.Nodes)
            {
                if (node != null && !string.IsNullOrEmpty(node.NodeId) && !nodesById.ContainsKey(node.NodeId))
                {
                    nodesById.Add(node.NodeId, node);
                }
            }

            foreach (PassiveEdgeData edge in tree.Edges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.NodeA) || string.IsNullOrEmpty(edge.NodeB)
                    || !nodesById.ContainsKey(edge.NodeA) || !nodesById.ContainsKey(edge.NodeB))
                {
                    continue;
                }
                Link(edge.NodeA, edge.NodeB);
                Link(edge.NodeB, edge.NodeA);
            }

            foreach (string startId in tree.StartNodeIds)
            {
                if (!string.IsNullOrEmpty(startId) && nodesById.ContainsKey(startId) && owned.Add(startId))
                {
                    autoGranted.Add(startId);
                }
            }
        }

        private void Link(string from, string to)
        {
            if (!adjacency.TryGetValue(from, out List<string> list))
            {
                list = new List<string>();
                adjacency.Add(from, list);
            }
            list.Add(to);
        }

        public bool IsOwned(string nodeId)
        {
            return !string.IsNullOrEmpty(nodeId) && owned.Contains(nodeId);
        }

        /// <summary>
        /// Unspent points at the given level. Derived, floor 0: the invariant
        /// (level - 1) == available + spent holds through any purchase/reset/load order.
        /// </summary>
        public int GetAvailablePoints(int level)
        {
            return Math.Max(0, Math.Max(1, level) - 1 - spentPoints);
        }

        /// <summary>Point cost of the node, or -1 when unknown.</summary>
        public int GetCost(string nodeId)
        {
            return !string.IsNullOrEmpty(nodeId) && nodesById.TryGetValue(nodeId, out PassiveNodeData node)
                ? node.Cost
                : -1;
        }

        /// <summary>
        /// True when the node exists, is not owned, touches an owned node through an edge,
        /// and its cost fits the unspent points at <paramref name="level"/>.
        /// </summary>
        public bool CanPurchase(string nodeId, int level)
        {
            if (string.IsNullOrEmpty(nodeId) || owned.Contains(nodeId)
                || !nodesById.TryGetValue(nodeId, out PassiveNodeData node))
            {
                return false;
            }
            return IsAdjacentToOwned(nodeId) && node.Cost <= GetAvailablePoints(level);
        }

        /// <summary>Purchases the node, spending its cost. Returns false (changing nothing) when invalid.</summary>
        public bool TryPurchase(string nodeId, int level)
        {
            if (!CanPurchase(nodeId, level))
            {
                return false;
            }

            owned.Add(nodeId);
            spentPoints += nodesById[nodeId].Cost;
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// Free full reset (demo feedback tool): removes every purchased node, keeps the free
        /// start nodes, and returns every spent point (derived, so simply zeroed).
        /// </summary>
        public void ResetAll()
        {
            if (owned.Count == autoGranted.Count && spentPoints == 0)
            {
                return;
            }

            owned.Clear();
            foreach (string startId in autoGranted)
            {
                owned.Add(startId);
            }
            spentPoints = 0;
            OnChanged?.Invoke();
        }

        /// <summary>
        /// Restores purchased nodes from save data without affordability checks (points are
        /// re-derived from the restored cost sum). Multi-pass so list order never matters;
        /// ids unknown to this tree or disconnected from the owned set are skipped safely.
        /// Returns the number restored; raises OnChanged once when anything was added.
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
                    if (string.IsNullOrEmpty(nodeId) || owned.Contains(nodeId))
                    {
                        pending.RemoveAt(i);
                        continue;
                    }
                    if (nodesById.TryGetValue(nodeId, out PassiveNodeData node) && IsAdjacentToOwned(nodeId))
                    {
                        owned.Add(nodeId);
                        spentPoints += node.Cost;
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

        /// <summary>Purchased node ids for save capture: excludes the free start nodes, sorted for stable files.</summary>
        public List<string> PurchasedForSave
        {
            get
            {
                var ids = new List<string>();
                foreach (string id in owned)
                {
                    if (!autoGranted.Contains(id))
                    {
                        ids.Add(id);
                    }
                }
                ids.Sort(StringComparer.Ordinal);
                return ids;
            }
        }

        /// <summary>Fills the buffer (cleared first) with every owned node's effects.</summary>
        public void CollectEffects(List<PassiveStatModifier> buffer)
        {
            if (buffer == null)
            {
                return;
            }
            buffer.Clear();
            foreach (string id in owned)
            {
                PassiveNodeData node = nodesById[id];
                for (int i = 0; i < node.Effects.Count; i++)
                {
                    buffer.Add(node.Effects[i]);
                }
            }
        }

        private bool IsAdjacentToOwned(string nodeId)
        {
            if (!adjacency.TryGetValue(nodeId, out List<string> neighbors))
            {
                return false;
            }
            foreach (string neighbor in neighbors)
            {
                if (owned.Contains(neighbor))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
