using System;
using System.Linq;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.Skills;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests.EditMode
{
    public class BerserkerRSkillTests
    {
        private const string SpriteRoot = "Assets/_Project/Art/Characters/RSkill360Low8";
        private const string AnimationRoot = "Assets/_Project/Animation/Berserker";
        private const float ExpectedPivotY = 172f / 768f;

        private static readonly string[] Labels = { "SE", "E", "NE", "N", "NW", "W", "SW", "S" };
        private static readonly string[] Folders =
        {
            "direction_00_000deg", "direction_01_045deg", "direction_02_090deg", "direction_03_135deg",
            "direction_04_180deg", "direction_05_225deg", "direction_06_270deg", "direction_07_315deg",
        };

        [Test]
        public void IndividualSprites_MatchMetadataImportContract()
        {
            for (int direction = 0; direction < 8; direction++)
            {
                for (int frame = 0; frame < 32; frame++)
                {
                    string path = $"{SpriteRoot}/{Folders[direction]}/" +
                        $"rskill_360low_d{direction:00}_f{frame:00}.png";
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;

                    Assert.NotNull(texture, path);
                    Assert.NotNull(sprite, path);
                    Assert.NotNull(importer, path);
                    Assert.AreEqual(768, texture.width, path);
                    Assert.AreEqual(768, texture.height, path);
                    Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode, path);
                    Assert.AreEqual(256f, importer.spritePixelsPerUnit, 0.001f, path);
                    Assert.IsFalse(importer.mipmapEnabled, path);
                    Assert.AreEqual(FilterMode.Bilinear, importer.filterMode, path);
                    Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode, path);
                    Assert.IsTrue(importer.alphaIsTransparency, path);
                    Assert.AreEqual(TextureImporterNPOTScale.None, importer.npotScale, path);
                    Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression, path);

                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    Assert.AreEqual(SpriteMeshType.FullRect, settings.spriteMeshType, path);
                    Assert.AreEqual((int)SpriteAlignment.Custom, settings.spriteAlignment, path);
                    Assert.AreEqual(0.5f, settings.spritePivot.x, 0.000001f, path);
                    Assert.AreEqual(ExpectedPivotY, settings.spritePivot.y, 0.000001f, path);

                    Assert.AreEqual(768f, sprite.rect.width, 0.001f, path);
                    Assert.AreEqual(768f, sprite.rect.height, 0.001f, path);
                    Assert.AreEqual(384f, sprite.pivot.x, 0.001f, path);
                    Assert.AreEqual(172f, sprite.pivot.y, 0.001f, path);
                }
            }
        }

        [Test]
        public void DirectionalClips_ContainExactly32OrderedFramesAt12Fps()
        {
            for (int direction = 0; direction < 8; direction++)
            {
                string path = $"{AnimationRoot}/Berserker_R_360Low_{Labels[direction]}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.NotNull(clip, path);
                Assert.AreEqual(12f, clip.frameRate, path);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);
                Assert.IsEmpty(AnimationUtility.GetCurveBindings(clip), "R clip must not animate Transform properties.");

                EditorCurveBinding[] bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
                Assert.AreEqual(1, bindings.Length, path);
                ObjectReferenceKeyframe[] frames = AnimationUtility.GetObjectReferenceCurve(clip, bindings[0]);
                Assert.AreEqual(32, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(frame / 12f, frames[frame].time, 0.000001f, path);
                    StringAssert.Contains($"d{direction:00}_f{frame:00}", frames[frame].value.name, path);
                }
            }
        }

        [Test]
        public void AnimatorController_HasLockedOneShotRStateAndDeathOverride()
        {
            string path = $"{AnimationRoot}/Berserker_Locomotion.controller";
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            Assert.NotNull(controller);
            Assert.IsTrue(controller.parameters.Any(p => p.name == "RSkill" &&
                p.type == AnimatorControllerParameterType.Trigger));

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState rState = machine.states.Select(s => s.state).Single(s => s.name == "RSkill");
            var tree = rState.motion as BlendTree;
            Assert.NotNull(tree);
            Assert.AreEqual("RSkill360Low8", tree.name);
            Assert.AreEqual(2f, rState.speed, 0.0001f);
            Assert.AreEqual(8, tree.children.Length);
            Assert.AreEqual(2, rState.transitions.Length);
            Assert.IsTrue(rState.transitions.All(t => t.hasExitTime && Mathf.Approximately(t.exitTime, 1f)));
            Assert.IsFalse(rState.transitions.Any(t => t.destinationState == rState));

            Assert.IsTrue(machine.anyStateTransitions.Any(t => t.destinationState != null &&
                t.destinationState.name == "Death" && !t.canTransitionToSelf));
        }

        [Test]
        public void RadialCast_DamagesOneEnemyOnlyOnceAcrossSeveralTicks()
        {
            var casterObject = new GameObject("RSkillCasterTest");
            var enemyObject = new GameObject("RSkillEnemyTest") { layer = 8 };
            try
            {
                SkillCaster caster = casterObject.AddComponent<SkillCaster>();
                var enemyCollider = enemyObject.AddComponent<CircleCollider2D>();
                enemyCollider.radius = 0.5f;
                Health enemyHealth = enemyObject.AddComponent<Health>();
                enemyHealth.Configure(100f);

                SetField(caster, "enemyLayers", (LayerMask)(1 << 8));
                caster.Configure(0f);
                Physics2D.SyncTransforms();

                var resolved = new ResolvedSkill(null, 10f, 1f, 8f, 0f, 0f, 2.2f, 0f, 0f, 0f);
                Invoke(caster, "ExecuteRadialMelee", resolved);
                Assert.IsTrue(caster.IsRadialCasting);
                Assert.IsTrue(caster.IsBusy);

                SetField(caster, "radialElapsed", 14f / 24f);
                Invoke(caster, "TickRadialCast");
                Assert.AreEqual(90f, enemyHealth.CurrentHealth, 0.001f);

                Invoke(caster, "TickRadialCast");
                Assert.AreEqual(90f, enemyHealth.CurrentHealth, 0.001f,
                    "A single R cast must not damage the same target twice.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(enemyObject);
                UnityEngine.Object.DestroyImmediate(casterObject);
            }
        }

        private static void SetField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field, name);
            field.SetValue(target, value);
        }

        private static void Invoke(object target, string name, params object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(method, name);
            method.Invoke(target, args);
        }
    }
}
