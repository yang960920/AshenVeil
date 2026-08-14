using System.IO;
using System.Linq;
using AshenVeil.Enemy;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Imports the delivered GraveBrute Idle, Walk, Attack and Death 8-direction render sets and
    /// wires them to the existing GraveBrute enemy definition.
    ///
    /// Every operation is re-runnable: CharacterSheetSlicer preserves sprite IDs by name,
    /// AnimationClips rebuild in place through CopySerialized, and the AnimatorController asset
    /// is rebuilt without deleting its asset file so its GUID remains stable.
    /// </summary>
    public static class GraveBruteAnimationBuilder
    {
        private const string IdleSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Attack";
        private const string DeathSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Death";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/GraveBrute";
        private const string ControllerPath = AnimFolder + "/GraveBrute_Locomotion.controller";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_GraveBrute.asset";

        // The wide arm motion was rendered with the safety camera at ortho_scale 1.75.
        // PPU 178 restores the intended hulking world size at EnemyData scale 1.4.
        private const int PixelsPerUnit = 178;
        private const float IdleFps = 4.496487f;
        private const float WalkFps = 22.325581f;
        private const float AttackFps = 28.235294f;
        private const float DeathFps = 13.81295f;
        private const float DeathPresentationSeconds = 4.633333f;
        private const float MoveThreshold = 0.1f;
        private const int IdleFrameCount = 64;
        private const int WalkFrameCount = 32;
        private const int AttackFrameCount = 32;
        private const int DeathFrameCount = 64;
        private const int DeathPixelsPerUnit = 164;

        // Shared projected Blender world origin. Never derive it from per-frame alpha bounds.
        private static readonly Vector2 SharedPivot = new Vector2(0.5f, 0.265557289f);

        // Death uses a wider ortho_scale 1.90 safety camera. This dedicated PPU/pivot pair keeps
        // its world size and projected origin aligned with the 1.75-camera locomotion renders.
        private static readonly Vector2 DeathPivot = new Vector2(0.5f, 0.284065924f);

        private static readonly Vector2[] BlendPositions =
        {
            new Vector2(0.7071f, -0.7071f),  // SE
            new Vector2(0f, -1f),            // S
            new Vector2(-0.7071f, -0.7071f), // SW
            new Vector2(-1f, 0f),            // W
            new Vector2(-0.7071f, 0.7071f),  // NW
            new Vector2(0f, 1f),             // N
            new Vector2(0.7071f, 0.7071f),   // NE
            new Vector2(1f, 0f),             // E
        };

        [MenuItem("AshenVeil/Sprites/Slice GraveBrute Idle 8-Dir (8 sheets, 8x8)")]
        public static void SliceGraveBruteIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{IdleSheetFolder}/GraveBrute_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 8,
                    frameCount: IdleFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"GraveBrute_Idle8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice GraveBrute Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceGraveBruteWalk8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{WalkSheetFolder}/GraveBrute_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: WalkFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"GraveBrute_Walk8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice GraveBrute Attack 8-Dir (8 sheets, 8x4)")]
        public static void SliceGraveBruteAttack8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{AttackSheetFolder}/GraveBrute_Attack8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: AttackFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"GraveBrute_Attack8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice GraveBrute Death 8-Dir (8 sheets, 8x8)")]
        public static void SliceGraveBruteDeath8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{DeathSheetFolder}/GraveBrute_Death8_{suffix}.png",
                    columns: 8,
                    rows: 8,
                    frameCount: DeathFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: DeathPixelsPerUnit,
                    pivot: DeathPivot,
                    namePrefix: $"GraveBrute_Death8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build GraveBrute Animator (Idle + Walk + Attack + Death 8-Dir)")]
        public static void BuildGraveBruteAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("GraveBruteAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            BuildAnimatorAssets();
        }

        [MenuItem("AshenVeil/Sprites/Build GraveBrute Art (Idle + Walk + Attack + Death 8-Dir)")]
        public static void BuildGraveBruteArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("GraveBruteAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceGraveBruteIdle8();
            SliceGraveBruteWalk8();
            SliceGraveBruteAttack8();
            SliceGraveBruteDeath8();
            BuildAnimatorAssets();
        }

        private static void BuildAnimatorAssets()
        {
            EnsureFolder(AnimFolder);

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string clipName = $"GraveBrute_Idle8_{suffixes[i]}";
                idle8[i] = BuildClip(
                    $"{IdleSheetFolder}/{clipName}.png", clipName, IdleFrameCount, IdleFps,
                    loop: true);
                if (idle8[i] == null)
                {
                    Debug.LogError("GraveBruteAnimationBuilder: an Idle sheet is missing or not "
                        + "sliced to exactly 64 sprites. Run the GraveBrute slice menu first.");
                    return;
                }
            }

            var walk8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string clipName = $"GraveBrute_Walk8_{suffixes[i]}";
                walk8[i] = BuildClip(
                    $"{WalkSheetFolder}/{clipName}.png", clipName, WalkFrameCount, WalkFps,
                    loop: true);
                if (walk8[i] == null)
                {
                    Debug.LogError("GraveBruteAnimationBuilder: a Walk sheet is missing or not "
                        + "sliced to exactly 32 sprites. Run the GraveBrute slice menu first.");
                    return;
                }
            }

            var attack8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string clipName = $"GraveBrute_Attack8_{suffixes[i]}";
                attack8[i] = BuildClip(
                    $"{AttackSheetFolder}/{clipName}.png", clipName, AttackFrameCount, AttackFps,
                    loop: false);
                if (attack8[i] == null)
                {
                    Debug.LogError("GraveBruteAnimationBuilder: an Attack sheet is missing or not "
                        + "sliced to exactly 32 sprites. Run the GraveBrute Attack slice menu first.");
                    return;
                }
            }

            var death8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string clipName = $"GraveBrute_Death8_{suffixes[i]}";
                death8[i] = BuildClip(
                    $"{DeathSheetFolder}/{clipName}.png", clipName, DeathFrameCount, DeathFps,
                    loop: false);
                if (death8[i] == null)
                {
                    Debug.LogError("GraveBruteAnimationBuilder: a Death sheet is missing or not "
                        + "sliced to exactly 64 sprites. Run the GraveBrute Death slice menu first.");
                    return;
                }
            }

            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            AnimatorControllerParameter[] oldParameters = controller.parameters;
            for (int i = oldParameters.Length - 1; i >= 0; i--)
            {
                controller.RemoveParameter(oldParameters[i]);
            }

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (AnimatorStateTransition transition in stateMachine.anyStateTransitions)
            {
                stateMachine.RemoveAnyStateTransition(transition);
            }
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                stateMachine.RemoveState(child.state);
            }
            foreach (Object subAsset in AssetDatabase.LoadAllAssetsAtPath(ControllerPath))
            {
                if (subAsset is BlendTree staleTree)
                {
                    Object.DestroyImmediate(staleTree, true);
                }
            }

            // EnemyAnimator writes these four floats every frame and fires Attack only when a
            // contact hit lands. EnemyDeathPresentation sets Dead once when Health dies.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);

            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY")
                {
                    parameter.defaultFloat = -1f;
                }
                else if (parameter.name == "LocomotionPlayback")
                {
                    parameter.defaultFloat = 1f;
                }
                else if (parameter.name == "Dead")
                {
                    parameter.defaultBool = false;
                }
            }
            controller.parameters = parameters;

            AnimatorState idleState = stateMachine.AddState("Idle");
            var idleTree = new BlendTree
            {
                name = "Idle8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(idleTree, controller);
            for (int i = 0; i < idle8.Length; i++)
            {
                idleTree.AddChild(idle8[i], BlendPositions[i]);
            }
            idleState.motion = idleTree;
            stateMachine.defaultState = idleState;

            // Only Walk scales with actual velocity. Idle must keep the authored 4.496487 fps.
            AnimatorState walkState = stateMachine.AddState("Walk");
            walkState.speedParameterActive = true;
            walkState.speedParameter = "LocomotionPlayback";
            var walkTree = new BlendTree
            {
                name = "Walk8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(walkTree, controller);
            for (int i = 0; i < walk8.Length; i++)
            {
                walkTree.AddChild(walk8[i], BlendPositions[i]);
            }
            walkState.motion = walkTree;

            // Attack keeps its authored 28.235294 fps and never uses LocomotionPlayback.
            AnimatorState attackState = stateMachine.AddState("Attack");
            var attackTree = new BlendTree
            {
                name = "Attack8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(attackTree, controller);
            for (int i = 0; i < attack8.Length; i++)
            {
                attackTree.AddChild(attack8[i], BlendPositions[i]);
            }
            attackState.motion = attackTree;

            // Death keeps its authored 13.81295 fps and holds the final corpse frame forever.
            AnimatorState deathState = stateMachine.AddState("Death");
            deathState.speedParameterActive = false;
            var deathTree = new BlendTree
            {
                name = "Death8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(deathTree, controller);
            for (int i = 0; i < death8.Length; i++)
            {
                deathTree.AddChild(death8[i], BlendPositions[i]);
            }
            deathState.motion = deathTree;

            // Put Attack transitions first so the trigger wins over a same-frame Speed change.
            AnimatorStateTransition idleToAttack = idleState.AddTransition(attackState);
            idleToAttack.hasExitTime = false;
            idleToAttack.hasFixedDuration = true;
            idleToAttack.duration = 0f;
            idleToAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            AnimatorStateTransition walkToAttack = walkState.AddTransition(attackState);
            walkToAttack.hasExitTime = false;
            walkToAttack.hasFixedDuration = true;
            walkToAttack.duration = 0f;
            walkToAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            AnimatorStateTransition attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 1f;
            attackToIdle.hasFixedDuration = true;
            attackToIdle.duration = 0f;

            AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.hasExitTime = false;
            idleToWalk.hasFixedDuration = true;
            idleToWalk.duration = 0f;
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, MoveThreshold, "Speed");

            AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.hasExitTime = false;
            walkToIdle.hasFixedDuration = true;
            walkToIdle.duration = 0f;
            walkToIdle.AddCondition(AnimatorConditionMode.Less, MoveThreshold, "Speed");

            // Death overrides Idle, Walk and Attack immediately. It cannot re-enter itself while
            // Dead remains true, and Death has no outgoing transition so its last frame holds.
            AnimatorStateTransition anyToDeath = stateMachine.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.hasFixedDuration = true;
            anyToDeath.duration = 0f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

            EditorUtility.SetDirty(controller);

            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"EnemyData_GraveBrute not found at {EnemyDataPath}; "
                    + "Idle/Walk/Attack/Death assets were built but not wired.");
                return;
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            serialized.FindProperty("tint").colorValue = Color.white;
            serialized.FindProperty("deathPresentationSeconds").floatValue =
                DeathPresentationSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            foreach (AnimationClip clip in idle8)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in walk8)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in attack8)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in death8)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            AssetDatabase.SaveAssetIfDirty(controller);
            AssetDatabase.SaveAssetIfDirty(data);

            // Do not call the global AssetDatabase.SaveAssets here: an open Editor can carry
            // unrelated dynamic TMP font atlases as dirty objects. Saving only Builder-owned
            // assets preserves those user changes while still persisting this complete build.
            AssetDatabase.Refresh();

            Debug.Log("GraveBruteAnimationBuilder: built 8 looping Idle clips "
                + "(64 frames at 4.496487 fps) and 8 looping Walk clips "
                + "(32 frames at 22.325581 fps, LocomotionPlayback-scaled), plus 8 one-shot "
                + "Attack clips (32 frames at 28.235294 fps) and 8 one-shot Death clips "
                + "(64 frames at 13.81295 fps). Configured direct 8-direction SimpleDirectional2D "
                + "trees with priority Attack, zero-duration Speed transitions and Any State -> "
                + "Death, then wired EnemyData_GraveBrute (controller + white tint + 4.633333s "
                + "death presentation).");
        }

        private static AnimationClip BuildClip(
            string sheetPath, string clipName, int frameCount, float framesPerSecond, bool loop)
        {
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(sheetPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                .ToArray();
            if (frames.Length != frameCount)
            {
                return null;
            }

            var clip = new AnimationClip { name = clipName, frameRate = framesPerSecond };
            var binding = EditorCurveBinding.PPtrCurve(
                string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / framesPerSecond,
                    value = frames[i],
                };
            }
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string clipPath = $"{AnimFolder}/{clipName}.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                return existing;
            }

            AssetDatabase.CreateAsset(clip, clipPath);
            return clip;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath).Replace('\\', '/');
            string leaf = Path.GetFileName(folderPath);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
