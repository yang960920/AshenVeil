using UnityEngine;
using UnityEngine.InputSystem;

namespace AshenVeil.Player
{
    /// <summary>
    /// Tracks the direction from the player to the mouse cursor in world space.
    /// Attach to: Player.prefab (no additional component requirements).
    /// PlayerAttack reads <see cref="AimDirection"/> to align its directional hit box with the cursor.
    /// </summary>
    public class PlayerAim : MonoBehaviour
    {
        // Last known aim direction. Defaults to +X so the very first attack before any cursor read is still valid.
        private Vector2 aimDirection = Vector2.right;

        // Last known cursor position in world space. Initialized to the player position in Awake.
        private Vector2 aimWorldPoint;

        // Cached main camera. Re-resolved on demand because Camera.main can become invalid (e.g. scene reload).
        private Camera mainCamera;

        /// <summary>Normalized direction from the player toward the mouse cursor. Falls back to the last known direction when no cursor input is available.</summary>
        public Vector2 AimDirection => aimDirection;

        /// <summary>Last known cursor position in world space (cursor-targeted skills). Falls back to the last known point when no cursor input is available.</summary>
        public Vector2 AimWorldPoint => aimWorldPoint;

        private void Awake()
        {
            mainCamera = Camera.main;
            aimWorldPoint = (Vector2)transform.position + Vector2.right;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null)
                {
                    return;
                }
            }

            Vector2 mouseScreen = mouse.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, mainCamera.nearClipPlane));
            aimWorldPoint = worldPos;
            Vector2 delta = (Vector2)worldPos - (Vector2)transform.position;

            // Ignore micro-jitter so the box does not flicker when the cursor is over the player.
            if (delta.sqrMagnitude > 0.0001f)
            {
                aimDirection = delta.normalized;
            }
        }
    }
}
