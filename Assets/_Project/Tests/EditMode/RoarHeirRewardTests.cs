using System;
using System.IO;
using System.Linq;
using AshenVeil.Items;
using AshenVeil.Progression;
using NUnit.Framework;
using UnityEngine;

namespace AshenVeil.Tests.EditMode
{
    public sealed class RoarHeirRewardTests
    {
        private const string Id = AshenImprintCatalog.RoarHeirId;
        private ItemSetData Set => Resources.Load<ItemSetData>("Set_AshenRoar");
        private AshenImprintCatalog Catalog => Resources.Load<AshenImprintCatalog>("AshenImprints");
        private AshenImprintModel Full() => new AshenImprintModel(Catalog.Definitions,
            new AshenImprintState { migrationVersion = 1, equipmentIds = Set.Members.Select(i => i.ItemId).ToList() });

        [Test]
        public void Collection_UsesSixDistinctMemberIds_RetainsDiscardedHistory_AndRequiresClaim()
        {
            var old = new AshenImprintState { migrationVersion = 1,
                equipmentIds = Set.Members.Take(5).Select(i => i.ItemId).ToList() };
            old.equipmentIds.Add(old.equipmentIds[0]);
            old.equipmentIds.Add("item.unrelated");
            var model = new AshenImprintModel(Catalog.Definitions, old);
            var definition = Catalog.Definitions.Single(d => d.id == Id);
            Assert.That(model.Progress(definition), Is.EqualTo(5));
            Assert.That(model.TryClaimImprint(Id, () => true), Is.EqualTo(ImprintClaimResult.Locked));
            model.RecordEquipment(Set.Members[5].ItemId);
            model.RecordEquipment(Set.Members[5].ItemId);
            Assert.That(model.Progress(definition), Is.EqualTo(6));
            Assert.That(model.IsComplete(Id), Is.True);
            Assert.That(model.IsRewardClaimed(Id), Is.False);
            Assert.That(model.Bonuses(), Is.Empty); // 7 collected types; special reward is not a flat passive
            var loaded = new AshenImprintModel(Catalog.Definitions,
                JsonUtility.FromJson<AshenImprintState>(JsonUtility.ToJson(model.Snapshot())));
            loaded.Migrate(Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>());
            Assert.That(loaded.Progress(definition), Is.EqualTo(6));
            Assert.That(loaded.CanClaimImprint(Id), Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FailedSave_NeverExposesStagedReward_AndCanRetry(bool throws)
        {
            var model = Full();
            int changed = 0;
            bool snapshotStaged = false, rewardVisible = true;
            ImprintClaimResult reentrant = ImprintClaimResult.Success;
            model.OnChanged += () => changed++;
            var result = model.TryClaimImprint(Id, () => {
                snapshotStaged = model.Snapshot().claimedImprintIds.Contains(Id);
                rewardVisible = model.IsRewardClaimed(Id);
                reentrant = model.TryClaimImprint(Id, () => true);
                if (throws) throw new IOException("Simulated write failure");
                return false;
            });
            Assert.That(result, Is.EqualTo(ImprintClaimResult.SaveFailed));
            Assert.That(snapshotStaged, Is.True);
            Assert.That(rewardVisible, Is.False);
            Assert.That(reentrant, Is.EqualTo(ImprintClaimResult.Busy));
            Assert.That(changed, Is.Zero);
            Assert.That(model.Snapshot().claimedImprintIds, Is.Empty);
            Assert.That(model.CanClaimImprint(Id), Is.True);
            Assert.That(model.TryClaimImprint(Id, () => true), Is.EqualTo(ImprintClaimResult.Success));
        }

        [Test]
        public void SuccessfulClaim_SavesOnce_BlocksReentry_AndRemainsCharacterScoped()
        {
            var model = Full();
            int writes = 0;
            AshenImprintState disk = null;
            model.OnChanged += () => Assert.That(model.TryClaimImprint(Id, () => true), Is.EqualTo(ImprintClaimResult.Busy));
            Assert.That(model.TryClaimImprint(Id, () => {
                writes++;
                disk = JsonUtility.FromJson<AshenImprintState>(JsonUtility.ToJson(model.Snapshot()));
                return true;
            }), Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(model.TryClaimImprint(Id, () => { writes++; return true; }), Is.EqualTo(ImprintClaimResult.AlreadyClaimed));
            Assert.That(writes, Is.EqualTo(1));
            Assert.That(new AshenImprintModel(Catalog.Definitions, disk).IsRewardClaimed(Id), Is.True);
            Assert.That(Full().IsRewardClaimed(Id), Is.False);
            Assert.That(model.Claimed, Is.False); // separate from the random Relic milestone
            Assert.That(model.RewardItemId, Is.Empty);
        }

        [Test]
        public void OldJsonWithoutClaimList_RecognizesCollection_ButDoesNotGrantReward()
        {
            string json = JsonUtility.ToJson(new AshenImprintState {
                migrationVersion = 1, equipmentIds = Set.Members.Select(i => i.ItemId).ToList()
            }).Replace(",\"claimedImprintIds\":[]", "");
            var loaded = new AshenImprintModel(Catalog.Definitions, JsonUtility.FromJson<AshenImprintState>(json));
            Assert.That(loaded.IsComplete(Id), Is.True);
            Assert.That(loaded.IsRewardClaimed(Id), Is.False);
            Assert.That(loaded.CanClaimImprint(Id), Is.True);
        }
    }
}
