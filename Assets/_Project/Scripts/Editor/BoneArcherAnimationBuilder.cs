using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;
using System.Linq;
using AshenVeil.Enemy;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Slices the BoneArcher 8-direction Aim Idle sheets (the SkeletonArcher render set, owner
    /// delivery 2026-08-14: GPT -> Tripo -> Blender "Standing Aim Idle 02 Looking" retarget with
    /// the rigid quiver-UV fix, Docs/17) and builds the BoneArcher Idle-only animator. BoneArcher
    /// reuses the existing data-driven enemy pipeline - no new enemy type: EnemyData_BoneArcher
    /// gets the controller and a white tint, everything else (stats, ranged settings, scale 0.95)
    /// stays untouched.
    ///
    /// IDLE ONLY by owner contract: no Walk/Attack/Death art exists yet, so the controller has a
    /// single Idle state and NO Attack trigger - EnemyAnimator caches hasAttackParameter and
    /// skips the swing on locomotion-only controllers, and EnemyDeathPresentation takes its
    /// fall-over fallback without a Dead bool. The enemy keeps the directional Aim Idle while
    /// moving; that is the intended interim state, not a bug.
    ///
    /// Menu: AshenVeil > Sprites > Slice BoneArcher Idle 8-Dir (8 sheets, 8x4)
    ///   - 4096x2048 sheets, 8x4 grid of 512px cells, 32 frames per direction, CompressedHQ.
    ///     PPU 213 (NOT the shared 256): the delivery was rendered with a widened Blender
    ///     camera (ortho_scale 1.72 instead of the approved preview's 1.4310696125) so the
    ///     drawn bow tips keep an edge margin; 256 * 1.4310696125 / 1.72 = ~213 restores the
    ///     approved world size. Custom pivot (0.5, 0.275040567) = the Blender world origin
    ///     projected into the cell, shared by every frame of every direction.
    ///
    /// Menu: AshenVeil > Sprites > Build BoneArcher Animator (Idle 8-Dir)
    ///   - 8 looping Idle clips at 6.4 fps (151 source frames / 30 fps sampled to 32, the ~5s
    ///     authored loop) and BoneArcher_Locomotion.controller: params Speed/DirX/DirY/
    ///     LocomotionPlayback (all four written by EnemyAnimator every frame - each must exist
    ///     or Unity logs a missing-parameter warning per SetFloat), default facing S (DirX 0 /
    ///     DirY -1, LocomotionPlayback 1), a single Idle default state on a SimpleDirectional2D
    ///     tree with DIRECT direction mapping (the E sheet faces screen-right; no HollowThrall
    ///     E/W mirror) and no transitions.
    ///   - Wires EnemyData_BoneArcher: animatorController + tint white (art shows true colors).
    ///     All gameplay values (health/defense/speed/damage/detection/ranged/scale 0.95) stay
    ///     untouched by contract.
    ///
    /// Both menus are re-runnable: SliceGrid keeps sprite GUIDs by name, clips rebuild in place
    /// via CopySerialized, and the controller asset GUID never changes.
    /// </summary>
    public static class BoneArcherAnimationBuilder
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Idle";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/BoneArcher";
        private const string ControllerPath = AnimFolder + "/BoneArcher_Locomotion.controller";
        private const string EnemyDataPath = "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BoneArcher.asset";

        // Delivery-stated ground line: the Blender world origin projected into the 512px cell.
        // Never replace with Bottom Center or per-frame alpha bounds (facing swaps would hop).
        private static readonly Vector2 IdlePivot = new Vector2(0.5f, 0.275040567f);

        // The delivery widened the render camera to ortho_scale 1.72 (from the approved
        // single-direction preview's 1.4310696125) so the bow tips keep a safe edge margin;
        // the character therefore covers fewer pixels per world unit. PPU 213 cancels that
        // (256 * 1.4310696125 / 1.72) and restores the approved world size. Never "fix" this
        // back to the shared 256 - the archer would shrink ~17% on screen.
        private const int IdlePpu = 213;

        // 151 source frames at 30 fps sampled to 32: the delivery-stated 6.4 fps keeps the
        // authored ~5s aim-idle loop timing.
        private const float Idle8Fps = 6.4f;

        /// <summary>
        /// Blend positions index-aligned with CharacterSheetSlicer.Walk8Suffixes
        /// (SE, S, SW, W, NW, N, NE, E). DIRECT mapping - each sheet was rendered facing its
        /// own compass direction, so E goes to (1,0) and W to (-1,0) with no mirror exception.
        /// </summary>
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

        [MenuItem("AshenVeil/Sprites/Slice BoneArcher Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceBoneArcherIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SheetFolder}/BoneArcher_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: IdlePpu, // 213: widened-camera compensation, see above
                    pivot: IdlePivot,
                    namePrefix: $"BoneArcher_Idle8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build BoneArcher Animator (Idle 8-Dir)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BoneArcherAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                idle8[i] = BuildClip($"{SheetFolder}/BoneArcher_Idle8_{suffixes[i]}.png",
                    $"BoneArcher_Idle8_{suffixes[i]}", Idle8Fps, loop: true);
                if (idle8[i] == null)
                {
                    Debug.LogError("BoneArcherAnimationBuilder: missing 8-dir idle sheet. Run " +
                        "'AshenVeil > Sprites > Slice BoneArcher Idle 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            // Clean rebuild with a stable asset GUID (same recipe as AshCasterAnimationBuilder).
            AnimatorControllerParameter[] oldParams = controller.parameters;
            for (int i = oldParams.Length - 1; i >= 0; i--)
            {
                controller.RemoveParameter(oldParams[i]);
            }
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (AnimatorStateTransition staleAnyTransition in stateMachine.anyStateTransitions)
            {
                stateMachine.RemoveAnyStateTransition(staleAnyTransition);
            }
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                stateMachine.RemoveState(child.state);
            }
            foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(ControllerPath))
            {
                if (sub is BlendTree staleTree)
                {
                    Object.DestroyImmediate(staleTree, true);
                }
            }

            // EnemyAnimator writes all four floats every frame - each must exist or Unity logs
            // a missing-parameter warning per SetFloat. NO Attack trigger and NO Dead bool yet:
            // EnemyAnimator skips the swing (hasAttackParameter) and EnemyDeathPresentation
            // falls back to the ash-gray tip-over until those art sets arrive.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);

            // Default facing = south (toward the camera) before the first velocity write.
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
            }
            controller.parameters = parameters;

            // Single Idle state, no transitions: the enemy keeps the directional Aim Idle even
            // while moving until the Walk set is delivered (owner-intended interim state).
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

            EditorUtility.SetDirty(controller);

            // Wire the variant: controller + white tint so the art shows true colors. All
            // gameplay values (health/defense/speed/damage/detection/ranged/scale) stay
            // untouched by contract.
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"EnemyData_BoneArcher not found at {EnemyDataPath}; controller built but not wired.");
                return;
            }
            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            serialized.FindProperty("tint").colorValue = Color.white;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // Save only assets this builder owns. A global SaveAssets can persist unrelated
            // dynamic TMP font atlases that happen to be dirty in the open Editor session.
            foreach (AnimationClip clip in idle8)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            AssetDatabase.SaveAssetIfDirty(controller);
            AssetDatabase.SaveAssetIfDirty(data);
            AssetDatabase.Refresh();

            Debug.Log("BoneArcherAnimationBuilder: configured 8 looping Idle clips (6.4 fps), the "
                + "SimpleDirectional2D Idle blend tree (direct mapping, default facing S), the "
                + "Speed/DirX/DirY/LocomotionPlayback parameters, and wired EnemyData_BoneArcher "
                + "(controller + white tint). Idle-only by contract - no Walk/Attack/Death states.\n"
                + $"  Controller: {ControllerPath}");
        }

        /// <summary>Builds a sprite clip from a sliced sheet, rebuilt in place (stable GUID)
        /// when it already exists. Mirrors AshCasterAnimationBuilder.BuildClip.</summary>
        private static AnimationClip BuildClip(string sheetPath, string clipName, float fps, bool loop)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(sheetPath);
            Sprite[] frames = all == null
                ? null
                : all.OfType<Sprite>().OrderBy(s => s.name, System.StringComparer.Ordinal).ToArray();
            if (frames == null || frames.Length == 0)
            {
                return null;
            }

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
