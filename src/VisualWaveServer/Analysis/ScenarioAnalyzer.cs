using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using VisualWaveServer.Syntax;
using VisualWaveServer.Workspace;

namespace VisualWaveServer.Analysis
{
    /// <summary>
    /// 문서 하나의 문제를 찾는다. 코어(VisualWaveCoreLib)가 읽지 못하는 것은 오류, 읽기는 하지만 의도와 다르게
    /// 동작할 것은 경고, 실행되지 않는 줄은 정보로 알린다.
    /// </summary>
    public static class ScenarioAnalyzer
    {
        private static readonly Regex ColorMarkup = new Regex(@"(?<!\\)<#([0-9A-Za-z]*)_");

        public static List<Finding> Analyze(ProjectSnapshot? snapshot, string path, string text)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            switch (extension)
            {
                case ".vwsor":
                    return AnalyzeResource(snapshot, path, text);
                case ".vwsmr":
                    return AnalyzeSystem(snapshot, path, text);
                default:
                    return AnalyzeScenario(snapshot, path, ScenarioDocument.Parse(text));
            }
        }

        private static List<Finding> AnalyzeResource(ProjectSnapshot? snapshot, string path, string text)
        {
            ResourceCatalog catalog = ResourceCatalog.Parse(path, text);
            List<Finding> findings = new List<Finding>(catalog.Findings);

            if (snapshot != null)
            {
                if (snapshot.ResourceFiles.Count > 1)
                {
                    findings.Add(new Finding(0, 0, 1, Severity.Error,
                        $"이 폴더 아래에 .vwsor이 {snapshot.ResourceFiles.Count}개 있습니다. 코어는 정확히 하나만 있어야 읽습니다."));
                }

                // Resources 폴더에 실제로 있는지.
                IEnumerable<ResourceEntry> entries = catalog.Entries.Values.SelectMany(table => table.Values)
                    .Concat(catalog.Characters.Values.SelectMany(character => character.Expressions.Values));
                foreach (ResourceEntry entry in entries)
                {
                    if (snapshot.ResourceFileExists(entry.Path) == false)
                    {
                        string line = ScenarioDocument.SplitLines(text)[entry.Location.Line];
                        int start = line.IndexOf(entry.Path, StringComparison.Ordinal);
                        findings.Add(new Finding(entry.Location.Line, start, entry.Path.Length, Severity.Warning,
                            $"Unity의 Resources 폴더에서 '{entry.Path}'를 찾을 수 없습니다. 시나리오에서 쓰면 불러오지 못합니다.", "missing-file"));
                    }
                }

                // 대사에 이름을 쓰는 캐릭터인데 ##CH_NAME이 없는 경우.
                foreach (CharacterEntry character in catalog.Characters.Values)
                {
                    if (character.NameLocation == null && character.Expressions.Count > 0)
                    {
                        SourceLocation location = character.Expressions.Values.First().Location;
                        findings.Add(new Finding(location.Line, location.Start, location.Length, Severity.Warning,
                            $"캐릭터 {character.Id:00}의 이름(##CH_NAME의 CH_{character.Id:00})이 없습니다. 이 캐릭터가 말하면 이름을 찾지 못합니다."));
                    }
                }

                // 선언되지 않은 언어로 적은 이름.
                if (snapshot.System != null)
                {
                    string[] lines = ScenarioDocument.SplitLines(text);
                    foreach (CharacterEntry character in catalog.Characters.Values)
                    {
                        if (character.NameLocation == null)
                        {
                            continue;
                        }
                        foreach (Token token in ScenarioDocument.SplitTokens(lines[character.NameLocation.Line], character.NameLocation.Line))
                        {
                            if (token.Value.StartsWith("!LA_", StringComparison.Ordinal) && !snapshot.System.Languages.ContainsKey(token.Value.Substring(1)))
                            {
                                findings.Add(new Finding(token.Line, token.Start, token.Length, Severity.Warning,
                                    $"{token.Value.Substring(1)}는 .vwsmr #Language에 없는 언어입니다."));
                            }
                        }
                    }
                }
            }
            return findings;
        }

