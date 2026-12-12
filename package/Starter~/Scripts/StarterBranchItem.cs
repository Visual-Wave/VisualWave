using TMPro;
using UnityEngine;
using UnityEngine.Events;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // One choice button. BCH [?CD_...] [?JMP_<scene>] [!GV_...] !LA_KO "text"
    public sealed class StarterBranchItem : IBranchItmHandler
    {
        [SerializeField] private TMP_Text m_label;

        public StarterBranchHandler Owner { get; set; }

        private void Awake()
        {
            StarterKit.ApplyFont(m_label);

            if (m_onExecuteScenarioLine == null)
            {
                m_onExecuteScenarioLine = new UnityEvent<string>();
            }
            m_onExecuteScenarioLine.AddListener(SetLabel);
            m_button.onClick.AddListener(Choose);
        }

        private void SetLabel(string line)
        {
            if (!ScenarioTokenParser.BranchCommand.TryParseCommand(line, out var command) || command.SpeakTexts.Length == 0)
            {
                return;
            }

            string content = command.SpeakTexts[0].Content;
            foreach (var text in command.SpeakTexts)
            {
                if (text.Language == StarterKit.Language)
                {
                    content = text.Content;
                    break;
                }
            }

            m_label.text = StarterKit.FormatLine(content.Trim());
        }

        private void Choose()
        {
            // Clear the list before moving on. Objects are destroyed at the end of the frame.
            Owner.ResetElements();
            ExecuteDefaultBranchClickedProcedure();
        }

        public override void ResetElements()
        {
        }

        public override void Dispose()
        {
        }
    }
}
