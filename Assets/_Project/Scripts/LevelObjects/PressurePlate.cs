using UnityEngine;

namespace RewindHeist
{
    /// <summary>How a plate reacts to characters.</summary>
    public enum PlateMode
    {
        /// <summary>Active while someone stands on it.</summary>
        Hold,

        /// <summary>A lever: every time someone steps on it, it flips on or off. Clones flip it too.</summary>
        Lever,

        /// <summary>A pulse button: stepping on it makes it active for a few seconds, standing on it does not keep it on.</summary>
        Pulse
    }

    /// <summary>
    /// A plate that the player or any clone can press. Depending on its mode it is a normal plate,
    /// a lever or a pulse button. It checks the area every physics step, so it also works when a character
    /// is teleported or destroyed. Levers and pulse buttons reset at the start of every loop.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PressurePlate : MonoBehaviour
    {
        [SerializeField] private LayerMask _characterLayers;
        [SerializeField] private Vector2 _detectOffset = new Vector2(0f, 0.15f);
        [SerializeField] private Vector2 _detectSize = new Vector2(0.6f, 0.3f);
        [SerializeField] private Sprite _upSprite;
        [SerializeField] private Sprite _downSprite;

        [SerializeField] private PlateMode _mode = PlateMode.Hold;
        [SerializeField] private float _pulseTime = 2f;

        private SpriteRenderer _renderer;
        private bool _touching;
        private float _pulseLeft;

        public bool IsActive { get; private set; }

        public PlateMode Mode => _mode;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            TimeLoopManager.LoopReset += ResetState;
        }

        private void OnDisable()
        {
            TimeLoopManager.LoopReset -= ResetState;
        }

        private void ResetState()
        {
            _touching = false;
            _pulseLeft = 0f;
            if (_mode != PlateMode.Hold)
            {
                IsActive = false;
            }
        }

        private void FixedUpdate()
        {
            Vector2 center = (Vector2)transform.position + _detectOffset;
            bool touching = Physics2D.OverlapBox(center, _detectSize, 0f, _characterLayers) != null;
            bool stepped = touching && !_touching;
            _touching = touching;

            bool active = touching;
            if (_mode == PlateMode.Lever)
            {
                active = stepped ? !IsActive : IsActive;
            }
            else if (_mode == PlateMode.Pulse)
            {
                _pulseLeft = stepped ? _pulseTime : Mathf.Max(0f, _pulseLeft - Time.fixedDeltaTime);
                active = _pulseLeft > 0f;
            }

            if (active != IsActive)
            {
                IsActive = active;
                Fx.Burst(transform.position + new Vector3(0f, 0.1f, 0f),
                    active ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.4f, 0.4f), active ? 10 : 5, 2.5f, 0.35f, 0.1f);
                GameEvents.RaisePlateChanged(active);
            }

            _renderer.sprite = IsActive ? _downSprite : _upSprite;
        }

        private void Update()
        {
            if (_mode == PlateMode.Lever)
            {
                _renderer.color = IsActive ? new Color(1f, 0.75f, 0.2f) : new Color(0.75f, 0.45f, 0.2f);
            }
            else if (_mode == PlateMode.Pulse)
            {
                bool ending = IsActive && _pulseLeft < 0.6f;
                float blink = ending ? 0.6f + 0.4f * Mathf.Sin(Time.time * 40f) : 1f;
                _renderer.color = IsActive ? new Color(0.4f * blink, 1f * blink, 1f * blink) : new Color(0.3f, 0.6f, 0.75f);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube((Vector2)transform.position + _detectOffset, _detectSize);
        }
    }
}
