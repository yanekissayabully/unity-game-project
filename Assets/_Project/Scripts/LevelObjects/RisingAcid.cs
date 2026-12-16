using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Toxic acid that starts rising a few seconds into every loop. It is driven by the loop timer,
    /// so it is the same in every run. It only hurts the live player: clones can stand in it.
    /// </summary>
    public class RisingAcid : MonoBehaviour
    {
        [SerializeField] private float _delay = 3f;
        [SerializeField] private float _speed = 0.5f;
        [SerializeField] private float _baseLevel = 0.8f;
        [SerializeField] private float _width = 24f;

        private TimeLoopManager _loopManager;
        private Collider2D _playerCollider;
        private Transform _body;
        private Transform _surface;
        private SpriteRenderer _surfaceRenderer;
        private float _bubbleTimer;

        /// <summary>Height of the acid surface right now.</summary>
        public float Level
        {
            get
            {
                float elapsed = _loopManager != null ? _loopManager.LoopElapsed : 0f;
                return _baseLevel + Mathf.Max(0f, elapsed - _delay) * _speed;
            }
        }

        private void Awake()
        {
            _body = MakePart("AcidBody", new Color(0.25f, 1f, 0.3f, 0.42f), 9).transform;
            _surfaceRenderer = MakePart("AcidSurface", new Color(0.6f, 1f, 0.5f, 0.9f), 10);
            _surface = _surfaceRenderer.transform;
        }

        private SpriteRenderer MakePart(string partName, Color color, int order)
        {
            GameObject part = new GameObject(partName);
            part.transform.SetParent(transform, false);
            SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
            renderer.sprite = PixelSprites.White;
            renderer.color = color;
            renderer.sortingOrder = order;
            return renderer;
        }

        private void Start()
        {
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
            LivePlayer player = FindAnyObjectByType<LivePlayer>();
            if (player != null)
            {
                _playerCollider = player.GetComponent<Collider2D>();
            }
        }

        private void FixedUpdate()
        {
            if (_loopManager == null || _playerCollider == null || _loopManager.LoopElapsed <= _delay)
            {
                return;
            }

            if (_playerCollider.bounds.min.y < Level - 0.1f)
            {
                _loopManager.FailLoop();
            }
        }

        private void Update()
        {
            float level = Level;
            _body.position = new Vector3(_width / 2f, level / 2f, 0f);
            _body.localScale = new Vector3(_width, level, 1f);
            _surface.position = new Vector3(_width / 2f, level, 0f);
            _surface.localScale = new Vector3(_width, 0.12f + 0.04f * Mathf.Sin(Time.time * 6f), 1f);

            bool rising = _loopManager != null && _loopManager.LoopElapsed > _delay;
            _surfaceRenderer.color = rising ? new Color(0.7f, 1f, 0.5f, 0.95f) : new Color(0.6f, 1f, 0.5f, 0.6f);

            _bubbleTimer -= Time.deltaTime;
            if (_bubbleTimer <= 0f)
            {
                _bubbleTimer = rising ? 0.08f : 0.3f;
                Fx.Burst(new Vector3(Random.Range(1f, _width - 1f), level, 0f), new Color(0.6f, 1f, 0.5f), 2, 1.5f, 0.6f, 0.1f, 1.5f);
            }
        }
    }
}
