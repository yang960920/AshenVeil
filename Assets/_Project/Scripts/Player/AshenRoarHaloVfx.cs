using AshenVeil.Combat;
using AshenVeil.Inventory;
using AshenVeil.Items;
using UnityEngine;

namespace AshenVeil.Player
{
    /// <summary>Six worn pieces grant the green halo, independently of the earned golden accent.</summary>
    [DisallowMultipleComponent]
    public sealed class AshenRoarHaloVfx : MonoBehaviour
    {
        private ItemSetData set;
        private Equipment equipment;
        private PlayerAshenImprints imprints;
        private Health health;
        private SpriteRenderer actor, halo;
        private float elapsed;
        private int currentFrame = -1;
        public bool IsVisible => halo != null && halo.gameObject.activeSelf;

        private void Awake()
        {
            set = Resources.Load<ItemSetData>("Set_AshenRoar");
            equipment = GetComponent<Equipment>();
            imprints = GetComponent<PlayerAshenImprints>();
            health = GetComponent<Health>();
            actor = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            // Imprints already relays equipment and character-session changes.
            if (imprints != null) imprints.OnChanged += Refresh;
            if (health != null) { health.OnDied += Refresh; health.OnRevived += Refresh; }
            Refresh();
        }

        private void OnDisable()
        {
            if (imprints != null) imprints.OnChanged -= Refresh;
            if (health != null) { health.OnDied -= Refresh; health.OnRevived -= Refresh; }
            if (halo != null) halo.gameObject.SetActive(false);
        }

        private void Refresh()
        {
            if (actor == null) actor = GetComponent<SpriteRenderer>();
            bool visible = imprints != null && imprints.isActiveAndEnabled && imprints.Ready
                && health != null && !health.IsDead && actor != null && equipment != null
                && set != null && set.Members.Count == 6 && equipment.Set.CountSetPieces(set) == 6
                && set.FullSetHaloFrames.Count == 32 && set.FullSetHaloFrameRate > 0;
            if (visible)
                foreach (var frame in set.FullSetHaloFrames)
                    if (frame == null) { visible = false; break; }
            if (visible && halo == null)
            {
                halo = new GameObject("AshenRoarFullSetHalo").AddComponent<SpriteRenderer>();
                halo.transform.SetParent(transform, false);
                halo.color = new Color(1, 1, 1, .8f);
            }
            if (halo == null) return;
            if (visible && (!IsVisible || currentFrame < 0))
            {
                elapsed = 0;
                currentFrame = -1;
                ApplyFrame();
            }
            halo.gameObject.SetActive(visible);
            if (visible) UpdateSorting();
        }

        private void LateUpdate()
        {
            if (!IsVisible || actor == null) return;
            // Only sprite playback here: equipment is evaluated on events, never per frame.
            elapsed = Mathf.Repeat(elapsed + Time.deltaTime, set.FullSetHaloFrames.Count / set.FullSetHaloFrameRate);
            ApplyFrame();
            UpdateSorting();
        }

        private void ApplyFrame()
        {
            int frame = Mathf.Min((int)(elapsed * set.FullSetHaloFrameRate), set.FullSetHaloFrames.Count - 1);
            if (frame == currentFrame) return;
            currentFrame = frame;
            halo.sprite = set.FullSetHaloFrames[frame];
        }

        private void UpdateSorting()
        {
            halo.enabled = actor.enabled;
            halo.sortingLayerID = actor.sortingLayerID;
            halo.sortingOrder = actor.sortingOrder - 2;
            halo.gameObject.layer = actor.gameObject.layer;
        }

        private void OnDestroy()
        {
            if (halo != null) Destroy(halo.gameObject);
        }
    }
}
