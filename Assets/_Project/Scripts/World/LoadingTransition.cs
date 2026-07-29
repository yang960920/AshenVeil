using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.World
{
    /// <summary>
    /// Static gate for scene transitions that go through the dedicated loading scene
    /// (99_Loading). Holds the pending destination and a global in-flight guard so button
    /// mashing, double portal Collider2D entries or repeated E presses can never start a
    /// second transition. Deliberately NOT a MonoBehaviour and NOT DontDestroyOnLoad -
    /// plain statics survive scene loads without carrying objects across scenes, matching
    /// the SceneFlow.EnteredViaPortal pattern (Docs/12 2026-06-21). It never touches
    /// SceneFlow.EnteredViaPortal itself: main-menu starts stay portal-flag-false while
    /// portal travel raises the flag in SceneFlow before calling in here.
    /// </summary>
    public static class LoadingTransition
    {
        /// <summary>Scene file name of the dedicated loading scene (Build Index 3).</summary>
        public const string LoadingSceneName = "99_Loading";

        /// <summary>
        /// Destination consumed by LoadingSceneController once 99_Loading is up.
        /// Null whenever no transition is pending.
        /// </summary>
        public static string PendingTargetScene { get; private set; }

        /// <summary>
        /// True from BeginTransition until LoadingSceneController activates the destination
        /// (or aborts). While true every further transition request is ignored.
        /// </summary>
        public static bool IsTransitioning { get; private set; }

        // Reset on every Play start so a leftover pending target or a stuck guard from a
        // previous session can never block or hijack the next one (covers disabled domain
        // reload, like SceneFlow.ResetOnPlay).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            ResetState();
        }

        /// <summary>Clears the pending target and the in-flight guard (also used by tests).</summary>
        public static void ResetState()
        {
            PendingTargetScene = null;
            IsTransitioning = false;
        }

        /// <summary>True when the scene is registered in Build Settings and can be loaded.</summary>
        public static bool IsSceneLoadable(string sceneName)
        {
            return !string.IsNullOrWhiteSpace(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName);
        }

        /// <summary>
        /// Starts a loading-screen transition to <paramref name="targetSceneName"/>. Returns
        /// false without touching any state when a transition is already in flight or the
        /// request is invalid (empty name, the loading scene itself, or a scene missing from
        /// Build Settings). When the loading scene itself is not registered it degrades to a
        /// plain direct load so the game never becomes unable to change scenes.
        /// </summary>
        public static bool BeginTransition(string targetSceneName)
        {
            if (IsTransitioning)
            {
                return false; // one transition at a time; repeat clicks/E presses land here
            }

            if (string.IsNullOrWhiteSpace(targetSceneName))
            {
                Debug.LogError("LoadingTransition.BeginTransition called with an empty scene name; ignoring.");
                return false;
            }

            if (targetSceneName == LoadingSceneName)
            {
                Debug.LogError("LoadingTransition.BeginTransition: the loading scene cannot be its own destination; ignoring.");
                return false;
            }

            if (!Application.CanStreamedLevelBeLoaded(targetSceneName))
            {
                Debug.LogError($"LoadingTransition.BeginTransition: scene '{targetSceneName}' is not in Build Settings; ignoring.");
                return false;
            }

            if (!Application.CanStreamedLevelBeLoaded(LoadingSceneName))
            {
                // Degraded but functional: without 99_Loading registered, load directly.
                // The guard stays false on purpose - nothing would ever clear it on this path.
                Debug.LogWarning($"LoadingTransition: loading scene '{LoadingSceneName}' is not in Build Settings; " +
                    $"falling back to a direct load of '{targetSceneName}'.");
                SceneManager.LoadScene(targetSceneName);
                return true;
            }

            PendingTargetScene = targetSceneName;
            IsTransitioning = true;
            SceneManager.LoadScene(LoadingSceneName);
            return true;
        }

        /// <summary>
        /// Hands the pending destination to LoadingSceneController (one-shot: clears it).
        /// Returns null when nothing is pending, e.g. 99_Loading was played directly.
        /// </summary>
        public static string ConsumePendingTarget()
        {
            string target = PendingTargetScene;
            PendingTargetScene = null;
            return target;
        }

        /// <summary>Marks the in-flight transition finished; called right before the destination activates.</summary>
        public static void CompleteTransition()
        {
            IsTransitioning = false;
        }

        /// <summary>
        /// Recovers from a failed transition: clears both the pending target and the guard so
        /// the game is never left permanently unable to change scenes.
        /// </summary>
        public static void AbortTransition()
        {
            ResetState();
        }
    }
}
