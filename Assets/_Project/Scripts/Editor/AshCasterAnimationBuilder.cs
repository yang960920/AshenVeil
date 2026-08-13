using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenVeil.Enemy;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Slices the AshCaster 8-direction Idle sheets (the Necromancer render set, owner delivery
    /// 2026-08-10: GPT -> Tripo -> Blender "Standing Idle 02" retarget, Docs/17) and builds the
    /// AshCaster locomotion animator. AshCaster reuses the existing data-driven enemy pipeline -
    /// no new enemy type: EnemyData_AshCaster gets the controller and a white tint, everything
    /// else (stats, projectile, scale 1.05) stays untouched.
    ///
    /// Menu: AshenVeil > Sprites > Slice AshCaster Idle 8-Dir (8 sheets, 8x4)
    ///   - 4096x2048 sheets, 8x4 grid of 512px cells, 32 frames per direction, PPU 256,
    ///     CompressedHQ - the HollowThrall/RotHound sheet contract. Custom pivot
    ///     (0.5, 0.237308277) = the Blender world origin projected into the cell, shared by
    ///     every frame of every direction so facing swaps never hop.
    ///
    /// Menu: AshenVeil > Sprites > Slice AshCaster Walk 8-Dir (8 sheets, 8x4)
    ///   - Same sheet contract as Idle ("Crouch Walk Forward" retarget rendered with the
    ///     Idle camera, owner-approved early restart 2026-08-13). Pivot is the Idle
    ///     Blender-origin value on seven directions; E ONLY uses pivot X 0.4375 because the
    ///     delivery shifted the E cell content 32px left for edge margin and moved the
    ///     projected world origin by the same 32/512 - a 0.5 pivot on E would hop the body
    ///     horizontally on facing changes.
    ///
    /// Menu: AshenVeil > Sprites > Slice AshCaster Death 8-Dir (8 sheets, 8x4)
    ///   - 6144x3072 sheets, 8x4 grid of 768px cells, 32 frames per direction, PPU 384
    ///     (NOT the shared 256 - see DeathPpu), max size 8192 (the 4096 default would halve
    ///     the 6144px sheet), CompressedHQ. "Standing React Death Right" retarget rendered
    ///     at 1.5x the Idle pixel density (owner-observed size pop 2026-08-14; the delivery
    ///     metadata's matching-density claim is wrong) from a wider raw frame, then
    ///     per-direction cropped - so each direction carries its OWN fixed Blender-origin
    ///     pivot (delivery metadata values, identical across all 32 frames of that
    ///     direction). Never replace them with Bottom Center, a shared pivot, or per-frame
    ///     alpha bounds.
    ///
    /// Menu: AshenVeil > Sprites > Build AshCaster Animator (Idle/Walk/Attack/Death 8-Dir)
    ///   - 8 looping Idle clips at 6.153846 fps (157 source frames / 30 fps sampled to 32
    ///     without a duplicated end frame), 8 looping Walk clips at 28.235294 fps (34 unique
    ///     "Crouch Walk Forward" frames / 30 fps resampled to 32, ~1.1333 s loop), 8 one-shot
    ///     Attack clips at 14.5454545 fps ("Standing 1H Magic Attack 02" frames 1-67 / 30 fps
    ///     sampled to 32), and AshCaster_Locomotion.controller: params
    ///     Speed/DirX/DirY/LocomotionPlayback (all read by EnemyAnimator every frame) + the
    ///     Attack trigger, default facing S (DirX 0 / DirY -1), Idle (default) / Walk / Attack
    ///     states on SimpleDirectional2D trees with DIRECT direction mapping (E sheet faces
    ///     screen-right; no HollowThrall E/W mirror). Idle <-> Walk switch on Speed vs the
    ///     0.1 threshold (no exit time, duration 0); Idle -> Attack and Walk -> Attack fire
    ///     instantly on the trigger; Attack -> Idle returns on exit time 1 (leftover Speed
    ///     re-enters Walk through the Idle -> Walk condition on the next frame). The Walk
    ///     state multiplies playback by LocomotionPlayback (EnemyAnimator's move-speed ratio).
    ///     Death: 8 one-shot clips at 9.0566038 fps (106 source frames / 30 fps sampled to 32,
    ///     ~3.533 s), a Death state on its own SimpleDirectional2D tree entered from Any State
    ///     the instant EnemyDeathPresentation sets the Dead bool (works mid-Attack too,
    ///     canTransitionToSelf off) with NO outgoing transitions - the non-looping clip's last
    ///     frame holds as the corpse until the shared linger/fade flow destroys it.
    ///   - Wires EnemyData_AshCaster: animatorController + tint white (art shows true colors)
    ///     + deathPresentationSeconds 3.5333333 (the corpse linger starts after the full
    ///     authored Death clip instead of the shared 1.34s default; presentation only).
    ///
    /// The slice/build menus are re-runnable: SliceGrid keeps sprite GUIDs by name, clips rebuild
    /// in place via CopySerialized, and the controller asset GUID never changes.
    /// </summary>
    public static class AshCasterAnimationBuilder
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Attack";
        private const string DeathSheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Death";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/AshCaster";
        private const string ControllerPath = AnimFolder + "/AshCaster_Locomotion.controller";
        private const string EnemyDataPath = "Assets/_Project/ScriptableObjects/Enemies/EnemyData_AshCaster.asset";
        private const string ProjectilePath = "Assets/_Project/Art/Enemies/AshCaster/Projectile/AshCaster_Projectile.png";

        // AshCaster-exclusive fireball (owner 2026-08-10, WizardMS.png keyed copy, Docs/17).
        // The art flies +X; the pivot sits on the fireball head's center (measured opaque
        // bounds) so the pooled projectile's collider and rotation both anchor on the head
        // while the debris trail sweeps behind. PPU 225 maps the ~300px head to ~1.33 import
        // units = ~0.4 world units under the Projectile prefab's 0.3 scale (a touch larger
        // than the 0.3-unit default blob, matching the heavier fireball read).
        private static readonly Vector2 ProjectilePivot = new Vector2(0.602073f, 0.505582f);
        private const float ProjectilePpu = 225f;

        // Delivery-stated ground lines: the Blender world origin projected into the 512px cell,
        // one value per action's camera setup. Never replace with Bottom Center or per-frame
        // alpha bounds (facing swaps would hop).
        private static readonly Vector2 IdlePivot = new Vector2(0.5f, 0.237308277f);
        private static readonly Vector2 AttackPivot = new Vector2(0.5f, 0.248639205f);

        // Walk shares the Idle camera (metadata: ortho_scale matches Necromancer_Idle_Retargeted),
        // so seven directions reuse the Idle ground line. E ONLY: the delivered E cells were
        // shifted 32px left inside the transparent canvas (the raw arm silhouette reached 1px
        // from the right edge), moving the projected world origin by 32/512 = 0.0625. A 0.5
        // pivot on E would therefore hop the body horizontally on facing changes.
        private static readonly Vector2 WalkPivot = new Vector2(0.5f, 0.237308277f);
        private static readonly Vector2 WalkEastPivot = new Vector2(0.4375f, 0.237308277f);

        // Death was rendered at the Idle pixel density from a wider 1280x1024 raw frame and
        // per-direction cropped to its 768px cells, so EVERY direction has its own fixed
        // Blender-origin pivot (delivery metadata, constant across that direction's 32 frames).
        // The dying body sprawls away from the world origin differently per facing - replacing
        // these with Bottom Center, one shared value, or alpha bounds would slide the corpse
        // off the enemy's world position.
        private static readonly Dictionary<string, Vector2> DeathPivots = new Dictionary<string, Vector2>
        {
            { "SE", new Vector2(0.66368109f, 0.401715875f) },
            { "S", new Vector2(0.760035257f, 0.305361708f) },
            { "SW", new Vector2(0.73789984f, 0.272809625f) },
            { "W", new Vector2(0.559514423f, 0.214215875f) },
            { "NW", new Vector2(0.336858173f, 0.222028375f) },
            { "N", new Vector2(0.239201923f, 0.259788791f) },
            { "NE", new Vector2(0.262639423f, 0.370465875f) },
            { "E", new Vector2(0.44102484f, 0.425153375f) },
        };

        // The delivered Death render is 1.5x the Idle pixel density: frame-0 alpha bounds vs
        // Idle frame 0 measure 1.49..1.51 on all 8 directions while the retarget metadata pins
        // the frame-0 POSE to Idle within 0.04 degrees - so the ratio is render density, not
        // pose (the delivery metadata's "matches Idle density" claim is wrong; owner saw the
        // body grow 1.5x at death, 2026-08-14). PPU 384 = 256 * 1.5 cancels it losslessly at
        // import; pixels and the normalized per-direction pivots stay untouched.
        private const int DeathPpu = 384;

        // 157 source frames at 30 fps sampled to 32 frames without the duplicated end frame:
        // 32 * (30 / 156) = 6.153846 fps keeps the approved single-direction preview timing.
        private const float Idle8Fps = 6.153846f;

        // "Standing 1H Magic Attack 02" frames 1-67 at 30 fps sampled to 32 frames without the
        // duplicated end frame: 32 * (30 / 66) = 14.5454545 fps (one-shot, ~2.2 s < the 3.2 s
        // projectile cooldown, so every volley plays the full swing).
        private const float Attack8Fps = 14.5454545f;

        // "Crouch Walk Forward" has 34 unique source frames at 30 fps, resampled evenly to 32:
        // 32 * (30 / 34) = 28.235294 fps keeps the source stride timing (~1.1333 s loop).
        private const float Walk8Fps = 28.235294117647058f;

        // "Standing React Death Right" frames 1-106 at 30 fps sampled to 32: 32 * (30 / 106)
        // = 9.0566038 fps keeps the authored fall timing (~3.533 s one-shot, last frame holds).
        private const float Death8Fps = 9.056603773584905f;

        // 32 frames / Death8Fps: EnemyDeathPresentation waits this long before the corpse
        // linger starts (wired into EnemyData_AshCaster.deathPresentationSeconds; other
        // variants keep the component's shared 1.34s default via their 0 value).
        private const float DeathPresentationSeconds = 3.5333333f;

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

        [MenuItem("AshenVeil/Sprites/Slice AshCaster Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceAshCasterIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SheetFolder}/AshCaster_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: IdlePivot,
                    namePrefix: $"AshCaster_Idle8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice AshCaster Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceAshCasterWalk8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                // E ONLY carries the 32px canvas-shift pivot; see the pivot constants above.
                Vector2 pivot = suffix == "E" ? WalkEastPivot : WalkPivot;
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{WalkSheetFolder}/AshCaster_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: pivot,
                    namePrefix: $"AshCaster_Walk8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice AshCaster Death 8-Dir (8 sheets, 8x4)")]
        public static void SliceAshCasterDeath8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{DeathSheetFolder}/AshCaster_Death8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 768,
                    cellHeight: 768,
                    pixelsPerUnit: DeathPpu, // 384: the render is 1.5x Idle density, see above
                    pivot: DeathPivots[suffix],
                    namePrefix: $"AshCaster_Death8_{suffix}_",
                    maxTextureSize: 8192, // 6144px sheet; the 4096 default would halve it
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice AshCaster Attack 8-Dir (8 sheets, 8x4)")]
        public static void SliceAshCasterAttack8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{AttackSheetFolder}/AshCaster_Attack8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: AttackPivot,
                    namePrefix: $"AshCaster_Attack8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build AshCaster Animator (Idle/Walk/Attack/Death 8-Dir)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("AshCasterAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            // Preserve the already-approved Idle clips exactly as imported. They are loaded in
            // place (and only rebuilt as a recovery fallback if an asset is actually missing),
            // so adding/re-running Attack cannot churn the stable Idle clip GUIDs or contents.
            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string idleName = $"AshCaster_Idle8_{suffixes[i]}";
                idle8[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{AnimFolder}/{idleName}.anim");
                if (idle8[i] == null)
                {
                    idle8[i] = BuildClip($"{SheetFolder}/{idleName}.png",
                        idleName, Idle8Fps, loop: true);
                }
                if (idle8[i] == null)
                {
                    Debug.LogError("AshCasterAnimationBuilder: missing 8-dir idle sheet. Run " +
                        "'AshenVeil > Sprites > Slice AshCaster Idle 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var walk8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                walk8[i] = BuildClip($"{WalkSheetFolder}/AshCaster_Walk8_{suffixes[i]}.png",
                    $"AshCaster_Walk8_{suffixes[i]}", Walk8Fps, loop: true);
                if (walk8[i] == null)
                {
                    Debug.LogError("AshCasterAnimationBuilder: missing 8-dir walk sheet. Run " +
                        "'AshenVeil > Sprites > Slice AshCaster Walk 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var attack8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                attack8[i] = BuildClip($"{AttackSheetFolder}/AshCaster_Attack8_{suffixes[i]}.png",
                    $"AshCaster_Attack8_{suffixes[i]}", Attack8Fps, loop: false);
                if (attack8[i] == null)
                {
                    Debug.LogError("AshCasterAnimationBuilder: missing 8-dir attack sheet. Run " +
                        "'AshenVeil > Sprites > Slice AshCaster Attack 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var death8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                death8[i] = BuildClip($"{DeathSheetFolder}/AshCaster_Death8_{suffixes[i]}.png",
                    $"AshCaster_Death8_{suffixes[i]}", Death8Fps, loop: false);
                if (death8[i] == null)
                {
                    Debug.LogError("AshCasterAnimationBuilder: missing 8-dir death sheet. Run " +
                        "'AshenVeil > Sprites > Slice AshCaster Death 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            // Clean rebuild with a stable asset GUID (same recipe as BerserkerAnimationBuilder).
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
            // a missing-parameter warning per SetFloat. The Attack trigger drives the ranged
            // volley swing (and contact swings) through EnemyAnimator's shared attack path.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            // Set once by EnemyDeathPresentation the moment Health dies (EnemyAnimator is
            // disabled right after, so nothing fights the death facing it wrote).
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

            // Idle/Walk -> Attack on the trigger (instant), Attack -> Idle when the one-shot
            // ends. Presentation only - the projectile fires on EnemyRangedAttack's own schedule
            // and this swing merely plays alongside it (no wind-up, no timing changes). After
            // Attack returns to Idle, any leftover Speed re-enters Walk via Idle -> Walk on the
            // very next evaluation, so no dedicated Attack -> Walk transition is needed.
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

            // Any State -> Death the instant the Dead bool goes true - a kill mid-Attack or
            // mid-Walk drops immediately. Death has NO outgoing transitions: the non-looping
            // clip's last frame holds as the corpse until EnemyDeathPresentation fades and
            // destroys the GameObject. canTransitionToSelf off, or the still-true Dead bool
            // would restart the fall every frame.
            AnimatorStateTransition anyToDeath = stateMachine.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.hasFixedDuration = true;
            anyToDeath.duration = 0f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

            EditorUtility.SetDirty(controller);

            // Wire the variant: controller + white tint so the art shows true colors. All
            // gameplay values (health/defense/speed/damage/cooldowns/projectile/detection/scale)
            // stay untouched by contract.
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"EnemyData_AshCaster not found at {EnemyDataPath}; controller built but not wired.");
                return;
            }
            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            serialized.FindProperty("tint").colorValue = Color.white;
            // Corpse linger waits for the full 3.533s authored Death clip (presentation only;
            // other variants keep 0 = the EnemyDeathPresentation 1.34s default).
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

            Debug.Log("AshCasterAnimationBuilder: configured 8 looping Idle clips (6.153846 fps), 8 "
                + "looping Walk clips (28.235294 fps, LocomotionPlayback-scaled), 8 one-shot Attack "
                + "clips (14.5454545 fps), 8 one-shot Death clips (9.0566038 fps, last frame holds), "
                + "the SimpleDirectional2D Idle/Walk/Attack/Death blend trees (direct mapping, "
                + "default facing S), the Speed-threshold Idle<->Walk, Attack trigger and Any State "
                + "-> Death (Dead bool) transitions, and wired EnemyData_AshCaster (controller + "
                + "white tint + 3.5333333s death presentation).\n"
                + $"  Controller: {ControllerPath}");
        }

        [MenuItem("AshenVeil/Sprites/Apply AshCaster Projectile Art")]
        public static void ApplyProjectileArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("AshCasterAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            var importer = AssetImporter.GetAtPath(ProjectilePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Projectile art not found or not imported yet: {ProjectilePath}. "
                    + "Copy the PNG there, let Unity import it, then re-run.");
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
            // 1254px is not 4px-aligned, so block compression cannot apply; Uncompressed also
            // keeps the ember-glow gradients band-free.
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectilePath);
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (sprite == null || data == null)
            {
                Debug.LogError("AshCasterAnimationBuilder: projectile sprite or EnemyData_AshCaster missing; nothing wired.");
                return;
            }
            var serialized = new SerializedObject(data);
            serialized.FindProperty("projectileSprite").objectReferenceValue = sprite;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();

            Debug.Log("AshCaster projectile art applied: head-pivot fireball sprite (PPU 225, +X "
                + "flight axis) wired to EnemyData_AshCaster.projectileSprite. Only AshCaster "
                + "shots use it - every other shooter keeps the shared pool visual.");
        }

        /// <summary>Builds a looping sprite clip from a sliced sheet, rebuilt in place (stable
        /// GUID) when it already exists. Mirrors BerserkerAnimationBuilder.BuildClip.</summary>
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
