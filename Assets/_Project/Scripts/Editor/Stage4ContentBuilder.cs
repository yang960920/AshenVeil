using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;
using AshenVeil.Loot;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Applies stage-4 runtime references without rebuilding gameplay scenes: enemy tier
    /// profiles, the hidden-rune world prefab, common/boss LootDropper catalogs, Q/R Animator
    /// speed parameters, and the Berserker-only character-create catalog.
    /// </summary>
    public static class Stage4ContentBuilder
    {
        private const string ProfilesRoot = "Assets/_Project/ScriptableObjects/Balance/DropProfiles";
        private const string EnemiesRoot = "Assets/_Project/ScriptableObjects/Enemies";
        private const string SaveRegistryPath = "Assets/_Project/ScriptableObjects/SaveRegistry.asset";
        private const string RuneDropPath = "Assets/_Project/Prefabs/Items/RuneDrop.prefab";
        private const string AnimatorPath = "Assets/_Project/Animation/Berserker/Berserker_Locomotion.controller";

        [MenuItem("AshenVeil/Setup/Apply Stage 4 Rune Drops And Demo Scope")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stage 4 content setup must run in Edit Mode.");
                return;
            }

            SaveRegistry registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(SaveRegistryPath);
            if (registry == null)
            {
                Debug.LogError($"SaveRegistry not found at {SaveRegistryPath}; run Build Save System first.");
                return;
            }

            RuneDrop runeDrop = BuildRuneDropPrefab();
            if (runeDrop == null)
            {
                return;
            }

            Dictionary<string, DropProfileData> profiles = LoadProfiles();
            if (profiles.Count != 5)
            {
                Debug.LogError("All five DropProfile assets are required; run Build Berserker Runes And Drop Profiles first.");
                return;
            }

            ApplyEnemyProfile("EnemyData_HollowThrall", profiles["EarlyNormal"]);
            ApplyEnemyProfile("EnemyData_RotHound", profiles["EarlyNormal"]);
            ApplyEnemyProfile("EnemyData_BoneArcher", profiles["MidNormal"]);
            ApplyEnemyProfile("EnemyData_EmberCrawler", profiles["MidNormal"]);
            ApplyEnemyProfile("EnemyData_AshCaster", profiles["LateNormal"]);
            ApplyEnemyProfile("EnemyData_GraveBrute", profiles["LateNormal"]);
            ApplyEnemyProfile("EnemyData_CursedCaptain", profiles["Elite"]);
            ApplyEnemyProfile("EnemyData_BurningWarden", profiles["Elite"]);

            ConfigureDropperPrefab("Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab",
                registry, runeDrop, profiles["EarlyNormal"]);
            ConfigureDropperPrefab("Assets/_Project/Prefabs/Enemies/Enemy_HollowThrall.prefab",
                registry, runeDrop, profiles["EarlyNormal"]);
            ConfigureDropperPrefab("Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab",
                registry, runeDrop, profiles["Boss"]);

            ConfigureAnimator();
            CharacterCreateClassCatalog catalog = CharacterCreateSceneBuilder.EnsureCatalog();
            if (catalog == null)
            {
                Debug.LogError("Berserker-only character catalog could not be refreshed.");
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Stage 4 content applied: 8 enemy profile mappings, boss profile, independent " +
                "equipment/rune drops, RuneDrop prefab, Q/R timing parameters, and Berserker-only catalog.");
        }

        private static Dictionary<string, DropProfileData> LoadProfiles()
        {
            var result = new Dictionary<string, DropProfileData>();
            foreach (string key in new[] { "EarlyNormal", "MidNormal", "LateNormal", "Elite", "Boss" })
            {
                DropProfileData profile = AssetDatabase.LoadAssetAtPath<DropProfileData>(
                    $"{ProfilesRoot}/DropProfile_{key}.asset");
                if (profile != null)
                {
                    result[key] = profile;
                }
            }
            return result;
        }

        private static void ApplyEnemyProfile(string assetName, DropProfileData profile)
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>($"{EnemiesRoot}/{assetName}.asset");
            if (data == null)
            {
                Debug.LogError($"Enemy data missing: {assetName}");
                return;
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("dropProfile").objectReferenceValue = profile;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
        }

        private static RuneDrop BuildRuneDropPrefab()
        {
            GameObject root = new GameObject("RuneDrop");
            try
            {
                root.transform.localScale = Vector3.one;
                SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 6;
                CircleCollider2D trigger = root.AddComponent<CircleCollider2D>();
                trigger.isTrigger = true;
                trigger.radius = 0.42f;
                RuneDrop drop = root.AddComponent<RuneDrop>();

                var serialized = new SerializedObject(drop);
                serialized.FindProperty("spriteRenderer").objectReferenceValue = renderer;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, RuneDropPath);
                return prefab != null ? prefab.GetComponent<RuneDrop>() : null;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void ConfigureDropperPrefab(string path, SaveRegistry registry,
            RuneDrop runeDrop, DropProfileData directProfile)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                LootDropper dropper = root.GetComponent<LootDropper>();
                if (dropper == null)
                {
                    Debug.LogError($"LootDropper missing on prefab: {path}");
                    return;
                }

                var serialized = new SerializedObject(dropper);
                serialized.FindProperty("registry").objectReferenceValue = registry;
                serialized.FindProperty("runeDropPrefab").objectReferenceValue = runeDrop;
                serialized.FindProperty("dropProfile").objectReferenceValue = directProfile;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ConfigureAnimator()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorPath);
            if (controller == null)
            {
                Debug.LogError($"Berserker AnimatorController missing: {AnimatorPath}");
                return;
            }

            EnsureFloatParameter(controller, "QSkillSpeed");
            EnsureFloatParameter(controller, "RSkillSpeed");
            foreach (AnimatorControllerLayer layer in controller.layers)
            {
                ConfigureStateRecursive(layer.stateMachine, "QSkill", "QSkillSpeed");
                ConfigureStateRecursive(layer.stateMachine, "RSkill", "RSkillSpeed");
            }
            EditorUtility.SetDirty(controller);
        }

        private static void EnsureFloatParameter(AnimatorController controller, string name)
        {
            foreach (AnimatorControllerParameter parameter in controller.parameters)
            {
                if (parameter.name == name)
                {
                    return;
                }
            }
            controller.AddParameter(new AnimatorControllerParameter
            {
                name = name,
                type = AnimatorControllerParameterType.Float,
                defaultFloat = 1f
            });
        }

        private static void ConfigureStateRecursive(AnimatorStateMachine machine, string stateName,
            string speedParameter)
        {
            foreach (ChildAnimatorState child in machine.states)
            {
                if (child.state != null && child.state.name == stateName)
                {
                    child.state.speedParameterActive = true;
                    child.state.speedParameter = speedParameter;
                    EditorUtility.SetDirty(child.state);
                }
            }
            foreach (ChildAnimatorStateMachine child in machine.stateMachines)
            {
                ConfigureStateRecursive(child.stateMachine, stateName, speedParameter);
            }
        }
    }
}
