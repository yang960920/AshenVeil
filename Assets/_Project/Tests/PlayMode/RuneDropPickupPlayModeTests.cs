using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Player;
using AshenVeil.Runes;

namespace AshenVeil.Tests.PlayMode
{
    public class RuneDropPickupPlayModeTests
    {
        [UnityTest]
        public IEnumerator RuneDrop_PickupAddsRuneWithoutUsingEquipmentBag()
        {
            GameObject player = new GameObject("RunePickupPlayer") { tag = "Player" };
            GameObject dropObject = new GameObject("RunePickupDrop");
            SkillRuneData rune = ScriptableObject.CreateInstance<SkillRuneData>();
            try
            {
                Rigidbody2D body = player.AddComponent<Rigidbody2D>();
                body.gravityScale = 0f;
                player.AddComponent<CircleCollider2D>().isTrigger = true;
                PlayerRunes playerRunes = player.AddComponent<PlayerRunes>();
                PlayerPickup pickup = player.AddComponent<PlayerPickup>();
                Assert.NotNull(pickup);

                rune.Configure("test.rune.pickup", "test.rune.name", "test.rune.desc",
                    null, RuneSlotFamily.Transform, ItemRarity.Rare, null);
                CircleCollider2D dropTrigger = dropObject.AddComponent<CircleCollider2D>();
                dropTrigger.isTrigger = true;
                RuneDrop drop = dropObject.AddComponent<RuneDrop>();
                drop.Initialize(rune);

                player.transform.position = Vector3.zero;
                dropObject.transform.position = Vector3.zero;
                Physics2D.SyncTransforms();
                yield return new WaitForFixedUpdate();
                yield return null;

                Assert.AreEqual(1, playerRunes.Inventory.GetCount("test.rune.pickup"));
                Assert.AreEqual(0, player.GetComponent<AshenVeil.Inventory.Inventory>().Count,
                    "Hidden runes must not occupy equipment inventory slots.");
                Assert.IsTrue(drop == null || drop.Consumed);
            }
            finally
            {
                Object.Destroy(player);
                Object.Destroy(dropObject);
                Object.Destroy(rune);
            }
        }
    }
}
