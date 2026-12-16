using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// An optional memory shard hidden in a hard to reach place. Taking it is not needed to finish
    /// the level, but if it is taken in the loop that finishes the level it is saved and counted in the menu.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Shard : MonoBehaviour
    {
        private static readonly Color ShardColor = new Color(0.4f, 1f, 0.95f, 1f);

        private SpriteRenderer _renderer;
        private Collider2D _collider;
        private Vector3 _basePosition;

        public bool IsCollected { get; private set; }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _collider.isTrigger = true;
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer == null)
            {
                _renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            _renderer.sprite = PixelSprites.White;
            _renderer.color = ShardColor;
            _renderer.sortingOrder = 7;
            transform.localScale = new Vector3(0.4f, 0.4f, 1f);
            transform.rotation = Quaternion.Euler(0f, 0f, 45f);
            _basePosition = transform.position;
        }

        private void OnEnable()
        {
            TimeLoopManager.LoopReset += ResetShard;
        }

        private void OnDisable()
        {
            TimeLoopManager.LoopReset -= ResetShard;
        }

        private void Update()
        {
            if (!IsCollected)
            {
                transform.position = _basePosition + new Vector3(0f, Mathf.Sin(Time.time * 3f) * 0.08f, 0f);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsCollected || other.GetComponent<PlayerMotor>() == null)
            {
                return;
            }

            SetCollected(true);
            Fx.Burst(_basePosition, ShardColor, 22, 6f, 0.7f, 0.15f);
            GameEvents.RaiseGemCollected();
        }

        private void ResetShard()
        {
            SetCollected(false);
        }

        private void SetCollected(bool collected)
        {
            IsCollected = collected;
            _renderer.enabled = !collected;
            _collider.enabled = !collected;
        }
    }
}
