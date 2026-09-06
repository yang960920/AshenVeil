using System.Linq;
using AshenVeil.Boss;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    public class VeilwardenWalkArtTests
    {
        private const string Art = "Assets/_Project/Art/Bosses/Veilwarden/Walk";
        private const string Anim = "Assets/_Project/Animation/Bosses/Veilwarden";
        private static readonly string[] Directions = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };
        private static readonly Vector2[] Positions = { new Vector2(1, -1), Vector2.down,
            new Vector2(-1, -1), Vector2.left, new Vector2(-1, 1), Vector2.up,
            new Vector2(1, 1), Vector2.right };

        [Test]
        public void WalkSheets_KeepAttackCanvasAndIdleGroundScale()
        {
            foreach (string d in Directions)
            {
                string path = $"{Art}/Veilwarden_Walk8_{d}.png";
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(6272, texture.width);
                Assert.AreEqual(5376, texture.height);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsFalse(importer.isReadable);
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(42, sprites.Length);
                foreach (var sprite in sprites)
                {
                    Assert.AreEqual(new Vector2(896, 896), sprite.rect.size);
                    Assert.AreEqual(400f, sprite.pixelsPerUnit);
                    Assert.AreEqual(448f, sprite.pivot.x, .01f);
                    Assert.AreEqual(512f * .136439234f + 192f, sprite.pivot.y, .01f);
                }
            }
        }

        [Test]
        public void WalkClips_LoopAllFortyTwoFramesAtThirtyFps()
        {
            foreach (string d in Directions)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Anim}/Veilwarden_Walk8_{d}.anim");
                Assert.IsNotNull(clip);
                Assert.AreEqual(30f, clip.frameRate);
                Assert.AreEqual(BossAnimator.WalkDurationSeconds, clip.length, .0001f);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                Assert.AreEqual(typeof(SpriteRenderer), binding.type);
                Assert.AreEqual(string.Empty, binding.path);
                var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(42, keys.Length);
                for (int i = 0; i < keys.Length; i++)
                {
                    Assert.AreEqual(i / 30f, keys[i].time, .0001f);
                    Assert.AreEqual($"Veilwarden_Walk8_{d}_{i:00}", keys[i].value.name);
                }
                Assert.IsEmpty(AnimationUtility.GetCurveBindings(clip), "Walk must not animate root position or combat values.");
            }
        }

        [Test]
        public void Controller_WalkDirectionsAndImmediateTransitionsAreUnique()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>($"{Anim}/Veilwarden_Idle.controller");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.states.Single(s => s.state.name == "Idle").state;
            var walk = machine.states.Single(s => s.state.name == "Walk").state;
            var attack = machine.states.Single(s => s.state.name == "Attack").state;
            Assert.AreSame(idle, machine.defaultState);
            var tree = walk.motion as BlendTree;
            Assert.IsNotNull(tree);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual(8, tree.children.Length);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            for (int i = 0; i < 8; i++)
            {
                Assert.AreEqual($"Veilwarden_Walk8_{Directions[i]}", tree.children[i].motion.name);
                Assert.Less(Vector2.Distance(Positions[i].normalized, tree.children[i].position), .001f);
            }
            CheckTransition(idle, walk, "IsMoving", AnimatorConditionMode.If);
            CheckTransition(walk, idle, "IsMoving", AnimatorConditionMode.IfNot);
            CheckTransition(walk, attack, "Attack", AnimatorConditionMode.If);
        }

        private static void CheckTransition(AnimatorState from, AnimatorState to, string parameter, AnimatorConditionMode mode)
        {
            var transition = from.transitions.Single(t => t.destinationState == to);
            Assert.IsFalse(transition.hasExitTime);
            Assert.AreEqual(0f, transition.duration);
            Assert.AreEqual(parameter, transition.conditions.Single().parameter);
            Assert.AreEqual(mode, transition.conditions.Single().mode);
        }
    }
}
