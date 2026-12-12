using UnityEngine;
using UnityEngine.UI;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // CG_<number> shows a full-screen picture until the next BG_.
    public sealed class StarterCGHandler : ICGEffectHandler
    {
        [SerializeField] private Image m_picture;

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (ScenarioTokenParser.CGEffectCommand.TryParseCommand(line, out var command)
                && StarterKit.TryGet(() => ScenarioResourceInterface.GetCGEffectResourceDesc(command.CGResourceID), out var desc))
            {
                m_picture.sprite = StarterKit.LoadSprite(desc.Path);
                m_picture.enabled = m_picture.sprite != null;
            }
        }

        public override void ResetElements()
        {
            m_picture.enabled = false;
        }

        public override void Dispose()
        {
        }
    }
}
