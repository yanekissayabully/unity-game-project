using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A ceiling camera that sweeps left and right. If it sees the live player for a short moment,
    /// the alarm goes off and the run starts over. Walls block its view, and so do clones:
    /// hide behind your past self! The sweep is driven by the loop timer, so it is the same every loop.
    /// </summary>
    public class SecurityCamera : MonoBehaviour
    {
        [SerializeField] private float _sweep = 55f;
        [SerializeField] private float _period = 5f;
        [SerializeField] private float _phase;
        [SerializeField] private float _halfAngle = 16f;
        [SerializeField] private float _range = 12f;
        [SerializeField] private float _alarmTime = 0.2f;

        private TimeLoopManager _loopManager;
        private Collider2D _playerCollider;
        private int _blockMask;
        private float _seenTimer;
        private SpriteRenderer _cone;
        private SpriteRenderer _lamp;

        /// <summary>Direction of the camera in degrees, -90 is straight down.</summary>
        public float Angle
        {
            get
            {
                float elapsed = _loopManager != null ? _loopManager.LoopElapsed : 0f;
                return -90f + _sweep * Mathf.Sin((elapsed / _period + _phase) * Mathf.PI * 2f);
            }
        }

        public bool SeesPlayer { get; private set; }

        private void Awake()
        {
            SpriteRenderer body = gameObject.AddComponent<SpriteRenderer>();
            body.sprite = PixelSprites.White;
            body.color = new Color(0.25f, 0.27f, 0.35f);
            body.sortingOrder = 9;
            transform.localScale = Vector3.one;

            GameObject lamp = new GameObject("Lamp");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            lamp.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            _lamp = lamp.AddComponent<SpriteRenderer>();
            _lamp.sprite = PixelSprites.White;
            _lamp.sortingOrder = 10;

            GameObject cone = new GameObject("CameraCone");
            cone.transform.SetParent(transform, false);
            _cone = cone.AddComponent<SpriteRenderer>();
            _cone.sprite = ConeSprite.Get;
            _cone.sortingOrder = 8;
        }

        private void Start()
        {
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
            LivePlayer player = FindAnyObjectByType<LivePlayer>();
            if (player != null)
            {
                _playerCollider = player.GetComponent<Collider2D>();
            }

            _blockMask = LayerMask.GetMask("Ground", "Clone");
        }

        private bool CanSeePlayer()
        {
            if (_playerCollider == null)
            {
                return false;
            }

            Vector2 eye = transform.position;
            Vector2 target = _playerCollider.bounds.center;
            Vector2 toTarget = target - eye;
            if (toTarget.magnitude > _range)
            {
                return false;
            }

            float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(angle, Angle)) > _halfAngle)
            {
                return false;
            }

            Vector2 start = eye + toTarget.normalized * 0.6f;
            return !Physics2D.Linecast(start, target, _blockMask);
        }

        private void FixedUpdate()
        {
            if (_loopManager == null)
            {
                return;
            }

            SeesPlayer = CanSeePlayer();
            _seenTimer = SeesPlayer ? _seenTimer + Time.fixedDeltaTime : 0f;
            if (_seenTimer >= _alarmTime)
            {
                _seenTimer = 0f;
                Fx.Burst(transform.position, new Color(1f, 0.2f, 0.2f), 16, 4f, 0.4f, 0.14f);
                _loopManager.FailLoop();
            }
        }

        private void Update()
        {
            float angle = Angle;
            _cone.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            float width = 2f * _range * Mathf.Tan(_halfAngle * Mathf.Deg2Rad);
            _cone.transform.localScale = new Vector3(_range, width, 1f);
            _cone.color = SeesPlayer ? new Color(1f, 0.2f, 0.2f, 0.32f) : new Color(1f, 0.95f, 0.5f, 0.14f);
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            _lamp.color = SeesPlayer ? Color.red : (blink ? new Color(1f, 0.25f, 0.25f) : new Color(0.4f, 0.1f, 0.1f));
        }
    }
}
