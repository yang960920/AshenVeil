using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Enemy;

namespace AshenVeil.Player
{
    /// <summary>Earned golden crown/motes, independent of the future green halo sheet.</summary>
    [DisallowMultipleComponent]
    public sealed class RoarHeirVfx : MonoBehaviour
    {
        private PlayerAshenImprints imprints;
        private Health health;
        private SpriteRenderer actor;
        private Transform visuals;
        private readonly SpriteRenderer[] motes = new SpriteRenderer[8];
        public bool IsVisible => visuals != null && visuals.gameObject.activeSelf;

        private void Awake()
        {
            imprints = GetComponent<PlayerAshenImprints>();
            health = GetComponent<Health>();
            actor = GetComponent<SpriteRenderer>();
        }
        private void OnEnable()
        {
            if (imprints != null) imprints.OnChanged += Refresh;
            if (health != null) { health.OnDied += Refresh; health.OnRevived += Refresh; }
            Refresh();
        }
        private void OnDisable()
        {
            if (imprints != null) imprints.OnChanged -= Refresh;
            if (health != null) { health.OnDied -= Refresh; health.OnRevived -= Refresh; }
            if (visuals != null) visuals.gameObject.SetActive(false);
        }
        private void Refresh()
        {
            if (actor == null) actor = GetComponent<SpriteRenderer>();
            // Re-evaluate equipment only on progress/equipment/life-cycle events.
            bool visible = imprints != null && imprints.isActiveAndEnabled && imprints.RoarHeirActive
                && health != null && !health.IsDead && actor != null;
            if (visible && visuals == null)
            {
                visuals = new GameObject("RoarHeirGoldenAccent").transform;
                visuals.SetParent(transform, false);
                for (int i = 0; i < motes.Length; i++)
                {
                    var mote = new GameObject("GoldenAsh" + i).AddComponent<SpriteRenderer>();
                    mote.transform.SetParent(visuals, false);
                    mote.sprite = EliteAuraVfx.SharedMoteSprite;
                    motes[i] = mote;
                }
            }
            if (visuals != null) visuals.gameObject.SetActive(visible);
        }
        private void LateUpdate()
        {
            if (!IsVisible || actor == null) return;
            float phase = Time.time * Mathf.PI;
            for (int i = 0; i < motes.Length; i++)
            {
                var mote = motes[i];
                mote.enabled = actor.enabled;
                mote.sortingLayerID = actor.sortingLayerID;
                mote.sortingOrder = actor.sortingOrder - 1;
                float wave = Mathf.Sin(phase + i * .8f);
                if (i < 5)
                {
                    // Stable local anchor; animation frame/canvas changes cannot make it jump.
                    mote.transform.localPosition = new Vector3((i - 2) * .14f,
                        1.28f + (2 - Mathf.Abs(i - 2)) * .075f + wave * .025f, 0);
                    mote.transform.localScale = new Vector3(.032f, .065f + (i == 2 ? .025f : 0), 1);
                }
                else
                {
                    float angle = phase * .5f + i * Mathf.PI * 2 / 3;
                    mote.transform.localPosition = new Vector3(Mathf.Cos(angle) * .4f,
                        .65f + Mathf.Sin(angle) * .42f, 0);
                    mote.transform.localScale = Vector3.one * .028f;
                }
                mote.color = new Color(1f, .76f, .3f, .5f + .15f * wave);
            }
        }
        private void OnDestroy()
        {
            if (visuals != null) Destroy(visuals.gameObject);
        }
    }
}
