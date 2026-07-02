using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// A one-way progression gate (Docs/12 2026-06-20). Stays closed until the boss named by
    /// <see cref="requiredBossId"/> has been cleared (tracked by <see cref="DungeonProgress"/>,
    /// persisted in the save file), then opens permanently. Opening disables the blocking collider
    /// and hides the barrier visual so the player can pass; the clear is non-volatile, so re-killing
    /// a regenerated boss never re-closes it.
    ///
    /// Refreshes on enable and on every <see cref="DungeonProgress.OnChanged"/>, so a save load that
    /// restores a clear opens the gate immediately, and a fresh run keeps it shut until the kill.
    ///
    /// Attach to: a gate GameObject carrying a non-trigger Collider2D barrier (e.g. DungeonGate_Demo01).
    /// </summary>
    public class DungeonGate : MonoBehaviour
    {
        [Tooltip("BossController.bossId that must be cleared for this gate to open. Must match the boss's id exactly.")]
        [SerializeField] private string requiredBossId = "veilwarden";

        [Tooltip("Non-trigger collider that blocks passage while closed; disabled when the gate opens. Usually the Collider2D on this same GameObject.")]
        [SerializeField] private Collider2D blockingCollider;

        [Tooltip("Optional barrier visual hidden when the gate opens (e.g. this GameObject's SpriteRenderer). Leave empty for an invisible gate.")]
        [SerializeField] private SpriteRenderer barrierVisual;

        private bool isOpen;

        /// <summary>True once the gate has opened.</summary>
        public bool IsOpen => isOpen;

        /// <summary>The boss id this gate waits on.</summary>
        public string RequiredBossId => requiredBossId;

        private void OnEnable()
        {
            DungeonProgress.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            DungeonProgress.OnChanged -= Refresh;
        }

        /// <summary>Re-evaluates open/closed from current progression. Safe to call any time.</summary>
        public void Refresh()
        {
            SetOpen(DungeonProgress.IsBossClearedStatic(requiredBossId));
        }

        /// <summary>Applies an open/closed state to the collider and visual.</summary>
        public void SetOpen(bool open)
        {
            isOpen = open;
            if (blockingCollider != null)
            {
                blockingCollider.enabled = !open;
            }
            if (barrierVisual != null)
            {
                barrierVisual.enabled = !open;
            }
        }
    }
}
