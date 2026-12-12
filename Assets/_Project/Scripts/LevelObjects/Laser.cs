using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A laser beam. It is on until one of its plates is pressed. It only hurts the live player,
    /// clones walk through it. Touching it restarts the current run.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class Laser : MonoBehaviour
    {
        [SerializeField] private PressurePlate[] _plates;
        [SerializeField] private Color _color = new Color(1f, 0.2f, 0.25f, 1f);
        [SerializeField] private bool _blink;
        [SerializeField] private float _period = 2.4f;
        [SerializeField] private float _onTime = 1.2f;
        [SerializeField] private float _phase;

        private SpriteRenderer _renderer;
        private BoxCollider2D _collider;
        private TimeLoopManager _loopManager;

        public bool IsOn { get; private set; }

        /// <summary>True for lasers that switch on and off by themselves.</summary>
        public bool IsBlinking => _blink;

        /// <summary>True if a blinking laser stays off for at least this many seconds.</summary>
        public bool SafeFor(float seconds)
        {
            float t = Mathf.Repeat(_loopManager.LoopElapsed + _phase, _period);
            return t >= _onTime && _period - t >= seconds;
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<BoxCollider2D>();
            _collider.isTrigger = true;
            _renderer.sprite = PixelSprites.White;
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
        }

        private void Update()
        {
            float warning = 0f;
            if (_blink && _loopManager != null)
            {
                float t = Mathf.Repeat(_loopManager.LoopElapsed + _phase, _period);
                IsOn = t < _onTime;
                warning = !IsOn && _period - t < 0.4f ? 1f : 0f;
            }
            else
            {
                IsOn = true;
                if (_plates != null)
                {
                    foreach (PressurePlate plate in _plates)
                    {
                        if (plate != null && plate.IsActive)
                        {
                            IsOn = false;
                            break;
                        }
                    }
                }
            }

            _collider.enabled = IsOn;
            _renderer.enabled = IsOn || warning > 0f;

            if (IsOn)
            {
                float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 18f);
                _renderer.color = new Color(_color.r * pulse, _color.g * pulse, _color.b * pulse, 1f);
            }
            else if (warning > 0f)
            {
                _renderer.color = new Color(_color.r, _color.g, _color.b, 0.3f);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsOn || _loopManager == null)
            {
                return;
            }

            if (other.GetComponent<LivePlayer>() != null)
            {
                _loopManager.FailLoop();
            }
        }
    }
}
