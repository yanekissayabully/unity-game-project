using System.Collections.Generic;
using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Paints the cyan suit of the player sprite in the colour of the skin bought in the shop.
    /// Eyes, outline and skin stay as they are. Results are cached, so every sprite is recoloured once.
    /// </summary>
    public static class SkinRecolor
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Apply(Sprite source, Color skin)
        {
            if (source == null || skin == Color.white)
            {
                return source;
            }

            string key = source.name + "_" + source.textureRect + "_" + ColorUtility.ToHtmlStringRGB(skin);
            if (Cache.TryGetValue(key, out Sprite cached))
            {
                return cached;
            }

            Texture2D readable = CopyReadable(source.texture);
            Rect rect = source.textureRect;
            int x0 = Mathf.RoundToInt(rect.x);
            int y0 = Mathf.RoundToInt(rect.y);
            int w = Mathf.RoundToInt(rect.width);
            int h = Mathf.RoundToInt(rect.height);
            Color[] pixels = readable.GetPixels(x0, y0, w, h);
            for (int i = 0; i < pixels.Length; i++)
            {
                Color p = pixels[i];
                bool suit = p.a > 0.5f && p.b > p.r + 0.2f && p.g > p.r + 0.2f;
                if (suit)
                {
                    float shade = (p.g + p.b) / (0.78f + 0.88f);
                    pixels[i] = new Color(skin.r * shade, skin.g * shade, skin.b * shade, p.a);
                }
            }

            Texture2D result = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            result.SetPixels(pixels);
            result.Apply();
            Vector2 pivot = new Vector2(source.pivot.x / w, source.pivot.y / h);
            Sprite sprite = Sprite.Create(result, new Rect(0, 0, w, h), pivot, source.pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>Imported textures are not readable, so they are copied through a render texture.</summary>
        private static Texture2D CopyReadable(Texture2D texture)
        {
            RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            RenderTexture previous = RenderTexture.active;
            Graphics.Blit(texture, temporary);
            RenderTexture.active = temporary;
            Texture2D copy = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
            copy.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);
            return copy;
        }
    }
}
