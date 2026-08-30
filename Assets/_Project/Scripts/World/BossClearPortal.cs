using UnityEngine;
using AshenVeil.Progression;

namespace AshenVeil.World
{
    /// <summary>
    /// Reveals a next-region portal after a required boss has been cleared. The visual can be
    /// delivered before the destination scene exists: travel stays disabled until ScenePortal has
    /// a non-empty destination that is present in Build Settings. Boss-clear progression remains
    /// permanent across save/load and field regeneration through DungeonProgress.
    /// </summary>
    [DisallowMultipleComponent]
    public class BossClearPortal : MonoBehaviour
    {
        [Tooltip("BossController.bossId required to reveal this portal.")]
        [SerializeField] private string requiredBossId = "veilwarden";

        [Tooltip("Visual child revealed after the boss clear. Keep this separate from the controller root so the subscription remains active while hidden.")]
        [SerializeField] private GameObject portalVisualRoot;

        [Tooltip("Travel trigger. It remains disabled when the destination scene is not ready.")]
        [SerializeField] private Collider2D portalTrigger;

        [Tooltip("Scene travel component. The builder may leave its destination empty for a future-region placeholder.")]
        [SerializeField] private ScenePortal scenePortal;

        [Tooltip("Player progression that receives the one-time final encounter clear reward.")]
        [SerializeField] private PlayerProgression playerProgression;

        [Tooltip("XP granted only on the first clear of the required boss. Re-fights and save restoration never repay it.")]
        [SerializeField] private int firstClearXp = 300;

        private bool isUnlocked;
        private bool canTravel;

        public bool IsUnlocked => isUnlocked;
        public bool CanTravel => canTravel;
        public string RequiredBossId => requiredBossId;

        private void Awake()
        {
            ResolvePlayerProgression();
        }

        private void OnEnable()
        {
            DungeonProgress.OnChanged += Refresh;
            DungeonProgress.OnBossFirstCleared += HandleBossFirstCleared;
            ResolvePlayerProgression();
            Refresh();
        }

        private void OnDisable()
        {
            DungeonProgress.OnChanged -= Refresh;
            DungeonProgress.OnBossFirstCleared -= HandleBossFirstCleared;
        }

        /// <summary>Re-evaluates reveal and travel state after a kill or save restoration.</summary>
        public void Refresh()
        {
            isUnlocked = DungeonProgress.IsBossClearedStatic(requiredBossId);
            if (portalVisualRoot != null)
            {
                portalVisualRoot.SetActive(isUnlocked);
            }

            string targetScene = scenePortal != null ? scenePortal.TargetSceneName : string.Empty;
            canTravel = isUnlocked
                && !string.IsNullOrWhiteSpace(targetScene)
                && Application.CanStreamedLevelBeLoaded(targetScene);

            if (portalTrigger != null)
            {
                portalTrigger.enabled = canTravel;
            }
            if (scenePortal != null)
            {
                scenePortal.enabled = canTravel;
            }
        }

        private void HandleBossFirstCleared(string bossId)
        {
            if (!string.Equals(bossId, requiredBossId, System.StringComparison.Ordinal)
                || firstClearXp <= 0)
            {
                return;
            }

            ResolvePlayerProgression();
            if (playerProgression != null)
            {
                playerProgression.AddXp(firstClearXp);
            }
        }

        private void ResolvePlayerProgression()
        {
            if (playerProgression != null)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerProgression = player.GetComponent<PlayerProgression>();
            }
        }

        private void OnValidate()
        {
            requiredBossId = string.IsNullOrWhiteSpace(requiredBossId)
                ? "veilwarden"
                : requiredBossId.Trim();
            if (firstClearXp < 0)
            {
                firstClearXp = 0;
            }
        }
    }
}
