using System;
using System.IO;
using TMPro;
using UnityEngine;
using VisualWaveCoreLib;

namespace VisualWave.Starter
{
    // Small helpers shared by the starter handlers.
    public static class StarterKit
    {
        // The language written after !LA_ in scripts.
        public static string Language = "KO";

        private static readonly string[] FontFamilies = { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR" };
        private static TMP_FontAsset s_font;
        private static bool s_bisFontSearched;

        // TextMeshPro's default font has no Hangul, so an installed system font is used when there is one.
        public static void ApplyFont(TMP_Text text)
        {
            if (!s_bisFontSearched)
            {
                s_bisFontSearched = true;
                foreach (string family in FontFamilies)
                {
                    s_font = TMP_FontAsset.CreateFontAsset(family, "Regular");
                    if (s_font != null)
                    {
                        break;
                    }
                }
            }

            if (s_font != null && text != null)
            {
                text.font = s_font;
            }
        }

        // Script paths include the extension, Resources.Load does not.
        public static T Load<T>(string path) where T : UnityEngine.Object
        {
            return Resources.Load<T>(Path.ChangeExtension(path, null));
        }

        public static Sprite LoadSprite(string path)
        {
            Sprite sprite = Load<Sprite>(path);
            if (sprite != null)
            {
                return sprite;
            }

            Texture2D texture = Load<Texture2D>(path);
            if (texture == null)
            {
                Debug.LogWarning($"[VisualWave] Image not found in Resources: {path}");
                return null;
            }

            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        // Resource getters throw for a number that is not in the .vwsor file.
        public static bool TryGet<T>(Func<T> getter, out T value)
        {
            try
            {
                value = getter();
                return value != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[VisualWave] Missing resource entry: {exception.Message}");
                value = default;
                return false;
            }
        }

        public static string GetGlobalText(string name)
        {
            var desc = SystemResourceInterface.GetGlobalVariableDesc(name);
            return desc == null || desc.Value == null ? string.Empty : desc.Value.ToString().Trim('"');
        }

        // Replaces [Player] and turns VisualWave line markup into TextMeshPro tags.
        public static string FormatLine(string content)
        {
            string text = content.Replace("[Player]", GetGlobalText("MainCharacterName"));
            return LineMarkup.ToRichText(LineMarkup.StripAnimatorTags(text));
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
