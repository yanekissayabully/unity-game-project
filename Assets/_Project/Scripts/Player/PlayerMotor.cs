using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Moves a character with a Rigidbody2D. Used by the player and by every clone,
    /// the only difference is where the InputFrame comes from.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _jumpSpeed = 13f;
        [SerializeField] private float _jumpCutMultiplier = 0.6f;

        [Header("Feel")]
        [SerializeField] private float _coyoteTime = 0.1f;
        [SerializeField] private float _jumpBufferTime = 0.1f;

        [Header("Ground check")]
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.6f, 0.12f);
        [SerializeField] private LayerMask _groundLayer;

        private Rigidbody2D _rb;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private int _airJumpsLeft;
        private bool _launched;

        public bool IsGrounded { get; private set; }

        /// <summary>Portals use this so a character does not bounce back and forth. Time.fixedTime based.</summary>
        public float PortalReadyTime { get; set; }
        public Vector2 Velocity => _rb.linearVelocity;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        /// <summary>Call exactly once per FixedUpdate.</summary>
        public void Simulate(InputFrame input)
        {
            float dt = Time.fixedDeltaTime;

            if (_launched && _rb.linearVelocity.y <= 0f)
            {
                _launched = false;
            }

            IsGrounded = Physics2D.OverlapBox(_groundCheck.position, _groundCheckSize, 0f, _groundLayer) != null;
            _coyoteTimer = IsGrounded ? _coyoteTime : _coyoteTimer - dt;
            _jumpBufferTimer = input.JumpPressed ? _jumpBufferTime : _jumpBufferTimer - dt;

            if (IsGrounded)
            {
                // The double jump gadget is unlocked by beating a level, see SaveSystem.
                _airJumpsLeft = SaveSystem.DoubleJumpUnlocked ? 1 : 0;
            }

            Vector2 velocity = _rb.linearVelocity;
            velocity.x = input.Move * _moveSpeed;

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                velocity.y = _jumpSpeed;
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                GameEvents.RaiseJumped();
            }
            else if (input.JumpPressed && !IsGrounded && _airJumpsLeft > 0)
            {
                velocity.y = _jumpSpeed;
                _airJumpsLeft--;
                _jumpBufferTimer = 0f;
                GameEvents.RaiseJumped();
            }
            else if (!input.JumpHeld && velocity.y > 0f && !_launched)
            {
                velocity.y *= _jumpCutMultiplier;
            }

            _rb.linearVelocity = velocity;
        }

        /// <summary>Throws the character upwards (used by jump pads). The jump cut does not apply to it.</summary>
        public void Launch(float speed)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, speed);
            _launched = true;
            _airJumpsLeft = SaveSystem.DoubleJumpUnlocked ? 1 : 0;
            GameEvents.RaiseJumped();
        }

        /// <summary>Moves the character to another place and keeps its speed (used by portals).</summary>
        public void Teleport(Vector2 position)
        {
            transform.position = position;
            _rb.position = position;
        }

        public void ResetTo(Vector2 position)
        {
            transform.position = position;
            _rb.position = position;
            _rb.linearVelocity = Vector2.zero;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            _airJumpsLeft = 0;
            _launched = false;
            PortalReadyTime = 0f;
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null)
            {
                return;
            }

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_groundCheck.position, _groundCheckSize);
        }
    }
}
