using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.UI
{
    /// <summary>
    /// World-side preview of the SELECTED character on the roster screen (owner request
    /// 2026-07-29, after the slice-3 실측 pass): the selected slot's class idles facing the
    /// down-left diagonal (southwest - the owner's preferred pose over the creation screen's
    /// front-facing look), rendered by the dedicated PreviewCamera into a transparent
    /// RenderTexture that the canvas shows through a RawImage inside CharacterPreviewRoot.
    ///
    /// Reuses the creation screen's data: one cached instance per
    /// <see cref="CharacterCreateClassCatalog"/> entry, spawned once and toggled per
    /// selection (no respawns, SpriteRenderer-only - no material access). The facing is
    /// applied through the controller's DirX/DirY floats AFTER activation (an inactive
    /// Animator drops parameter writes on rebind), so the 8-direction idle blend tree holds
    /// the diagonal. Entries without preview art (Ember Arcanist - postponed by owner
    /// decision) simply show nothing; unknown class keys hide the preview entirely.
    /// Attach to: the CharacterPreviewRig object in 00_CharacterRoster
    /// (created by AshenVeil > Setup > Build Character Roster Scene).
    /// </summary>
    public class CharacterRosterPreview : MonoBehaviour
    {
        [Tooltip("Camera rendering the preview into the transparent RenderTexture shown inside CharacterPreviewRoot.")]
        [SerializeField] private Camera previewCamera;

        [Tooltip("Class list shared with the creation screen. Assign CharacterCreateCatalog.asset.")]
        [SerializeField] private CharacterCreateClassCatalog catalog;

        [Tooltip("Idle facing written to DirX/DirY. Default = down-left diagonal (southwest), the owner's roster pose.")]
        [SerializeField] private Vector2 idleFacing = new Vector2(-0.7071f, -0.7071f);

        [Tooltip("Local Y of the preview's feet anchor (sprites grow upward from here).")]
        [SerializeField] private float feetBaselineY = -1f;

        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");

        /// <summary>One cached class instance; Root stays null for entries without preview art.</summary>
        private class Slot
        {
            public string ClassKey;
            public GameObject Root;
            public Animator Animator;
            public int IdleStateHash;
            public bool HasFacingParams;
        }

        private readonly List<Slot> slots = new List<Slot>();
        private bool initialized;

        /// <summary>Catalog entry index whose ClassKey matches, or -1. Static + pure for EditMode tests.</summary>
        public static int FindEntryIndex(IReadOnlyList<CharacterCreateClassCatalog.Entry> entries, string classKey)
        {
            if (entries == null || string.IsNullOrEmpty(classKey))
            {
                return -1;
            }
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].ClassKey == classKey)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Shows the class preview for <paramref name="classKey"/> (null/empty/unknown key,
        /// or an entry without preview art, hides everything). Instances are cached - this
        /// only toggles activity and re-applies the idle facing.
        /// </summary>
        public void ShowClass(string classKey)
        {
            EnsureInitialized();
            int targetIndex = catalog != null ? FindEntryIndex(catalog.Entries, classKey) : -1;
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                if (slot.Root == null)
                {
                    continue; // no preview art for this class (e.g. postponed Ember Arcanist)
                }
                bool show = i == targetIndex;
                if (slot.Root.activeSelf != show)
                {
                    slot.Root.SetActive(show);
                }
                if (show && slot.Animator != null && slot.Animator.isActiveAndEnabled)
                {
                    // After SetActive the Animator rebinds with default parameters; re-apply
                    // the diagonal facing and restart the idle from a clean state.
                    if (slot.HasFacingParams)
                    {
                        Vector2 facing = idleFacing.sqrMagnitude > 0.0001f ? idleFacing.normalized : Vector2.down;
                        slot.Animator.SetFloat(DirXHash, facing.x);
                        slot.Animator.SetFloat(DirYHash, facing.y);
                    }
                    slot.Animator.Play(slot.IdleStateHash, 0, 0f);
                }
            }
        }

        // Lazy: CharacterRosterUI.Start may call ShowClass before this component's own Start.
        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }
            initialized = true;
            if (catalog == null)
            {
                return;
            }

            for (int i = 0; i < catalog.Entries.Count; i++)
            {
                CharacterCreateClassCatalog.Entry entry = catalog.Entries[i];
                var slot = new Slot { ClassKey = entry != null ? entry.ClassKey : "" };
                if (entry != null && entry.previewAnimator != null)
                {
                    var go = new GameObject($"RosterPreview_{slot.ClassKey}");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(
                        entry.previewFeetOffset.x,
                        feetBaselineY + entry.previewFeetOffset.y,
                        0f);
                    go.transform.localScale = Vector3.one * Mathf.Max(0.01f, entry.previewScale);
                    go.AddComponent<SpriteRenderer>();
                    slot.Animator = go.AddComponent<Animator>();
                    slot.Animator.runtimeAnimatorController = entry.previewAnimator;
                    slot.IdleStateHash = Animator.StringToHash(
                        string.IsNullOrEmpty(entry.idleStateName) ? "Idle" : entry.idleStateName);
                    slot.HasFacingParams = HasFloatParams(slot.Animator);
                    slot.Root = go;
                    go.SetActive(false); // hidden until a slot selection shows it
                }
                slots.Add(slot);
            }
        }

        /// <summary>True when the controller exposes BOTH DirX and DirY floats (one-time scan, never per frame).</summary>
        private static bool HasFloatParams(Animator animator)
        {
            bool hasX = false, hasY = false;
            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].type != AnimatorControllerParameterType.Float)
                {
                    continue;
                }
                if (parameters[i].nameHash == DirXHash) hasX = true;
                else if (parameters[i].nameHash == DirYHash) hasY = true;
            }
            return hasX && hasY;
        }
    }
}
