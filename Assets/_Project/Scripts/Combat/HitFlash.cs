using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Combat feel: briefly flashes the sprite when this combatant takes damage (Docs/06
    /// combat feel checklist). Captures the current tint at flash start so roster tints and
    /// rarity colors are restored exactly.
    /// Attach to: Player.prefab, Enemy_HollowThrall.prefab, Enemy_Base.prefab, Boss_Veilwarden.prefab.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class HitFlash : MonoBehaviour
    {
        [Tooltip("Sprite tinted by the flash. Falls back to GetComponent when empty.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Flash tint. White reads as a hit on dark placeholder sprites; use red for the player.")]
        [SerializeField] private Color flashColor = Color.white;

        [Tooltip("Flash duration in seconds.")]
        [SerializeField] private float flashDuration = 0.08f;

        private Health health;
        private Color originalColor;
        private float flashUntil;
        private bool flashing;

        private void Awake()
        {
            health = GetComponent<Health>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            health.OnDamaged -= HandleDamaged;
            if (flashing) SetBaseColor(originalColor, cancelFlash: true);
        }

        /// <summary>Changes the persistent tint without letting an in-flight flash restore a stale color.</summary>
        public void SetBaseColor(Color color, bool cancelFlash = false)
        {
            originalColor = color;
            if (cancelFlash) flashing = false;
            if (!flashing && spriteRenderer != null) spriteRenderer.color = color;
        }

        private void HandleDamaged(float damage, float remaining)
        {
            if (spriteRenderer == null)
            {
                return;
            }

            if (!flashing)
            {
                originalColor = spriteRenderer.color;
            }
            flashing = true;
            flashUntil = Time.time + flashDuration;
            spriteRenderer.color = flashColor;
        }

        private void Update()
        {
            if (flashing && Time.time >= flashUntil)
            {
                spriteRenderer.color = originalColor;
                flashing = false;
            }
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (flashDuration < 0.02f) flashDuration = 0.02f;
        }
    }
}
