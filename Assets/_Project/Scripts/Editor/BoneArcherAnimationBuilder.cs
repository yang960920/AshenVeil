using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;
using System.Linq;
using AshenVeil.Enemy;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Slices the BoneArcher 8-direction Aim Idle, Walk, Attack and Death sheets (the SkeletonArcher
    /// render set, owner
    /// delivery 2026-08-14: GPT -> Tripo -> Blender "Standing Aim Idle 02 Looking" retarget with
    /// the rigid quiver-UV fix, Docs/17) and builds the BoneArcher locomotion/attack/death animator.
    /// BoneArcher
    /// reuses the existing data-driven enemy pipeline - no new enemy type: EnemyData_BoneArcher
    /// gets the controller and a white tint, everything else (stats, ranged settings, scale 0.95)
    /// stays untouched.
    ///
    /// IDLE + WALK + ATTACK + DEATH by owner contract: the controller exposes the Attack trigger
    /// used by EnemyAnimator's existing projectile-fired presentation hook and the Dead bool used
    /// by EnemyDeathPresentation. Death is an immediate Any State transition and holds its final
    /// corpse frame until the existing linger/fade flow removes the enemy.
    ///
    /// Menu: AshenVeil > Sprites > Slice BoneArcher Idle 8-Dir (8 sheets, 8x4)
    /// Menu: AshenVeil > Sprites > Slice BoneArcher Walk 8-Dir (8 sheets, 8x4)
    /// Menu: AshenVeil > Sprites > Slice BoneArcher Attack 8-Dir (8 sheets, 8x4)
    /// Menu: AshenVeil > Sprites > Slice BoneArcher Death 8-Dir (8 sheets, 8x4)
    ///   - 4096x2048 sheets, 8x4 grid of 512px cells, 32 frames per direction, CompressedHQ.
    ///     Idle/Walk/Attack use PPU 213 (NOT the shared 256): those deliveries were rendered with a widened Blender
    ///     camera (ortho_scale 1.72 instead of the approved preview's 1.4310696125) so the
    ///     drawn bow tips keep an edge margin; 256 * 1.4310696125 / 1.72 = ~213 restores the
    ///     approved world size. Custom pivot (0.5, 0.275040567) = the Blender world origin
    ///     projected into the cell, shared by every Idle/Walk/Attack frame and direction
    ///     (Walk/Attack metadata confirms the identical camera/pivot; density spot-checked vs Idle).
    ///
    /// Menu: AshenVeil > Sprites > Build BoneArcher Animator (Idle/Walk/Attack/Death 8-Dir)
    ///   - 8 looping Idle clips at 6.4 fps (151 source frames / 30 fps sampled to 32, the ~5s
    ///     authored loop), 8 looping Walk clips at 19.5918367 fps ("Walking (2)" frames 1-49
    ///     unique / 30 fps resampled to 32 - frame 50 duplicates the loop start; forward root
    ///     travel removed in the render, weight shift and bob preserved, no Unity-side
    ///     position correction), and BoneArcher_Locomotion.controller: params Speed/DirX/DirY/
    ///     LocomotionPlayback (all four written by EnemyAnimator every frame - each must exist
    ///     or Unity logs a missing-parameter warning per SetFloat), default facing S (DirX 0 /
    ///     DirY -1, LocomotionPlayback 1), Idle (default) / Walk / Attack / Death states on
    ///     SimpleDirectional2D
    ///     trees with DIRECT direction mapping (the E sheet faces screen-right; no HollowThrall
    ///     E/W mirror). Idle &lt;-&gt; Walk switch on Speed vs the 0.1 threshold (no exit time,
    ///     duration 0); the Walk state multiplies playback by LocomotionPlayback
    ///     (EnemyAnimator's move-speed ratio). Idle/Walk enter Attack immediately on the Attack
    ///     trigger; the 30 fps, 32-frame one-shot returns to Idle at exit time 1. The projectile
    ///     still spawns first on EnemyRangedAttack's existing schedule.
    ///   - Death uses its own ortho-scale compensation: PPU 204 and pivot
    ///     (0.5, 0.365038723), 8 one-shot clips at 13.3333333 fps, and Any State -> Death
    ///     on Dead with no outgoing transition. EnemyData waits 2.4 seconds before corpse linger.
    ///   - Wires EnemyData_BoneArcher: animatorController + tint white (art shows true colors).
    ///     All gameplay values (health/defense/speed/damage/detection/ranged/scale 0.95) stay
    ///     untouched by contract.
    ///
    /// Every menu is re-runnable: SliceGrid keeps sprite GUIDs by name, clips rebuild in place
    /// via CopySerialized, and the controller asset GUID never changes. The combined menu also
    /// imports/wires the exclusive +X-facing arrow without touching gameplay values.
    /// </summary>
    public static class BoneArcherAnimationBuilder
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Attack";
        private const string DeathSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Death";
        private const string ProjectilePath = "Assets/_Project/Art/Enemies/BoneArcher/Projectile/BoneArcher_Projectile.png";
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

        // "Walking (2)" has 49 unique source frames at 30 fps (frame 50 duplicates the loop
        // start), resampled evenly to 32: 32 * (30 / 49) = 19.5918367 fps keeps the source
        // stride timing (~1.633s loop).
        private const float Walk8Fps = 19.5918367347f;

        // Delivered as 32 authored frames at 30 fps. Presentation/reload only: gameplay
        // cooldown and movement-lock timing remain on EnemyData_BoneArcher.
        private const float Attack8Fps = 30f;

        // Death was rendered with a wider ortho scale (1.80 vs locomotion's 1.72). These
        // dedicated values preserve world scale and the projected corpse ground point.
        private static readonly Vector2 DeathPivot = new Vector2(0.5f, 0.365038723f);
        private const int DeathPpu = 204;
        private const float Death8Fps = 13.3333333333f;
        private const float DeathPresentationSeconds = 2.4f;

        // The projectile canvas keeps its source 1254x1254 coordinates. The pivot sits at the
        // arrowhead so the pooled collider/origin leads the +X-authored sprite in flight.
        private static readonly Vector2 ProjectilePivot = new Vector2(0.9386f, 0.5f);
        private const float ProjectilePpu = 256f;

        // Idle <-> Walk switch point for the Speed float EnemyAnimator writes every frame.
        private const float MoveThreshold = 0.1f;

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

        [MenuItem("AshenVeil/Sprites/Slice BoneArcher Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceBoneArcherWalk8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{WalkSheetFolder}/BoneArcher_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: IdlePpu, // same 213 camera compensation as AimIdle
                    pivot: IdlePivot,
                    namePrefix: $"BoneArcher_Walk8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice BoneArcher Attack 8-Dir (8 sheets, 8x4)")]
        public static void SliceBoneArcherAttack8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{AttackSheetFolder}/BoneArcher_Attack8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: IdlePpu,
                    pivot: IdlePivot,
                    namePrefix: $"BoneArcher_Attack8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice BoneArcher Death 8-Dir (8 sheets, 8x4)")]
        public static void SliceBoneArcherDeath8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{DeathSheetFolder}/BoneArcher_Death8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: DeathPpu,
                    pivot: DeathPivot,
                    namePrefix: $"BoneArcher_Death8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Apply BoneArcher Death Art")]
        public static void ApplyDeathArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BoneArcherAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceBoneArcherDeath8();
            BuildAnimator();
        }

        [MenuItem("AshenVeil/Sprites/Apply BoneArcher Attack + Projectile Art")]
        public static void ApplyAttackAndProjectileArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BoneArcherAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            // Import copied source PNGs before slicing, then run the three idempotent stages in
            // dependency order. Idle/Walk sheets are intentionally not re-sliced.
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceBoneArcherAttack8();
            BuildAnimator();
            ApplyProjectileArt();
        }

        [MenuItem("AshenVeil/Sprites/Build BoneArcher Animator (Idle/Walk/Attack/Death 8-Dir)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BoneArcherAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            // Preserve the existing approved Idle/Walk clips exactly. Rebuild only as a
            // recovery fallback when an asset is genuinely missing.
            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string idleName = $"BoneArcher_Idle8_{suffixes[i]}";
                idle8[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{AnimFolder}/{idleName}.anim");
                if (idle8[i] == null)
                {
                    idle8[i] = BuildClip($"{SheetFolder}/{idleName}.png",
                        idleName, Idle8Fps, loop: true);
                }
                if (idle8[i] == null)
                {
                    Debug.LogError("BoneArcherAnimationBuilder: missing 8-dir idle sheet. Run " +
                        "'AshenVeil > Sprites > Slice BoneArcher Idle 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var walk8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string walkName = $"BoneArcher_Walk8_{suffixes[i]}";
                walk8[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{AnimFolder}/{walkName}.anim");
                if (walk8[i] == null)
                {
                    walk8[i] = BuildClip($"{WalkSheetFolder}/{walkName}.png",
                        walkName, Walk8Fps, loop: true);
                }
                if (walk8[i] == null)
                {
                    Debug.LogError("BoneArcherAnimationBuilder: missing 8-dir walk sheet. Run " +
                        "'AshenVeil > Sprites > Slice BoneArcher Walk 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var attack8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                attack8[i] = BuildClip($"{AttackSheetFolder}/BoneArcher_Attack8_{suffixes[i]}.png",
                    $"BoneArcher_Attack8_{suffixes[i]}", Attack8Fps, loop: false);
                if (attack8[i] == null)
                {
                    Debug.LogError("BoneArcherAnimationBuilder: missing 8-dir attack sheet. Run " +
                        "'AshenVeil > Sprites > Slice BoneArcher Attack 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var death8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                death8[i] = BuildClip($"{DeathSheetFolder}/BoneArcher_Death8_{suffixes[i]}.png",
                    $"BoneArcher_Death8_{suffixes[i]}", Death8Fps, loop: false);
                if (death8[i] == null)
                {
                    Debug.LogError("BoneArcherAnimationBuilder: missing 8-dir death sheet. Run " +
                        "'AshenVeil > Sprites > Slice BoneArcher Death 8-Dir (8 sheets, 8x4)' first.");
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
            // a missing-parameter warning per SetFloat. Attack drives the existing ranged-shot
            // presentation hook; Dead is set once by EnemyDeathPresentation at death.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);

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

            // Walk playback scales with EnemyAnimator's LocomotionPlayback (move-speed ratio),
            // exactly like the other walking enemies - stride speed follows actual velocity.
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

            AnimatorState deathState = stateMachine.AddState("Death");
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

            // Add the Attack transitions before the locomotion transitions so Unity evaluates
            // the trigger first when Speed changes on the same frame as a shot.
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

            // Idle <-> Walk switch instantly on the Speed threshold (EnemyAnimator writes Speed
            // from Rigidbody2D velocity every frame).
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

            // Death preempts Idle, Walk and Attack immediately. No outgoing transition means
            // the non-looping clip holds its final corpse frame through linger and fade.
            AnimatorStateTransition anyToDeath = stateMachine.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.hasFixedDuration = true;
            anyToDeath.duration = 0f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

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
            serialized.FindProperty("deathPresentationSeconds").floatValue = DeathPresentationSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // Save only assets this builder owns. A global SaveAssets can persist unrelated
            // dynamic TMP font atlases that happen to be dirty in the open Editor session.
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
            AssetDatabase.Refresh();

            Debug.Log("BoneArcherAnimationBuilder: preserved 8 looping Idle clips (6.4 fps) and "
                + "8 looping Walk clips (19.5918367 fps, LocomotionPlayback-scaled), configured "
                + "8 one-shot Attack clips (30 fps) and 8 one-shot Death clips (13.3333333 fps), "
                + "the SimpleDirectional2D Idle/Walk/Attack/Death "
                + "blend trees (direct mapping, default facing S), the priority Attack trigger "
                + "transitions and Speed-threshold Idle<->Walk transitions, and wired "
                + "EnemyData_BoneArcher (controller + white tint + 2.4s death presentation), "
                + "plus Any State -> Death (Dead bool, final frame holds).\n"
                + $"  Controller: {ControllerPath}");
        }

        [MenuItem("AshenVeil/Sprites/Apply BoneArcher Projectile Art")]
        public static void ApplyProjectileArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("BoneArcherAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            if (AssetImporter.GetAtPath(ProjectilePath) is not TextureImporter importer)
            {
                Debug.LogError($"BoneArcher projectile art not found or not imported yet: {ProjectilePath}.");
                return;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.Tight;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = ProjectilePivot;
            settings.spritePixelsPerUnit = ProjectilePpu;
            settings.mipmapEnabled = false;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.filterMode = FilterMode.Bilinear;
            settings.alphaIsTransparency = true;
            settings.npotScale = TextureImporterNPOTScale.None;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectilePath);
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (sprite == null || data == null)
            {
                Debug.LogError("BoneArcherAnimationBuilder: projectile sprite or EnemyData_BoneArcher missing; nothing wired.");
                return;
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("projectileSprite").objectReferenceValue = sprite;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(data);

            Debug.Log("BoneArcher projectile art applied: arrowhead-pivot sprite (PPU 256, +X "
                + "flight axis) wired only to EnemyData_BoneArcher.projectileSprite.");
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
