using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// A pulsing ground marker that warns the player where damage is about to land
    /// (Docs/08 "attack telegraphs"). The spawner (boss patterns) shows it with a size and
    /// duration; the marker pulses its alpha and destroys itself when the duration ends.
    /// Purely visual - the damage check stays in the caller.
    /// Attach to: AreaTelegraph.prefab under Assets/_Project/Prefabs/Bosses/.
    /// </summary>
    public class AreaTelegraph : MonoBehaviour
    {
        [Tooltip("Tinted sprite stretched over the warned area. Falls back to GetComponent when empty.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        private float lifetime;
        private float age;
        private float baseAlpha;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            baseAlpha = spriteRenderer != null ? spriteRenderer.color.a : 0.3f;
        }

        /// <summary>Places and sizes the marker, then lets it expire after the duration.</summary>
        public void Show(Vector2 center, Vector2 size, float angleDegrees, float duration)
        {
            transform.position = center;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDegrees);
            transform.localScale = new Vector3(size.x, size.y, 1f);
            lifetime = Mathf.Max(0.1f, duration);
            age = 0f;
        }

        private void Update()
        {
            age += Time.deltaTime;

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                // Pulse harder as the hit gets close.
                float urgency = Mathf.Clamp01(age / lifetime);
                color.a = baseAlpha + 0.2f * urgency * Mathf.PingPong(age * 8f, 1f);
                spriteRenderer.color = color;
            }

            if (age >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
