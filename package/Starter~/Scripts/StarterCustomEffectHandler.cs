using UnityEngine;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // CustomEF_<number> puts the prefab listed under #CUSTOMEF on screen and fades it away.
    public sealed class StarterCustomEffectHandler : ICustomEffectHandler
    {
        [SerializeField] private float m_fadeSeconds = 1f;

        private CanvasGroup m_current;

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (!ScenarioTokenParser.CustomEffectCommand.TryParseCommand(line, out var command)
                || !StarterKit.TryGet(() => ScenarioResourceInterface.GetCustomEffectResourceDesc(command.CustomEffectResourceID), out var desc))
            {
                return;
            }

            GameObject prefab = StarterKit.Load<GameObject>(desc.Path);
            if (prefab == null)
            {
                Debug.LogWarning($"[VisualWave] Effect prefab not found in Resources: {desc.Path}");
                return;
            }

            ResetElements();
            GameObject effect = Instantiate(prefab, transform);
            if (!effect.TryGetComponent(out m_current))
            {
                m_current = effect.AddComponent<CanvasGroup>();
            }
            m_current.blocksRaycasts = false;
        }

        private void Update()
        {
            if (m_current == null)
            {
                return;
            }

            m_current.alpha -= m_fadeSeconds <= 0f ? 1f : Time.unscaledDeltaTime / m_fadeSeconds;
            if (m_current.alpha <= 0f)
            {
                ResetElements();
            }
        }

        public override void ResetElements()
        {
            if (m_current != null)
            {
                Destroy(m_current.gameObject);
                m_current = null;
            }
        }

        public override void Dispose()
        {
        }
    }
}
