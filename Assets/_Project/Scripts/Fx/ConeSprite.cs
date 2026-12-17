using UnityEngine;

namespace RewindHeist
{
    /// <summary>A soft triangle that points right, with its tip at the pivot. Used for vision cones.</summary>
    public static class ConeSprite
    {
        private static Sprite _sprite;

        public static Sprite Get
        {
            get
            {
                if (_sprite == null)
                {
                    const int w = 64;
                    const int h = 64;
                    Texture2D texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            float u = x / (w - 1f);
                            float v = Mathf.Abs(y / (h - 1f) - 0.5f) * 2f;
                            float a = v <= u ? (1f - u * 0.7f) * (v > u - 0.06f ? 1f : 0.75f) : 0f;
                            texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }

                    texture.Apply();
                    _sprite = Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(0f, 0.5f), w);
                }

                return _sprite;
            }
        }

        /// <summary>A small text mark (like "!" or "?") floating in the world.</summary>
        public static TextMesh MakeMark(Transform parent, Vector3 localPosition)
        {
            GameObject go = new GameObject("Mark");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            TextMesh text = go.AddComponent<TextMesh>();
            text.font = UiFactory.DefaultFont;
            text.fontSize = 64;
            text.characterSize = 0.12f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontStyle = FontStyle.Bold;
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = text.font.material;
            renderer.sortingOrder = 30;
            return text;
        }
    }
}
