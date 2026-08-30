using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using AshenVeil.Passives;
using AshenVeil.Player;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click berserker passive graph wiring (plan stage 1).
    /// Menu: AshenVeil > Setup > Build Berserker Passive Tree.
    /// (1) Creates/refreshes PassiveTree_AshboundBerserker.asset from the deterministic
    /// PassiveTreeGenerator (node ids are stable, so re-running never breaks saves),
    /// (2) links it into Class_AshboundBerserker.passiveTree,
    /// (3) adds the PlayerPassiveTree and PlayerRunes components to Player.prefab (idempotent).
    /// Re-run after changing the generator; validation problems are logged as errors.
    /// </summary>
    public static class PassiveTreeSetupBuilder
    {
        private const string PassivesFolder = "Assets/_Project/ScriptableObjects/Passives";
        private const string TreeAssetPath = PassivesFolder + "/PassiveTree_AshboundBerserker.asset";
        private const string ClassAssetPath = "Assets/_Project/ScriptableObjects/Characters/Class_AshboundBerserker.asset";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";

        [MenuItem("AshenVeil/Setup/Build Berserker Passive Tree")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Berserker Passive Tree must run in Edit Mode, not Play Mode.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(PassivesFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Passives");
            }

            PassiveTreeData tree = AssetDatabase.LoadAssetAtPath<PassiveTreeData>(TreeAssetPath);
            if (tree == null)
            {
                tree = ScriptableObject.CreateInstance<PassiveTreeData>();
                AssetDatabase.CreateAsset(tree, TreeAssetPath);
            }

            PassiveTreeGenerator.Generate(out List<PassiveNodeData> nodes,
                out List<PassiveEdgeData> edges, out List<string> startIds);
            tree.SetGraph(PassiveTreeGenerator.TreeKey, nodes, edges, startIds);
            EditorUtility.SetDirty(tree);

            List<string> problems = tree.Validate();
            foreach (string problem in problems)
            {
                Debug.LogError($"PassiveTree_AshboundBerserker: {problem}", tree);
            }

            LinkClassAsset(tree);
            AddPlayerComponents();

            AssetDatabase.SaveAssets();
            Debug.Log($"Berserker passive tree built: {nodes.Count} nodes, {edges.Count} edges, " +
                $"{startIds.Count} start nodes, {problems.Count} validation problems. " +
                "Class asset linked and Player.prefab components ensured.");
        }

        private static void LinkClassAsset(PassiveTreeData tree)
        {
            var classData = AssetDatabase.LoadAssetAtPath<PlayerClassData>(ClassAssetPath);
            if (classData == null)
            {
                Debug.LogWarning($"Class asset not found at {ClassAssetPath}; assign the passive tree manually.");
                return;
            }

            var serialized = new SerializedObject(classData);
            serialized.FindProperty("passiveTree").objectReferenceValue = tree;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(classData);
        }

        private static void AddPlayerComponents()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"Player prefab not found at {PlayerPrefabPath}; add PlayerPassiveTree and PlayerRunes manually.");
                return;
            }

            using (var scope = new PrefabUtility.EditPrefabContentsScope(PlayerPrefabPath))
            {
                GameObject root = scope.prefabContentsRoot;
                bool added = false;
                if (root.GetComponent<PlayerPassiveTree>() == null)
                {
                    root.AddComponent<PlayerPassiveTree>();
                    added = true;
                }
                if (root.GetComponent<PlayerRunes>() == null)
                {
                    root.AddComponent<PlayerRunes>();
                    added = true;
                }
                if (added)
                {
                    Debug.Log("Player.prefab: PlayerPassiveTree/PlayerRunes components added.");
                }
            }
        }
    }
}
