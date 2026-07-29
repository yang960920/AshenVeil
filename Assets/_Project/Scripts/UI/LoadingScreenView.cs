using UnityEngine;
using UnityEngine.UI;

namespace AshenVeil.UI
{
    /// <summary>
    /// Presentation-only face of the loading screen: the fullscreen background art and the
    /// ember progress bar. It owns NO loading logic - LoadingSceneController (dedicated
    /// 99_Loading scene) or ClassSelectUI (short start-game overlay) drive it through
    /// <see cref="SetProgress"/>. The root CanvasGroup blocks raycasts while visible so
    /// clicks can never reach the UI underneath, and Show() re-asserts last-sibling order
    /// so the overlay always draws on top of its canvas.
    /// Attach to: the root of Prefabs/UI/LoadingScreen.prefab
    /// (created by AshenVeil > Setup > Build Loading Screen).
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class LoadingScreenView : MonoBehaviour
    {
        [Tooltip("Left-to-right ember fill of the progress bar (Image type Filled/Horizontal). Wired by Build Loading Screen.")]
        [SerializeField] private Image fillImage;

        /// <summary>Currently displayed progress in [0,1] (0 when no fill image is wired).</summary>
        public float CurrentProgress => fillImage != null ? fillImage.fillAmount : 0f;

        /// <summary>Sets the displayed progress; values are clamped to [0,1].</summary>
        public void SetProgress(float progress01)
        {
            if (fillImage != null)
            {
                fillImage.fillAmount = Mathf.Clamp01(progress01);
            }
        }

        /// <summary>Shows the screen on top of every sibling under the same canvas.</summary>
        public void Show()
        {
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        /// <summary>Hides the screen (the instance stays for reuse; nothing is destroyed).</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
