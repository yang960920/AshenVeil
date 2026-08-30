using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Items;
using AshenVeil.Player;
using AshenVeil.Runes;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click save system wiring per the Docs/12 save-scope decision.
    /// Menu: AshenVeil > Setup > Build Save System.
    /// (1) Creates/refreshes SaveRegistry.asset by scanning every PlayerClassData and ItemData
    /// under ScriptableObjects (sorted by name for stable diffs, with duplicate-id warnings),
    /// (2) creates the SaveManager GameObject with a wired SaveSystem,
    /// (3) adds the Continue button to the existing ClassSelectPanel and wires ClassSelectUI.
    /// Idempotent: the registry refreshes in place, the manager and button are reused.
    /// Run AFTER Build Demo Flow UI; re-run whenever items or classes are added.
    /// </summary>
    public static class SaveSetupBuilder
    {
        private const string RegistryPath = "Assets/_Project/ScriptableObjects/SaveRegistry.asset";
        private const string ScanRoot = "Assets/_Project/ScriptableObjects";
        private const string ManagerName = "SaveManager";
        private const string ContinueButtonName = "ContinueSavedButton";

        /// <summary>
        /// Registry-only refresh (classes/items/runes) for data-stage work: touches NO scene
        /// objects, so it is safe to run regardless of which scene is open. Use the full
        /// Build Save System when the SaveManager/Continue-button wiring also needs a pass.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Refresh Save Registry Only")]
        public static void RefreshRegistryOnly()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Refresh Save Registry Only must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureRegistry();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("AshenVeil/Setup/Build Save System")]
        public static void BuildSaveSystem()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Save System must run in Edit Mode, not Play Mode.");
                return;
            }

            SaveRegistry registry = EnsureRegistry();
            SaveSystem saveSystem = EnsureSaveManager(registry);
            WireContinueButton(saveSystem);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("AshenVeil save system built (registry refreshed, SaveManager wired, Continue button added). Save the scene (Ctrl+S) to keep it.");
        }

        /// <summary>Creates the registry asset if missing and refreshes its class/item lists from the project.</summary>
        private static SaveRegistry EnsureRegistry()
        {
            SaveRegistry registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(RegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<SaveRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryPath);
            }

            List<PlayerClassData> classes = LoadAll<PlayerClassData>("t:PlayerClassData");
            List<ItemData> items = LoadAll<ItemData>("t:ItemData");
            List<SkillRuneData> runes = LoadAll<SkillRuneData>("t:SkillRuneData");

            WarnOnBadIds(items.Select(i => (i.name, i.ItemId)), "ItemData", "Item Id");
            WarnOnBadIds(classes.Select(c => (c.name, c.ClassNameKey)), "PlayerClassData", "Class Name Key");
            WarnOnBadIds(runes.Select(r => (r.name, r.RuneId)), "SkillRuneData", "Rune Id");

            var serialized = new SerializedObject(registry);
            FillList(serialized.FindProperty("classes"), classes.Cast<Object>().ToList());
            FillList(serialized.FindProperty("items"), items.Cast<Object>().ToList());
            FillList(serialized.FindProperty("runes"), runes.Cast<Object>().ToList());
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(registry);

            Debug.Log($"SaveRegistry refreshed: {classes.Count} classes, {items.Count} items, {runes.Count} runes.");
            return registry;
        }

        private static List<T> LoadAll<T>(string filter) where T : Object
        {
            return AssetDatabase.FindAssets(filter, new[] { ScanRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(asset => asset != null)
                .OrderBy(asset => asset.name, System.StringComparer.Ordinal)
                .ToList();
        }

        private static void WarnOnBadIds(IEnumerable<(string assetName, string id)> entries, string assetType, string fieldLabel)
        {
            var seen = new Dictionary<string, string>();
            foreach ((string assetName, string id) in entries)
            {
                if (string.IsNullOrEmpty(id))
                {
                    Debug.LogWarning($"{assetType} '{assetName}' has an empty {fieldLabel}; it cannot be saved/loaded.");
                    continue;
                }
                if (seen.TryGetValue(id, out string firstOwner))
                {
                    Debug.LogWarning($"{assetType} '{assetName}' duplicates {fieldLabel} '{id}' (also on '{firstOwner}'); loads will resolve the first match.");
                    continue;
                }
                seen.Add(id, assetName);
            }
        }

        private static void FillList(SerializedProperty listProperty, List<Object> values)
        {
            listProperty.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++)
            {
                listProperty.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        /// <summary>Finds or creates the SaveManager scene object and wires its references.</summary>
        private static SaveSystem EnsureSaveManager(SaveRegistry registry)
        {
            SaveSystem saveSystem = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (saveSystem == null)
            {
                var managerGo = new GameObject(ManagerName, typeof(SaveSystem));
                saveSystem = managerGo.GetComponent<SaveSystem>();
            }

            var serialized = new SerializedObject(saveSystem);
            UiSetupBuilder.SetReference(serialized, "registry", registry);

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                UiSetupBuilder.SetReference(serialized, "player", player.GetComponent<PlayerController>());
            }
            else
            {
                Debug.LogWarning("No GameObject tagged 'Player' found; SaveSystem will resolve it at runtime.");
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return saveSystem;
        }

        /// <summary>Adds the Continue button to the class select panel and wires ClassSelectUI.</summary>
        private static void WireContinueButton(SaveSystem saveSystem)
        {
            GameObject panelRoot = GameObject.Find("ClassSelectPanel");
            ClassSelectUI classSelect = panelRoot != null ? panelRoot.GetComponent<ClassSelectUI>() : null;
            Transform panel = panelRoot != null ? panelRoot.transform.Find("Panel") : null;
            if (classSelect == null || panel == null)
            {
                Debug.LogWarning("ClassSelectPanel not found. Run AshenVeil > Setup > Build Demo Flow UI first, then re-run Build Save System for the Continue button.");
                return;
            }

            Button continueButton;
            TextMeshProUGUI continueLabel;
            Transform existing = panel.Find(ContinueButtonName);
            if (existing != null)
            {
                continueButton = existing.GetComponent<Button>();
                continueLabel = existing.GetComponentInChildren<TextMeshProUGUI>();
            }
            else
            {
                // Centered between the class buttons row (-20) and the controls text (-160).
                continueButton = UiSetupBuilder.CreateMenuButton(panel, ContinueButtonName,
                    new Vector2(0f, -90f), new Vector2(220f, 48f), out continueLabel);
                continueButton.GetComponent<Image>().color = new Color(0.18f, 0.32f, 0.22f, 1f);
            }

            var serialized = new SerializedObject(classSelect);
            UiSetupBuilder.SetReference(serialized, "saveSystem", saveSystem);
            UiSetupBuilder.SetReference(serialized, "continueButton", continueButton);
            UiSetupBuilder.SetReference(serialized, "continueLabel", continueLabel);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
