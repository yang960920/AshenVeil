using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.UI
{
    /// <summary>
    /// World-side class preview row for the character creation screen (owner request
    /// 2026-07-29, slice 3). Spawns one cached preview instance per catalog entry
    /// (SpriteRenderer + Animator, feet-anchored) in a horizontal row far from the origin,
    /// rendered by the dedicated PreviewCamera into a transparent RenderTexture that the
    /// canvas shows through a RawImage - real sprites are never parented under the overlay
    /// canvas where they would not draw.
    ///
    /// Behaviour contract: instances and their renderer lists are created ONCE in
    /// Initialize and only re-tinted afterwards (no per-selection respawns, no
    /// Renderer.material access - SpriteRenderer.color only, so no material instancing);
    /// the selected entry shows at full brightness while the others are darkened; a newly
    /// selected entry plays its one-shot select trigger exactly once and the controller's
    /// own exit-time transition returns it to idle; entries with no select trigger (or no
    /// animator at all) fall back to idle with no errors; switching away hard-resets a slot
    /// to its idle state so rapid arrow presses can never leave a stale flourish playing.
    /// Attach to: the CharacterPreviewRig object in 00_CharacterCreate
    /// (created by AshenVeil > Setup > Build Character Create Scene).
    /// </summary>
    public class CharacterCreatePreview : MonoBehaviour
    {
        [Tooltip("Camera rendering the preview row into the transparent RenderTexture shown by the canvas RawImage.")]
        [SerializeField] private Camera previewCamera;

        [Tooltip("Horizontal distance between neighbouring preview slots, in world units.")]
        [SerializeField] private float slotSpacing = 2.2f;

        [Tooltip("Baseline local Y of every preview's feet anchor (sprites grow upward from here). Entry feetOffset is added on top.")]
        [SerializeField] private float feetBaselineY = -1.05f;

        [Tooltip("Tint of the selected preview (normal brightness).")]
        [SerializeField] private Color selectedTint = Color.white;

        [Tooltip("Tint of unselected previews (darkened).")]
        [SerializeField] private Color unselectedTint = new Color(0.32f, 0.32f, 0.36f, 1f);

        /// <summary>Everything one slot needs after Initialize - cached, never rebuilt per selection.</summary>
        private class Slot
        {
            public Animator Animator;                 // null while the class has no preview art
            public SpriteRenderer[] Renderers;        // cached once; tint changes only touch .color
            public int IdleStateHash;
            public int SelectTriggerHash;             // 0 = no flourish, idle-only fallback
        }

        private readonly List<Slot> slots = new List<Slot>();

        /// <summary>Number of initialized preview slots.</summary>
        public int Count => slots.Count;

        /// <summary>True when the entry at <paramref name="index"/> has real preview art (an animator instance).</summary>
        public bool HasPreview(int index)
        {
            return index >= 0 && index < slots.Count && slots[index].Animator != null;
        }

        /// <summary>
        /// Builds the cached preview row from the catalog: one slot per entry, in order.
        /// Safe to call once per scene load (Start); re-initializing clears the old row first
        /// so a duplicate row can never accumulate.
        /// </summary>
        public void Initialize(CharacterCreateClassCatalog catalog)
        {
            ClearSlots();
            if (catalog == null || catalog.Entries.Count == 0)
            {
                return;
            }

            for (int i = 0; i < catalog.Entries.Count; i++)
            {
                CharacterCreateClassCatalog.Entry entry = catalog.Entries[i];
                var slot = new Slot();
                if (entry != null && entry.previewAnimator != null)
                {
                    float x = (i - (catalog.Entries.Count - 1) * 0.5f) * slotSpacing;
                    var go = new GameObject($"Preview_{(string.IsNullOrEmpty(entry.ClassKey) ? i.ToString() : entry.ClassKey)}");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(
                        x + entry.previewFeetOffset.x,
                        feetBaselineY + entry.previewFeetOffset.y,
                        0f);
                    go.transform.localScale = Vector3.one * Mathf.Max(0.01f, entry.previewScale);

                    slot.Renderers = new[] { go.AddComponent<SpriteRenderer>() };
                    slot.Animator = go.AddComponent<Animator>();
                    slot.Animator.runtimeAnimatorController = entry.previewAnimator;
                    slot.IdleStateHash = Animator.StringToHash(
                        string.IsNullOrEmpty(entry.idleStateName) ? "Idle" : entry.idleStateName);
                    slot.SelectTriggerHash = ResolveTriggerHash(slot.Animator, entry.selectTriggerName);
                }
                slots.Add(slot);
            }
        }

        /// <summary>
        /// Applies a selection: tints every slot (selected bright, others dark), hard-resets
        /// every unselected slot to idle, and - when <paramref name="playFlourish"/> is true
        /// and the slot has a select trigger - plays the one-shot select flourish from a clean
        /// idle so repeated rapid selections can never stack or leave stale states behind.
        /// </summary>
        public void Select(int index, bool playFlourish)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                bool isSelected = i == index;

                if (slot.Renderers != null)
                {
                    Color tint = isSelected ? selectedTint : unselectedTint;
                    for (int r = 0; r < slot.Renderers.Length; r++)
                    {
                        if (slot.Renderers[r] != null)
                        {
                            slot.Renderers[r].color = tint;
                        }
                    }
                }

                if (slot.Animator == null || !slot.Animator.isActiveAndEnabled)
                {
                    continue;
                }

                if (!isSelected)
                {
                    // Clean parking: cancel any pending flourish and snap back to idle.
                    if (slot.SelectTriggerHash != 0)
                    {
                        slot.Animator.ResetTrigger(slot.SelectTriggerHash);
                    }
                    slot.Animator.Play(slot.IdleStateHash, 0, 0f);
                }
                else if (playFlourish && slot.SelectTriggerHash != 0)
                {
                    // Restart from idle first so the trigger always fires from a known state -
                    // never on top of a still-playing flourish.
                    slot.Animator.Play(slot.IdleStateHash, 0, 0f);
                    slot.Animator.ResetTrigger(slot.SelectTriggerHash);
                    slot.Animator.SetTrigger(slot.SelectTriggerHash);
                }
                // Selected without a flourish (screen entry, or no select clip): the slot
                // simply keeps idling - the controller's default state - with no errors.
            }
        }

        /// <summary>Trigger hash when the controller actually has that trigger parameter; 0 otherwise (idle-only fallback).</summary>
        private static int ResolveTriggerHash(Animator animator, string triggerName)
        {
            if (animator == null || string.IsNullOrEmpty(triggerName))
            {
                return 0;
            }
            // One-time scan at initialization (Animator.parameters allocates; never per frame).
            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].type == AnimatorControllerParameterType.Trigger
                    && parameters[i].name == triggerName)
                {
                    return parameters[i].nameHash;
                }
            }
            return 0;
        }

        private void ClearSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].Animator != null)
                {
                    Destroy(slots[i].Animator.gameObject);
                }
            }
            slots.Clear();
        }
    }
}
