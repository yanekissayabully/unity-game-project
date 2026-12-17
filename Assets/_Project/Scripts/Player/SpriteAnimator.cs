using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Picks the sprite for idle, walking and jumping. Works for the player and the clones.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor), typeof(SpriteRenderer))]
    public class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite _idle;
        [SerializeField] private Sprite _walk1;
        [SerializeField] private Sprite _walk2;
        [SerializeField] private Sprite _jump;
        [SerializeField] private float _frameTime = 0.13f;

        private PlayerMotor _motor;
        private SpriteRenderer _renderer;
        private float _timer;
        private int _step;
        private bool _wasGrounded = true;
        private float _lastVy;
        private float _dustTimer;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _renderer = GetComponent<SpriteRenderer>();

            // the live player wears the skin bought in the shop
            if (GetComponent<LivePlayer>() != null)
            {
                Color skin = SaveSystem.SkinColor;
                _idle = SkinRecolor.Apply(_idle, skin);
                _walk1 = SkinRecolor.Apply(_walk1, skin);
                _walk2 = SkinRecolor.Apply(_walk2, skin);
                _jump = SkinRecolor.Apply(_jump, skin);
            }
        }

        private void EmitDust()
        {
            Vector3 feet = transform.position + new Vector3(0f, -0.4f, 0f);
            bool grounded = _motor.IsGrounded;
            if (grounded && !_wasGrounded && _lastVy < -4f)
            {
                Fx.Dust(feet, 6, 1.2f);
            }
            else if (!grounded && _wasGrounded && _motor.Velocity.y > 2f)
            {
                Fx.Dust(feet, 4);
            }

            if (grounded && Mathf.Abs(_motor.Velocity.x) > 1f)
            {
                _dustTimer -= Time.deltaTime;
                if (_dustTimer <= 0f)
                {
                    _dustTimer = 0.16f;
                    Fx.Dust(feet, 1, 0.6f);
                }
            }

            _wasGrounded = grounded;
            _lastVy = _motor.Velocity.y;
        }

        private void Update()
        {
            EmitDust();

            if (!_motor.IsGrounded)
            {
                _renderer.sprite = _jump;
                return;
            }

            bool moving = Mathf.Abs(_motor.Velocity.x) > 0.1f;
            if (!moving)
            {
                _renderer.sprite = _idle;
                _timer = 0f;
                _step = 0;
                return;
            }

            _timer += Time.deltaTime;
            if (_timer >= _frameTime)
            {
                _timer -= _frameTime;
                _step = (_step + 1) % 4;
            }

            switch (_step)
            {
                case 0:
                    _renderer.sprite = _walk1;
                    break;
                case 2:
                    _renderer.sprite = _walk2;
                    break;
                default:
                    _renderer.sprite = _idle;
                    break;
            }
        }
    }
}
