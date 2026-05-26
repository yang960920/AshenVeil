using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.UI
{
    /// <summary>
    /// Pool of reusable <see cref="DamageText"/> instances. One pool object lives in the scene.
    /// Attach to: DamageTextPool.prefab (placed once per gameplay scene).
    /// Use the static <see cref="Spawn"/> method to show a number; the pool handles instantiation and recycling.
    /// </summary>
    public class DamageTextPool : MonoBehaviour
    {
        [Tooltip("Prefab used to spawn damage numbers. Must have a DamageText component on the root.")]
        [SerializeField] private DamageText damageTextPrefab;

        [Tooltip("Initial pool size pre-warmed on Awake.")]
        [SerializeField] private int prewarmCount = 8;

        private static DamageTextPool instance;

        private readonly Queue<DamageText> available = new Queue<DamageText>();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate DamageTextPool detected; disabling extra instance.", this);
                enabled = false;
                return;
            }

            instance = this;

            if (damageTextPrefab == null)
            {
                Debug.LogError("DamageTextPool has no prefab assigned; damage numbers will not be shown.", this);
                return;
            }

            for (int i = 0; i < prewarmCount; i++)
            {
                available.Enqueue(CreateInstance());
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>Spawns a damage number at the given world position. Safe to call when no pool exists (does nothing).</summary>
        public static void Spawn(Vector3 worldPosition, float damage)
        {
            if (instance == null || instance.damageTextPrefab == null || damage <= 0f)
            {
                return;
            }

            DamageText text = instance.available.Count > 0 ? instance.available.Dequeue() : instance.CreateInstance();
            text.Spawn(worldPosition, damage, instance);
        }

        /// <summary>Returns a text to the pool. Called by DamageText when its lifetime ends.</summary>
        public void Return(DamageText text)
        {
            if (text == null)
            {
                return;
            }

            text.gameObject.SetActive(false);
            available.Enqueue(text);
        }

        private DamageText CreateInstance()
        {
            DamageText text = Instantiate(damageTextPrefab, transform);
            text.gameObject.SetActive(false);
            return text;
        }
    }
}
