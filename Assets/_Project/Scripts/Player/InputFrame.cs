namespace RewindHeist
{
    /// <summary>
    /// Input for exactly one physics step. A list of these is a recording of a run.
    /// </summary>
    public readonly struct InputFrame
    {
        public readonly float Move;
        public readonly bool JumpPressed;
        public readonly bool JumpHeld;
        public readonly bool Dash;

        public InputFrame(float move, bool jumpPressed, bool jumpHeld) : this(move, jumpPressed, jumpHeld, false)
        {
        }

        public InputFrame(float move, bool jumpPressed, bool jumpHeld, bool dash)
        {
            Move = move;
            JumpPressed = jumpPressed;
            JumpHeld = jumpHeld;
            Dash = dash;
        }
    }
}
