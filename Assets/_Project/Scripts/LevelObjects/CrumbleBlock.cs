using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A block that breaks a moment after someone (player or clone) steps on it.
    /// It stays broken until the next loop, so a clone can break the path you need later.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CrumbleBlock : MonoBehaviour
    {
        private const int CharacterMask = (1 << 7) | (1 << 8);

        private static Sprite _sprite;

        [SerializeField] private float _delay = 0.4f;

        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;
        private float _timer = -1f;
        private bool _broken;

        private static Sprite BlockSprite
        {
            get
            {
                if (_sprite == null)
                {
                    const int size = 16;
                    Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            bool edge = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                            bool crack = x == y / 2 + 4 || x == 12 - y / 3 || (y == 9 && x > 6 && x < 12);
                            float shade = edge ? 0.55f : crack ? 0.35f : 0.85f + 0.1f * ((x * 7 + y * 3) % 3) / 2f;
                            texture.SetPixel(x, y, new Color(shade, shade, shade, 1f));
                        }
                    }

                    texture.Apply();
                    _sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }

                return _sprite;
            }
        }

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            _collider.size = Vector2.one;

            GameObject visual = new GameObject("CrumbleVisual");
            visual.transform.SetParent(transform, false);
            _renderer = visual.AddComponent<SpriteRenderer>();
            _renderer.sprite = BlockSprite;
            _renderer.color = new Color(0.95f, 0.65f, 0.4f, 1f);
            _renderer.sortingOrder = 3;
        }

        private void OnEnable()
        {
            TimeLoopManager.LoopReset += Restore;
        }

        private void OnDisable()
        {
            TimeLoopManager.LoopReset -= Restore;
        }

        private void Restore()
        {
            _broken = false;
            _timer = -1f;
            _collider.enabled = true;
            _renderer.transform.localPosition = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (_broken)
            {
                return;
            }

            if (_timer < 0f)
            {
                Vector2 top = (Vector2)transform.position + new Vector2(0f, 0.6f);
                if (Physics2D.OverlapBox(top, new Vector2(0.9f, 0.2f), 0f, CharacterMask) != null)
                {
                    _timer = 0f;
                }

                return;
            }

            _timer += Time.fixedDeltaTime;
            if (_timer >= _delay)
            {
                _broken = true;
                _collider.enabled = false;
                Fx.Burst(transform.position, new Color(0.95f, 0.65f, 0.4f), 12, 4f, 0.5f, 0.16f, -9f);
            }
        }

        private void Update()
        {
            if (_broken)
            {
                _renderer.color = new Color(0.95f, 0.65f, 0.4f, 0.12f);
                _renderer.transform.localPosition = Vector3.zero;
                return;
            }

            _renderer.color = new Color(0.95f, 0.65f, 0.4f, 1f);
            _renderer.transform.localPosition = _timer >= 0f
                ? new Vector3(Random.Range(-0.06f, 0.06f), Random.Range(-0.04f, 0.04f), 0f)
                : Vector3.zero;
        }
    }
}
