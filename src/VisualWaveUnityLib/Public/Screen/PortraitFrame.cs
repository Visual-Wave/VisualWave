using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace VisualWaveUnityLib
{
    /// <summary>
    /// Frames a character's standing picture in a round portrait. The pictures share one canvas size but
    /// each character stands in it a little differently, so the picture is placed by where its head is: the
    /// head centred across the portrait and its top a set share of the way down.
    /// </summary>
    public static class PortraitFrame
    {
        // How finely the picture's outline is read to find the head, and how much of the figure's height,
        // from the top, counts as the head.
        private const int SampleWidth = 120;
        private const float HeadShare = 0.15f;

        private static readonly Dictionary<Sprite, Vector2> s_heads = new Dictionary<Sprite, Vector2>();


        /// <summary>
        /// Moves image within its parent (the round mask) so the head sits centred, its top headTopRate of
        /// the mask's height below the mask's top. The image keeps its size, so the zoom stays as designed.
        /// </summary>
        public static void Frame(Image image, float headTopRate)
        {
            if (image == null || image.sprite == null)
            {
                return;
            }
            RectTransform rect = image.rectTransform;
            RectTransform mask = rect.parent as RectTransform;
            if (mask == null)
            {
                return;
            }

            Vector2 head = GetHead(image.sprite);
            Vector2 size = rect.rect.size;
            Vector2 spriteSize = image.sprite.rect.size;
            Vector2 shown = size;
            if (image.preserveAspect && spriteSize.x > 0.0f && spriteSize.y > 0.0f)
            {
                float scale = Mathf.Min(size.x / spriteSize.x, size.y / spriteSize.y);
                shown = spriteSize * scale;
            }

            // The picture is drawn centred in its rect, and the rect is placed from the mask's middle.
            Vector2 pivotShift = (rect.pivot - new Vector2(0.5f, 0.5f)) * size;
            float maskHeight = mask.rect.height;
            float x = -(head.x - 0.5f) * shown.x;
            float y = maskHeight * 0.5f - headTopRate * maskHeight - shown.y * 0.5f + head.y * shown.y;
            rect.anchoredPosition = new Vector2(x, y) + pivotShift;
        }

        /// <summary>
        /// Where the head is, as shares of the picture: x across from the left to the head's middle, y down
        /// from the top to the top of the head. Read once per picture from its outline.
        /// </summary>
        private static Vector2 GetHead(Sprite sprite)
        {
            Vector2 head;
            if (s_heads.TryGetValue(sprite, out head))
            {
                return head;
            }
            head = new Vector2(0.5f, 0.0f);

            Texture texture = sprite.texture;
            Rect area = sprite.textureRect;
            if (texture != null && area.width > 0.0f && area.height > 0.0f)
            {
                int width = SampleWidth;
                int height = Mathf.Max(1, Mathf.RoundToInt(width * area.height / area.width));
                Color32[] pixels = ReadAlpha(texture, area, width, height);
                if (pixels != null)
                {
                    head = FindHead(pixels, width, height);
                }
            }
            s_heads[sprite] = head;
            return head;
        }

        // The pictures are not kept readable, so they are drawn small into a render texture and read back.
        private static Color32[] ReadAlpha(Texture texture, Rect area, int width, int height)
        {
            RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            Vector2 scale = new Vector2(area.width / texture.width, area.height / texture.height);
            Vector2 offset = new Vector2(area.x / texture.width, area.y / texture.height);
            Graphics.Blit(texture, target, scale, offset);
            RenderTexture.active = target;
            Texture2D read = new Texture2D(width, height, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            read.Apply(false);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Color32[] pixels = read.GetPixels32();
            Object.Destroy(read);
            return pixels;
        }

        private static Vector2 FindHead(Color32[] pixels, int width, int height)
        {
            // Rows run from the bottom up.
            int top = -1;
            int bottom = -1;
            for (int y = height - 1; y >= 0 && top < 0; y--)
            {
                if (RowHasFigure(pixels, width, y))
                {
                    top = y;
                }
            }
            for (int y = 0; y < height && bottom < 0; y++)
            {
                if (RowHasFigure(pixels, width, y))
                {
                    bottom = y;
                }
            }
            if (top < 0 || bottom < 0)
            {
                return new Vector2(0.5f, 0.0f);
            }

            int bandBottom = Mathf.Max(bottom, top - Mathf.RoundToInt((top - bottom) * HeadShare));
            float weight = 0.0f;
            float sum = 0.0f;
            for (int y = bandBottom; y <= top; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float alpha = pixels[y * width + x].a / 255.0f;
                    weight += alpha;
                    sum += alpha * (x + 0.5f);
                }
            }
            float across = weight > 0.0f ? sum / weight / width : 0.5f;
            float down = (height - 1 - top) / (float)height;
            return new Vector2(across, down);
        }

        private static bool RowHasFigure(Color32[] pixels, int width, int y)
        {
            for (int x = 0; x < width; x++)
            {
                if (pixels[y * width + x].a > 128)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
