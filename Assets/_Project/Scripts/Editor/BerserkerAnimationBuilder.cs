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
    ///   - 8-direction Idle, Walk, one-shot Attack and one-shot Death blend trees (the
    ///     Idle8/Walk8/Attack8/Death8 Berserker_*8_*.png sheets on SimpleDirectional2D trees
    ///     over DirX/DirY — sprite curves cannot blend, so the highest-weight clip wins, which
    ///     snaps cleanly to the nearest of the 8 directions and keeps frame phase across
    ///     turns), plus a controller:
    ///       params: Speed (float), Attack (trigger), Dead (bool), DirX/DirY (float, facing),
    ///       AttackSpeed (float, Attack state speed multiplier driven by the equipment stat),
    ///       LocomotionPlayback (float, Walk state speed multiplier PlayerAnimator scales with
    ///       the planned move speed for foot-slide mitigation)
    ///       Idle(default) <-> Walk on Speed; Idle/Walk -> Attack on the Attack trigger, Attack ->
    ///       Idle on exit time; Any State -> Death when Dead, Death -> Idle when not Dead (revive).
    ///     Clips and controller are rebuilt in place (stable GUIDs) so a wired prefab keeps its refs.
    ///     The legacy side-view Berserker_Idle and Berserker_Walk clips are still rebuilt as
    ///     fallback assets but are no longer referenced by the controller.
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
        private const string Idle8Folder = "Assets/_Project/Art/Characters/Idle8";
        private const string Attack8Folder = "Assets/_Project/Art/Characters/Attack8";
        private const string Death8Folder = "Assets/_Project/Art/Characters/Death8";
        private const string Q8Folder = "Assets/_Project/Art/Characters/Q8";
        private const string Buff8Folder = "Assets/_Project/Art/Characters/Buff8";
        private const string RSkill360Low8Folder = CharacterSheetSlicer.RSkill360Low8Folder;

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
        // 32-frame idle at 17fps ~= the delivery's exact 16.84fps (1.9s source loop -> 1.88s).
        private const float Idle8Fps = 17f;
        private const float WalkFps = 12f;
        // 32-frame cycle at 24fps = 1.33s per loop (delivery's exact period is 23.41fps),
        // the same cadence as the legacy 16 @ 12fps walk, so the stride keeps matching the
        // tuned move speed (no new foot sliding).
        private const float Walk8Fps = 24f;
        private const float AttackFps = 14f;  // legacy side-view swing (fallback asset)
        // 32-frame horizontal swing at 13fps ~= the delivery's exact 12.92fps (2.46s, plays once).
        private const float Attack8Fps = 13f;
        private const float DeathFps = 12f;   // legacy side-view fall (fallback asset)
        // 32-frame falling-forward death at 12fps ~= the delivery's exact 12.08fps (2.67s,
        // plays once; the non-looping clip holds f31 while the Death state stays active).
        private const float Death8Fps = 12f;
        // 48-frame run-jump-attack (Q leap) at 13fps ~= the delivery's exact 12.82fps (3.69s,
        // plays once; the landing impact frame is f23 - SkillCaster.leapHitTime mirrors it).
        private const float Q8Fps = 13f;
        // 32-frame battlecry (E-slot buff cast) at 11fps ~= the delivery's exact 10.94fps
        // (2.91s, plays once; the buff lands at f08 - SkillCaster.buffApplyTime mirrors it).
        private const float Buff8Fps = 11f;
        // 32-frame low 360-degree radial melee R skill. The package recommends 12fps
        // (exact source correspondence 12.4fps). Keep the clip authored at 12fps, then play
        // only the R state at 2x so its effective visual rate is 24fps.
        private const float RSkill360Low8Fps = 12f;
        private const float RSkill360Low8PlaybackSpeed = 2f;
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

            // Legacy side-view idle/walk/attack/death: rebuilt as fallback assets, no longer wired into the controller.
            AnimationClip idle = BuildClip(IdleSheetPath, "Berserker_Idle", IdleFps, loop: true);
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
                        "'AshenVeil > Sprites > Slice Berserker Walk 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                idle8[i] = BuildClip($"{Idle8Folder}/Berserker_Idle8_{suffixes[i]}.png",
                    $"Berserker_Idle8_{suffixes[i]}", Idle8Fps, loop: true);
                if (idle8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir idle sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker Idle 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            var attack8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                attack8[i] = BuildClip($"{Attack8Folder}/Berserker_Attack8_{suffixes[i]}.png",
                    $"Berserker_Attack8_{suffixes[i]}", Attack8Fps, loop: false);
                if (attack8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir attack sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker Attack 8-Dir (8 sheets, 8x4, 768px)' first.");
                    return;
                }
            }

            var death8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                death8[i] = BuildClip($"{Death8Folder}/Berserker_Death8_{suffixes[i]}.png",
                    $"Berserker_Death8_{suffixes[i]}", Death8Fps, loop: false);
                if (death8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir death sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker Death 8-Dir (8 sheets, 8x4, 768px)' first.");
                    return;
                }
            }

            var q8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                q8[i] = BuildClip($"{Q8Folder}/Berserker_Q8_{suffixes[i]}.png",
                    $"Berserker_Q8_{suffixes[i]}", Q8Fps, loop: false);
                if (q8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir Q-skill sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker QSkill 8-Dir (8 sheets, 8x6, 1024px)' first.");
                    return;
                }
            }

            var buff8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                buff8[i] = BuildClip($"{Buff8Folder}/Berserker_Buff8_{suffixes[i]}.png",
                    $"Berserker_Buff8_{suffixes[i]}", Buff8Fps, loop: false);
                if (buff8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir buff sheet. Run " +
                        "'AshenVeil > Sprites > Slice Berserker Buff 8-Dir (8 sheets, 8x4, 768px)' first.");
                    return;
                }
            }

            var rSkill360Low8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                rSkill360Low8[i] = BuildClipFromIndividualFrames(
                    $"{RSkill360Low8Folder}/{CharacterSheetSlicer.RSkill360Low8DirectionFolders[i]}",
                    CharacterSheetSlicer.RSkill360Low8DirectionIndices[i],
                    $"Berserker_R_360Low_{suffixes[i]}",
                    RSkill360Low8Fps,
                    loop: false);
                if (rSkill360Low8[i] == null)
                {
                    Debug.LogError("BerserkerAnimationBuilder: missing 8-dir R-skill frames. Run " +
                        "'AshenVeil > Sprites > Import Berserker RSkill 360 Low 8-Dir " +
                        "(256 individual, 768px)' first.");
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
            controller.AddParameter("AttackSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("QSkill", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("BuffSkill", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("RSkill", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);

            // Default facing = south (toward the camera), so the tree has a valid direction
            // even before PlayerAnimator writes the first moving frame. AttackSpeed and
            // LocomotionPlayback default to 1 (the authored clip rates) until PlayerAnimator
            // mirrors the stat-driven / speed-scaled values.
            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY")
                {
                    parameter.defaultFloat = -1f;
                }
                else if (parameter.name == "AttackSpeed")
                {
                    parameter.defaultFloat = 1f;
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
                idleTree.AddChild(idle8[i], Walk8Positions[i]);
            }
            idleState.motion = idleTree;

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
            // Foot-slide mitigation: the walk cycle plays at the LocomotionPlayback multiplier
            // (PlayerAnimator scales it with the planned move speed; 1 = the authored 24fps).
            // The state's own speed stays 1 so the multiplier is the single tuning knob.
            walkState.speedParameterActive = true;
            walkState.speedParameter = "LocomotionPlayback";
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
                attackTree.AddChild(attack8[i], Walk8Positions[i]);
            }
            attackState.motion = attackTree;
            // Attack-speed items scale the swing: the state plays at the AttackSpeed multiplier
            // (PlayerAnimator mirrors PlayerAttack.AttackSpeed into the parameter every frame).
            attackState.speedParameterActive = true;
            attackState.speedParameter = "AttackSpeed";
            AnimatorState qState = stateMachine.AddState("QSkill");
            var qTree = new BlendTree
            {
                name = "Q8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(qTree, controller);
            for (int i = 0; i < q8.Length; i++)
            {
                qTree.AddChild(q8[i], Walk8Positions[i]);
            }
            qState.motion = qTree;

            AnimatorState buffState = stateMachine.AddState("BuffSkill");
            var buffTree = new BlendTree
            {
                name = "Buff8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(buffTree, controller);
            for (int i = 0; i < buff8.Length; i++)
            {
                buffTree.AddChild(buff8[i], Walk8Positions[i]);
            }
            buffState.motion = buffTree;
            // Owner pace decision 2026-07-11: the 2.91s battlecry plays at 3x (~0.97s cast).
            // SkillCaster.buffApplyTime/buffCastDuration are authored against this speed.
            buffState.speed = 3f;

            AnimatorState rSkillState = stateMachine.AddState("RSkill");
            var rSkillTree = new BlendTree
            {
                name = "RSkill360Low8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(rSkillTree, controller);
            for (int i = 0; i < rSkill360Low8.Length; i++)
            {
                rSkillTree.AddChild(rSkill360Low8[i], Walk8Positions[i]);
            }
            rSkillState.motion = rSkillTree;
            rSkillState.speed = RSkill360Low8PlaybackSpeed;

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
                deathTree.AddChild(death8[i], Walk8Positions[i]);
            }
            deathState.motion = deathTree;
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

            // Q leap: interrupts locomotion on the trigger, returns to Idle when the one-shot
            // run-jump-attack finishes. The basic Attack cannot interrupt it (no transition);
            // Any State -> Death still overrides it.
            AddTransition(idleState, qState, AnimatorConditionMode.If, 0f, "QSkill");
            AddTransition(walkState, qState, AnimatorConditionMode.If, 0f, "QSkill");
            AnimatorStateTransition qToIdle = qState.AddTransition(idleState);
            qToIdle.hasExitTime = true;
            qToIdle.exitTime = 0.95f;
            qToIdle.hasFixedDuration = true;
            qToIdle.duration = 0f;

            // Battlecry (E-slot buff cast): same one-shot pattern as the leap; the basic Attack
            // cannot interrupt it and Any State -> Death still overrides it.
            AddTransition(idleState, buffState, AnimatorConditionMode.If, 0f, "BuffSkill");
            AddTransition(walkState, buffState, AnimatorConditionMode.If, 0f, "BuffSkill");
            AnimatorStateTransition buffToIdle = buffState.AddTransition(idleState);
            buffToIdle.hasExitTime = true;
            buffToIdle.exitTime = 0.95f;
            buffToIdle.hasFixedDuration = true;
            buffToIdle.duration = 0f;

            // Execution Spin (R): lock the already-latched direction for the whole one-shot.
            // Only locomotion can enter it, no Attack/Q/Buff/R transition can interrupt or
            // self-reenter it, and Any State -> Death below remains the sole interruption.
            AddTransition(idleState, rSkillState, AnimatorConditionMode.If, 0f, "RSkill");
            AddTransition(walkState, rSkillState, AnimatorConditionMode.If, 0f, "RSkill");

            AnimatorStateTransition rSkillToWalk = rSkillState.AddTransition(walkState);
            rSkillToWalk.hasExitTime = true;
            rSkillToWalk.exitTime = 1f;
            rSkillToWalk.hasFixedDuration = true;
            rSkillToWalk.duration = 0f;
            rSkillToWalk.AddCondition(AnimatorConditionMode.Greater, MoveThreshold, "Speed");

            AnimatorStateTransition rSkillToIdle = rSkillState.AddTransition(idleState);
            rSkillToIdle.hasExitTime = true;
            rSkillToIdle.exitTime = 1f;
            rSkillToIdle.hasFixedDuration = true;
            rSkillToIdle.duration = 0f;
            rSkillToIdle.AddCondition(AnimatorConditionMode.Less, MoveThreshold, "Speed");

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

            Debug.Log("BerserkerAnimationBuilder: built the Berserker directional locomotion, " +
                      "Attack/Death/Q/Buff/R clips and SimpleDirectional2D trees (DirX/DirY), " +
                      $"including the committed RSkill state.\n  Controller: {ControllerPath}");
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

            return BuildClip(frames, clipName, fps, loop);
        }

        /// <summary>Builds a 32-frame directional R-skill clip from the delivered individual PNGs.</summary>
        private static AnimationClip BuildClipFromIndividualFrames(string folderPath, int deliveryIndex,
            string clipName, float fps, bool loop)
        {
            const int frameCount = 32;
            var frames = new Sprite[frameCount];
            for (int frame = 0; frame < frameCount; frame++)
            {
                string path = $"{folderPath}/rskill_360low_d{deliveryIndex:00}_f{frame:00}.png";
                frames[frame] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (frames[frame] == null)
                {
                    Debug.LogError($"BerserkerAnimationBuilder: no Sprite found at '{path}'. " +
                        "Run the R-skill individual-frame importer first.");
                    return null;
                }
            }

            return BuildClip(frames, clipName, fps, loop);
        }

        private static AnimationClip BuildClip(Sprite[] frames, string clipName, float fps, bool loop)
        {
            if (frames == null || frames.Length == 0)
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
