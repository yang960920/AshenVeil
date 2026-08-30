using UnityEditor;
using UnityEngine;
using AshenVeil.Player;
using AshenVeil.Progression;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Wires the development-only live-run recorder required for the owner's final two-hour
    /// playtest. It changes no combat, XP, drop, or scene balance values.
    /// </summary>
    public static class Stage5ValidationBuilder
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";

        [MenuItem("AshenVeil/Setup/Apply Stage 5 Telemetry")]
        public static void ApplyTelemetry()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Apply Stage 5 Telemetry must run in Edit Mode.");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                PlayerController player = root.GetComponent<PlayerController>();
                if (player == null)
                {
                    Debug.LogError($"PlayerController missing on {PlayerPrefabPath}.");
                    return;
                }

                RunTelemetryRecorder recorder = root.GetComponent<RunTelemetryRecorder>();
                if (recorder == null)
                {
                    recorder = root.AddComponent<RunTelemetryRecorder>();
                }

                var serialized = new SerializedObject(recorder);
                serialized.FindProperty("player").objectReferenceValue = player;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Stage 5 telemetry applied. During the final Play Mode run, select the " +
                "Player's RunTelemetryRecorder component and use 'Dump Run Telemetry Report'.");
        }
    }
}
