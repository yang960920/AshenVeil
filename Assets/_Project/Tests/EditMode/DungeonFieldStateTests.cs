using NUnit.Framework;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the runtime-only kill ledger behind "cleared rooms stay cleared" (Docs/12
    /// 2026-07-03): per-spawner accumulation, the per-spawner forget (EnemySpawner.ResetField)
    /// versus the full wipe (the healer's dungeon reset via MapResetService), and empty-id
    /// safety. Persistence deliberately does not exist - quitting the game refills the dungeon.
    /// </summary>
    public class DungeonFieldStateTests
    {
        [SetUp]
        public void SetUp()
        {
            DungeonFieldState.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            DungeonFieldState.Clear();
        }

        [Test]
        public void RecordKill_AccumulatesPerSpawner()
        {
            DungeonFieldState.RecordKill("EnemySpawner_R1");
            DungeonFieldState.RecordKill("EnemySpawner_R1");
            DungeonFieldState.RecordKill("EnemySpawner_R2");

            Assert.AreEqual(2, DungeonFieldState.GetKilled("EnemySpawner_R1"));
            Assert.AreEqual(1, DungeonFieldState.GetKilled("EnemySpawner_R2"));
            Assert.AreEqual(0, DungeonFieldState.GetKilled("EnemySpawner_R3"), "Unknown ids report zero kills.");
        }

        [Test]
        public void ClearSpawner_ForgetsOnlyThatSpawner()
        {
            DungeonFieldState.RecordKill("EnemySpawner_R1");
            DungeonFieldState.RecordKill("EnemySpawner_R2");

            DungeonFieldState.ClearSpawner("EnemySpawner_R1");

            Assert.AreEqual(0, DungeonFieldState.GetKilled("EnemySpawner_R1"));
            Assert.AreEqual(1, DungeonFieldState.GetKilled("EnemySpawner_R2"),
                "A per-spawner forget must not leak into other rooms.");
        }

        [Test]
        public void Clear_ForgetsEverything()
        {
            DungeonFieldState.RecordKill("EnemySpawner_R1");
            DungeonFieldState.RecordKill("EnemySpawner_R2");

            DungeonFieldState.Clear();

            Assert.AreEqual(0, DungeonFieldState.GetKilled("EnemySpawner_R1"));
            Assert.AreEqual(0, DungeonFieldState.GetKilled("EnemySpawner_R2"));
        }

        [Test]
        public void EmptyIds_AreSafeNoOps()
        {
            Assert.DoesNotThrow(() =>
            {
                DungeonFieldState.RecordKill(null);
                DungeonFieldState.RecordKill(string.Empty);
                DungeonFieldState.ClearSpawner(null);
                DungeonFieldState.ClearSpawner(string.Empty);
            });
            Assert.AreEqual(0, DungeonFieldState.GetKilled(null));
            Assert.AreEqual(0, DungeonFieldState.GetKilled(string.Empty));
        }
    }
}
