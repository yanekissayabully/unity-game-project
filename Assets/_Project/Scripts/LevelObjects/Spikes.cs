using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Floor spikes. They catch only the live player (like lasers), clones walk over them.
    /// The run starts over when the player touches them.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Spikes : MonoBehaviour
    {
        private static Sprite _sprite;

        private TimeLoopManager _loopManager;

        private static Sprite SpikeSprite
        {
            get
            {
                if (_sprite == null)
                {
                    const int size = 32;
                    Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                    Color clear = new Color(0f, 0f, 0f, 0f);
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            // four triangles side by side, each 8 pixels wide
                            int local = x % 8;
                            float height = (4f - Mathf.Abs(local - 3.5f)) / 4f * 20f;
                            texture.SetPixel(x, y, y < height ? Color.white : clear);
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
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.85f, 0.4f);
            box.offset = new Vector2(0f, -0.25f);

            GameObject visual = new GameObject("SpikeVisual");
            visual.transform.SetParent(transform, false);
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = SpikeSprite;
            renderer.color = new Color(1f, 0.35f, 0.4f, 1f);
            renderer.sortingOrder = 6;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.GetComponent<LivePlayer>() == null)
            {
                return;
            }

            if (_loopManager == null)
            {
                _loopManager = FindAnyObjectByType<TimeLoopManager>();
            }

            _loopManager.FailLoop();
        }
    }
}
