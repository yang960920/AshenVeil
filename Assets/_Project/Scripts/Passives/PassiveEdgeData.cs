using System;
using UnityEngine;

namespace AshenVeil.Passives
{
    /// <summary>
    /// One undirected connection between two passive nodes. Serializable payload inside
    /// PassiveTreeData. Purchases may travel it in either direction; isCross marks the rare
    /// dashed between-region shortcuts for the UI.
    /// </summary>
    [Serializable]
    public class PassiveEdgeData
    {
        [Tooltip("NodeId of one endpoint.")]
        [SerializeField] private string nodeA;

        [Tooltip("NodeId of the other endpoint.")]
        [SerializeField] private string nodeB;

        [Tooltip("True for a between-region shortcut (rendered dashed by the UI).")]
        [SerializeField] private bool isCross;

        public PassiveEdgeData(string nodeA, string nodeB, bool isCross = false)
        {
            this.nodeA = nodeA;
            this.nodeB = nodeB;
            this.isCross = isCross;
        }

        public string NodeA => nodeA;
        public string NodeB => nodeB;
        public bool IsCross => isCross;
    }
}
