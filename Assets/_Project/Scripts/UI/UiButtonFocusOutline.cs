using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AshenVeil.UI
{
    /// <summary>
    /// Keyboard/gamepad focus second-signal (Claude Design R1: focus must never be color-tint
    /// alone). Toggles an ember-gold Outline effect on the button's graphic while the EventSystem
    /// selection sits on this object, so controller users always see where focus is even on
    /// screens whose ColorBlock selected tint is subtle. The Outline component itself is created
    /// disabled by Apply UI Theme; this component only flips its enabled flag.
    /// Attach to: any Button GameObject alongside a disabled Outline (wired by
    /// AshenVeil > Setup > Apply UI Theme To All Scenes and by the themed builder helpers).
    /// </summary>
    public class UiButtonFocusOutline : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        [Tooltip("The focus ring Outline (ember gold, 2px), kept disabled until this object is selected. Auto-found on this GameObject when left empty.")]
        [SerializeField] private Outline focusOutline;

        private void Awake()
        {
            if (focusOutline == null)
            {
                focusOutline = GetComponent<Outline>();
            }
            if (focusOutline != null)
            {
                focusOutline.enabled = false;
            }
        }

        // Selection can outlive an open/close cycle; re-sync on disable so a window that closes
        // while its button is focused never re-opens with a stale lit ring.
        private void OnDisable()
        {
            if (focusOutline != null)
            {
                focusOutline.enabled = false;
            }
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (focusOutline != null)
            {
                focusOutline.enabled = true;
            }
        }

        public void OnDeselect(BaseEventData eventData)
        {
            if (focusOutline != null)
            {
                focusOutline.enabled = false;
            }
        }
    }
}
