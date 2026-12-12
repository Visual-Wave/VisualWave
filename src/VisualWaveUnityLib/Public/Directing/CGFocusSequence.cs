using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using VisualWaveCoreLib;


namespace VisualWaveUnityLib
{
    /// <summary>Intro shots of a looping CG. Points use normalized source coordinates measured from the top left.</summary>
    public sealed class CGFocusSequence : MonoBehaviour
    {
        private const float ShotDuration = 2.05f;
        private static readonly Rect FullFrame = new Rect(0f, 0f, 1f, 1f);

        private RawImage m_picture;
        private CGFocusBlendImage m_incoming;
        private Vector2[] m_points;
        private float m_elapsed;
        private float m_waitingForFrame;

        public bool IsPlaying => m_points != null;

        // null means no option, an empty array explicitly requests the full frame.
        public static Vector2[] Parse(string line)
        {
            if (!ScenarioOptionReader.TryRead(line, "Focus", out ScenarioOption focus) || focus.Argument == null) return null;
            if (!focus.BIsWellFormed) return InvalidPoints(line);
            string args = focus.Argument;
            if (string.IsNullOrWhiteSpace(args)) return Array.Empty<Vector2>();
            string[] pairs = args.Split(';');
            var points = new Vector2[pairs.Length];
            for (int index = 0; index < pairs.Length; index++)
            {
                string[] xy = pairs[index].Split(',');
                if (xy.Length != 2 || !TryCoordinate(xy[0], out float x) || !TryCoordinate(xy[1], out float y))
                {
                    return InvalidPoints(line);
                }
                points[index] = new Vector2(x, y);
            }
            return points;
        }

        private static Vector2[] InvalidPoints(string line)
        {
            Debug.LogWarning($"Invalid CG focus points. Expected ?EF_Focus(x,y;x,y) with coordinates from 0 to 1: {line}");
            return Array.Empty<Vector2>();
        }

        private static bool TryCoordinate(string text, out float value)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && value >= 0f && value <= 1f;
        }

        public void Play(RawImage picture, Vector2[] points)
        {
            m_picture = picture;
            m_points = points;
            m_elapsed = 0f;
            m_waitingForFrame = 0f;
            enabled = true;
            if (!m_incoming)
            {
                var frame = new GameObject("CG focus blend", typeof(RectTransform), typeof(CGFocusBlendImage));
                m_incoming = frame.GetComponent<CGFocusBlendImage>();
                m_incoming.material = picture.material;
                m_incoming.raycastTarget = false;
                RectTransform rect = m_incoming.rectTransform;
                rect.SetParent(picture.transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }
            m_incoming.enabled = false;
            picture.uvRect = Crop(points[0], 0f);
        }

        public void Finish()
        {
            m_points = null;
            m_picture.uvRect = FullFrame;
            m_incoming.enabled = false;
            enabled = false;
        }

        // Keep the outgoing layer's current composition during a CG or BG dissolve.
        public void Freeze()
        {
            m_points = null;
            enabled = m_incoming.enabled;
        }

        private static Rect Crop(Vector2 point, float t)
        {
            float size = 1f / Mathf.Lerp(2.25f, 2.4f, Mathf.SmoothStep(0f, 1f, t));
            return new Rect(Mathf.Clamp(point.x - size * 0.5f, 0f, 1f - size),
                Mathf.Clamp(1f - point.y - size * 0.5f, 0f, 1f - size), size, size);
        }

        private void LateUpdate()
        {
            if (IsPlaying)
            {
                if (m_picture.texture == null)
                {
                    m_waitingForFrame += Time.unscaledDeltaTime;
                    if (m_waitingForFrame >= 8f) Finish();
                    return;
                }
                if (m_picture.texture == Texture2D.blackTexture)
                {
                    Finish();
                    return;
                }
                m_elapsed += Time.deltaTime;
                int shot = Mathf.FloorToInt(m_elapsed / ShotDuration);
                float time = m_elapsed - shot * ShotDuration;
                if (m_elapsed >= m_points.Length * ShotDuration + CGFocusBlendImage.Duration)
                {
                    Finish();
                    return;
                }
                Rect nextFrame = shot < m_points.Length ? Crop(m_points[shot], time / ShotDuration) : FullFrame;
                m_incoming.enabled = shot > 0 && time < CGFocusBlendImage.Duration;
                if (m_incoming.enabled)
                {
                    m_picture.uvRect = Crop(m_points[shot - 1], 1f);
                    m_incoming.texture = m_picture.texture;
                    m_incoming.uvRect = nextFrame;
                    m_incoming.SetBlendTime(time);
                }
                else
                {
                    m_picture.uvRect = nextFrame;
                }
            }
            if (m_incoming.enabled)
            {
                m_incoming.color = m_picture.color;
            }
        }
    }
}
