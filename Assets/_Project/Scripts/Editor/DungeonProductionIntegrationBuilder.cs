using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using AshenVeil.Boss;
using AshenVeil.Enemy;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Promotes the owner-approved ruin-cave candidate into the production dungeon while keeping
    /// the production scene path and .meta GUID stable. The candidate remains the authored source;
    /// production receives the final HUD, inventory comparison, passive and rune integration.
    /// </summary>
    public static class DungeonProductionIntegrationBuilder
    {
        private const string CandidateScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts_HUDCandidate.unity";
        private const string ProductionScenePath =
            "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";

        [MenuItem("AshenVeil/Setup/Promote Approved Dungeon Candidate To Production")]
        public static void PromoteApprovedCandidate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Dungeon promotion must run in Edit Mode.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CandidateScenePath) == null
                || AssetDatabase.LoadAssetAtPath<SceneAsset>(ProductionScenePath) == null)
            {
                Debug.LogError("Both candidate and production dungeon scene assets are required.");
                return;
            }

            string productionGuid = AssetDatabase.AssetPathToGUID(ProductionScenePath);

            // Rebuild the candidate from its approved eight-section layout, then apply the HUD
            // art pass before copying its serialized scene contents into the stable production path.
            DungeonRuinCaveCandidateBuilder.Build();
            DungeonHudCandidateBuilder.BuildDungeonHudCandidate();
            AssetDatabase.SaveAssets();

            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            if (string.IsNullOrEmpty(projectRoot))
            {
                Debug.LogError("Could not resolve the Unity project root; production was not replaced.");
                return;
            }

            string candidateAbsolute = Path.Combine(projectRoot,
                CandidateScenePath.Replace('/', Path.DirectorySeparatorChar));
            string productionAbsolute = Path.Combine(projectRoot,
                ProductionScenePath.Replace('/', Path.DirectorySeparatorChar));
            File.Copy(candidateAbsolute, productionAbsolute, overwrite: true);
            AssetDatabase.ImportAsset(ProductionScenePath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

            if (AssetDatabase.AssetPathToGUID(ProductionScenePath) != productionGuid)
            {
                Debug.LogError("Production scene GUID changed during promotion. Stop and restore its .meta file.");
                return;
            }

            // These builders deliberately target the stable production path. They preserve the
            // promoted dungeon geometry while layering the latest equipment comparison and
            // passive/rune windows over the approved HUD candidate.
            InventoryWindowBuilder.BuildInventoryWindowLayout();
            PassiveRuneWindowBuilder.BuildAll();

            Scene production = EditorSceneManager.OpenScene(ProductionScenePath, OpenSceneMode.Single);
            if (!ValidateProductionScene(production))
            {
                Debug.LogError("Dungeon promotion completed with missing required integration objects. "
                    + "Review the preceding errors before entering Play Mode.");
                return;
            }

            EditorSceneManager.MarkSceneDirty(production);
            EditorSceneManager.SaveScene(production, ProductionScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Approved expanded dungeon promoted to production with staged encounters, "
                + "Veilwarden, boss-clear portal placeholder, HUD, inventory comparison, passive tree "
                + "and rune window. Production scene path/GUID and Build Settings routing were preserved.");
        }

        private static bool ValidateProductionScene(Scene scene)
        {
            bool valid = true;
            valid &= Require(scene, "DungeonArt_RuinCaveVerticalSlice");
            valid &= Require(scene, "BossSpawnAnchor");
            valid &= Require(scene, "Portal_To_Town");
            valid &= Require(scene, "Portal_NextRegion");
            valid &= Require(scene, "ASHENVEIL_HUD_Rework");
            valid &= Require(scene, "CharacterPanel");
            valid &= Require(scene, "PassiveTree_Canvas");
            valid &= Require(scene, "Rune_Canvas");

            if (FindComponent<BossController>(scene) == null)
            {
                Debug.LogError("Production dungeon has no BossController.");
                valid = false;
            }
            if (FindComponent<BossClearPortal>(scene) == null)
            {
                Debug.LogError("Production dungeon has no BossClearPortal.");
                valid = false;
            }
            if (FindComponents<EnemySpawner>(scene).Length < 14)
            {
                Debug.LogError("Production dungeon has fewer than fourteen authored encounter spawners.");
                valid = false;
            }
            if (FindComponent<InventoryPanelUI>(scene) == null
                || FindComponent<EquipmentPanelUI>(scene) == null)
            {
                Debug.LogError("Production dungeon inventory/equipment UI references are missing.");
                valid = false;
            }
            return valid;
        }

        private static bool Require(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (FindRecursive(root.transform, name) != null)
                {
                    return true;
                }
            }
            Debug.LogError($"Production dungeon is missing required object '{name}'.");
            return false;
        }

        private static T FindComponent<T>(Scene scene) where T : Component
        {
            T[] components = FindComponents<T>(scene);
            return components.Length > 0 ? components[0] : null;
        }

        private static T[] FindComponents<T>(Scene scene) where T : Component
        {
            var components = new System.Collections.Generic.List<T>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                components.AddRange(root.GetComponentsInChildren<T>(includeInactive: true));
            }
            return components.ToArray();
        }

        private static Transform FindRecursive(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindRecursive(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
