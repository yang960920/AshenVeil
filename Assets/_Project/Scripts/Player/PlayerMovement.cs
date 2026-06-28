using UnityEngine;
using UnityEngine.InputSystem;

namespace AshenVeil.Player
{
    /// <summary>
    /// Top-down player movement driven by the new Input System (WASD / arrow keys).
    /// Attach to: Player.prefab (requires a Rigidbody2D on the same GameObject).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Tooltip("Movement speed in world units per second. Overwritten at runtime by PlayerController from PlayerClassData.")]
        [SerializeField] private float moveSpeed = 5f;

        private Rigidbody2D body;
        private Vector2 moveInput;

        /// <summary>Intended velocity from input (direction * speed), independent of physics collisions.
        /// PlayerAnimator reads this so an enemy shoving the player never triggers the walk animation.</summary>
        public Vector2 PlannedVelocity => moveInput * moveSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        /// <summary>Sets the movement speed. Called by PlayerController to apply class data.</summary>
        public void Configure(float newMoveSpeed)
        {
            moveSpeed = Mathf.Max(0f, newMoveSpeed);
        }

        private void Update()
        {
            moveInput = ReadMoveInput();
        }

        private void FixedUpdate()
        {
            body.linearVelocity = moveInput * moveSpeed;
        }

        /// <summary>Reads WASD / arrow key input from the keyboard as a direction of magnitude at most 1.</summary>
        private static Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;

            Vector2 input = new Vector2(x, y);
            return input.sqrMagnitude > 1f ? input.normalized : input;
        }
    }
}
