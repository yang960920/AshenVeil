using System;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Global kill signal for the player's on-kill effects and run telemetry. XpReward reports
    /// each enemy death it rewards (so bosses and spawner enemies are all covered by the same
    /// path that already grants XP). Plain static state like WaypointProgress - listeners are
    /// player-side components (PlayerPassiveTree conditional hooks, RunTelemetryRecorder).
    /// Typed definition/receiver signals also drive the character's permanent imprint ledger.
    /// </summary>
    public static class KillEvents
    {
        /// <summary>Raised once per rewarded enemy kill, with the XP amount that was granted.</summary>
        public static event Action<int> OnEnemyKilled;

        /// <summary>Development telemetry signal: enemy object name plus rewarded XP.</summary>
        public static event Action<string, int> OnEnemyKilledDetailed;
        public static event Action<AshenVeil.Enemy.EnemyData, AshenVeil.Progression.PlayerProgression, ulong> OnClassifiedEnemyKilled;
        private static ulong killSequence;

        public static void ReportClassifiedKill(AshenVeil.Enemy.EnemyData definition,
            AshenVeil.Progression.PlayerProgression receiver)
        {
            if (definition != null && receiver != null)
                OnClassifiedEnemyKilled?.Invoke(definition, receiver, ++killSequence);
        }

        /// <summary>Reports one enemy kill. Called by XpReward.HandleDeath.</summary>
        public static void ReportEnemyKilled(int xpAmount, string enemyId = "")
        {
            OnEnemyKilled?.Invoke(xpAmount);
            OnEnemyKilledDetailed?.Invoke(enemyId ?? string.Empty, xpAmount);
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (WaypointProgress, SceneFlow).
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnEnemyKilled = null;
            OnEnemyKilledDetailed = null;
            OnClassifiedEnemyKilled = null;
            killSequence = 0;
        }
    }
}
