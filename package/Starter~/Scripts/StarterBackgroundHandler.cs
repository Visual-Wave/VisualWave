using UnityEngine;
using UnityEngine.UI;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // BG_<number> [?EF_Cut | ?EF_Shiver | ?EF_Sway | ?EF_Hop]
    public sealed class StarterBackgroundHandler : IBackgroundHandler
    {
        [SerializeField] private Image m_back;
        [SerializeField] private Image m_front;
        [SerializeField] private float m_fadeSeconds = 0.5f;
        [SerializeField] private ShakeAmplitudes m_shake = new ShakeAmplitudes { Shiver = 14f, Sway = 24f, Hop = 30f };

        private readonly ShakeMotion m_motion = new ShakeMotion();
        private float m_fade = 1f;

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (!ScenarioTokenParser.BackgroundCommand.TryParseCommand(line, out var command)
                || !StarterKit.TryGet(() => ScenarioResourceInterface.GetBackgroundResourceDesc(command.BackgroundResourceID), out var desc))
            {
                return;
            }

            if (m_front.enabled)
            {
                m_back.sprite = m_front.sprite;
                m_back.enabled = true;
            }

            m_front.sprite = StarterKit.LoadSprite(desc.Path);
            m_front.enabled = m_front.sprite != null;
            m_fade = ScenarioOptionReader.Has(line, "Cut") ? 1f : 0f;
            m_front.canvasRenderer.SetAlpha(m_fade);

            ShakeType shake = ShakeMotion.ParseOption(line);
            if (shake != ShakeType.None)
            {
                m_motion.Play(shake);
            }
        }

        private void Update()
        {
            if (m_fade < 1f)
            {
                m_fade = m_fadeSeconds <= 0f ? 1f : Mathf.Min(1f, m_fade + Time.unscaledDeltaTime / m_fadeSeconds);
                m_front.canvasRenderer.SetAlpha(m_fade);
            }

            ShakeType type = m_motion.CurType;
            m_front.rectTransform.anchoredPosition = m_motion.Advance(Time.unscaledDeltaTime) * m_shake.Get(type);
        }

        public override void ResetElements()
        {
            m_motion.Stop();
            m_back.enabled = false;
            m_front.enabled = false;
        }

        public override void Dispose()
        {
        }
    }
}
