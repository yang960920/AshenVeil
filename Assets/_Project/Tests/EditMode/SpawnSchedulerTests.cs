using NUnit.Framework;
using AshenVeil.Enemy;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the spawn-timing rules: interval, alive cap, ready-hold, and clamping.</summary>
    public class SpawnSchedulerTests
    {
        [Test]
        public void Tick_BeforeFirstInterval_DoesNotSpawn()
        {
            var scheduler = new SpawnScheduler(4f, 6);
            Assert.IsFalse(scheduler.Tick(3.9f, 0));
        }

        [Test]
        public void Tick_AfterFullInterval_SpawnsOnce()
        {
            var scheduler = new SpawnScheduler(4f, 6);
            Assert.IsTrue(scheduler.Tick(4f, 0));
        }

        [Test]
        public void Tick_AccumulatesAcrossCalls()
        {
            var scheduler = new SpawnScheduler(4f, 6);
            Assert.IsFalse(scheduler.Tick(2f, 0));
            Assert.IsTrue(scheduler.Tick(2f, 0));
        }

        [Test]
        public void Tick_AfterSpawn_RequiresFullIntervalAgain()
        {
            var scheduler = new SpawnScheduler(4f, 6);
            scheduler.Tick(4f, 0);
            Assert.IsFalse(scheduler.Tick(3.9f, 1));
            Assert.IsTrue(scheduler.Tick(0.1f, 1));
        }

        [Test]
        public void Tick_LongFrame_SpawnsOnlyOnce()
        {
            // No burst catch-up: a 40-second hitch must not dump 10 enemies at once.
            var scheduler = new SpawnScheduler(4f, 6);
            Assert.IsTrue(scheduler.Tick(40f, 0));
            Assert.IsFalse(scheduler.Tick(0f, 1));
        }

        [Test]
        public void Tick_AtAliveCap_DoesNotSpawn()
        {
            var scheduler = new SpawnScheduler(4f, 2);
            Assert.IsFalse(scheduler.Tick(10f, 2));
        }

        [Test]
        public void Tick_HeldReadyWhileCapped_SpawnsImmediatelyAfterKill()
        {
            var scheduler = new SpawnScheduler(4f, 2);
            Assert.IsFalse(scheduler.Tick(10f, 2));
            // A kill frees a slot; the held-ready timer spawns without waiting another interval.
            Assert.IsTrue(scheduler.Tick(0.01f, 1));
        }

        [Test]
        public void Tick_ZeroMaxAlive_NeverSpawns()
        {
            var scheduler = new SpawnScheduler(4f, 0);
            Assert.IsFalse(scheduler.Tick(100f, 0));
        }

        [Test]
        public void Tick_NegativeDelta_IsIgnored()
        {
            var scheduler = new SpawnScheduler(4f, 6);
            Assert.IsFalse(scheduler.Tick(-100f, 0));
            Assert.IsFalse(scheduler.Tick(3.9f, 0));
            Assert.IsTrue(scheduler.Tick(0.1f, 0));
        }

        [Test]
        public void Constructor_ClampsNonPositiveInterval()
        {
            // A zero interval must not divide-by-zero or spawn every frame forever; it clamps to 0.05.
            var scheduler = new SpawnScheduler(0f, 1);
            Assert.IsTrue(scheduler.Tick(0.05f, 0));
            Assert.IsFalse(scheduler.Tick(0f, 0));
        }
    }
}
