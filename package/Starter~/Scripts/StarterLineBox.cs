using TMPro;
using UnityEngine;
using UnityEngine.Events;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // The dialogue box. Duplicate LineBackground.prefab to make other looks for LineBG_<number>.
    public sealed class StarterLineBox : ILineBackgroundHandler
    {
        [SerializeField] private TMP_Text m_name;
        [SerializeField] private TMP_Text m_body;
        [SerializeField] private float m_charactersPerSecond = 40f;

        private float m_shown;
        private bool m_bisTyping;

        private void Awake()
        {
            StarterKit.ApplyFont(m_name);
            StarterKit.ApplyFont(m_body);

            if (m_onExecuteScenarioLine == null)
            {
                m_onExecuteScenarioLine = new UnityEvent<string>();
            }
        }

        public void Show(string speaker, string text, bool bisTyping)
        {
            m_name.text = speaker;
            m_body.text = text;
            m_body.ForceMeshUpdate();

            m_shown = 0f;
            m_bisTyping = bisTyping;
            m_body.maxVisibleCharacters = bisTyping ? 0 : int.MaxValue;
        }

        private void Update()
        {
            if (!m_bisTyping)
            {
                return;
            }

            m_shown += Time.unscaledDeltaTime * m_charactersPerSecond;
            m_body.maxVisibleCharacters = (int)m_shown;
            if (m_shown >= m_body.textInfo.characterCount)
            {
                ForceDisplayFullText();
            }
        }

        public override bool BIsEndDisplay()
        {
            return !m_bisTyping;
        }

        public override void ForceDisplayFullText()
        {
            m_bisTyping = false;
            m_body.maxVisibleCharacters = int.MaxValue;
        }

        public override void ResetElements()
        {
            m_bisTyping = false;
            m_name.text = string.Empty;
            m_body.text = string.Empty;
            gameObject.SetActive(false);
        }

        public override void Dispose()
        {
        }
    }
}
