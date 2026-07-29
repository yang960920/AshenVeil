using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using AshenVeil.UI;

namespace AshenVeil.World
{
    /// <summary>
    /// Runs the dedicated loading scene (99_Loading): asynchronously loads the destination
    /// handed over by <see cref="LoadingTransition"/>, drives the LoadingScreenView progress
    /// bar, and only activates the destination once it is ready, the minimum display time
    /// has passed AND the bar has visibly reached 100% for at least one frame. Everything
    /// runs on unscaled time so a stray Time.timeScale of 0 can never freeze the screen.
    /// When the scene is played directly (no pending target) it recovers to the fallback
    /// scene instead of hanging.
    /// Attach to: the LoadingFlow GameObject in Scenes/99_Loading.unity
    /// (created by AshenVeil > Setup > Build Loading Screen).
    /// </summary>
    public class LoadingSceneController : MonoBehaviour
    {
        [Tooltip("Loading screen view driven by this controller. Wired by Build Loading Screen; when missing the transition still completes, just without visuals.")]
        [SerializeField] private LoadingScreenView view;

        [Tooltip("Minimum seconds (unscaled) the loading screen stays visible, so fast loads do not flash. The bar fills at most at 1/this per second; slow loads keep following the real progress instead.")]
        [SerializeField] private float minDisplaySeconds = 0.7f;

        [Tooltip("Scene loaded when 99_Loading starts with no pending destination (direct Play in the editor). Must be in Build Settings.")]
        [SerializeField] private string fallbackSceneName = "00_MainMenu";

        /// <summary>
        /// Maps AsyncOperation.progress (which parks at ~0.9 while activation is held back)
        /// onto a full 0..1 bar. Static + pure for EditMode tests.
        /// </summary>
        public static float NormalizeAsyncProgress(float rawProgress)
        {
            return Mathf.Clamp01(rawProgress / 0.9f);
        }

        /// <summary>
        /// Advances the displayed progress toward the real progress, rate-limited so the bar
        /// takes at least <paramref name="minDisplaySeconds"/> to cross the whole track.
        /// MoveTowards (not Lerp) so 1.0 is actually reached. Static + pure for EditMode tests.
        /// </summary>
        public static float StepDisplayedProgress(float displayed, float target, float minDisplaySeconds, float unscaledDeltaTime)
        {
            float maxSpeed = minDisplaySeconds > 0f ? 1f / minDisplaySeconds : float.PositiveInfinity;
            return Mathf.MoveTowards(displayed, Mathf.Clamp01(target), maxSpeed * unscaledDeltaTime);
        }

        private void Start()
        {
            StartCoroutine(RunTransition());
        }

        private IEnumerator RunTransition()
        {
            string target = LoadingTransition.ConsumePendingTarget();
            if (string.IsNullOrEmpty(target))
            {
                // Direct Play of 99_Loading (or a stale handoff): never hang on the bar.
                Debug.LogWarning("99_Loading started with no pending destination; loading the fallback scene.");
                LoadingTransition.AbortTransition();
                if (!LoadingTransition.IsSceneLoadable(fallbackSceneName))
                {
                    Debug.LogError($"LoadingSceneController: fallback scene '{fallbackSceneName}' is not loadable either; staying idle.");
                    yield break;
                }
                target = fallbackSceneName;
            }

            if (view != null)
            {
                view.Show();
                view.SetProgress(0f);
            }
            else
            {
                Debug.LogWarning("LoadingSceneController has no LoadingScreenView wired; transitioning without visuals.", this);
            }

            // Let the 0% frame render before the async load starts competing for time.
            yield return null;

            AsyncOperation operation = SceneManager.LoadSceneAsync(target);
            if (operation == null)
            {
                // Defensive: BeginTransition validated the scene, but never strand the player.
                Debug.LogError($"LoadingSceneController: LoadSceneAsync('{target}') failed; recovering to '{fallbackSceneName}'.");
                LoadingTransition.AbortTransition();
                if (LoadingTransition.IsSceneLoadable(fallbackSceneName) && target != fallbackSceneName)
                {
                    SceneManager.LoadScene(fallbackSceneName);
                }
                yield break;
            }

            operation.allowSceneActivation = false;

            float displayed = 0f;
            float elapsed = 0f;
            while (true)
            {
                elapsed += Time.unscaledDeltaTime;
                float real = NormalizeAsyncProgress(operation.progress);
                displayed = StepDisplayedProgress(displayed, real, minDisplaySeconds, Time.unscaledDeltaTime);
                if (view != null)
                {
                    view.SetProgress(displayed);
                }

                if (real >= 1f && displayed >= 1f && elapsed >= minDisplaySeconds)
                {
                    break;
                }
                yield return null;
            }

            // Guarantee the full bar is on screen for at least one rendered frame.
            if (view != null)
            {
                view.SetProgress(1f);
            }
            yield return null;

            // The guard drops only now: the destination load is done and activation is the
            // very next engine step, so nothing can slip in a second transition.
            LoadingTransition.CompleteTransition();
            operation.allowSceneActivation = true;
        }
    }
}