        private static List<Finding> AnalyzeSystem(ProjectSnapshot? snapshot, string path, string text)
        {
            SystemCatalog catalog = SystemCatalog.Parse(path, text);
            List<Finding> findings = new List<Finding>(catalog.Findings);
            if (snapshot != null && snapshot.SystemFiles.Count > 1)
            {
                findings.Add(new Finding(0, 0, 1, Severity.Error,
                    $"이 폴더 아래에 .vwsmr이 {snapshot.SystemFiles.Count}개 있습니다. 코어는 정확히 하나만 있어야 읽습니다."));
            }
            return findings;
        }

        private static List<Finding> AnalyzeScenario(ProjectSnapshot? snapshot, string path, ScenarioDocument document)
        {
            List<Finding> findings = new List<Finding>();

            foreach (StrayLine stray in document.StrayLines)
            {
                findings.Add(new Finding(stray.Line, stray.Start, stray.Text.Length, Severity.Information,
                    "명령으로 읽히지 않아 실행되지 않는 줄입니다. 메모라면 //로 시작하세요.", "stray-line"));
            }

            if (snapshot == null)
            {
                findings.Add(new Finding(0, 0, 1, Severity.Information,
                    "이 파일이 있는 폴더와 그 위에서 .vwsor을 찾지 못했습니다. 리소스 번호와 장면 이동은 검사하지 않습니다."));
            }

            int sceneCount = 0;
            foreach (ScenarioCommand command in document.Commands)
            {
                CheckIndent(document, command, findings);
                CheckHead(snapshot, command, findings);
                CheckOptions(snapshot, command, findings);
                CheckTexts(snapshot, command, findings);
                CheckUnknownTokens(command, findings);

                if (command.Kind == CommandKind.SceneStart)
                {
                    sceneCount++;
                    if (sceneCount > 1)
                    {
                        findings.Add(new Finding(command.Head.Line, command.Head.Start, command.Head.Length, Severity.Error,
                            "한 파일에 SS#가 둘 이상 있습니다. 코어는 장면을 파일 처음부터 재생하므로 장면마다 파일을 나눠야 합니다."));
                    }
                }
            }
            return findings;
        }

        /// <summary>코어는 공백으로 시작하는 줄을 명령으로 세지 않는다 (GetLine의 Lines[i][0] != ' ').</summary>
        private static void CheckIndent(ScenarioDocument document, ScenarioCommand command, List<Finding> findings)
        {
            string line = document.Lines[command.Head.Line];
            if (line.Length > 0 && line[0] == ' ')
            {
                findings.Add(new Finding(command.Head.Line, 0, command.Head.End, Severity.Warning,
                    "공백으로 시작하는 줄은 코어가 명령으로 세지 않아 실행되지 않습니다. 들여쓰기를 지우세요."));
            }
        }

