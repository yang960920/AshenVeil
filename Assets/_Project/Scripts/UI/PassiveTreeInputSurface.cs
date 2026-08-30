using UnityEngine;
using UnityEngine.EventSystems;

namespace AshenVeil.UI
{
    /// <summary>Pointer input relay kept separate so the viewport owns the raycast surface.</summary>
    public sealed class PassiveTreeInputSurface : MonoBehaviour, IDragHandler, IScrollHandler
    {
        private PassiveTreeUI owner;

        public void Bind(PassiveTreeUI value) => owner = value;

        public void OnDrag(PointerEventData eventData)
        {
            owner?.Pan(eventData.delta);
        }

        public void OnScroll(PointerEventData eventData)
        {
            owner?.Zoom(eventData.scrollDelta.y);
        }
    }
}
