using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Builds the full Berserker animator from the sliced sheets and wires it onto the Player prefab.
    ///
    /// Menu: AshenVeil > Sprites > Build Berserker Animator (Idle/Walk/Attack/Death)
    ///   - Looping Idle (Berserker_Idle.png) clip, an 8-direction Walk blend tree (the 8
    ///     Walk8/Berserker_Walk8_*.png sheets on a SimpleDirectional2D tree over DirX/DirY —
    ///     sprite curves cannot blend, so the highest-weight clip wins, which snaps cleanly to
    ///     the nearest of the 8 directions and keeps frame phase across turns), one-shot Attack
    ///     (Berserker_Attack.png) and Death (Berserker_Death.png) clips, plus a controller:
    ///       params: Speed (float), Attack (trigger), Dead (bool), DirX/DirY (float, walk facing)
    ///       Idle(default) <-> Walk on Speed; Idle/Walk -> Attack on the Attack trigger, Attack ->
    ///       Idle on exit time; Any State -> Death when Dead, Death -> Idle when not Dead (revive).
    ///     Clips and controller are rebuilt in place (stable GUIDs) so a wired prefab keeps its refs.
    ///     The legacy side-view Berserker_Walk clip is still rebuilt as a fallback asset but is no
    ///     longer referenced by the controller.
    ///
    /// Menu: AshenVeil > Sprites > Apply Berserker Animator To Player
    ///   - Sets the SpriteRenderer to Idle frame 0, resets the tint to white, and adds/assigns an
    ///     Animator (with the controller) plus the PlayerAnimator driver.
    /// </summary>
    public static class BerserkerAnimationBuilder
    {
        private const string IdleSheetPath = "Assets/_Project/Art/Characters/Berserker_Idle.png";
        private const string WalkSheetPath = "Assets/_Project/Art/Characters/Berserker_Walk.png";
        private const string AttackSheetPath = "Assets/_Project/Art/Characters/Berserker_Attack.png";
        private const string DeathSheetPath = "Assets/_Project/Art/Characters/Berserker_Death.png";
        private const string Walk8Folder = "Assets/_Project/Art/Characters/Walk8";

        /// <summary>
        /// Blend positions for the 8 walk clips, index-aligned with
        /// CharacterSheetSlicer.Walk8Suffixes (SE, S, SW, W, NW, N, NE, E). Unit vectors so the
        /// normalized planned velocity written to DirX/DirY lands on/near a child and
        /// SimpleDirectional2D picks the nearest direction.
        /// </summary>
        private static readonly Vector2[] Walk8Positions =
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
        private const string AnimFolder = "Assets/_Project/Animation/Berserker";
        private const string ControllerPath = AnimFolder + "/Berserker_Locomotion.controller";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";

        private const float IdleFps = 10f;
        private const float WalkFps = 12f;
        // 24-frame cycle at 18fps = 1.33s per loop, the same cadence as the previous 32 @
        // 24fps and the legacy 16 @ 12fps walk, so the stride keeps matching the tuned move
        // speed (no new foot sliding).
        private const float Walk8Fps = 18f;
        private const float AttackFps = 14f;  // a quick swing
        private const float DeathFps = 12f;
        private const float MoveThreshold = 0.1f;

        [MenuItem("AshenVeil/Sprites/Build Berserker Animator (Idle/Walk/Attack/Death)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BerserkerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            AnimationClip idle = BuildClip(IdleSheetPath, "Berserker_Idle", IdleFps, loop: true);
            // Legacy side-view walk: rebuilt as a fallback asset, no longer wired into the controller.
            AnimationClip walk = BuildClip(WalkSheetPath, "Berserker_Walk", WalkFps, loop: true);
            AnimationClip attack = BuildClip(AttackSheetPath, "Berserker_Attack", AttackFps, loop: false);
            AnimationClip death = BuildClip(DeathSheetPath, "Berserker_Death", DeathFps, loop: false);
            if (idle == null || walk == null || attack == null || death == null)
            {
                return;
            }

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var walk8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                walk8[i] = BuildClip($"{Walk8Folder}/Berserker_Walk8_{suffixes[i]}.png",
                    $"Berserker_Walk8_{suffixes[i]}", Walk8Fps, loop: true);
                if (walk8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir walk sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker Walk 8-Dir (8 sheets, 8x3)' first.");
                    return;
                }
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            // Clear params + states for a clean rebuild while keeping the asset GUID stable.
            AnimatorControllerParameter[] oldParams = controller.parameters;
            for (int i = oldParams.Length - 1; i >= 0; i--)
            {
                controller.RemoveParameter(oldParams[i]);
            }
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                stateMachine.RemoveState(child.state);
            }

            // Blend trees live as sub-assets of the controller; destroy stale ones from earlier
            // rebuilds so they do not pile up as orphans inside the .controller file.
            foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(ControllerPath))
            {
                if (sub is BlendTree staleTree)
                {
                    Object.DestroyImmediate(staleTree, true);
                }
            }

            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);

            // Default facing = south (toward the camera), so the tree has a valid direction
            // even before PlayerAnimator writes the first moving frame.
            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY")
                {
                    parameter.defaultFloat = -1f;
                }
            }
            controller.parameters = parameters;

            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = idle;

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
                walkTree.AddChild(walk8[i], Walk8Positions[i]);
            }
            AnimatorState walkState = stateMachine.AddState("Walk");
            walkState.motion = walkTree;
            AnimatorState attackState = stateMachine.AddState("Attack");
            attackState.motion = attack;
            AnimatorState deathState = stateMachine.AddState("Death");
            deathState.motion = death;
            stateMachine.defaultState = idleState;

            // Locomotion.
            AddTransition(idleState, walkState, AnimatorConditionMode.Greater, MoveThreshold, "Speed");
            AddTransition(walkState, idleState, AnimatorConditionMode.Less, MoveThreshold, "Speed");

            // Attack: interrupt locomotion on the trigger, auto-return when the one-shot finishes.
            AddTransition(idleState, attackState, AnimatorConditionMode.If, 0f, "Attack");
            AddTransition(walkState, attackState, AnimatorConditionMode.If, 0f, "Attack");
            AnimatorStateTransition attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 0.95f;
            attackToIdle.hasFixedDuration = true;
            attackToIdle.duration = 0f;

            // Death: from anywhere when Dead, back to Idle on revive (Dead = false).
            AnimatorStateTransition anyToDeath = stateMachine.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.hasFixedDuration = true;
            anyToDeath.duration = 0f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");
            AddTransition(deathState, idleState, AnimatorConditionMode.IfNot, 0f, "Dead");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("BerserkerAnimationBuilder: built Idle/Attack/Death clips, 8 directional walk " +
                      "clips on a SimpleDirectional2D blend tree (DirX/DirY), and the animator " +
                      $"(Speed, Attack trigger, Dead bool).\n  Controller: {ControllerPath}");
        }

        [MenuItem("AshenVeil/Sprites/Apply Berserker Animator To Player")]
        public static void ApplyAnimatorToPlayer()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BerserkerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                Debug.LogError("No controller found. Run 'AshenVeil > Sprites > Build Berserker Animator (Idle/Walk/Attack/Death)' first.");
                return;
            }

            Sprite[] idleFrames = LoadFrames(IdleSheetPath);
            if (idleFrames == null)
            {
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                var renderer = root.GetComponent<SpriteRenderer>();
                if (renderer == null)
                {
                    Debug.LogError($"Player prefab has no SpriteRenderer at '{PlayerPrefabPath}'.");
                    return;
                }

                renderer.sprite = idleFrames[0];
                renderer.color = Color.white; // placeholder used a blue tint; reset so the art shows true.

                var animator = root.GetComponent<Animator>();
                if (animator == null)
                {
                    animator = root.AddComponent<Animator>();
                }
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;

                if (root.GetComponent<AshenVeil.Player.PlayerAnimator>() == null)
                {
                    root.AddComponent<AshenVeil.Player.PlayerAnimator>();
                }

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
                Debug.Log("BerserkerAnimationBuilder: wired the animator onto the Player prefab " +
                          $"(sprite = {idleFrames[0].name}, color = white, Animator + controller + PlayerAnimator).");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Adds a zero-duration, no-exit-time transition with a single condition.</summary>
        private static void AddTransition(AnimatorState from, AnimatorState to,
            AnimatorConditionMode mode, float threshold, string parameter)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0f;
            transition.AddCondition(mode, threshold, parameter);
        }

        /// <summary>Builds a sprite AnimationClip from a sliced sheet, rebuilt in place if it already exists.</summary>
        private static AnimationClip BuildClip(string sheetPath, string clipName, float fps, bool loop)
        {
            Sprite[] frames = LoadFrames(sheetPath);
            if (frames == null)
            {
                return null;
            }

            // The asset's main-object name must match the file name, or Unity warns.
            var clip = new AnimationClip { name = clipName, frameRate = fps };
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string path = $"{AnimFolder}/{clipName}.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                return existing;
            }
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        /// <summary>Loads a sheet's sliced sprites in frame order (prefix_00, _01, ...). Returns null on failure.</summary>
        private static Sprite[] LoadFrames(string sheetPath)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(sheetPath);
            if (all == null || all.Length == 0)
            {
                Debug.LogError($"No texture found at '{sheetPath}'. Slice it via the AshenVeil > Sprites menu first.");
                return null;
            }

            Sprite[] frames = all.OfType<Sprite>().OrderBy(s => s.name, System.StringComparer.Ordinal).ToArray();
            if (frames.Length == 0)
            {
                Debug.LogError($"'{sheetPath}' has no sprites. Slice it via the AshenVeil > Sprites menu first.");
                return null;
            }
            return frames;
        }

        /// <summary>Creates the folder chain under Assets if any part is missing.</summary>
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
