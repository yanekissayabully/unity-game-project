using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A guard that walks back and forth. It catches only the live player (clones are ghosts).
    /// The patrol restarts with every loop, so it is always the same and clones can rely on it.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class Guard : MonoBehaviour
    {
        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _range = 3f;
        [SerializeField] private Sprite _idle;
        [SerializeField] private Sprite _walk1;
        [SerializeField] private Sprite _walk2;
        [SerializeField] private float _frameTime = 0.2f;

        private SpriteRenderer _renderer;
        private Rigidbody2D _body;
        private TimeLoopManager _loopManager;
        private Vector2 _origin;
        private int _direction = 1;
        private float _animTimer;
        private int _step;

        /// <summary>Left end of the patrol. Used by the autoplay test.</summary>
        public float MinX => _origin.x - _range;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<BoxCollider2D>().isTrigger = true;
            _origin = transform.position;
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
        }

        private void OnEnable()
        {
            TimeLoopManager.LoopReset += ResetPatrol;
        }

        private void OnDisable()
        {
            TimeLoopManager.LoopReset -= ResetPatrol;
        }

        private void ResetPatrol()
        {
            _direction = 1;
            _body.position = _origin;
            transform.position = _origin;
        }

        private void FixedUpdate()
        {
            Vector2 position = _body.position;
            position.x += _direction * _speed * Time.fixedDeltaTime;

            if (position.x > _origin.x + _range)
            {
                position.x = _origin.x + _range;
                _direction = -1;
            }
            else if (position.x < _origin.x - _range)
            {
                position.x = _origin.x - _range;
                _direction = 1;
            }

            _body.MovePosition(position);
        }

        private void Update()
        {
            _renderer.flipX = _direction < 0;
            _animTimer += Time.deltaTime;
            if (_animTimer >= _frameTime)
            {
                _animTimer -= _frameTime;
                _step = (_step + 1) % 4;
            }

            Sprite sprite = _step == 0 ? _walk1 : _step == 2 ? _walk2 : _idle;
            if (sprite != null)
            {
                _renderer.sprite = sprite;
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_loopManager != null && other.GetComponent<LivePlayer>() != null)
            {
                _loopManager.FailLoop();
            }
        }
    }
}
