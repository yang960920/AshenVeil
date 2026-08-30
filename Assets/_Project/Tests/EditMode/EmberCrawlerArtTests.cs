using System.IO;
using System.Linq;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the FBX-rendered Ember Crawler Walk/SelfDestruct art and the existing
    /// one-shot death-explosion gameplay contract.
    /// </summary>
    public class EmberCrawlerArtTests
    {
        private const string WalkFolder =
            "Assets/_Project/Art/Enemies/EmberCrawler/Walk";
        private const string SelfDestructFolder =
            "Assets/_Project/Art/Enemies/EmberCrawler/SelfDestruct";
        private const string AnimFolder =
            "Assets/_Project/Animation/Enemies/EmberCrawler";
        private const string ControllerPath =
            AnimFolder + "/EmberCrawler_Locomotion.controller";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_EmberCrawler.asset";
        private const string EnemyPrefabPath =
            "Assets/_Project/Prefabs/Enemies/Enemy_Base.prefab";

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

        [TestCase(WalkFolder, "EmberCrawler_Walk8_")]
        [TestCase(SelfDestructFolder, "EmberCrawler_SelfDestruct8_")]
        public void ArtFolder_ContainsOnlyEightTransparentRgbaDirectionSheets(
            string folder, string prefix)
        {
            string[] actual = Directory.GetFiles(folder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes.Select(suffix => $"{prefix}{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIF, source frames, contact sheets and render backgrounds must stay out of Assets.");

            foreach (string path in Directory.GetFiles(folder, "*.png"))
            {
                byte[] header = File.ReadAllBytes(path).Take(26).ToArray();
                Assert.AreEqual(6, header[25],
                    $"{path} must be a PNG with an RGBA color type, not an opaque RGB sheet.");
            }
        }

        [TestCase(WalkFolder, "EmberCrawler_Walk8_")]
        [TestCase(SelfDestructFolder, "EmberCrawler_SelfDestruct8_")]
        public void Sheets_KeepSharedFullResolutionGridPivotAndThirtyTwoSprites(
            string folder, string prefix)
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{folder}/{prefix}{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(256f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(2048, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} must contain 32 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"{prefix}{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x);
                    Assert.AreEqual(2048f - ((frame / 8) + 1) * 512f, sprite.rect.y);
                    Vector2 pivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, pivot.x, 0.0001f);
                    Assert.AreEqual(0.404868126f, pivot.y, 0.0001f,
                        "Walk and SelfDestruct must share the projected world-origin pivot.");
                }
            }
        }

        [Test]
        public void WalkClips_LoopAcrossAllThirtyTwoFramesAtOnePointNineTwoSeconds()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/EmberCrawler_Walk8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);
                Assert.AreEqual(16.666667f, clip.frameRate, 0.0001f);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(33, keys.Length,
                    "The first sprite must be repeated at the loop endpoint.");
                Assert.AreEqual(1.92f, keys[32].time, 0.0001f);
                Assert.AreSame(keys[0].value, keys[32].value);
                for (int frame = 0; frame < 32; frame++)
                {
                    Assert.AreEqual(frame * 0.06f, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"EmberCrawler_Walk8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void SelfDestructClips_PlayOnceHoldRubbleAndDamageOnlyAtFrameTwentyTwo()
        {
            float[] expectedTimes = BuildSelfDestructStartTimes();
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/EmberCrawler_SelfDestruct8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime, path);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(33, keys.Length,
                    "Frame 32 must be held until the exact 2.89 second endpoint.");
                for (int frame = 0; frame < 32; frame++)
                {
                    Assert.AreEqual(expectedTimes[frame], keys[frame].time, 0.0001f);
                    Assert.AreEqual($"EmberCrawler_SelfDestruct8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
                Assert.AreEqual(2.89f, keys[32].time, 0.0001f);
                Assert.AreSame(keys[31].value, keys[32].value,
                    "The final rubble/smoke sprite must remain visible through frame 32's hold.");

                AnimationEvent damageEvent = AnimationUtility.GetAnimationEvents(clip).Single();
                Assert.AreEqual(1.68f, damageEvent.time, 0.0001f,
                    "Frame 22 begins after the twenty-one 80ms charge frames.");
                Assert.AreEqual("ApplyExplosionDamageAtAnimationFrame",
                    damageEvent.functionName);
            }
        }

        [Test]
        public void Controller_UsesRuntimeParametersDirectionalTreesAndLockedSelfDestruct()
        {
            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller);
            string[] expectedParameters =
                { "Dead", "DirX", "DirY", "LocomotionPlayback", "Speed" };
            CollectionAssert.AreEquivalent(expectedParameters,
                controller.parameters.Select(parameter => parameter.name));
            Assert.AreEqual(AnimatorControllerParameterType.Bool,
                controller.parameters.Single(parameter => parameter.name == "Dead").type);
            foreach (string name in expectedParameters.Where(name => name != "Dead"))
            {
                Assert.AreEqual(AnimatorControllerParameterType.Float,
                    controller.parameters.Single(parameter => parameter.name == name).type);
            }

            AnimatorStateMachine stateMachine = controller.layers.Single().stateMachine;
            CollectionAssert.AreEquivalent(new[] { "Idle", "Walk", "SelfDestruct" },
                stateMachine.states.Select(child => child.state.name));
            Assert.AreEqual("Idle", stateMachine.defaultState.name);

            AssertDirectionalTree(stateMachine, "Idle", "EmberCrawler_Idle8_");
            AssertDirectionalTree(stateMachine, "Walk", "EmberCrawler_Walk8_");
            AnimatorState selfDestruct = AssertDirectionalTree(
                stateMachine, "SelfDestruct", "EmberCrawler_SelfDestruct8_");
            Assert.IsEmpty(selfDestruct.transitions,
                "SelfDestruct must never return to Idle or Walk.");

            AnimatorState idle = stateMachine.states.Single(child =>
                child.state.name == "Idle").state;
            AnimatorState walk = stateMachine.states.Single(child =>
                child.state.name == "Walk").state;
            Assert.IsTrue(walk.speedParameterActive);
            Assert.AreEqual("LocomotionPlayback", walk.speedParameter);

            AnimatorStateTransition idleToWalk = idle.transitions.Single();
            Assert.AreSame(walk, idleToWalk.destinationState);
            Assert.AreEqual(AnimatorConditionMode.Greater, idleToWalk.conditions.Single().mode);
            Assert.AreEqual(0.15f, idleToWalk.conditions.Single().threshold, 0.0001f);
            AnimatorStateTransition walkToIdle = walk.transitions.Single();
            Assert.AreSame(idle, walkToIdle.destinationState);
            Assert.AreEqual(AnimatorConditionMode.Less, walkToIdle.conditions.Single().mode);
            Assert.AreEqual(0.05f, walkToIdle.conditions.Single().threshold, 0.0001f);

            AnimatorStateTransition transition = stateMachine.anyStateTransitions.Single();
            Assert.AreSame(selfDestruct, transition.destinationState);
            Assert.IsFalse(transition.hasExitTime);
            Assert.AreEqual(0f, transition.duration, 0.0001f);
            AnimatorCondition condition = transition.conditions.Single();
            Assert.AreEqual("Dead", condition.parameter);
            Assert.AreEqual(AnimatorConditionMode.If, condition.mode);
        }

        [Test]
        public void ExistingEnemyDataAndGenericPrefab_AreConnectedWithoutBalanceChanges()
        {
            string dataYaml = File.ReadAllText(EnemyDataPath);
            StringAssert.Contains("displayNameKey: enemy.ember_crawler.name", dataYaml);
            StringAssert.Contains("maxHealth: 20", dataYaml);
            StringAssert.Contains("defense: 0", dataYaml);
            StringAssert.Contains("moveSpeed: 3.5", dataYaml);
            StringAssert.Contains("contactDamage: 0", dataYaml);
            StringAssert.Contains("attackCooldown: 1", dataYaml);
            StringAssert.Contains("meleeRange: 1.5", dataYaml);
            StringAssert.Contains("xpReward: 8", dataYaml); // stage-1 prototype XP (plan section 4: 12 -> 8)
            StringAssert.Contains("detectionRadius: 9", dataYaml);
            StringAssert.Contains("deaggroRadius: 12", dataYaml);
            StringAssert.Contains("scale: 0.5", dataYaml,
                "Ember Crawler must keep the same compact runtime scale as RotHound.");
            StringAssert.Contains("locomotionPlaybackMultiplier: 2.5", dataYaml);
            StringAssert.Contains("useEightDirectionFacingHysteresis: 1", dataYaml);
            StringAssert.Contains("directionHysteresisDegrees: 7.5", dataYaml);
            StringAssert.Contains("deathPresentationSeconds: 0", dataYaml);
            StringAssert.Contains("keepDistance: 0", dataYaml);
            StringAssert.Contains("projectileDamage: 0", dataYaml);
            StringAssert.Contains("explosionDamage: 16", dataYaml);
            StringAssert.Contains("explosionRadius: 1.8", dataYaml);
            StringAssert.Contains("tint: {r: 1, g: 1, b: 1, a: 1}", dataYaml,
                "Authored PBR sprites must not inherit the old orange placeholder tint.");

            string controllerGuid = AssetDatabase.AssetPathToGUID(ControllerPath);
            Assert.IsNotEmpty(controllerGuid);
            StringAssert.Contains(
                $"animatorController: {{fileID: 9100000, guid: {controllerGuid}, type: 2}}",
                dataYaml);

            string prefabYaml = File.ReadAllText(EnemyPrefabPath);
            foreach (string componentScript in new[]
            {
                "Assets/_Project/Scripts/Enemy/EnemyController.cs.meta",
                "Assets/_Project/Scripts/Enemy/EnemyAnimator.cs.meta",
                "Assets/_Project/Scripts/Enemy/EnemyDeathExplosion.cs.meta",
                "Assets/_Project/Scripts/Enemy/EnemyDeathPresentation.cs.meta",
            })
            {
                StringAssert.Contains($"guid: {ReadMetaGuid(componentScript)}", prefabYaml,
                    $"The shared Enemy_Base prefab must retain {componentScript}.");
            }
            StringAssert.Contains("m_Controller: {fileID: 0}", prefabYaml,
                "The shared prefab stays generic; EnemyData assigns the controller at spawn.");
        }

        [Test]
        public void DeathExplosion_DelaysThenAppliesOriginalDamageExactlyOnce()
        {
            EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
            var dataProperties = new SerializedObject(data);
            dataProperties.FindProperty("maxHealth").floatValue = 20f;
            dataProperties.FindProperty("explosionDamage").floatValue = 16f;
            dataProperties.FindProperty("explosionRadius").floatValue = 1.8f;
            dataProperties.ApplyModifiedPropertiesWithoutUndo();
            var enemy = new GameObject("EmberCrawler_ExplosionTest");
            var target = new GameObject("Player_ExplosionTest");
            try
            {
                enemy.AddComponent<Rigidbody2D>();
                Health ownHealth = enemy.AddComponent<Health>();
                EnemyController controller = enemy.AddComponent<EnemyController>();
                EnemyDeathExplosion explosion = enemy.AddComponent<EnemyDeathExplosion>();
                Health targetHealth = target.AddComponent<Health>();

                // EditMode does not run the normal Play Mode lifecycle for newly added
                // MonoBehaviours. Invoke these two Unity callbacks so the component caches
                // Health and subscribes to OnDied exactly as it does at runtime.
                InvokeLifecycle(explosion, "Awake");
                InvokeLifecycle(explosion, "OnEnable");

                ownHealth.Configure(data.MaxHealth);
                targetHealth.Configure(100f);
                targetHealth.SetDefense(0f);
                controller.SetTarget(target.transform, targetHealth);
                explosion.Configure(data);

                ownHealth.TakeDamage(data.MaxHealth);
                Assert.AreEqual(100f, targetHealth.CurrentHealth,
                    "Damage must wait for self-destruct frame 22.");

                explosion.ApplyExplosionDamageAtAnimationFrame();
                explosion.ApplyExplosionDamageAtAnimationFrame();
                Assert.AreEqual(84f, targetHealth.CurrentHealth,
                    "Duplicate directional BlendTree events must still damage only once.");
            }
            finally
            {
                EnemyDeathExplosion explosion = enemy.GetComponent<EnemyDeathExplosion>();
                if (explosion != null)
                {
                    InvokeLifecycle(explosion, "OnDisable");
                }
                Object.DestroyImmediate(enemy);
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void EnemyAnimator_EmberCrawlerUsesFastPlaybackAndStableEightDirectionFacing()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("EmberCrawler_FacingTest");
            try
            {
                Animator animator = gameObject.AddComponent<Animator>();
                Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
                EnemyAnimator enemyAnimator = gameObject.AddComponent<EnemyAnimator>();
                enemyAnimator.Configure(data);

                SetVelocityAtAngle(body, 0f, data.MoveSpeed);
                InvokeLifecycle(enemyAnimator, "Update");
                AssertFacing(animator, 1f, 0f, "The first moving frame must select E exactly.");
                Assert.AreEqual(2.5f, animator.GetFloat("LocomotionPlayback"), 0.0001f,
                    "The crawler's authored 1.92-second cycle needs the small-fast-creature stride multiplier.");

                SetVelocityAtAngle(body, 25f, data.MoveSpeed);
                InvokeLifecycle(enemyAnimator, "Update");
                AssertFacing(animator, 1f, 0f,
                    "A small steering change beyond the raw 22.5-degree boundary must remain E.");

                SetVelocityAtAngle(body, 31f, data.MoveSpeed);
                InvokeLifecycle(enemyAnimator, "Update");
                AssertFacing(animator, Mathf.Sqrt(0.5f), Mathf.Sqrt(0.5f),
                    "Clearing the 30-degree hysteresis boundary must select NE.");

                SetVelocityAtAngle(body, 20f, data.MoveSpeed);
                InvokeLifecycle(enemyAnimator, "Update");
                AssertFacing(animator, Mathf.Sqrt(0.5f), Mathf.Sqrt(0.5f),
                    "Returning slightly across the boundary must retain NE instead of flickering.");

                SetVelocityAtAngle(body, 14f, data.MoveSpeed);
                InvokeLifecycle(enemyAnimator, "Update");
                AssertFacing(animator, 1f, 0f,
                    "Clearing the reverse hysteresis boundary must return to E.");
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private static AnimatorState AssertDirectionalTree(AnimatorStateMachine stateMachine,
            string stateName, string clipPrefix)
        {
            AnimatorState state = stateMachine.states.Single(child =>
                child.state.name == stateName).state;
            var tree = state.motion as BlendTree;
            Assert.IsNotNull(tree, stateName);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < tree.children.Length; i++)
            {
                Assert.AreEqual(BlendPositions[i], tree.children[i].position);
                Assert.AreEqual($"{clipPrefix}{Suffixes[i]}", tree.children[i].motion.name);
            }
            return state;
        }

        private static float[] BuildSelfDestructStartTimes()
        {
            var times = new float[32];
            float time = 0f;
            for (int i = 0; i < times.Length; i++)
            {
                times[i] = time;
                if (i <= 20) time += 0.08f;
                else if (i <= 23) time += 0.05f;
                else if (i <= 30) time += 0.08f;
                else time += 0.5f;
            }
            return times;
        }

        private static string ReadMetaGuid(string metaPath)
        {
            return File.ReadLines(metaPath)
                .Single(line => line.StartsWith("guid: "))
                .Substring("guid: ".Length);
        }

        private static void SetVelocityAtAngle(Rigidbody2D body, float degrees, float speed)
        {
            float radians = degrees * Mathf.Deg2Rad;
            body.linearVelocity = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * speed;
        }

        private static void AssertFacing(Animator animator, float expectedX, float expectedY,
            string message)
        {
            Assert.AreEqual(expectedX, animator.GetFloat("DirX"), 0.0001f, message);
            Assert.AreEqual(expectedY, animator.GetFloat("DirY"), 0.0001f, message);
        }

        private static void InvokeLifecycle(MonoBehaviour component, string methodName)
        {
            MethodInfo method = component.GetType().GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, $"Missing lifecycle method {methodName}.");
            method.Invoke(component, null);
        }
    }
}
