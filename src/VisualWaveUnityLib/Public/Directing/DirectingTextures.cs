using UnityEngine;


namespace VisualWaveUnityLib
{
    /// <summary>
    /// Textures the directing effects draw with, generated once in code so the effects need no art assets.
    /// </summary>
    public static class DirectingTextures
    {
        private static Sprite s_sprite_Streak;
        private static Sprite s_sprite_Vignette;
        private static Texture2D s_texture_FeatherHorizontal;
        private static Texture2D s_texture_FeatherVertical;


        /// <summary>
        /// A thin horizontal band of light, brightest along its middle and fading out towards both ends.
        /// The flash that runs across the screen as choices come up.
        /// </summary>
        public static Sprite Streak
        {
            get
            {
                if (s_sprite_Streak == null)
                {
                    s_sprite_Streak = BuildStreak();
                }

                return s_sprite_Streak;
            }
        }

        /// <summary>
        /// Dark rounded edges that soften towards a clear middle, the frame a remembered scene sits in.
        /// </summary>
        public static Sprite Vignette
        {
            get
            {
                if (s_sprite_Vignette == null)
                {
                    s_sprite_Vignette = BuildVignette();
                }

                return s_sprite_Vignette;
            }
        }

        /// <summary>
        /// White, solid at its left edge and fading smoothly to nothing at its right. Tinted and flipped as
        /// needed, it is the soft edge a sliding cover trails behind it.
        /// </summary>
        public static Texture2D FeatherHorizontal
        {
            get
            {
                if (s_texture_FeatherHorizontal == null)
                {
                    s_texture_FeatherHorizontal = BuildFeather(true);
                }

                return s_texture_FeatherHorizontal;
            }
        }

        /// <summary>
        /// White, solid at its top edge and fading smoothly to nothing at its bottom.
        /// </summary>
        public static Texture2D FeatherVertical
        {
            get
            {
                if (s_texture_FeatherVertical == null)
                {
                    s_texture_FeatherVertical = BuildFeather(false);
                }

                return s_texture_FeatherVertical;
            }
        }

        private static Texture2D BuildFeather(in bool bisHorizontal)
        {
            const int Length = 256;

            int width = 1;
            int height = Length;
            if (bisHorizontal)
            {
                width = Length;
                height = 1;
            }

            Texture2D texture = CreateTexture(width, height);
            Color32[] pixels = new Color32[Length];

            for (int index = 0; index < Length; index++)
            {
                // Along the fade, from the solid edge to the clear one.
                float rate = index / (float)(Length - 1);
                if (!bisHorizontal)
                {
                    rate = 1.0f - rate;
                }

                float alpha = 1.0f - Mathf.SmoothStep(0.0f, 1.0f, rate);
                pixels[index] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255.0f));
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            return texture;
        }

        private static Sprite BuildStreak()
        {
            const int Width = 512;
            const int Height = 32;

            Texture2D texture = CreateTexture(Width, Height);
            Color32[] pixels = new Color32[Width * Height];

            for (int y = 0; y < Height; y++)
            {
                float v = (y / (float)(Height - 1)) * 2.0f - 1.0f;
                float glow = Mathf.Exp(-v * v * 6.0f);
                float core = Mathf.Exp(-v * v * 90.0f);

                for (int x = 0; x < Width; x++)
                {
                    float u = (x / (float)(Width - 1)) * 2.0f - 1.0f;
                    float along = Mathf.Pow(1.0f - Mathf.Abs(u), 2.0f);

                    float alpha = Mathf.Clamp01((glow * 0.45f + core) * along);
                    pixels[y * Width + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255.0f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            return Sprite.Create(texture, new Rect(0.0f, 0.0f, Width, Height), new Vector2(0.5f, 0.5f));
        }

        private static Sprite BuildVignette()
        {
            const int Width = 320;
            const int Height = 180;

            // A superellipse rather than a circle, so the darkness follows the rounded corners of a wide
            // screen instead of closing in as a round porthole.
            const float Roundness = 6.0f;

            Texture2D texture = CreateTexture(Width, Height);
            Color32[] pixels = new Color32[Width * Height];

            for (int y = 0; y < Height; y++)
            {
                float v = Mathf.Abs((y / (float)(Height - 1)) * 2.0f - 1.0f);

                for (int x = 0; x < Width; x++)
                {
                    float u = Mathf.Abs((x / (float)(Width - 1)) * 2.0f - 1.0f);

                    float distance = Mathf.Pow(Mathf.Pow(u, Roundness) + Mathf.Pow(v, Roundness), 1.0f / Roundness);
                    float alpha = Mathf.SmoothStep(0.0f, 1.0f, Mathf.InverseLerp(0.72f, 1.02f, distance)) * 0.92f;

                    pixels[y * Width + x] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(alpha * 255.0f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            return Sprite.Create(texture, new Rect(0.0f, 0.0f, Width, Height), new Vector2(0.5f, 0.5f));
        }

        private static Texture2D CreateTexture(in int width, in int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            return texture;
        }
    }
}
