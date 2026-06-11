using UnityEngine;

namespace AshenVeil.Cameras
{
    /// <summary>
    /// Combat feel: a decaying random camera offset triggered via the static Shake call
    /// (player damage, big hits). CameraFollow reads <see cref="Offset"/> and applies it on
    /// top of its smoothed position, so shake and follow never fight each other.
    /// Attach to: Main Camera (next to CameraFollow).
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake instance;

        private float amplitude;
        private float duration;
        private float timeLeft;
        private Vector2 offset;

        /// <summary>Current shake offset, consumed by CameraFollow. Zero when no shake is active.</summary>
        public static Vector2 Offset => instance != null ? instance.offset : Vector2.zero;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate CameraShake detected; disabling extra instance.", this);
                enabled = false;
                return;
            }
            instance = this;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>Starts (or extends) a shake. Safe to call when no instance exists in the scene.</summary>
        public static void Shake(float newAmplitude, float newDuration)
        {
            if (instance == null)
            {
                return;
            }

            instance.amplitude = Mathf.Max(instance.amplitude, newAmplitude);
            instance.duration = Mathf.Max(instance.duration, newDuration);
            instance.timeLeft = Mathf.Max(instance.timeLeft, newDuration);
        }

        private void Update()
        {
            if (timeLeft <= 0f)
            {
                offset = Vector2.zero;
                amplitude = 0f;
                duration = 0f;
                return;
            }

            timeLeft -= Time.deltaTime;
            float falloff = duration > 0f ? Mathf.Clamp01(timeLeft / duration) : 0f;
            offset = Random.insideUnitCircle * amplitude * falloff;
        }
    }
}
