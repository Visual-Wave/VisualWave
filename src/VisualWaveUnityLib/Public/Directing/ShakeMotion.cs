using UnityEngine;
using VisualWaveCoreLib;


namespace VisualWaveUnityLib
{
    /// <summary>
    /// The kinds of one-off shake a scenario line can ask a character or a background for.
    /// </summary>
    public enum ShakeType
    {
        None,
        /// <summary>
        /// A quick diagonal shudder that dies away fast, a flinch of surprise.
        /// </summary>
        Shiver,
        /// <summary>
        /// A slow rock from side to side, easing in and out.
        /// </summary>
        Sway,
        /// <summary>
        /// A startled jump upwards that lands with a couple of smaller bounces.
        /// </summary>
        Hop
    }


    /// <summary>
    /// Plays one shake at a time and reports where the shaken thing should sit, as an offset measured in
    /// that shake's own amplitude. The caller scales it to whatever units it works in, world units for a
    /// character sprite and pixels for a background.
    /// </summary>
    public sealed class ShakeMotion
    {
        private const float ShiverDuration = 0.4f;
        private const float ShiverFrequency = 18.0f;

        private const float SwayDuration = 1.8f;
        private const float SwayCycleSeconds = 0.9f;

        private const float HopDuration = 0.6f;
        private const float HopBounceSeconds = 0.2f;
        private const float HopDecay = 5.0f;


        private ShakeType m_type = ShakeType.None;
        private float m_timer = 0.0f;
        private float m_timeScale = 1.0f;
        private Vector2 m_shiverDirection = Vector2.one;


        /// <summary>
        /// Whether a shake is still going.
        /// </summary>
        public bool BIsPlaying
        {
            get
            {
                return m_type != ShakeType.None;
            }
        }

        /// <summary>
        /// The shake currently playing, or None.
        /// </summary>
        public ShakeType CurType
        {
            get
            {
                return m_type;
            }
        }

        /// <summary>
        /// Finds which shake a scenario line asks for, if any: ?EF_Shiver, ?EF_Sway or ?EF_Hop after a
        /// command, e.g. CH_04_00 ?PS_13 ?EF_Shiver.
        /// </summary>
        public static ShakeType ParseOption(in string line)
        {
            if (ScenarioOptionReader.Has(line, "Shiver"))
            {
                return ShakeType.Shiver;
            }
            if (ScenarioOptionReader.Has(line, "Sway"))
            {
                return ShakeType.Sway;
            }
            if (ScenarioOptionReader.Has(line, "Hop"))
            {
                return ShakeType.Hop;
            }

            return ShakeType.None;
        }

        /// <summary>
        /// Starts a shake from the beginning, replacing any shake already going.
        /// </summary>
        public void Play(in ShakeType type)
        {
            Play(type, 1.0f);
        }

        /// <summary>
        /// Starts a shake played faster or slower than its own pace. 2 runs it at double speed, over half
        /// the time.
        /// </summary>
        public void Play(in ShakeType type, in float timeScale)
        {
            m_type = type;
            m_timer = 0.0f;

            m_timeScale = timeScale;
            if (m_timeScale <= 0.0f)
            {
                m_timeScale = 1.0f;
            }

            // Leans up-right or up-left at random, so repeated flinches do not all look the same.
            if (Random.value < 0.5f)
            {
                m_shiverDirection = new Vector2(1.0f, 0.8f).normalized;
            }
            else
            {
                m_shiverDirection = new Vector2(-1.0f, 0.8f).normalized;
            }
        }

        public void Stop()
        {
            m_type = ShakeType.None;
            m_timer = 0.0f;
        }

        /// <summary>
        /// Moves the shake on by a frame and returns the offset for it, in units of the shake's amplitude.
        /// Neither axis ever goes past <see cref="GetEnvelope"/> of the same frame.
        /// </summary>
        public Vector2 Advance(in float deltaTime)
        {
            if (m_type == ShakeType.None)
            {
                return Vector2.zero;
            }

            m_timer += deltaTime * m_timeScale;
            if (m_timer >= GetDuration(m_type))
            {
                Stop();
                return Vector2.zero;
            }

            float envelope = GetEnvelope();
            switch (m_type)
            {
                case ShakeType.Shiver:
                    return m_shiverDirection * (Mathf.Sin(m_timer * ShiverFrequency * Mathf.PI * 2.0f) * envelope);

                case ShakeType.Sway:
                    return new Vector2(Mathf.Sin((m_timer / SwayCycleSeconds) * Mathf.PI * 2.0f) * envelope, 0.0f);

                case ShakeType.Hop:
                    return new Vector2(0.0f, Mathf.Abs(Mathf.Sin((m_timer / HopBounceSeconds) * Mathf.PI)) * envelope);
            }

            return Vector2.zero;
        }

        /// <summary>
        /// How far, at most, the shake can reach right now, from 0 to 1. A background uses it to scale up
        /// just enough that the shake never shows an edge.
        /// </summary>
        public float GetEnvelope()
        {
            switch (m_type)
            {
                case ShakeType.Shiver:
                    {
                        float remain = 1.0f - Mathf.Clamp01(m_timer / ShiverDuration);
                        return remain * remain;
                    }

                case ShakeType.Sway:
                    return Mathf.Sin(Mathf.Clamp01(m_timer / SwayDuration) * Mathf.PI);

                case ShakeType.Hop:
                    return Mathf.Min(1.0f, Mathf.Exp(-HopDecay * (m_timer - (HopBounceSeconds * 0.5f))));
            }

            return 0.0f;
        }

        private static float GetDuration(in ShakeType type)
        {
            switch (type)
            {
                case ShakeType.Shiver:
                    return ShiverDuration;

                case ShakeType.Sway:
                    return SwayDuration;

                case ShakeType.Hop:
                    return HopDuration;
            }

            return 0.0f;
        }
    }


    /// <summary>
    /// How far each kind of shake reaches, in whatever units the shaken thing is placed in.
    /// </summary>
    [System.Serializable]
    public struct ShakeAmplitudes
    {
        public float Shiver;
        public float Sway;
        public float Hop;

        public float Get(in ShakeType type)
        {
            switch (type)
            {
                case ShakeType.Shiver:
                    return Shiver;

                case ShakeType.Sway:
                    return Sway;

                case ShakeType.Hop:
                    return Hop;
            }

            return 0.0f;
        }

        /// <summary>
        /// The furthest any of the shakes can reach along each axis. The diagonal shudder leans at the same
        /// angle as in <see cref="ShakeMotion"/>.
        /// </summary>
        public Vector2 GetMaxReach()
        {
            Vector2 shiverDirection = new Vector2(1.0f, 0.8f).normalized;

            float reachX = Mathf.Max(Shiver * shiverDirection.x, Sway);
            float reachY = Mathf.Max(Shiver * shiverDirection.y, Hop);

            return new Vector2(reachX, reachY);
        }

        /// <summary>
        /// Fills in any amplitude left at zero.
        /// </summary>
        public void ApplyFallbacks(in float shiver, in float sway, in float hop)
        {
            if (Shiver <= 0.0f)
            {
                Shiver = shiver;
            }
            if (Sway <= 0.0f)
            {
                Sway = sway;
            }
            if (Hop <= 0.0f)
            {
                Hop = hop;
            }
        }
    }
}
