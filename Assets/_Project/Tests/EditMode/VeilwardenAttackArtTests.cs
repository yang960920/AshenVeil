using System.Linq;
using AshenVeil.Boss;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    public class VeilwardenAttackArtTests
    {
        private const string Art = "Assets/_Project/Art/Bosses/Veilwarden/Attack";
        private const string Anim = "Assets/_Project/Animation/Bosses/Veilwarden";
        private static readonly string[] Directions = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        [Test]
        public void AttackSheets_KeepIdleScaleAndPaddedGroundPivot()
        {
            foreach (string d in Directions)
            {
                string path = $"{Art}/Veilwarden_Attack8_{d}.png";
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(7168, texture.width);
                Assert.AreEqual(4480, texture.height);
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(38, sprites.Length);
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
        public void AttackClips_PlayAllFramesInOrderOnceAtThirtyFps()
        {
            foreach (string d in Directions)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Anim}/Veilwarden_Attack8_{d}.anim");
                Assert.IsNotNull(clip);
                Assert.AreEqual(30f, clip.frameRate);
                Assert.AreEqual(BossAnimator.AttackDurationSeconds, clip.length, .0001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime);
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(38, keys.Length);
                for (int i = 0; i < keys.Length; i++)
                {
                    Assert.AreEqual(i / 30f, keys[i].time, .0001f);
                    Assert.AreEqual($"Veilwarden_Attack8_{d}_{i:00}", keys[i].value.name);
                }
            }
        }

        [Test]
        public void Controller_AttackUsesAllDirectionsAndReturnsToExistingIdle()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>($"{Anim}/Veilwarden_Idle.controller");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.states.Single(s => s.state.name == "Idle").state;
            var attack = machine.states.Single(s => s.state.name == "Attack").state;
            Assert.AreSame(idle, machine.defaultState);
            var tree = attack.motion as BlendTree;
            Assert.IsNotNull(tree);
            Assert.AreEqual(8, tree.children.Length);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            for (int i = 0; i < 8; i++)
                Assert.AreEqual($"Veilwarden_Attack8_{Directions[i]}", tree.children[i].motion.name);
            var enter = idle.transitions.Single(t => t.destinationState == attack);
            Assert.AreEqual("Attack", enter.conditions.Single().parameter);
            Assert.IsFalse(enter.hasExitTime);
            var leave = attack.transitions.Single(t => t.destinationState == idle);
            Assert.IsTrue(leave.hasExitTime);
            Assert.AreEqual(1f, leave.exitTime);
            Assert.AreEqual(0f, leave.duration);
            Assert.AreEqual(AnimatorConditionMode.IfNot, leave.conditions.Single().mode);
            Assert.AreEqual("IsMoving", leave.conditions.Single().parameter);
            var walk = machine.states.Single(s => s.state.name == "Walk").state;
            var moving = attack.transitions.Single(t => t.destinationState == walk);
            Assert.IsTrue(moving.hasExitTime);
            Assert.AreEqual(1f, moving.exitTime);
            Assert.AreEqual(AnimatorConditionMode.If, moving.conditions.Single().mode);
            Assert.AreEqual("IsMoving", moving.conditions.Single().parameter);
        }
    }
}
