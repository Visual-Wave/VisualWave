using System.Linq;
using UnityEngine;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // Line_<character>[_<expression>] [?EF_Typing] !LA_KO "text"
    // LineBG_<number> swaps the dialogue box for another prefab listed under #LineBG.
    public sealed class StarterLineHandler : ILineHandler
    {
        [SerializeField] private StarterLineBox m_box;

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (ScenarioInterface.GetScenarioLineType(line) == ScenarioInterface.ScenarioLineType.LineBackground)
            {
                SwapBox(line);
                return;
            }

            if (!ScenarioTokenParser.LineCommand.TryParseCommand(line, out var command) || command.SpeakTexts.Length == 0)
            {
                return;
            }

            string content = command.SpeakTexts.FirstOrDefault(text => text.Language == StarterKit.Language).Content
                             ?? command.SpeakTexts[0].Content;

            SetExpression(line, command.CharacterResourceID);

            // LineBackground_False hides the box for a choice, so show it again here.
            m_box.gameObject.SetActive(true);
            m_box.Show(GetName(command.CharacterResourceID), StarterKit.FormatLine(content), ScenarioOptionReader.Has(line, "Typing"));
        }

        // Line_<character>_<expression> also changes the face of that character if they are on screen.
        private static void SetExpression(string line, ulong characterID)
        {
            string[] head = line.Trim().Split(' ')[0].Split('_');
            if (head.Length > 2 && uint.TryParse(head[2], out uint expression)
                && ChiefVisualWaveManager.Instance.ScreenControl.CharacterHandler is StarterCharacterHandler characters)
            {
                characters.SetExpression(characterID, expression);
            }
        }

        private static string GetName(ulong characterID)
        {
            if (!StarterKit.TryGet(() => ScenarioResourceInterface.GetCharacterNameResourceDesc(characterID), out var desc)
                || !desc.NameTable.TryGetValue("LA_" + StarterKit.Language, out string name))
            {
                return string.Empty;
            }

            // "!SomeName" means the value of a global variable.
            return name.StartsWith("!") ? StarterKit.GetGlobalText(name.Substring(1)) : name;
        }

        private void SwapBox(string line)
        {
            if (!ScenarioTokenParser.LineBackgroundCommand.TryParseCommand(line, out var command)
                || !StarterKit.TryGet(() => ScenarioResourceInterface.GetLineBackgroundResourceDesc(command.LineBackgroundResourceID), out var desc))
            {
                return;
            }

            StarterLineBox prefab = StarterKit.Load<GameObject>(desc.Path)?.GetComponent<StarterLineBox>();
            if (prefab == null)
            {
                Debug.LogWarning($"[VisualWave] {desc.Path} is missing or has no StarterLineBox component.");
                return;
            }

            bool bisVisible = m_box.gameObject.activeSelf;
            m_box.gameObject.SetActive(false);
            Destroy(m_box.gameObject);
            m_box = Instantiate(prefab, transform);
            m_box.SetLineBackgroundResourceID(command.LineBackgroundResourceID);
            m_box.gameObject.SetActive(bisVisible);
        }

        public override void ResetElements()
        {
            m_box.ResetElements();
        }

        public override void Dispose()
        {
        }
    }
}