        private static void CheckHead(ProjectSnapshot? snapshot, ScenarioCommand command, List<Finding> findings)
        {
            Token head = command.Head;
            CommandSpec? spec = VisualWaveSpec.Get(command.Kind);
            ResourceCatalog? resource = snapshot?.Resource;

            void Report(Severity severity, string message) => findings.Add(new Finding(head.Line, head.Start, head.Length, severity, message));

            switch (command.Kind)
            {
                case CommandKind.SceneStart:
                    {
                        if (!head.Value.StartsWith("SS#", StringComparison.Ordinal))
                        {
                            Report(Severity.Error, "장면 시작은 `SS#이름_번호` 꼴이어야 합니다.");
                            return;
                        }
                        if (!SceneKey.TryParse(command.SceneText, out SceneKey key, out string error))
                        {
                            Report(Severity.Error, error);
                            return;
                        }
                        if (snapshot != null && snapshot.SceneIndex.TryGetValue(key, out var same) && same.Count > 1)
                        {
                            IEnumerable<string> others = same.Where(item => item.Command != command)
                                .Select(item => $"{Path.GetFileName(item.Path)} {item.Command.Head.Line + 1}번째 줄");
                            Report(Severity.Error, $"장면 {key}가 다른 곳에도 있습니다: {string.Join(", ", others)}");
                        }
                        return;
                    }

                case CommandKind.Jump:
                    {
                        if (!head.Value.StartsWith("JMP_", StringComparison.Ordinal))
                        {
                            Report(Severity.Error, "장면 이동은 `JMP_이름_번호` 꼴이어야 합니다.");
                            return;
                        }
                        CheckSceneTarget(snapshot, command.SceneText, head, findings);
                        return;
                    }

                case CommandKind.SceneEnd:
                    if (head.Value != "ES")
                    {
                        Report(Severity.Warning, "장면 끝은 `ES`만 적습니다.");
                    }
                    return;

                case CommandKind.Branch:
                    if (head.Value != "BCH" && head.Value != "BCH:")
                    {
                        Report(Severity.Error, "선택지는 `BCH` 또는 `BCH:`로 시작해야 합니다.");
                    }
                    return;

                case CommandKind.EndPropEffect:
                case CommandKind.PostProcessing:
                    return;

                case CommandKind.DenialSkip:
                    Report(Severity.Error, "DenialSkip은 현재 런타임(ChiefVisualWaveManager)에 구현되어 있지 않아, 이 줄에 닿으면 NotImplementedException이 납니다.");
                    return;

                case CommandKind.GlobalVariable:
                    CheckVariableManipulate(snapshot, head, findings);
                    findings.Add(new Finding(head.Line, head.Start, head.Length, Severity.Information,
                        "단독 줄의 !GV_는 현재 런타임이 건너뜁니다. 선택지(BCH) 안에 적으면 고를 때 적용됩니다."));
                    return;
            }

            // 번호를 받는 명령들.
            string keyword = spec?.Keyword ?? string.Empty;
            bool bisLineBlock = command.Kind == CommandKind.Line && command.BIsBlock;
            if (!bisLineBlock && keyword.Length > 0 && !head.Value.StartsWith(keyword, StringComparison.Ordinal))
            {
                Report(Severity.Error, $"`{keyword}번호` 꼴이어야 합니다. 예: {spec!.Syntax}");
                return;
            }

            List<ulong>? numbers = command.GetHeadNumbers();
            if (numbers == null || numbers.Count == 0)
            {
                Report(Severity.Error, bisLineBlock
                    ? "Line: 블록에 캐릭터 번호 줄이 없습니다. 다음 줄부터 들여쓰기해서 캐릭터 번호(와 표정 번호)를 한 줄씩 적으세요."
                    : $"번호를 읽을 수 없습니다. 예: {spec?.Syntax}");
                return;
            }

            int expected = command.Kind switch
            {
                CommandKind.Character => 2,
                CommandKind.Line => 2,
                CommandKind.PropEffect => 2,
                _ => 1
            };
            if (numbers.Count > expected)
            {
                Report(Severity.Warning, $"번호가 {numbers.Count}개입니다. 코어는 앞의 {expected}개만 읽습니다.");
            }
            if (command.Kind == CommandKind.PropEffect && numbers.Count < 2)
            {
                Report(Severity.Error, "`PPEF_배경번호_아이템번호` 꼴이어야 합니다.");
                return;
            }

            if (resource == null)
            {
                return;
            }

            switch (command.Kind)
            {
                case CommandKind.Character:
                case CommandKind.Line:
                case CommandKind.DeleteCharacter:
                    {
                        if (!resource.Characters.TryGetValue(numbers[0], out CharacterEntry? character))
                        {
                            Report(Severity.Error, $".vwsor #CH에 캐릭터 {numbers[0]:00}이 없습니다.");
                            return;
                        }
                        bool bisFaceGiven = numbers.Count > 1;
                        ulong face = bisFaceGiven ? numbers[1] : 0;
                        if ((command.Kind == CommandKind.Character || bisFaceGiven) && !character.Expressions.ContainsKey(face))
                        {
                            string known = string.Join(", ", character.Expressions.Keys.Select(key => key.ToString("00", CultureInfo.InvariantCulture)));
                            Report(Severity.Error, $"캐릭터 {numbers[0]:00}({character.DisplayName})에 표정 {face:00}이 없습니다. 있는 표정: {known}");
                            return;
                        }
                        if (command.Kind == CommandKind.Character && character.Expressions.TryGetValue(face, out ResourceEntry? entry))
                        {
                            CheckFileExists(snapshot!, entry, head, findings);
                        }
                        return;
                    }

                case CommandKind.PropEffect:
                    {
                        if (resource.Find(ResourceSection.PPEFBG, numbers[0]) == null)
                        {
                            Report(Severity.Error, $".vwsor #PPEFBG에 {numbers[0]:00}이 없습니다.");
                        }
                        if (resource.Find(ResourceSection.PPEFITEM, numbers[1]) == null)
                        {
                            Report(Severity.Error, $".vwsor #PPEFITEM에 {numbers[1]:00}이 없습니다.");
                        }
                        return;
                    }

                default:
                    {
                        ResourceSection section = SymbolResolver.SectionOf(command.Kind);
                        if (section == ResourceSection.None)
                        {
                            return;
                        }
                        ResourceEntry? entry = resource.Find(section, numbers[0]);
                        if (entry == null)
                        {
                            Report(Severity.Error, $".vwsor #{section}({SymbolResolver.SectionTitle(section)})에 {numbers[0]:00}번이 없습니다.");
                            return;
                        }
                        CheckFileExists(snapshot!, entry, head, findings);
                        return;
                    }
            }
        }

