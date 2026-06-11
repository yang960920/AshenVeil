using UnityEngine;

namespace AshenVeil.Cameras
{
    /// <summary>
    /// Smoothly follows a target (the player) on X/Y while preserving the camera's Z.
    /// Attach to: Main Camera in gameplay scenes. Wired automatically by
    /// AshenVeil > Setup > Build Tutorial Field, or manually: add the component and
    /// drag the Player into Target.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Tooltip("Transform to follow. When null, the Player tag is searched once in Start.")]
        [SerializeField] private Transform target;

        [Tooltip("Approximate seconds the camera takes to catch up. 0 = locked to the target.")]
        [SerializeField] private float smoothTime = 0.15f;

        private Vector3 velocity;
        private Vector3 lastShakeOffset;

        private void Start()
        {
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

            lastShakeOffset = (Vector3)CameraShake.Offset;
            transform.position = smoothed + lastShakeOffset;
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (smoothTime < 0f) smoothTime = 0f;
        }
    }
}
