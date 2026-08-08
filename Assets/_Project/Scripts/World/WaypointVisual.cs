using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// Swaps a waypoint node's floor-plate art between the dormant (closed) and lit (open) sprites
    /// from WaypointProgress (owner request 2026-08-08): default-unlocked waypoints (the town)
    /// always show the lit plate, dungeon waypoints start dormant and light up the moment the
    /// player first steps onto the node (discovery raises WaypointProgress.OnChanged) - and stay
    /// lit from then on, because the discovered set is saved/restored by SaveSystem. Purely
    /// visual: interaction and unlock rules live entirely in WaypointInteractable/WaypointProgress.
    /// Attach to: the same GameObject as WaypointInteractable (Town_Waypoint /
    /// Waypoint_Dungeon01_R*, wired by AshenVeil > Setup > Build Waypoint System).
    /// </summary>
    public class WaypointVisual : MonoBehaviour
    {
        [Tooltip("Renderer on the node's Visual child showing the plate (wired by Build Waypoint System).")]
        [SerializeField] private SpriteRenderer plateRenderer;

        [Tooltip("Dormant plate shown while the waypoint is still locked (Waypoint_Closed).")]
        [SerializeField] private Sprite closedSprite;

        [Tooltip("Lit plate shown once the waypoint is unlocked (Waypoint_Open).")]
        [SerializeField] private Sprite openSprite;

        private WaypointInteractable interactable;

        private void Awake()
        {
            interactable = GetComponent<WaypointInteractable>();
        }

        private void OnEnable()
        {
            // Discovery fires from WaypointInteractable.OnTriggerEnter2D on THIS GameObject, so
            // the plate lights up the same frame the player steps on; the initial Refresh covers
            // scene loads after a save restore (LoadDiscovered deliberately raises no event).
            WaypointProgress.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            WaypointProgress.OnChanged -= Refresh;
        }

        /// <summary>Shows the sprite matching the current unlock state (lit is permanent once discovered).</summary>
        private void Refresh()
        {
            if (plateRenderer == null || interactable == null)
            {
                return;
            }
            Sprite target = WaypointProgress.IsUnlocked(interactable.Waypoint) ? openSprite : closedSprite;
            if (target != null && plateRenderer.sprite != target)
            {
                plateRenderer.sprite = target;
            }
        }
    }
}