        private static void CheckFileExists(ProjectSnapshot snapshot, ResourceEntry entry, Token token, List<Finding> findings)
        {
            if (snapshot.ResourceFileExists(entry.Path) == false)
            {
                findings.Add(new Finding(token.Line, token.Start, token.Length, Severity.Warning,
                    $"리소스 파일 '{entry.Path}'가 Unity의 Resources 폴더에 없어 실행 시 불러오지 못합니다.", "missing-file"));
            }
        }

        private static void CheckSceneTarget(ProjectSnapshot? snapshot, string sceneText, Token token, List<Finding> findings)
        {
            if (!SceneKey.TryParse(sceneText, out SceneKey key, out string error))
            {
                findings.Add(new Finding(token.Line, token.Start, token.Length, Severity.Error, error));
                return;
            }
            if (snapshot != null && !snapshot.SceneIndex.ContainsKey(key))
            {
                findings.Add(new Finding(token.Line, token.Start, token.Length, Severity.Error, $"장면 {key}를 찾을 수 없습니다. 어떤 .vwso에도 `SS#{key}`가 없습니다."));
            }
        }

        private static void CheckOptions(ProjectSnapshot? snapshot, ScenarioCommand command, List<Finding> findings)
        {
            CommandSpec? spec = VisualWaveSpec.Get(command.Kind);
            ResourceCatalog? resource = snapshot?.Resource;
            List<Token> options = command.Options.ToList();

            foreach (Token token in options)
            {
                string value = token.Value.Substring(1);
                void Report(Severity severity, string message) => findings.Add(new Finding(token.Line, token.Start, token.Length, severity, message));

                if (value == "EF_Idle")
                {
                    continue;
                }

                OptionSpec? option = spec == null ? null : ProjectOptions.Find(snapshot, spec, value);
                if (option == null)
                {
                    IReadOnlyList<OptionSpec> usable = spec == null ? Array.Empty<OptionSpec>() : ProjectOptions.OptionsFor(snapshot, spec);
                    string known = usable.Count == 0
                        ? "이 명령은 옵션을 받지 않습니다."
                        : "쓸 수 있는 옵션: " + string.Join(", ", usable.Select(o => "?" + o.Name + (o.Name.EndsWith("_") ? "번호" : o.Name.EndsWith("(") ? "...)" : string.Empty)));
                    Report(Severity.Warning, $"{token.Value}는 이 명령({spec?.Keyword ?? command.Kind.ToString()})에서 쓰지 않는 옵션입니다. {known}");
                    continue;
                }

                switch (option.Name)
                {
                    case "PS_":
                        if (!SymbolResolver.TryNumber(value.Substring(3), out ulong preset))
                        {
                            Report(Severity.Error, "?PS_ 뒤에는 위치 프리셋 번호를 적습니다. 예: ?PS_13");
                        }
                        else if (resource != null && !resource.Presets.ContainsKey(preset))
                        {
                            Report(Severity.Error, $".vwsor #PRESET에 {preset:00}번이 없습니다. 있는 프리셋: {string.Join(", ", resource.Presets.Keys.Select(k => k.ToString("00", CultureInfo.InvariantCulture)))}");
                        }
                        break;

                    case "SZ_":
                        if (!SymbolResolver.TryNumber(value.Substring(3), out ulong set))
                        {
                            Report(Severity.Error, "?SZ_ 뒤에는 CHSet 번호를 적습니다. 예: ?SZ_2");
                        }
                        else if (resource != null && !resource.CharacterSets.ContainsKey(set))
                        {
                            Report(Severity.Error, $".vwsor ##CH_DETAIL에 CHSet_{set}이 없습니다.");
                        }
                        break;

                    case "JMP_":
                        CheckSceneTarget(snapshot, value.Substring(4), token, findings);
                        break;

                    case "LineBackground_True":
                    case "LineBackground_False":
                        break;

                    case "CD_":
                        CheckCondition(snapshot, token, findings);
                        break;

                }
            }

            // 코어(ChiefVisualWaveManager)는 CG의 첫 옵션이 OnlyCG일 때만 캐릭터와 대사창을 치운다.
            if (command.Kind == CommandKind.CGEffect && options.Count > 0)
            {
                Token? onlyCg = options.FirstOrDefault(token => token.Value == "?EF_OnlyCG");
                if (onlyCg != null && command.Tokens.IndexOf(onlyCg) != 1)
                {
                    findings.Add(new Finding(onlyCg.Line, onlyCg.Start, onlyCg.Length, Severity.Warning,
                        "?EF_OnlyCG는 CG 번호 바로 뒤에 적어야 합니다. 코어가 첫 번째 옵션만 보고 캐릭터와 대사창을 치우기 때문입니다."));
                }
            }

            if (command.Kind == CommandKind.Character && !options.Any(token => token.Value.StartsWith("?PS_", StringComparison.Ordinal)))
            {
                findings.Add(new Finding(command.Head.Line, command.Head.Start, command.Head.Length, Severity.Information,
                    "?PS_ 위치 프리셋이 없습니다. 코어는 0번 프리셋으로 읽습니다."));
            }
        }

