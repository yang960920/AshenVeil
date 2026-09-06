using System;
using System.IO;
using System.Linq;
using AshenVeil.Boss;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    public class VeilwardenDeathArtTests
    {
        private const string Art = "Assets/_Project/Art/Bosses/Veilwarden/Death";
        private const string Anim = "Assets/_Project/Animation/Bosses/Veilwarden";
        private static readonly string[] Directions = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };
        private static readonly Vector2[] Positions = { new Vector2(1, -1), Vector2.down,
            new Vector2(-1, -1), Vector2.left, new Vector2(-1, 1), Vector2.up,
            new Vector2(1, 1), Vector2.right };
        // Independent delivery schema: test assembly does not reference editor builders.
        [Serializable] private class Manifest
        {
            public int sourceCell;
            public float sourcePivotX, sourcePivotY;
            public Page[] pages;
        }
        [Serializable] private class Page
        {
            public string file;
            public int width, height;
            public Frame[] sprites;
        }
        [Serializable] private class Frame
        {
            public string name;
            public int x, y, width, height, cropX, cropY;
        }

        [Test]
        public void CroppedAtlases_PreserveAll944FramesAndTheIdleGroundAnchorWithoutRescaling()
        {
            var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(Art + "/Death8_AtlasManifest.json"));
            int count = 0;
            foreach (var page in manifest.pages)
            {
                string path = Art + "/" + page.file;
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(page.width, texture.width);
                Assert.AreEqual(page.height, texture.height);
                Assert.LessOrEqual(texture.width, 4096);
                Assert.LessOrEqual(texture.height, 4096);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(TextureImporterNPOTScale.None, importer.npotScale);
                Assert.IsFalse(importer.isReadable);
                Assert.IsFalse(importer.mipmapEnabled);
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name);
                Assert.AreEqual(page.sprites.Length, sprites.Count);
                count += sprites.Count;
                for (int i = 0; i < page.sprites.Length; i++)
                {
                    var frame = page.sprites[i];
                    var sprite = sprites[frame.name];
                    Assert.AreEqual(400f, sprite.pixelsPerUnit);
                    Assert.AreEqual(new Rect(frame.x, frame.y, frame.width, frame.height), sprite.rect);
                    Assert.AreEqual(manifest.sourceCell * manifest.sourcePivotX,
                        sprite.pivot.x + frame.cropX, .01f, frame.name);
                    Assert.AreEqual(manifest.sourceCell * manifest.sourcePivotY,
                        sprite.pivot.y + manifest.sourceCell - frame.cropY - frame.height, .01f, frame.name);
                    Assert.GreaterOrEqual(sprite.rect.xMin, 0);
                    Assert.GreaterOrEqual(sprite.rect.yMin, 0);
                    Assert.LessOrEqual(sprite.rect.xMax, texture.width);
                    Assert.LessOrEqual(sprite.rect.yMax, texture.height);
                    for (int j = i + 1; j < page.sprites.Length; j++)
                        Assert.IsFalse(sprite.rect.Overlaps(sprites[page.sprites[j].name].rect), frame.name);
                }
            }
            Assert.AreEqual(944, count);
        }

        [Test]
        public void DeathClips_Play118OrderedFramesOnceAndNeverAnimateTheRoot()
        {
            foreach (string direction in Directions)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Anim}/Veilwarden_Death8_{direction}.anim");
                Assert.IsNotNull(clip);
                Assert.AreEqual(30f, clip.frameRate);
                Assert.AreEqual(BossAnimator.DeathDurationSeconds, clip.length, .0001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime);
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                Assert.AreEqual(typeof(SpriteRenderer), binding.type);
                Assert.AreEqual(string.Empty, binding.path);
                var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(118, keys.Length);
                for (int f = 0; f < keys.Length; f++)
                {
                    Assert.AreEqual(f / 30f, keys[f].time, .0001f);
                    Assert.AreEqual($"Veilwarden_Death8_{direction}_{f:000}", keys[f].value.name);
                }
                Assert.IsEmpty(AnimationUtility.GetCurveBindings(clip));
            }
        }

        [Test]
        public void DeathState_HasEightDirectionsAndCannotLoopOrExitBackToCombat()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Anim + "/Veilwarden_Idle.controller");
            Assert.AreEqual(AnimatorControllerParameterType.Bool, controller.parameters.Single(p => p.name == "Dead").type);
            var machine = controller.layers[0].stateMachine;
            Assert.AreEqual("Idle", machine.defaultState.name);
            var death = machine.states.Single(s => s.state.name == "Death").state;
            var tree = death.motion as BlendTree;
            Assert.IsNotNull(tree);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < 8; i++)
            {
                Assert.AreEqual("Veilwarden_Death8_" + Directions[i], tree.children[i].motion.name);
                Assert.Less(Vector2.Distance(Positions[i].normalized, tree.children[i].position), .001f);
            }
            Assert.IsEmpty(death.transitions);
            var transition = machine.anyStateTransitions.Single(t => t.destinationState == death);
            Assert.IsFalse(transition.canTransitionToSelf);
            Assert.IsFalse(transition.hasExitTime);
            Assert.AreEqual(0f, transition.duration);
            Assert.AreEqual("Dead", transition.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.If, transition.conditions.Single().mode);
        }
    }
}
