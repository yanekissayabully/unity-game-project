using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A platform that is solid only for part of every cycle. The cycle is driven by the loop timer,
    /// so clones meet exactly the same platforms as the player did. It flickers before it vanishes.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class PhasePlatform : MonoBehaviour
    {
        [SerializeField] private float _period = 3f;
        [SerializeField] private float _start;
        [SerializeField] private float _duration = 2f;
        [SerializeField] private Color _color = new Color(0.3f, 0.9f, 1f, 1f);

        private TimeLoopManager _loopManager;
        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            _collider.size = Vector2.one;
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sprite = PixelSprites.White;
            _renderer.sortingOrder = 3;
            _loopManager = FindAnyObjectByType<TimeLoopManager>();
        }

        private float TimeInCycle()
        {
            float elapsed = _loopManager != null ? _loopManager.LoopElapsed : 0f;
            return Mathf.Repeat(elapsed - _start, _period);
        }

        private void FixedUpdate()
        {
            _collider.enabled = TimeInCycle() < _duration;
        }

        private void Update()
        {
            float t = TimeInCycle();
            if (t < _duration)
            {
                bool warning = _duration - t < 0.5f;
                float alpha = warning ? 0.45f + 0.4f * Mathf.Sin(Time.time * 30f) : 1f;
                _renderer.color = new Color(_color.r, _color.g, _color.b, alpha);
            }
            else
            {
                _renderer.color = new Color(_color.r, _color.g, _color.b, 0.15f);
            }
        }
    }
}
