using UnityEngine;
using UnityEngine.EventSystems;

namespace AshenVeil.UI
{
    /// <summary>
    /// Makes a UI window draggable with the left mouse button. Drag anywhere on the window
    /// background; drags that start on child widgets (slots, buttons) also work because those
    /// widgets implement no drag handler, so the drag bubbles up to this component. Clicks are
    /// unaffected - the EventSystem's drag threshold separates them from drags.
    /// Attach to: the Window object of CharacterPanel and the TreeWindow object of
    /// SkillTreePanel under HUD_Canvas (any UI object with a raycast-receiving Image).
    /// </summary>
    public class UiWindowDrag : MonoBehaviour, IDragHandler
    {
        private RectTransform rectTransform;
        private Canvas rootCanvas;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            Canvas canvas = GetComponentInParent<Canvas>();
            rootCanvas = canvas != null ? canvas.rootCanvas : null;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            // Pointer delta is in screen pixels; divide by the canvas scale so the window
            // tracks the cursor 1:1 under CanvasScaler scaling.
            float scale = rootCanvas != null && rootCanvas.scaleFactor > 0f ? rootCanvas.scaleFactor : 1f;
            rectTransform.anchoredPosition += eventData.delta / scale;
        }
    }
}