        private static void CheckCondition(ProjectSnapshot? snapshot, Token token, List<Finding> findings)
        {
            void Report(string message) => findings.Add(new Finding(token.Line, token.Start, token.Length, Severity.Error, message));

            string body = token.Value.Substring(4);
            if (!body.StartsWith("[", StringComparison.Ordinal) || !body.EndsWith("]", StringComparison.Ordinal))
            {
                Report("조건은 `?CD_[왼쪽 연산자 오른쪽]` 꼴로 대괄호로 감쌉니다.");
                return;
            }
            string[] parts = body.Trim('[', ']').Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
            {
                Report("조건은 `[왼쪽 연산자 오른쪽]` 세 조각을 공백으로 나눠 적습니다.");
                return;
            }
            string[] operators = { "==", "!=", "<", ">", "<=", ">=" };
            if (!operators.Contains(parts[1]))
            {
                Report($"연산자 '{parts[1]}'는 쓸 수 없습니다. {string.Join(" ", operators)} 중 하나를 씁니다.");
                return;
            }
            if (!parts[0].StartsWith("!GV_", StringComparison.Ordinal) && !parts[2].StartsWith("!GV_", StringComparison.Ordinal))
            {
                Report("조건의 적어도 한쪽은 !GV_변수여야 합니다.");
                return;
            }
            SystemCatalog? system = snapshot?.System;
            if (system == null)
            {
                return;
            }
            foreach (string part in new[] { parts[0], parts[2] })
            {
                if (part.StartsWith("!GV_", StringComparison.Ordinal) && !system.Variables.ContainsKey(part.Substring(4)))
                {
                    Report($"전역 변수 {part.Substring(4)}가 .vwsmr #GlobalVariable에 없습니다.");
                }
            }
        }

