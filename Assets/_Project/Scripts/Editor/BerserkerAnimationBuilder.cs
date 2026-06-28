using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Builds the Berserker locomotion animation set from the sliced sheets and wires it onto
    /// the Player prefab.
    ///
    /// Menu: AshenVeil > Sprites > Build Berserker Locomotion (Idle+Walk)
    ///   - Builds a looping Idle clip (from Berserker_Idle.png) and Walk clip (from
    ///     Berserker_Walk.png), then a controller with a "Speed" float parameter and
    ///     Idle &lt;-&gt; Walk transitions (Speed &gt; threshold => Walk, &lt; threshold => Idle).
    ///     Rebuilds the clips and controller in place, keeping their asset GUIDs stable so an
    ///     already-wired Player prefab keeps its reference. Only writes assets under
    ///     Assets/_Project/Animation/Berserker/.
    ///
    /// Menu: AshenVeil > Sprites > Apply Berserker Locomotion To Player
    ///   - Sets the Player prefab's SpriteRenderer to Idle frame 0, resets the tint to white
    ///     (placeholder used a blue tint), adds/assigns an Animator with the locomotion
    ///     controller, and adds the PlayerAnimator driver. Touches Player.prefab, so kept as a
    ///     separate explicit (git-revertible) action.
    ///
    /// Both menu items are idempotent and re-runnable. After re-running Build, the controller is
    /// rebuilt in place, so Apply does not need to be re-run unless the prefab was reverted.
    /// </summary>
    public static class BerserkerAnimationBuilder
    {
        private const string IdleSheetPath = "Assets/_Project/Art/Characters/Berserker_Idle.png";
        private const string WalkSheetPath = "Assets/_Project/Art/Characters/Berserker_Walk.png";
        private const string AnimFolder = "Assets/_Project/Animation/Berserker";
        private const string ControllerPath = AnimFolder + "/Berserker_Locomotion.controller";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";

        // Idle ~1.2s loop (calm breathing); Walk a touch faster. Tune here and re-run Build.
        private const float IdleFps = 10f;
        private const float WalkFps = 12f;
        // Speed (world units/sec) above which the player is considered walking.
        private const float MoveThreshold = 0.1f;

        [MenuItem("AshenVeil/Sprites/Build Berserker Locomotion (Idle+Walk)")]
        public static void BuildLocomotion()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BerserkerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            AnimationClip idleClip = BuildClip(IdleSheetPath, "Berserker_Idle", IdleFps);
            AnimationClip walkClip = BuildClip(WalkSheetPath, "Berserker_Walk", WalkFps);
            if (idleClip == null || walkClip == null)
            {
                return;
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

            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = idleClip;
            AnimatorState walkState = stateMachine.AddState("Walk");
            walkState.motion = walkClip;
            stateMachine.defaultState = idleState;

            AnimatorStateTransition toWalk = idleState.AddTransition(walkState);
            toWalk.hasExitTime = false;
            toWalk.hasFixedDuration = true;
            toWalk.duration = 0f;
            toWalk.AddCondition(AnimatorConditionMode.Greater, MoveThreshold, "Speed");

            AnimatorStateTransition toIdle = walkState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.hasFixedDuration = true;
            toIdle.duration = 0f;
            toIdle.AddCondition(AnimatorConditionMode.Less, MoveThreshold, "Speed");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("BerserkerAnimationBuilder: built Idle + Walk clips and locomotion controller " +
                      $"(Speed > {MoveThreshold} => Walk).\n  Controller: {ControllerPath}");
        }

        [MenuItem("AshenVeil/Sprites/Apply Berserker Locomotion To Player")]
        public static void ApplyLocomotionToPlayer()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BerserkerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                Debug.LogError("No locomotion controller found. Run 'AshenVeil > Sprites > Build Berserker Locomotion (Idle+Walk)' first.");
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
                Debug.Log($"BerserkerAnimationBuilder: wired locomotion onto Player prefab " +
                          $"(sprite = {idleFrames[0].name}, color = white, Animator + controller + PlayerAnimator).");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Builds a looping sprite AnimationClip from a sliced sheet, rebuilt in place if it already exists.</summary>
        private static AnimationClip BuildClip(string sheetPath, string clipName, float fps)
        {
            Sprite[] frames = LoadFrames(sheetPath);
            if (frames == null)
            {
                return null;
            }

            // The asset's main-object name must match the file name, or Unity warns
            // "Main Object Name '' does not match filename". Set it before saving/copying.
            var clip = new AnimationClip { name = clipName, frameRate = fps };
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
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
                Debug.LogError($"No texture found at '{sheetPath}'.");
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
