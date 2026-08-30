using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace AshenVeil.Capture
{
    /// <summary>
    /// Capture-only input source. It creates virtual Input System keyboard/mouse devices and
    /// feeds the same controls used by PlayerMovement, PlayerAttack, SkillCaster and the
    /// interaction UIs. It never writes a Transform; world movement remains Rigidbody2D-driven.
    /// </summary>
    public sealed class ReferencePlayerDriver : MonoBehaviour
    {
        private readonly HashSet<Key> taps = new HashSet<Key>();

        private Keyboard virtualKeyboard;
        private Mouse virtualMouse;
        private Vector2 movement;
        private Vector2 aimWorldPoint;
        private bool hasAimPoint;
        private bool clickQueued;

        public Keyboard VirtualKeyboard => virtualKeyboard;
        public Mouse VirtualMouse => virtualMouse;

        private void Awake()
        {
            virtualKeyboard = InputSystem.AddDevice<Keyboard>("AIReferenceCaptureKeyboard");
            virtualMouse = InputSystem.AddDevice<Mouse>("AIReferenceCaptureMouse");
            virtualKeyboard.MakeCurrent();
            virtualMouse.MakeCurrent();
        }

        public void SetMovement(Vector2 direction)
        {
            movement = direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }

        public void AimAt(Vector2 worldPoint)
        {
            aimWorldPoint = worldPoint;
            hasAimPoint = true;
        }

        public void Tap(Key key)
        {
            taps.Add(key);
        }

        public void ClickAt(Vector2 worldPoint)
        {
            AimAt(worldPoint);
            clickQueued = true;
        }

        public void ReleaseAll()
        {
            movement = Vector2.zero;
            taps.Clear();
            clickQueued = false;
        }

        private void Update()
        {
            if (virtualKeyboard == null || virtualMouse == null)
            {
                return;
            }

            // Keep these devices current even if the user nudges a physical device mid-capture.
            virtualKeyboard.MakeCurrent();
            virtualMouse.MakeCurrent();

            KeyboardState keyboardState = default;
            if (movement.x < -0.25f) keyboardState.Set(Key.A, true);
            if (movement.x > 0.25f) keyboardState.Set(Key.D, true);
            if (movement.y < -0.25f) keyboardState.Set(Key.S, true);
            if (movement.y > 0.25f) keyboardState.Set(Key.W, true);
            foreach (Key key in taps)
            {
                keyboardState.Set(key, true);
            }
            InputSystem.QueueStateEvent(virtualKeyboard, keyboardState);
            taps.Clear();

            Vector2 screenPoint = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            if (hasAimPoint && Camera.main != null)
            {
                Vector3 projected = Camera.main.WorldToScreenPoint(aimWorldPoint);
                screenPoint = new Vector2(projected.x, projected.y);
            }

            MouseState mouseState = new MouseState { position = screenPoint };
            if (clickQueued)
            {
                mouseState = mouseState.WithButton(MouseButton.Left);
            }
            InputSystem.QueueStateEvent(virtualMouse, mouseState);
            clickQueued = false;
        }

        private void OnDestroy()
        {
            if (virtualKeyboard != null && virtualKeyboard.added)
            {
                InputSystem.RemoveDevice(virtualKeyboard);
            }
            if (virtualMouse != null && virtualMouse.added)
            {
                InputSystem.RemoveDevice(virtualMouse);
            }
        }
    }
}