        private static void CheckVariableManipulate(ProjectSnapshot? snapshot, Token token, List<Finding> findings)
        {
            void Report(Severity severity, string message) => findings.Add(new Finding(token.Line, token.Start, token.Length, severity, message));

            if (!token.Value.EndsWith("\"", StringComparison.Ordinal) || token.Value.Count(c => c == '"') != 2)
            {
                Report(Severity.Error, "값은 따옴표로 감쌉니다. 예: !GV_Affection_Plus_\"1\"");
                return;
            }
            // 코어는 공백과 밑줄로 모두 나눈다: 이름, 동작, 값.
            string[] parts = token.Value.Substring(4).Split(new[] { ' ', '_' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
            {
                Report(Severity.Error, "`!GV_변수_Plus|Minus|Set_\"값\"` 꼴이어야 합니다. 변수 이름에는 밑줄을 쓸 수 없습니다.");
                return;
            }
            string operation = parts[1].ToLowerInvariant();
            if (operation != "plus" && operation != "minus" && operation != "set")
            {
                Report(Severity.Error, $"'{parts[1]}'는 쓸 수 없습니다. Plus, Minus, Set 중 하나를 씁니다.");
                return;
            }

            SystemCatalog? system = snapshot?.System;
            if (system == null)
            {
                return;
            }
            if (!system.Variables.TryGetValue(parts[0], out GlobalVariableEntry? variable))
            {
                Report(Severity.Error, $"전역 변수 {parts[0]}가 .vwsmr #GlobalVariable에 없습니다.");
                return;
            }
            string value = parts[2].Trim('"');
            bool bisTypeOk = variable.Type switch
            {
                "Int" => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _),
                "RealNumber" => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _),
                "Bool" => bool.TryParse(value, out _),
                _ => true
            };
            if (!bisTypeOk)
            {
                Report(Severity.Warning, $"{variable.Name}는 {variable.Type} 변수인데 값 '{value}'를 그렇게 읽을 수 없습니다.");
            }
            if ((variable.Type == "Bool" || variable.Type == "String") && operation != "set")
            {
                Report(Severity.Warning, $"{variable.Type} 변수에는 Set만 쓸 수 있습니다.");
            }
        }

