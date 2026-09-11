using System.Linq;
using AshenVeil.Boss;
using AshenVeil.Combat;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    public class VeilwardenIdleArtTests
    {
        private const string SheetFolder =
            "Assets/_Project/Art/Bosses/Veilwarden/Idle";
        private const string AnimationFolder =
            "Assets/_Project/Animation/Bosses/Veilwarden";
        private const string ControllerPath =
            AnimationFolder + "/Veilwarden_Idle.controller";
        private const string PrefabPath =
            "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab";

        private static readonly string[] Directions =
            { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        [Test]
        public void IdleSheets_AreFullResolutionAndContainThirtyTwoSprites()
        {
            foreach (string direction in Directions)
            {
                string path = $"{SheetFolder}/Veilwarden_Idle8_{direction}.png";
                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(4096, texture.width, path);
                Assert.AreEqual(2048, texture.height, path);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>().OrderBy(sprite => sprite.name).ToArray();
                Assert.AreEqual(32, sprites.Length, path);
                Assert.That(sprites.All(sprite => sprite.rect.size == new Vector2(512f, 512f)));
            }
        }

        [Test]
        public void IdleClips_LoopForExactlyTwoPointFiveSixSeconds()
        {
            foreach (string direction in Directions)
            {
                string path = $"{AnimationFolder}/Veilwarden_Idle8_{direction}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(12.5f, clip.frameRate, 0.0001f, path);
                Assert.AreEqual(2.56f, clip.length, 0.0001f, path);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip)
                    .Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, path);
            }
        }

        [Test]
        public void Controller_HasDirectionalIdleTreeAndExpectedParameters()
        {
            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller);
            CollectionAssert.AreEquivalent(new[] { "DirX", "DirY", "Attack", "IsMoving", "Dead" },
                controller.parameters.Select(parameter => parameter.name));
            Assert.That(controller.parameters.Where(parameter => parameter.name == "DirX" || parameter.name == "DirY").All(parameter =>
                parameter.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(AnimatorControllerParameterType.Trigger,
                controller.parameters.Single(parameter => parameter.name == "Attack").type);
            Assert.AreEqual(AnimatorControllerParameterType.Bool,
                controller.parameters.Single(parameter => parameter.name == "IsMoving").type);

            AnimatorState state = controller.layers[0].stateMachine.defaultState;
            Assert.AreEqual("Idle", state.name);
            Assert.IsInstanceOf<BlendTree>(state.motion);
            var tree = (BlendTree)state.motion;
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
        }

        [Test]
        public void ActiveIdle_UsesApprovedGreatswordGuardInEveryDirection()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            var tree = (BlendTree)controller.layers[0].stateMachine.defaultState.motion;
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            for (int i = 0; i < Directions.Length; i++)
            {
                var guard = tree.children[i].motion as AnimationClip;
                Assert.IsNotNull(guard);
                Assert.AreEqual($"Veilwarden_Guard8_{Directions[i]}", guard.name);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(guard).loopTime);
                var keys = AnimationUtility.GetObjectReferenceCurve(guard, binding);
                Assert.IsNotEmpty(keys);
                Assert.That(keys.All(k => k.value != null && k.value.name == $"Veilwarden_Attack8_{Directions[i]}_00"));
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.AreEqual("Veilwarden_Attack8_S_00", prefab.GetComponent<SpriteRenderer>().sprite.name);
            Assert.That(controller.animationClips.All(c => !c.name.StartsWith("Veilwarden_Idle8_")),
                "The old shield appearance must not be reachable from the active controller.");
        }

        [Test]
        public void ExistingPrefab_IsAnimatedWithoutChangingGameplayValues()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab);
            Assert.IsNotNull(prefab.GetComponent<Animator>());
            Assert.IsNotNull(prefab.GetComponent<BossAnimator>());
            Assert.AreEqual(ControllerPath, AssetDatabase.GetAssetPath(
                prefab.GetComponent<Animator>().runtimeAnimatorController));
            Assert.AreEqual(new Vector3(2.2f, 2.2f, 1f), prefab.transform.localScale);
            Assert.AreEqual(Color.white, prefab.GetComponent<SpriteRenderer>().color);
            Assert.AreEqual(600f, prefab.GetComponent<Health>().MaxHealth);

            var serialized = new SerializedObject(prefab.GetComponent<BossController>());
            Assert.AreEqual("veilwarden", serialized.FindProperty("bossId").stringValue);
            Assert.AreEqual(8f, serialized.FindProperty("aggroRange").floatValue);
            Assert.AreEqual(1.6f, serialized.FindProperty("moveSpeed").floatValue);
            Assert.AreEqual(3.5f, serialized.FindProperty("patternInterval").floatValue);
            Assert.AreEqual(20f, serialized.FindProperty("cleaveDamage").floatValue);
            Assert.AreEqual(16f, serialized.FindProperty("circleDamage").floatValue);
            Assert.AreEqual(3, serialized.FindProperty("addCount").intValue);
        }
    }
}
