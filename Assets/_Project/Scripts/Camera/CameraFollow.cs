using UnityEngine;

namespace AshenVeil.Cameras
{
    /// <summary>
    /// Smoothly follows a target (the player) on X/Y while preserving the camera's Z, and keeps
    /// the VIEW inside worldBounds so walking up to a map edge never shows the void outside the
    /// baked area (owner decision 2026-07-15). Attach to: Main Camera in gameplay scenes. Wired
    /// automatically by AshenVeil > Setup > Build Tutorial Field, or manually: add the component
    /// and drag the Player into Target.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Tooltip("Transform to follow. When null, the Player tag is searched once in Start.")]
        [SerializeField] private Transform target;

        [Tooltip("Approximate seconds the camera takes to catch up. 0 = locked to the target.")]
        [SerializeField] private float smoothTime = 0.15f;

        [Tooltip("World rect the camera VIEW stays inside (map outer edges). Zero width or height = unbounded. Town/combat builders bake their map rects here.")]
        [SerializeField] private Rect worldBounds;

        private Camera cam;
        private Vector3 velocity;
        private Vector3 lastShakeOffset;

        private void Start()
        {
            cam = GetComponent<Camera>();
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
                else
                {
                    Debug.LogWarning("CameraFollow has no target and found no GameObject tagged 'Player'; the camera will not move.", this);
                }
            }
        }

        // LateUpdate so the camera moves after the player's physics/movement for the frame settled.
        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            // Remove last frame's shake before smoothing so the shake never feeds back into the follow.
            Vector3 current = transform.position - lastShakeOffset;
            Vector3 desired = new Vector3(target.position.x, target.position.y, current.z);
            Vector3 smoothed = smoothTime > 0f
                ? Vector3.SmoothDamp(current, desired, ref velocity, smoothTime)
                : desired;

            smoothed = ClampToBounds(smoothed);

            lastShakeOffset = (Vector3)CameraShake.Offset;
            transform.position = smoothed + lastShakeOffset;
        }

        /// <summary>
        /// Instantly centers the camera on a world position (bounds-clamped) and kills the smooth
        /// velocity - used by waypoint fast travel so the follow never pans across the whole map
        /// after a teleport. Safe to call before Start has run (resolves the Camera itself).
        /// </summary>
        public void SnapTo(Vector2 worldPosition)
        {
            if (cam == null)
            {
                cam = GetComponent<Camera>();
            }
            velocity = Vector3.zero;
            lastShakeOffset = Vector3.zero;
            var snapped = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
            transform.position = ClampToBounds(snapped);
        }

        // Clamp AFTER smoothing (and before shake, so a shake can still nudge past the edge
        // for a frame - imperceptible, and it keeps the shake honest). The clamp works on the
        // camera CENTER: view half-extents inset the bounds; a bounds axis smaller than the
        // view centers the camera on that axis instead.
        private Vector3 ClampToBounds(Vector3 position)
        {
            if (worldBounds.width > 0f && worldBounds.height > 0f && cam != null && cam.orthographic)
            {
                float halfH = cam.orthographicSize;
                float halfW = halfH * cam.aspect;
                position.x = ClampAxis(position.x, worldBounds.xMin + halfW, worldBounds.xMax - halfW);
                position.y = ClampAxis(position.y, worldBounds.yMin + halfH, worldBounds.yMax - halfH);
            }
            return position;
        }

        /// <summary>Clamp that degrades to the midpoint when the view is wider than the bounds.</summary>
        private static float ClampAxis(float value, float min, float max)
        {
            return min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (smoothTime < 0f) smoothTime = 0f;
        }
    }
}
