using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Player;

namespace AshenVeil.Progression
{
    /// <summary>
    /// Development-only recorder that feeds RunTelemetry from live events: kills (KillEvents),
    /// level-ups (PlayerProgression), deaths (player Health), and potion uses (PotionFlask
    /// charge drops). Drops are reported by LootDropper directly.
    /// Attach to: a dev-only "RunTelemetry" GameObject in the gameplay scene (optional - the
    /// game runs identically without it). Right-click the component header > "Dump Run
    /// Telemetry Report" to print the baseline report to the Console.
    /// </summary>
    public class RunTelemetryRecorder : MonoBehaviour
    {
        [Tooltip("Player to observe. Falls back to the Player tag when empty.")]
        [SerializeField] private PlayerController player;

        private PlayerProgression progression;
        private Health health;
        private PotionFlask flask;
        private int lastCharges = -1;
        private bool subscribed;

        private void Start()
        {
            if (player == null)
            {
                GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
                if (playerGo != null)
                {
                    player = playerGo.GetComponent<PlayerController>();
                }
            }

            if (player == null)
            {
                Debug.LogWarning("RunTelemetryRecorder found no player; nothing will be recorded.", this);
                return;
            }

            progression = player.GetComponent<PlayerProgression>();
            health = player.GetComponent<Health>();
            flask = player.GetComponent<PotionFlask>();

            if (progression != null) progression.OnLevelUp += HandleLevelUp;
            if (health != null) health.OnDied += HandleDeath;
            if (flask != null)
            {
                lastCharges = flask.Charges;
                flask.OnChargesChanged += HandleChargesChanged;
            }
            KillEvents.OnEnemyKilledDetailed += HandleKill;
            subscribed = true;

            if (!RunTelemetry.RunActive)
            {
                RunTelemetry.BeginRun(Time.time);
            }
        }

        private void OnDestroy()
        {
            if (!subscribed)
            {
                return;
            }
            if (progression != null) progression.OnLevelUp -= HandleLevelUp;
            if (health != null) health.OnDied -= HandleDeath;
            if (flask != null) flask.OnChargesChanged -= HandleChargesChanged;
            KillEvents.OnEnemyKilledDetailed -= HandleKill;
        }

        private void Update()
        {
            RunTelemetry.RecordFrame(Time.unscaledDeltaTime);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f10Key.wasPressedThisFrame)
            {
                DumpReport();
            }
#endif
        }

        private void HandleKill(string enemyId, int xpAmount)
        {
            RunTelemetry.RecordKill(xpAmount, enemyId);
        }

        private void HandleLevelUp(int newLevel)
        {
            RunTelemetry.RecordLevelUp(newLevel, Time.time);
        }

        private void HandleDeath()
        {
            RunTelemetry.RecordDeath();
        }

        // The flask raises one event for both refills and uses; only a DROP in charges is a use.
        private void HandleChargesChanged()
        {
            if (flask == null)
            {
                return;
            }
            int charges = flask.Charges;
            if (lastCharges >= 0 && charges < lastCharges)
            {
                RunTelemetry.RecordPotionUse();
            }
            lastCharges = charges;
        }

        /// <summary>Prints the current run report to the Console (owner baseline notes).</summary>
        [ContextMenu("Dump Run Telemetry Report")]
        public void DumpReport()
        {
            Debug.Log(RunTelemetry.BuildReport(Time.time), this);
        }
    }
}
