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

        private SpriteRenderer _renderer;
        private BoxCollider2D _collider;
        private TimeLoopManager _loopManager;

        public bool IsOn { get; private set; }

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

            _renderer.enabled = IsOn;
            _collider.enabled = IsOn;

            if (IsOn)
            {
                float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 18f);
                _renderer.color = new Color(_color.r * pulse, _color.g * pulse, _color.b * pulse, 1f);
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
