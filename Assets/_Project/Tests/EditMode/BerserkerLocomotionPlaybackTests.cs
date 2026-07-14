using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Guards the foot-slide mitigation contract: the Berserker controller exposes a
    /// LocomotionPlayback float (default 1 = the authored 24fps walk cycle) and ONLY the Walk
    /// state binds it as its speed multiplier, so PlayerAnimator's speed-scaled value can never
    /// leak into attack/skill/death timing.
    /// </summary>
    public class BerserkerLocomotionPlaybackTests
    {
        private const string ControllerPath =
            "Assets/_Project/Animation/Berserker/Berserker_Locomotion.controller";

        [Test]
        public void Controller_HasLocomotionPlaybackFloatDefaultingToOne()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.NotNull(controller, ControllerPath);

            AnimatorControllerParameter parameter = controller.parameters
                .SingleOrDefault(p => p.name == "LocomotionPlayback");
            Assert.NotNull(parameter, "Controller must expose a LocomotionPlayback parameter.");
            Assert.AreEqual(AnimatorControllerParameterType.Float, parameter.type);
            Assert.AreEqual(1f, parameter.defaultFloat, 0.0001f,
                "LocomotionPlayback must default to 1 (authored walk rate) until PlayerAnimator drives it.");
        }

        [Test]
        public void OnlyWalkState_UsesLocomotionPlaybackAsSpeedParameter()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.NotNull(controller, ControllerPath);

            AnimatorState[] states = controller.layers[0].stateMachine.states
                .Select(s => s.state).ToArray();

            AnimatorState walk = states.SingleOrDefault(s => s.name == "Walk");
            Assert.NotNull(walk, "Controller must contain the Walk state.");
            Assert.IsTrue(walk.speedParameterActive, "Walk must play at the LocomotionPlayback multiplier.");
            Assert.AreEqual("LocomotionPlayback", walk.speedParameter);
            Assert.AreEqual(1f, walk.speed, 0.0001f,
                "Walk's own speed must stay 1 so LocomotionPlayback is the single tuning knob.");

            foreach (AnimatorState state in states.Where(s => s.name != "Walk"))
            {
                Assert.IsFalse(state.speedParameterActive && state.speedParameter == "LocomotionPlayback",
                    $"Only Walk may bind LocomotionPlayback, but '{state.name}' does too.");
            }
        }
    }
}