        private static void CheckTexts(ProjectSnapshot? snapshot, ScenarioCommand command, List<Finding> findings)
        {
            if (command.Kind != CommandKind.Line && command.Kind != CommandKind.Branch)
            {
                foreach (SpeakText stray in command.Texts)
                {
                    findings.Add(new Finding(stray.LanguageTag.Line, stray.LanguageTag.Start, stray.LanguageTag.Length, Severity.Warning,
                        "대사(!LA_)는 Line과 BCH에서만 읽습니다."));
                }
                foreach (Token variable in command.Tokens.Where(token => token.Kind == TokenKind.GlobalVariable))
                {
                    findings.Add(new Finding(variable.Line, variable.Start, variable.Length, Severity.Warning, "!GV_는 선택지(BCH) 안에서만 적용됩니다."));
                }
                return;
            }

            if (command.Kind == CommandKind.Branch)
            {
                foreach (Token variable in command.Tokens.Where(token => token.Kind == TokenKind.GlobalVariable))
                {
                    CheckVariableManipulate(snapshot, variable, findings);
                }
            }
            else
            {
                foreach (Token variable in command.Tokens.Where(token => token.Kind == TokenKind.GlobalVariable))
                {
                    findings.Add(new Finding(variable.Line, variable.Start, variable.Length, Severity.Warning, "!GV_는 선택지(BCH) 안에서만 적용됩니다."));
                }
            }

            if (command.Texts.Count == 0)
            {
                findings.Add(new Finding(command.Head.Line, command.Head.Start, command.Head.Length, Severity.Warning,
                    command.Kind == CommandKind.Line ? "대사(!LA_KO \"...\")가 없습니다." : "선택지 글(!LA_KO \"...\")이 없습니다."));
                return;
            }

            HashSet<string> seen = new HashSet<string>();
            foreach (SpeakText text in command.Texts)
            {
                Token tag = text.LanguageTag;
                if (!seen.Add(text.Language))
                {
                    findings.Add(new Finding(tag.Line, tag.Start, tag.Length, Severity.Warning, $"{text.Language}를 두 번 적었습니다. 게임은 앞의 것을 씁니다."));
                }
                if (snapshot?.System != null && !snapshot.System.Languages.ContainsKey(text.Language))
                {
                    findings.Add(new Finding(tag.Line, tag.Start, tag.Length, Severity.Error,
                        $"{text.Language}는 .vwsmr #Language에 없는 언어입니다. 있는 언어: {string.Join(", ", snapshot.System.Languages.Keys)}"));
                }
                if (text.Text == null)
                {
                    findings.Add(new Finding(tag.Line, tag.Start, tag.Length, Severity.Error, $"{tag.Value} 뒤에 따옴표로 감싼 글이 없습니다."));
                    continue;
                }
                if (!text.Text.BIsQuoteClosed || !text.Text.Value.EndsWith("\"", StringComparison.Ordinal) || text.Text.Value.Length < 2)
                {
                    findings.Add(new Finding(text.Text.Line, text.Text.Start, text.Text.Length, Severity.Error, "따옴표가 닫히지 않았습니다."));
                    continue;
                }
                CheckMarkup(text.Text, findings);
            }

            if (snapshot?.System != null && snapshot.System.Languages.Count > 1)
            {
                List<string> missing = snapshot.System.Languages.Keys.Where(language => !seen.Contains(language)).ToList();
                if (missing.Count > 0)
                {
                    findings.Add(new Finding(command.Head.Line, command.Head.Start, command.Head.Length, Severity.Hint,
                        $"번역이 없는 언어: {string.Join(", ", missing)}", "missing-translation"));
                }
            }
        }

        private static void CheckMarkup(Token text, List<Finding> findings)
        {
            foreach (Match match in ColorMarkup.Matches(text.Value))
            {
                string hex = match.Groups[1].Value;
                bool bisHex = hex.All(Uri.IsHexDigit) && (hex.Length == 3 || hex.Length == 4 || hex.Length == 6 || hex.Length == 8);
                if (!bisHex)
                {
                    findings.Add(new Finding(text.Line, text.Start + match.Index, match.Length, Severity.Warning,
                        $"'#{hex}'는 색 표기(#RGB, #RGBA, #RRGGBB, #RRGGBBAA)가 아니라서 강조 없이 글자 그대로 나옵니다."));
                }
            }
        }

        private static void CheckUnknownTokens(ScenarioCommand command, List<Finding> findings)
        {
            foreach (Token token in command.Tokens.Where(t => t.Kind == TokenKind.Unknown))
            {
                bool bisBranch = command.Kind == CommandKind.Branch;
                findings.Add(new Finding(token.Line, token.Start, token.Length, bisBranch ? Severity.Error : Severity.Warning,
                    bisBranch
                        ? $"'{token.Value}'는 선택지에서 읽을 수 없는 조각입니다. 코어가 이 선택지를 읽지 못합니다."
                        : token.Value.StartsWith("\"", StringComparison.Ordinal)
                            ? "글 앞에 !LA_KO 같은 언어 표시가 없습니다."
                            : $"'{token.Value}'는 코어가 읽지 않는 조각입니다. 옵션은 ?, 대사는 !LA_로 시작합니다."));
            }
        }
    }
}
