using UnityEngine;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Plain C# spawn-timing model used by <see cref="EnemySpawner"/>. Holds no Unity scene state
    /// so it is unit-testable in EditMode. Rules:
    /// - A spawn becomes ready every <c>interval</c> seconds.
    /// - At most one spawn is reported per Tick call (no burst catch-up after a long frame).
    /// - While the alive count is at <c>maxAlive</c>, the timer holds at "ready" so the next kill
    ///   is replaced promptly instead of waiting a full interval.
    /// </summary>
    public class SpawnScheduler
    {
        private readonly float interval;
        private readonly int maxAlive;
        private float timer;

        /// <param name="interval">Seconds between spawns. Clamped to at least 0.05.</param>
        /// <param name="maxAlive">Maximum concurrent alive enemies. 0 disables spawning entirely.</param>
        public SpawnScheduler(float interval, int maxAlive)
        {
            this.interval = Mathf.Max(0.05f, interval);
            this.maxAlive = Mathf.Max(0, maxAlive);
            timer = this.interval;
        }

        /// <summary>Maximum concurrent alive enemies this scheduler allows.</summary>
        public int MaxAlive => maxAlive;

        /// <summary>
        /// Advances the timer and reports whether the caller should spawn one enemy now.
        /// Negative deltas are ignored.
        /// </summary>
        public bool Tick(float deltaTime, int aliveCount)
        {
            timer -= Mathf.Max(0f, deltaTime);
            if (timer > 0f)
            {
                return false;
            }

            if (aliveCount >= maxAlive)
            {
                // Hold at "ready": the moment a slot frees up, the next Tick spawns.
                timer = 0f;
                return false;
            }

            timer = interval;
            return true;
        }
    }
}
