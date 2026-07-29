using UnityEngine;
using AshenVeil.Save;

namespace AshenVeil.World
{
    /// <summary>
    /// Minimal Town &lt;-&gt; Combat scene-flow glue (Docs/12 2026-06-21). There is deliberately NO
    /// player-persistence object: the existing <see cref="SaveSystem"/> is the cross-scene carrier.
    /// <see cref="GoToScene"/> writes the current run to disk, raises a one-shot flag, then loads the
    /// target scene, where <c>ClassSelectUI</c> consumes the flag to auto-restore (ContinueRun) and
    /// skip the class-select screen. The flag is a plain static, so it survives the scene load without
    /// a DontDestroyOnLoad object - avoiding the duplicate Player/HUD/SaveManager/AudioManager risk of
    /// carrying objects across scenes. Each scene stays fully self-contained.
    /// </summary>
    public static class SceneFlow
    {
        /// <summary>
        /// True when the next scene is being entered through an in-game portal mid-run, so it should
        /// auto-restore from the save and skip class select. False on a cold launch into Town.
        /// Reset on every Play start so a leftover value can never auto-skip the first class select
        /// (covers projects that disable domain reload).
        /// </summary>
        public static bool EnteredViaPortal;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            EnteredViaPortal = false;
        }

        /// <summary>
        /// Persists the current run (when a session is active) and travels to
        /// <paramref name="sceneName"/> through the dedicated loading scene (LoadingTransition /
        /// 99_Loading). The destination's ClassSelectUI restores from that save, so class/level/XP/
        /// skills/inventory/equipment and boss-clear/gate progress all carry across the transition.
        /// The 99_Loading stopover never consumes EnteredViaPortal - only the destination's
        /// ClassSelectUI does. Saving happens exactly once per transition, and a failed start
        /// (invalid destination, duplicate request) leaves neither the flag nor the transition
        /// guard raised.
        /// </summary>
        public static void GoToScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("SceneFlow.GoToScene called with an empty scene name; ignoring.");
                return;
            }

            if (LoadingTransition.IsTransitioning)
            {
                return; // a transition is already in flight (double portal collider / repeated E)
            }

            if (!LoadingTransition.IsSceneLoadable(sceneName))
            {
                Debug.LogError($"SceneFlow.GoToScene: scene '{sceneName}' is not in Build Settings; ignoring.");
                return;
            }

            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (save != null)
            {
                save.SaveNow(); // no-op until a run is active; never writes from the class-select screen
            }

            EnteredViaPortal = true;
            if (!LoadingTransition.BeginTransition(sceneName))
            {
                // The transition refused to start after validation (raced by another request):
                // never leave the one-shot flag armed for a load that will not happen.
                EnteredViaPortal = false;
            }
        }
    }
}
