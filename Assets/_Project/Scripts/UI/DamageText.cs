using TMPro;
using UnityEngine;

namespace AshenVeil.UI
{
    /// <summary>
    /// Single floating damage number. Rises slightly and fades out, then returns itself to its pool.
    /// Attach to: DamageText.prefab (requires a TMP_Text on the same GameObject or a child).
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class DamageText : MonoBehaviour
    {
        [Tooltip("How long the text stays alive before being returned to the pool.")]
        [SerializeField] private float lifetime = 0.7f;

        [Tooltip("World-space distance the text rises over its lifetime.")]
        [SerializeField] private float riseDistance = 1f;

        private TMP_Text label;
        private DamageTextPool owner;
        private Vector3 startPosition;
        private float elapsed;
        private Color baseColor;
        private bool cached;

        private void EnsureCached()
        {
            if (cached)
            {
                return;
            }

            label = GetComponent<TMP_Text>();
            baseColor = label.color;
            cached = true;
        }

        /// <summary>Reactivates this text with a new world position and damage value.</summary>
        public void Spawn(Vector3 worldPosition, float damage, DamageTextPool returnTarget)
        {
            EnsureCached();
            owner = returnTarget;
            startPosition = worldPosition;
            elapsed = 0f;
            transform.position = worldPosition;
            label.color = baseColor;
            label.text = Mathf.RoundToInt(damage).ToString();
            gameObject.SetActive(true);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = lifetime > 0f ? elapsed / lifetime : 1f;
            transform.position = startPosition + Vector3.up * (riseDistance * t);

            Color c = baseColor;
            c.a = baseColor.a * Mathf.Clamp01(1f - t);
            label.color = c;

            if (t >= 1f)
            {
                if (owner != null)
                {
                    owner.Return(this);
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
