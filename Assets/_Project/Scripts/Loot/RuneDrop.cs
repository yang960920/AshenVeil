using UnityEngine;
using AshenVeil.Runes;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Single-use hidden rune world drop. Runes are collected by PlayerRunes and never consume
    /// equipment inventory slots. The assigned 64x64 rune icon is used as the world sprite.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class RuneDrop : MonoBehaviour
    {
        [SerializeField] private SkillRuneData rune;
        [SerializeField] private SpriteRenderer spriteRenderer;
        private bool consumed;

        public SkillRuneData Rune => rune;
        public bool Consumed => consumed;

        public void Initialize(SkillRuneData newRune)
        {
            rune = newRune;
            consumed = false;
            ApplyPresentation();
        }

        public void Consume()
        {
            if (consumed)
            {
                return;
            }
            consumed = true;
            Destroy(gameObject);
        }

        private void Awake()
        {
            Collider2D trigger = GetComponent<Collider2D>();
            if (trigger != null && !trigger.isTrigger)
            {
                Debug.LogError("RuneDrop requires a trigger Collider2D.", this);
            }
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            ApplyPresentation();
        }

        private void ApplyPresentation()
        {
            if (spriteRenderer != null && rune != null)
            {
                spriteRenderer.sprite = rune.Icon;
                spriteRenderer.color = Color.white;
            }
        }
    }
}
