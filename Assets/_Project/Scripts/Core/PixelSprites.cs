using UnityEngine;

namespace RewindHeist
{
    /// <summary>Creates small generated sprites that need no art files.</summary>
    public static class PixelSprites
    {
        private static Sprite _white;

        /// <summary>A white 1x1 sprite that is exactly one world unit big. Scale and tint it as needed.</summary>
        public static Sprite White
        {
            get
            {
                if (_white == null)
                {
                    Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                    texture.filterMode = FilterMode.Point;
                    texture.SetPixel(0, 0, Color.white);
                    texture.Apply();
                    _white = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
                }

                return _white;
            }
        }
    }
}
