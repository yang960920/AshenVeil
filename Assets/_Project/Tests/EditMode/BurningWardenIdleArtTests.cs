using System.IO;
using System.Linq;
using System.Reflection;
using AshenVeil.Enemy;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Guards the approved Burning Warden Idle, Walk, Attack, and Death art contract.</summary>
    public class BurningWardenIdleArtTests
    {
        private const string SheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Idle";
        private const string AttackSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Attack";
        private const string WalkSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Walk";
        private const string DeathSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Death";
        private const string AnimFolder =
            "Assets/_Project/Animation/Enemies/BurningWarden";
        private const string ControllerPath =
            AnimFolder + "/BurningWarden_Idle.controller";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BurningWarden.asset";

        private static readonly string[] Suffixes =
            { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        private static readonly Vector2[] BlendPositions =
        {
            new Vector2(0.7071f, -0.7071f),
            new Vector2(0f, -1f),
            new Vector2(-0.7071f, -0.7071f),
            new Vector2(-1f, 0f),
            new Vector2(-0.7071f, 0.7071f),
            new Vector2(0f, 1f),
            new Vector2(0.7071f, 0.7071f),
            new Vector2(1f, 0f),
        };

        private static readonly Vector2[] DeathPivots =
        {
            new Vector2(0.43732673f, 0.342f),
            new Vector2(0.5f, 0.342f),
            new Vector2(0.61229867f, 0.342f),
            new Vector2(0.60325646f, 0.342f),
            new Vector2(0.5604887f, 0.342f),
            new Vector2(0.5f, 0.342f),
            new Vector2(0.38551685f, 0.342f),
            new Vector2(0.3945589f, 0.342f),
        };

        [Test]
        public void IdleFolder_ContainsEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(SheetFolder, "*.png")
                .Select(path => path.Replace('\\', '/'))
                .OrderBy(path => path)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"{SheetFolder}/BurningWarden_Idle8_{suffix}.png")
                .OrderBy(path => path)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual);

            foreach (string path in expected)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, path);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, path);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode, path);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, path);
                Assert.IsTrue(importer.alphaIsTransparency, path);
                Assert.IsFalse(importer.mipmapEnabled, path);

                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(29, frames.Length, path);
                string suffix = Path.GetFileNameWithoutExtension(path).Split('_').Last();
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(
                        $"BurningWarden_Idle8_{suffix}_{frame:00}", frames[frame].name);
                    Assert.AreEqual(512f, frames[frame].rect.width, 0.001f);
                    Assert.AreEqual(512f, frames[frame].rect.height, 0.001f);
                    Vector2 normalizedPivot = frames[frame].pivot / 512f;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void IdleClips_LoopAt15FpsWithOrderedFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BurningWarden_Idle8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(15f, clip.frameRate, path);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip)
                    .Single();
                ObjectReferenceKeyframe[] frames =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(29, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual($"BurningWarden_Idle8_{suffix}_{frame:00}",
                        frames[frame].value.name);
                }
            }
        }

        [Test]
        public void AttackFolder_ContainsEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(AttackSheetFolder, "*.png")
                .Select(path => path.Replace('\\', '/'))
                .OrderBy(path => path)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix =>
                    $"{AttackSheetFolder}/BurningWarden_Attack8_{suffix}.png")
                .OrderBy(path => path)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual);

            foreach (string path in expected)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, path);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, path);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode, path);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, path);
                Assert.IsTrue(importer.alphaIsTransparency, path);
                Assert.IsFalse(importer.mipmapEnabled, path);

                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(31, frames.Length, path);
                string suffix = Path.GetFileNameWithoutExtension(path).Split('_').Last();
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(
                        $"BurningWarden_Attack8_{suffix}_{frame:00}",
                        frames[frame].name);
                    Assert.AreEqual(512f, frames[frame].rect.width, 0.001f);
                    Assert.AreEqual(512f, frames[frame].rect.height, 0.001f);
                    Vector2 normalizedPivot = frames[frame].pivot / 512f;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void AttackClips_AreOneShotAt30FpsWithOrderedFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BurningWarden_Attack8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(30f, clip.frameRate, path);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] frames =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(31, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual($"BurningWarden_Attack8_{suffix}_{frame:00}",
                        frames[frame].value.name);
                }
            }
        }

        [Test]
        public void WalkFolder_ContainsEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(WalkSheetFolder, "*.png")
                .Select(path => path.Replace('\\', '/'))
                .OrderBy(path => path)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"{WalkSheetFolder}/BurningWarden_Walk8_{suffix}.png")
                .OrderBy(path => path)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "Only the eight approved Unity sheets belong in the Walk folder.");

            foreach (string path in expected)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, path);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, path);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode, path);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, path);
                Assert.AreEqual(4096, importer.maxTextureSize, path);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression, path);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode, path);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode, path);
                Assert.IsTrue(importer.alphaIsTransparency, path);
                Assert.IsFalse(importer.mipmapEnabled, path);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(4096, texture.width, path);
                Assert.AreEqual(2048, texture.height, path);

                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(32, frames.Length, path);
                string suffix = Path.GetFileNameWithoutExtension(path).Split('_').Last();
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(
                        $"BurningWarden_Walk8_{suffix}_{frame:00}", frames[frame].name);
                    Assert.AreEqual(512f, frames[frame].rect.width, 0.001f);
                    Assert.AreEqual(512f, frames[frame].rect.height, 0.001f);
                    Vector2 normalizedPivot = frames[frame].pivot / 512f;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void WalkClips_LoopAt24FpsWithOrderedFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BurningWarden_Walk8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(24f, clip.frameRate, path);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] frames =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(frame / 24f, frames[frame].time, 0.0001f);
                    Assert.AreEqual($"BurningWarden_Walk8_{suffix}_{frame:00}",
                        frames[frame].value.name);
                }
            }
        }

        [Test]
        public void DeathFolder_ContainsEightTransparentDirectionSheetsWithWorldPivots()
        {
            string[] actual = Directory.GetFiles(DeathSheetFolder, "*.png")
                .Select(path => path.Replace('\\', '/'))
                .OrderBy(path => path)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"{DeathSheetFolder}/BurningWarden_Death8_{suffix}.png")
                .OrderBy(path => path)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIFs, Blender files, and raw frames must stay out of Unity Assets.");

            for (int direction = 0; direction < Suffixes.Length; direction++)
            {
                string suffix = Suffixes[direction];
                string path =
                    $"{DeathSheetFolder}/BurningWarden_Death8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, path);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, path);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode, path);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, path);
                Assert.AreEqual(4096, importer.maxTextureSize, path);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression, path);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode, path);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode, path);
                Assert.IsTrue(importer.alphaIsTransparency, path);
                Assert.IsFalse(importer.mipmapEnabled, path);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, path);
                Assert.AreEqual(4096, texture.width, path);
                Assert.AreEqual(4096, texture.height, path);

                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(60, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(
                        $"BurningWarden_Death8_{suffix}_{frame:00}",
                        frames[frame].name);
                    Assert.AreEqual(512f, frames[frame].rect.width, 0.001f);
                    Assert.AreEqual(512f, frames[frame].rect.height, 0.001f);
                    Vector2 normalizedPivot = frames[frame].pivot / 512f;
                    Assert.AreEqual(DeathPivots[direction].x,
                        normalizedPivot.x, 0.0001f,
                        $"{suffix} must restore the Blender world origin after cropping.");
                    Assert.AreEqual(DeathPivots[direction].y,
                        normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void DeathClips_AreOneShotAt15FpsWithOrderedFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BurningWarden_Death8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(15f, clip.frameRate, path);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must play once and hold the final corpse frame.");

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] frames =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(60, frames.Length, path);
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    Assert.AreEqual(frame / 15f, frames[frame].time, 0.0001f);
                    Assert.AreEqual($"BurningWarden_Death8_{suffix}_{frame:00}",
                        frames[frame].value.name);
                }
            }
        }

        [Test]
        public void Controller_UsesDirectEightDirectionIdleWalkAttackAndDeathTrees()
        {
            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller);
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback", "Attack", "Dead" },
                controller.parameters.Select(parameter => parameter.name).ToArray());
            Assert.AreEqual(AnimatorControllerParameterType.Bool,
                controller.parameters.Single(parameter => parameter.name == "Dead").type);
            Assert.IsFalse(controller.parameters.Single(parameter =>
                parameter.name == "Dead").defaultBool);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Assert.AreEqual(4, stateMachine.states.Length);
            Assert.AreEqual("Idle", stateMachine.defaultState.name);
            AnimatorState idle = stateMachine.states.Single(child =>
                child.state.name == "Idle").state;
            AnimatorState attack = stateMachine.states.Single(child =>
                child.state.name == "Attack").state;
            AnimatorState walk = stateMachine.states.Single(child =>
                child.state.name == "Walk").state;
            AnimatorState death = stateMachine.states.Single(child =>
                child.state.name == "Death").state;
            AssertDirectionalTree(idle, "Idle8", "BurningWarden_Idle8_");
            AssertDirectionalTree(walk, "Walk8", "BurningWarden_Walk8_");
            AssertDirectionalTree(attack, "Attack8", "BurningWarden_Attack8_");
            AssertDirectionalTree(death, "Death8", "BurningWarden_Death8_");
            Assert.IsTrue(walk.speedParameterActive);
            Assert.AreEqual("LocomotionPlayback", walk.speedParameter);

            AnimatorStateTransition idleToAttack = idle.transitions.Single(transition =>
                transition.destinationState == attack);
            Assert.AreSame(attack, idleToAttack.destinationState);
            Assert.IsFalse(idleToAttack.hasExitTime);
            Assert.AreEqual(0f, idleToAttack.duration, 0.0001f);
            Assert.AreEqual("Attack", idleToAttack.conditions.Single().parameter);

            AnimatorStateTransition walkToAttack = walk.transitions.Single(transition =>
                transition.destinationState == attack);
            Assert.IsFalse(walkToAttack.hasExitTime);
            Assert.AreEqual(0f, walkToAttack.duration, 0.0001f);
            Assert.AreEqual("Attack", walkToAttack.conditions.Single().parameter);

            AnimatorStateTransition attackToIdle = attack.transitions.Single();
            Assert.AreSame(idle, attackToIdle.destinationState);
            Assert.IsTrue(attackToIdle.hasExitTime);
            Assert.AreEqual(1f, attackToIdle.exitTime, 0.0001f);
            Assert.AreEqual(0f, attackToIdle.duration, 0.0001f);

            AnimatorStateTransition idleToWalk = idle.transitions.Single(transition =>
                transition.destinationState == walk);
            Assert.IsFalse(idleToWalk.hasExitTime);
            Assert.AreEqual(0f, idleToWalk.duration, 0.0001f);
            Assert.AreEqual("Speed", idleToWalk.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.Greater,
                idleToWalk.conditions.Single().mode);
            Assert.AreEqual(0.1f, idleToWalk.conditions.Single().threshold, 0.0001f);

            AnimatorStateTransition walkToIdle = walk.transitions.Single(transition =>
                transition.destinationState == idle);
            Assert.IsFalse(walkToIdle.hasExitTime);
            Assert.AreEqual(0f, walkToIdle.duration, 0.0001f);
            Assert.AreEqual("Speed", walkToIdle.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.Less,
                walkToIdle.conditions.Single().mode);
            Assert.AreEqual(0.1f, walkToIdle.conditions.Single().threshold, 0.0001f);

            AnimatorStateTransition anyToDeath = stateMachine.anyStateTransitions.Single();
            Assert.AreSame(death, anyToDeath.destinationState);
            Assert.IsFalse(anyToDeath.hasExitTime);
            Assert.IsTrue(anyToDeath.hasFixedDuration);
            Assert.AreEqual(0f, anyToDeath.duration, 0.0001f);
            Assert.IsFalse(anyToDeath.canTransitionToSelf,
                "The persistent Dead bool must not restart Death every frame.");
            Assert.AreEqual("Dead", anyToDeath.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.If,
                anyToDeath.conditions.Single().mode);
            Assert.IsEmpty(death.transitions,
                "Death must hold the final corpse frame and never return to Idle.");
        }

        [Test]
        public void EnemyData_UsesIdleControllerAndPreservesGameplayValues()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            Assert.AreEqual("enemy.burning_warden.name", data.DisplayNameKey);
            Assert.AreEqual(Color.white, data.Tint);
            Assert.AreEqual(ControllerPath, AssetDatabase.GetAssetPath(data.AnimatorController));
            Assert.IsTrue(data.UseEightDirectionFacingHysteresis);
            Assert.AreEqual(6f, data.DirectionHysteresisDegrees, 0.0001f);
            Assert.AreEqual(4f, data.DeathPresentationSeconds, 0.0001f);

            Assert.AreEqual(200f, data.MaxHealth);
            Assert.AreEqual(5f, data.Defense);
            Assert.AreEqual(2.2f, data.MoveSpeed);
            Assert.AreEqual(10f, data.ContactDamage);
            Assert.AreEqual(1.2f, data.AttackCooldown);
            Assert.AreEqual(32, data.XpReward); // stage-1 prototype XP (plan section 4: 45 -> 32)
            Assert.AreEqual(9f, data.DetectionRadius);
            Assert.AreEqual(12f, data.DeaggroRadius);
            Assert.AreEqual(1.5f, data.Scale);
            Assert.AreEqual(12f, data.PulseDamage);
            Assert.AreEqual(2.2f, data.PulseRadius);
            Assert.AreEqual(4f, data.PulseInterval);
            Assert.IsTrue(data.IsElite);
        }

        [Test]
        public void EnemyAnimator_DetectsBurningWardenAttackTrigger()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("Burning Warden attack contract test");
            try
            {
                gameObject.AddComponent<Animator>();
                gameObject.AddComponent<Rigidbody2D>();
                gameObject.AddComponent<EnemyController>();
                var enemyAnimator = gameObject.AddComponent<EnemyAnimator>();
                enemyAnimator.Configure(data);

                FieldInfo field = typeof(EnemyAnimator).GetField(
                    "hasAttackParameter", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(field);
                Assert.IsTrue((bool)field.GetValue(enemyAnimator));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void EnemyDeathPresentation_UsesDeadStateAndFourSecondClipDuration()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("Burning Warden death contract test");
            try
            {
                Animator animator = gameObject.AddComponent<Animator>();
                Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
                gameObject.AddComponent<SpriteRenderer>();
                EnemyController controller = gameObject.AddComponent<EnemyController>();
                var presentation = gameObject.AddComponent<EnemyDeathPresentation>();
                animator.runtimeAnimatorController = data.AnimatorController;
                presentation.Configure(data);

                MethodInfo awake = typeof(EnemyDeathPresentation).GetMethod(
                    "Awake", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(awake);
                awake.Invoke(presentation, null);

                MethodInfo hasDead = typeof(EnemyDeathPresentation).GetMethod(
                    "HasDeadParameter", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(hasDead);
                Assert.IsTrue((bool)hasDead.Invoke(presentation, null));

                MethodInfo handleDeath = typeof(EnemyDeathPresentation).GetMethod(
                    "HandleDeath", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(handleDeath);
                handleDeath.Invoke(presentation, null);

                Assert.IsTrue(animator.GetBool("Dead"));
                Assert.IsFalse(body.simulated);
                Assert.IsFalse(controller.enabled);
                FieldInfo corpseDelay = typeof(EnemyDeathPresentation).GetField(
                    "corpseDelay", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(corpseDelay);
                Assert.AreEqual(4f, (float)corpseDelay.GetValue(presentation), 0.0001f,
                    "Corpse linger must start after all 60 Death frames finish.");
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private static void AssertDirectionalTree(
            AnimatorState state, string expectedName, string clipPrefix)
        {
            var tree = state.motion as BlendTree;
            Assert.IsNotNull(tree, state.name);
            Assert.AreEqual(expectedName, tree.name);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < Suffixes.Length; i++)
            {
                ChildMotion child = tree.children.Single(candidate =>
                    candidate.motion.name == $"{clipPrefix}{Suffixes[i]}");
                Assert.AreEqual(BlendPositions[i], child.position);
            }
        }
    }
}
