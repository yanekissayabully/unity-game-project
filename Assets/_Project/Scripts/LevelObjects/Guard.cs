using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A smart guard. It patrols, looks ahead in a vision cone and chases whoever it sees.
    /// Walls block its view, it does not walk off ledges and it never leaves its leash area.
    /// It catches only the live player, but it also chases clones it sees: a clone is a perfect decoy.
    /// When it loses its target it stops and looks around ("?"), then walks back to its patrol.
    /// Everything resets at the start of every loop.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class Guard : MonoBehaviour
    {
        private enum State
        {
            Patrol,
            Alert,
            Chase,
            Search,
            Return
        }

        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _range = 3f;
        [SerializeField] private float _chaseSpeed = 3.6f;
        [SerializeField] private float _sight = 5f;
        [SerializeField] private float _leash = 2f;
        [SerializeField] private float _alertTime = 0.4f;
        [SerializeField] private float _searchTime = 1.4f;
        [SerializeField] private Sprite _idle;
        [SerializeField] private Sprite _walk1;
        [SerializeField] private Sprite _walk2;
        [SerializeField] private float _frameTime = 0.2f;

        private SpriteRenderer _renderer;
        private Rigidbody2D _body;
        private TimeLoopManager _loopManager;
        private LivePlayer _player;
        private Vector2 _origin;
        private int _direction = 1;
        private float _animTimer;
        private int _step;
        private bool _moving;
        private int _groundMask;

        private State _state;
        private Transform _target;
        private float _stateTimer;
        private float _turnTimer;
        private float _lastSeenX;

        private SpriteRenderer _cone;
        private TextMesh _mark;

        /// <summary>Left end of the patrol.</summary>
        public float MinX => _origin.x - _range;

        /// <summary>1 when looking right, -1 when looking left.</summary>
        public int Facing => _direction;

        public string StateName => _state.ToString();

        public bool IsHunting => _state == State.Alert || _state == State.Chase;

        private float LeftBound => _origin.x - _range - _leash;
        private float RightBound => _origin.x + _range + _leash;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<BoxCollider2D>().isTrigger = true;
            _origin = transform.position;
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
            _player = FindAnyObjectByType<LivePlayer>();
            _groundMask = LayerMask.GetMask("Ground");

            GameObject cone = new GameObject("VisionCone");
            cone.transform.SetParent(transform, false);
            cone.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            _cone = cone.AddComponent<SpriteRenderer>();
            _cone.sprite = ConeSprite.Get;
            _cone.sortingOrder = 7;

            _mark = ConeSprite.MakeMark(transform, new Vector3(0f, 0.95f, 0f));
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
            _state = State.Patrol;
            _target = null;
            _body.position = _origin;
            transform.position = _origin;
        }

        // ---------------------------------------------------------------- vision

        private bool CanSee(Transform target)
        {
            return CanSee(target, _sight);
        }

        /// <summary>A guard that is already chasing keeps track of its target from further away.</summary>
        private bool CanSee(Transform target, float sight)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                return false;
            }

            Vector2 eye = _body.position + new Vector2(0f, 0.2f);
            Vector2 point = target.position;
            float dx = point.x - eye.x;
            if (Mathf.Abs(dx) > sight || Mathf.Abs(point.y - _body.position.y) > 1.5f)
            {
                return false;
            }

            if (Mathf.Abs(dx) > 0.3f && Mathf.Sign(dx) != _direction)
            {
                return false;
            }

            return !Physics2D.Linecast(eye, point, _groundMask);
        }

        /// <summary>The closest character in view: the player or any clone.</summary>
        private Transform FindTarget()
        {
            Transform best = null;
            float bestDistance = float.MaxValue;
            if (_player != null && CanSee(_player.transform))
            {
                best = _player.transform;
                bestDistance = Mathf.Abs(_player.transform.position.x - _body.position.x);
            }

            foreach (CloneReplayer clone in FindObjectsByType<CloneReplayer>())
            {
                float distance = Mathf.Abs(clone.transform.position.x - _body.position.x);
                if (distance < bestDistance && CanSee(clone.transform))
                {
                    best = clone.transform;
                    bestDistance = distance;
                }
            }

            return best;
        }

        // ---------------------------------------------------------------- movement

        /// <summary>Walks one step. Returns false if a wall, a ledge or the leash stops it.</summary>
        private bool Walk(int direction, float speed)
        {
            _direction = direction;
            Vector2 position = _body.position;
            float nextX = position.x + direction * speed * Time.fixedDeltaTime;
            float probe = nextX + direction * 0.4f;
            // raycasts, because the level collider is an outline (point checks inside it find nothing)
            bool wall = Physics2D.Raycast(position, new Vector2(direction, 0f), Mathf.Abs(probe - position.x), _groundMask);
            bool floor = Physics2D.Raycast(new Vector2(probe, position.y), Vector2.down, 1f, _groundMask);
            if (wall || !floor || nextX < LeftBound || nextX > RightBound)
            {
                return false;
            }

            _body.MovePosition(new Vector2(nextX, position.y));
            _moving = true;
            return true;
        }

        private void FixedUpdate()
        {
            _moving = false;
            float dt = Time.fixedDeltaTime;

            switch (_state)
            {
                case State.Patrol:
                {
                    Transform seen = FindTarget();
                    if (seen != null)
                    {
                        StartAlert(seen, _alertTime);
                        break;
                    }

                    float x = _body.position.x;
                    bool atEnd = (_direction > 0 && x >= _origin.x + _range) || (_direction < 0 && x <= _origin.x - _range);
                    if (atEnd || !Walk(_direction, _speed))
                    {
                        _direction = -_direction;
                    }

                    break;
                }
                case State.Alert:
                    _stateTimer -= dt;
                    if (_target != null)
                    {
                        _direction = _target.position.x >= _body.position.x ? 1 : -1;
                    }

                    if (_stateTimer <= 0f)
                    {
                        _state = State.Chase;
                    }

                    break;
                case State.Chase:
                {
                    if (!CanSee(_target, _sight + 4f))
                    {
                        Transform other = FindTarget();
                        if (other == null)
                        {
                            _state = State.Search;
                            _stateTimer = _searchTime;
                            _turnTimer = 0.45f;
                            break;
                        }

                        _target = other;
                    }

                    _lastSeenX = _target.position.x;
                    float dx = _target.position.x - _body.position.x;
                    if (Mathf.Abs(dx) > 0.15f)
                    {
                        Walk(dx > 0f ? 1 : -1, _chaseSpeed);
                    }

                    break;
                }
                case State.Search:
                {
                    Transform seen = FindTarget();
                    if (seen != null)
                    {
                        StartAlert(seen, 0.2f);
                        break;
                    }

                    // first go to the place where the target was last seen, then look around
                    float toLast = _lastSeenX - _body.position.x;
                    if (Mathf.Abs(toLast) > 0.3f && Walk(toLast > 0f ? 1 : -1, _speed * 1.5f))
                    {
                        break;
                    }

                    _lastSeenX = _body.position.x;
                    _stateTimer -= dt;
                    _turnTimer -= dt;
                    if (_turnTimer <= 0f)
                    {
                        _turnTimer = 0.45f;
                        _direction = -_direction;
                    }

                    if (_stateTimer <= 0f)
                    {
                        _state = State.Return;
                    }

                    break;
                }
                case State.Return:
                {
                    Transform seen = FindTarget();
                    if (seen != null)
                    {
                        StartAlert(seen, _alertTime);
                        break;
                    }

                    float dx = _origin.x - _body.position.x;
                    if (Mathf.Abs(dx) <= _range || !Walk(dx > 0f ? 1 : -1, _speed))
                    {
                        _state = State.Patrol;
                    }

                    break;
                }
            }
        }

        private void StartAlert(Transform target, float time)
        {
            _target = target;
            _lastSeenX = target != null ? target.position.x : _body.position.x;
            _state = State.Alert;
            _stateTimer = time;
            if (target != null && _player != null && target == _player.transform)
            {
                Fx.Burst(transform.position + new Vector3(0f, 0.9f, 0f), new Color(1f, 0.3f, 0.3f), 6, 2f, 0.3f, 0.1f);
            }
        }

        // ---------------------------------------------------------------- visuals

        private void Update()
        {
            _renderer.flipX = _direction < 0;
            if (_moving)
            {
                _animTimer += Time.deltaTime * (_state == State.Chase ? 1.8f : 1f);
                if (_animTimer >= _frameTime)
                {
                    _animTimer -= _frameTime;
                    _step = (_step + 1) % 4;
                }
            }
            else
            {
                _step = 1;
            }

            Sprite sprite = _step == 0 ? _walk1 : _step == 2 ? _walk2 : _idle;
            if (sprite != null)
            {
                _renderer.sprite = sprite;
            }

            _cone.transform.localScale = new Vector3(_direction * _sight, 1.6f, 1f);
            Color coneColor;
            string mark = string.Empty;
            Color markColor = Color.white;
            switch (_state)
            {
                case State.Alert:
                    coneColor = new Color(1f, 0.5f, 0.2f, 0.35f);
                    mark = "!";
                    markColor = new Color(1f, 0.6f, 0.2f);
                    break;
                case State.Chase:
                    coneColor = new Color(1f, 0.2f, 0.2f, 0.35f);
                    mark = "!";
                    markColor = new Color(1f, 0.25f, 0.25f);
                    break;
                case State.Search:
                    coneColor = new Color(0.6f, 0.8f, 1f, 0.25f);
                    mark = "?";
                    markColor = new Color(1f, 0.9f, 0.3f);
                    break;
                default:
                    coneColor = new Color(1f, 0.95f, 0.4f, 0.16f);
                    break;
            }

            _cone.color = coneColor;
            _mark.text = mark;
            _mark.color = markColor;
            float bob = mark.Length > 0 ? 0.05f * Mathf.Sin(Time.time * 12f) : 0f;
            _mark.transform.localPosition = new Vector3(0f, 0.95f + bob, 0f);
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
