using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Reads the keyboard and turns it into one InputFrame per physics step.
    /// A jump press is remembered until the next physics step so it is never lost.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        private bool _jumpPressedPending;
        private bool _dashPending;

        private void Update()
        {
            if (Input.GetButtonDown("Jump"))
            {
                _jumpPressedPending = true;
            }

            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            {
                _dashPending = true;
            }
        }

        /// <summary>Set only by the editor autoplay test (DevAutoplay). Always null in a real game.</summary>
        public static InputFrame? TestOverride;

        public InputFrame ReadFrame()
        {
            if (TestOverride.HasValue)
            {
                return TestOverride.Value;
            }

            float move = Input.GetAxisRaw("Horizontal");
            bool jumpPressed = _jumpPressedPending;
            _jumpPressedPending = false;
            bool jumpHeld = Input.GetButton("Jump");
            bool dash = _dashPending;
            _dashPending = false;
            return new InputFrame(move, jumpPressed, jumpHeld, dash);
        }
    }
}
