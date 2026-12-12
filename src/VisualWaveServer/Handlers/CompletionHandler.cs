using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using System.Globalization;
using System.Text.RegularExpressions;
using VisualWaveServer.Analysis;
using VisualWaveServer.Syntax;
using VisualWaveServer.Workspace;
using LspRange = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace VisualWaveServer.Handlers
{
    public sealed class VisualWaveCompletionHandler : ICompletionHandler
    {
        private static readonly Regex IdPrefix = new Regex(@"^(BG|CG|BGM|SFX|LineBG|BCHBG|CustomEF|CameraEF|DCH|CH|Line|JMP|PPEF)_");
        private static readonly Command TriggerSuggest = new Command { Name = "editor.action.triggerSuggest", Title = "다음 후보" };

        public CompletionRegistrationOptions GetRegistrationOptions(CompletionCapability capability, ClientCapabilities clientCapabilities) => new CompletionRegistrationOptions
        {
            DocumentSelector = LspUtil.AllFiles,
            TriggerCharacters = new Container<string>("_", "?", "!", "#", "<", "{", "["),
            ResolveProvider = false
        };

        public Task<CompletionList> Handle(CompletionParams request, CancellationToken token)
        {
            string path = LspUtil.PathOf(request.TextDocument.Uri);
            string text = DocumentStore.Read(path) ?? string.Empty;
            string[] lines = ScenarioDocument.SplitLines(text);
            int lineNumber = request.Position.Line;
            string line = lineNumber < lines.Length ? lines[lineNumber] : string.Empty;
            int column = Math.Min(request.Position.Character, line.Length);

            List<CompletionItem> items;
            try
            {
                switch (LspUtil.Extension(path))
                {
                    case ".vwsor":
                        items = ResourceFileItems(path, line, lineNumber, column);
                        break;
                    case ".vwsmr":
                        items = SystemFileItems(line, lineNumber, column);
                        break;
                    default:
                        items = ScenarioItems(VisualWaveProject.For(path)?.Snapshot(), text, lines, line, lineNumber, column);
                        break;
                }
            }
            catch
            {
                items = new List<CompletionItem>();
            }
            return Task.FromResult(new CompletionList(items));
        }

        // ---------------------------------------------------------------- .vwso

        private static List<CompletionItem> ScenarioItems(ProjectSnapshot? snapshot, string text, string[] lines, string line, int lineNumber, int column)
        {
            string before = line.Substring(0, column);
            if (before.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                return new List<CompletionItem>();
            }

            // 선택지 조건 ?CD_[ ... ] 안: 비교할 전역 변수.
            int condition = before.LastIndexOf("?CD_[", StringComparison.Ordinal);
            if (condition >= 0 && before.IndexOf(']', condition) < 0)
            {
                return ConditionItems(snapshot, before, condition + 5, lineNumber, column);
            }

            // 대사 따옴표 안: 강조 문법.
            if (before.Count(c => c == '"') % 2 == 1)
            {
                return MarkupItems(before, lineNumber, column);
            }

            int tokenStart = column;
            while (tokenStart > 0 && line[tokenStart - 1] != ' ' && line[tokenStart - 1] != '\t')
            {
                tokenStart--;
            }
            int tokenEnd = column;
            while (tokenEnd < line.Length && line[tokenEnd] != ' ' && line[tokenEnd] != '\t')
            {
                tokenEnd++;
            }
            string current = line.Substring(tokenStart, column - tokenStart);
            LspRange range = LspUtil.Range(lineNumber, tokenStart, tokenEnd - tokenStart);
            bool bisFirstToken = line.Substring(0, tokenStart).Trim().Length == 0;
            bool bisIndented = line.Length > 0 && (line[0] == ' ' || line[0] == '\t');
            bool bisRestEmpty = line.Substring(tokenEnd).Trim().Length == 0;

            // 이 줄이 속한 명령의 종류. 블록의 들여쓴 줄이면 블록 머리를 본다.
            CommandKind kind = CommandKind.None;
            string headLine = line;
            if (bisIndented)
            {
                for (int index = lineNumber - 1; index >= 0; index--)
                {
                    string previous = lines[index];
                    if (previous.Trim().Length == 0)
                    {
                        break;
                    }
                    if (previous[0] != ' ' && previous[0] != '\t')
                    {
                        if (previous.StartsWith("Line:", StringComparison.Ordinal) || previous.StartsWith("BCH:", StringComparison.Ordinal))
                        {
                            headLine = previous;
                        }
                        break;
                    }
                }
            }
            kind = VisualWaveSpec.Classify(headLine);

            if (bisFirstToken && !bisIndented)
            {
                Match idMatch = IdPrefix.Match(current);
                if (idMatch.Success && snapshot != null)
                {
                    return IdItems(snapshot, idMatch.Groups[1].Value, range, bisRestEmpty);
                }
                return KeywordItems(snapshot, range);
            }

            List<CompletionItem> items = new List<CompletionItem>();
            ScenarioDocument document = ScenarioDocument.Parse(text);
            ScenarioCommand? command = document.FindCommandOnLine(lineNumber);
            HashSet<string> usedLanguages = new HashSet<string>(command?.Texts.Select(t => t.Language) ?? Enumerable.Empty<string>());
            HashSet<string> usedOptions = new HashSet<string>(command?.Options.Select(t => t.Value) ?? Enumerable.Empty<string>());

            if (current.StartsWith("?", StringComparison.Ordinal) || current.Length == 0)
            {
                items.AddRange(OptionItems(snapshot, kind, current, range, usedOptions));
            }
            if (current.StartsWith("!", StringComparison.Ordinal) || current.Length == 0)
            {
                if (kind == CommandKind.Line || kind == CommandKind.Branch)
                {
                    items.AddRange(LanguageItems(snapshot, range, usedLanguages, current.Length == 0));
                }
                if (kind == CommandKind.Branch && snapshot?.System != null)
                {
                    items.AddRange(VariableItems(snapshot.System, range));
                }
            }

            // LineBG_01 뒤의 상대 캐릭터.
            if (kind == CommandKind.LineBackground && snapshot?.Resource != null && (current.Length == 0 || current.All(char.IsDigit)))
            {
                foreach (CharacterEntry character in snapshot.Resource.Characters.Values)
                {
                    items.Add(new CompletionItem
                    {
                        Label = character.Id.ToString("00", CultureInfo.InvariantCulture),
                        Detail = character.Describe(null),
                        Kind = CompletionItemKind.Unit,
                        TextEdit = new TextEdit { Range = range, NewText = character.Id.ToString("00", CultureInfo.InvariantCulture) }
                    });
                }
            }

            // Line: 블록 안의 캐릭터 번호 줄.
            if (bisFirstToken && bisIndented && kind == CommandKind.Line && snapshot?.Resource != null && (current.Length == 0 || current.All(char.IsDigit)))
            {
                foreach (CharacterEntry character in snapshot.Resource.Characters.Values)
                {
                    items.Add(new CompletionItem
                    {
                        Label = character.Id.ToString("00", CultureInfo.InvariantCulture),
                        Detail = character.Describe(null),
                        Kind = CompletionItemKind.Unit,
                        TextEdit = new TextEdit { Range = range, NewText = character.Id.ToString("00", CultureInfo.InvariantCulture) }
                    });
                }
            }
            return items;
        }

        private static List<CompletionItem> KeywordItems(ProjectSnapshot? snapshot, LspRange range)
        {
            List<CompletionItem> items = new List<CompletionItem>();
            int order = 0;
            string languages = LanguageSnippet(snapshot, 2);
            foreach (CommandSpec spec in VisualWaveSpec.Commands)
            {
                if (spec.Kind == CommandKind.GlobalVariable || spec.Kind == CommandKind.DenialSkip || spec.Kind == CommandKind.PostProcessing)
                {
                    continue;
                }
                string snippet = spec.Snippet;
                if (spec.Kind == CommandKind.Line)
                {
                    snippet = "Line_${1:06} ?EF_Typing " + languages;
                }
                else if (spec.Kind == CommandKind.Branch)
                {
                    snippet = "BCH ?LineBackground_False ?JMP_${1:장면}_${2:00} " + LanguageSnippet(snapshot, 3);
                }

                // 번호를 고르는 명령은 이름까지만 넣고 바로 번호 후보(별칭과 함께)를 띄운다.
                bool bisPicksId = snapshot != null && spec.Keyword.EndsWith("_", StringComparison.Ordinal) && IdPrefix.IsMatch(spec.Keyword);
                if (bisPicksId)
                {
                    snippet = spec.Keyword;
                }

                items.Add(new CompletionItem
                {
                    Label = spec.Keyword,
                    LabelDetails = new CompletionItemLabelDetails { Description = spec.Summary },
                    Detail = spec.Syntax,
                    Documentation = new MarkupContent { Kind = MarkupKind.Markdown, Value = spec.Detail },
                    Kind = CompletionItemKind.Keyword,
                    InsertTextFormat = InsertTextFormat.Snippet,
                    TextEdit = new TextEdit { Range = range, NewText = snippet },
                    FilterText = spec.Keyword,
                    SortText = (order++).ToString("000", CultureInfo.InvariantCulture),
                    Command = bisPicksId ? TriggerSuggest : null
                });
            }

            items.Add(new CompletionItem
            {
                Label = "Line:",
                LabelDetails = new CompletionItemLabelDetails { Description = "여러 줄로 쓰는 대사" },
                Kind = CompletionItemKind.Snippet,
                InsertTextFormat = InsertTextFormat.Snippet,
                TextEdit = new TextEdit { Range = range, NewText = "Line:\n\t${1:06}\n\t?EF_Typing\n" + LanguageBlockSnippet(snapshot, 2) },
                SortText = (order++).ToString("000", CultureInfo.InvariantCulture)
            });
            items.Add(new CompletionItem
            {
                Label = "BCH:",
                LabelDetails = new CompletionItemLabelDetails { Description = "여러 줄로 쓰는 선택지" },
                Kind = CompletionItemKind.Snippet,
                InsertTextFormat = InsertTextFormat.Snippet,
                TextEdit = new TextEdit { Range = range, NewText = "BCH:\n" + LanguageBlockSnippet(snapshot, 1) + "\n\t?LineBackground_False\n\t?JMP_${9:장면}_${10:00}" },
                SortText = (order++).ToString("000", CultureInfo.InvariantCulture)
            });
            return items;
        }

        /// <summary>선언된 언어마다 !LA_XX "..." 칸을 만든다. .vwsmr이 없으면 한국어만.</summary>
        private static string LanguageSnippet(ProjectSnapshot? snapshot, int firstTabStop)
        {
            List<string> languages = snapshot?.System?.Languages.Keys.ToList() ?? new List<string> { "LA_KO" };
            if (languages.Count == 0)
            {
                languages.Add("LA_KO");
            }
            return string.Join(" ", languages.Select((language, index) => $"!{language} \"${firstTabStop + index}\""));
        }

        private static string LanguageBlockSnippet(ProjectSnapshot? snapshot, int firstTabStop)
        {
            List<string> languages = snapshot?.System?.Languages.Keys.ToList() ?? new List<string> { "LA_KO" };
            if (languages.Count == 0)
            {
                languages.Add("LA_KO");
            }
            return string.Join("\n", languages.Select((language, index) => $"\t!{language} \"${firstTabStop + index}\""));
        }

        private static List<CompletionItem> IdItems(ProjectSnapshot snapshot, string prefix, LspRange range, bool bisRestEmpty)
        {
            List<CompletionItem> items = new List<CompletionItem>();
            ResourceCatalog? resource = snapshot.Resource;
            int order = 0;

            void Add(string label, string detail, string documentation, CompletionItemKind kind, string? snippet = null)
            {
                items.Add(new CompletionItem
                {
                    Label = label,
                    LabelDetails = new CompletionItemLabelDetails { Description = detail },
                    Detail = detail,
                    Documentation = string.IsNullOrEmpty(documentation) ? null : new MarkupContent { Kind = MarkupKind.Markdown, Value = documentation },
                    Kind = kind,
                    FilterText = label + " " + detail,
                    InsertTextFormat = snippet == null ? InsertTextFormat.PlainText : InsertTextFormat.Snippet,
                    TextEdit = new TextEdit { Range = range, NewText = snippet ?? label },
                    SortText = (order++).ToString("0000", CultureInfo.InvariantCulture)
                });
            }

            string Id(ulong id) => id.ToString("00", CultureInfo.InvariantCulture);

            switch (prefix)
            {
                case "CH":
                case "Line":
                case "DCH":
                    if (resource == null)
                    {
                        break;
                    }
                    foreach (CharacterEntry character in resource.Characters.Values)
                    {
                        if (prefix == "DCH")
                        {
                            Add($"DCH_{Id(character.Id)}", character.Describe(null), string.Empty, CompletionItemKind.Unit);
                            continue;
                        }
                        if (prefix == "Line")
                        {
                            string tail = bisRestEmpty ? " ?EF_Typing " + LanguageSnippet(snapshot, 1) : string.Empty;
                            Add($"Line_{Id(character.Id)}", character.Describe(null), "표정 없이 말하기 (화면의 표정은 그대로)", CompletionItemKind.Unit,
                                bisRestEmpty ? $"Line_{Id(character.Id)}{tail}" : null);
                        }
                        foreach (ResourceEntry face in character.Expressions.Values)
                        {
                            string label = $"{prefix}_{Id(character.Id)}_{Id(face.Id)}";
                            string tail = prefix == "Line"
                                ? " ?EF_Typing " + LanguageSnippet(snapshot, 1)
                                : " ?PS_${1:13}";
                            Add(label, character.Describe(face.Id), $"`{face.Path}`", CompletionItemKind.Unit, bisRestEmpty ? label + tail : null);
                        }
                    }
                    break;

                case "JMP":
                    foreach (var scene in snapshot.SceneIndex.OrderBy(pair => pair.Key.ToString(), StringComparer.Ordinal))
                    {
                        string first = snapshot.FirstLineOf(scene.Key) ?? string.Empty;
                        Add($"JMP_{scene.Key}", Path.GetFileName(scene.Value[0].Path), first, CompletionItemKind.Reference);
                    }
                    break;

                case "PPEF":
                    if (resource == null)
                    {
                        break;
                    }
                    foreach (ResourceEntry background in resource.All(ResourceSection.PPEFBG))
                    {
                        foreach (ResourceEntry item in resource.All(ResourceSection.PPEFITEM))
                        {
                            Add($"PPEF_{Id(background.Id)}_{Id(item.Id)}", $"{background.DisplayName} + {item.DisplayName}", string.Empty, CompletionItemKind.Value);
                        }
                    }
                    break;

                default:
                    {
                        if (resource == null)
                        {
                            break;
                        }
                        ResourceSection section = prefix switch
                        {
                            "BG" => ResourceSection.BG,
                            "CG" => ResourceSection.CGEF,
                            "BGM" => ResourceSection.BGM,
                            "SFX" => ResourceSection.SFX,
                            "LineBG" => ResourceSection.LineBG,
                            "BCHBG" => ResourceSection.BranchBG,
                            "CustomEF" => ResourceSection.CUSTOMEF,
                            "CameraEF" => ResourceSection.CAMERAEF,
                            _ => ResourceSection.None
                        };
                        CompletionItemKind kind = section switch
                        {
                            ResourceSection.BGM => CompletionItemKind.Constant,
                            ResourceSection.SFX => CompletionItemKind.Event,
                            ResourceSection.BG => CompletionItemKind.Color,
                            ResourceSection.CGEF => CompletionItemKind.Color,
                            _ => CompletionItemKind.Value
                        };
                        foreach (ResourceEntry entry in resource.All(section))
                        {
                            string documentation = $"`{entry.Path}`";
                            if (snapshot.ResourceFileExists(entry.Path) == false)
                            {
                                documentation += "\n\n⚠ Unity Resources 폴더에 이 파일이 없습니다.";
                            }
                            Add($"{prefix}_{Id(entry.Id)}", entry.DisplayName, documentation, kind);
                        }
                    }
                    break;
            }
            return items;
        }

        private static List<CompletionItem> OptionItems(ProjectSnapshot? snapshot, CommandKind kind, string current, LspRange range, HashSet<string> usedOptions)
        {
            List<CompletionItem> items = new List<CompletionItem>();
            CommandSpec? spec = VisualWaveSpec.Get(kind);
            if (spec == null)
            {
                return items;
            }
            ResourceCatalog? resource = snapshot?.Resource;

            if (current.StartsWith("?PS_", StringComparison.Ordinal) && resource != null)
            {
                foreach (PresetEntry preset in resource.Presets.Values)
                {
                    string label = $"?PS_{preset.Id:00}";
                    items.Add(new CompletionItem
                    {
                        Label = label,
                        LabelDetails = new CompletionItemLabelDetails { Description = preset.Describe() },
                        Kind = CompletionItemKind.Value,
                        TextEdit = new TextEdit { Range = range, NewText = label }
                    });
                }
                return items;
            }
            if (current.StartsWith("?SZ_", StringComparison.Ordinal) && resource != null)
            {
                foreach (CharacterSetEntry set in resource.CharacterSets.Values)
                {
                    string label = $"?SZ_{set.Id}";
                    items.Add(new CompletionItem
                    {
                        Label = label,
                        LabelDetails = new CompletionItemLabelDetails { Description = set.Describe() },
                        Kind = CompletionItemKind.Value,
                        TextEdit = new TextEdit { Range = range, NewText = label }
                    });
                }
                return items;
            }
            if (current.StartsWith("?JMP_", StringComparison.Ordinal) && snapshot != null)
            {
                foreach (var scene in snapshot.SceneIndex.OrderBy(pair => pair.Key.ToString(), StringComparer.Ordinal))
                {
                    string label = $"?JMP_{scene.Key}";
                    items.Add(new CompletionItem
                    {
                        Label = label,
                        LabelDetails = new CompletionItemLabelDetails { Description = Path.GetFileName(scene.Value[0].Path) },
                        Documentation = snapshot.FirstLineOf(scene.Key),
                        Kind = CompletionItemKind.Reference,
                        TextEdit = new TextEdit { Range = range, NewText = label }
                    });
                }
                return items;
            }

            int order = 0;
            foreach (OptionSpec option in ProjectOptions.OptionsFor(snapshot, spec))
            {
                string label = "?" + option.Name;
                if (usedOptions.Contains(label))
                {
                    continue;
                }
                bool bisValueOption = option.Name.EndsWith("_", StringComparison.Ordinal);
                string snippet = option.Name switch
                {
                    "CD_" => "?CD_[!GV_${1:변수} ${2|==,!=,<,>,<=,>=|} \"${3:값}\"]",
                    _ => option.Name.EndsWith("(", StringComparison.Ordinal) ? "?" + option.Name + "$1)" : label
                };
                items.Add(new CompletionItem
                {
                    Label = bisValueOption ? label + "…" : option.Name.EndsWith("(", StringComparison.Ordinal) ? label + "…)" : label,
                    LabelDetails = new CompletionItemLabelDetails { Description = option.Summary },
                    Documentation = string.IsNullOrEmpty(option.Detail) ? null : new MarkupContent { Kind = MarkupKind.Markdown, Value = option.Detail },
                    Kind = CompletionItemKind.Property,
                    FilterText = label,
                    InsertTextFormat = InsertTextFormat.Snippet,
                    TextEdit = new TextEdit { Range = range, NewText = snippet },
                    SortText = (order++).ToString("000", CultureInfo.InvariantCulture),
                    Command = bisValueOption && option.Name != "CD_" ? TriggerSuggest : null
                });
            }
            return items;
        }

        private static IEnumerable<CompletionItem> LanguageItems(ProjectSnapshot? snapshot, LspRange range, HashSet<string> used, bool bisAfterSpace)
        {
            List<string> languages = snapshot?.System?.Languages.Keys.ToList() ?? new List<string> { "LA_KO", "LA_EN", "LA_JP" };
            int order = 0;
            foreach (string language in languages)
            {
                bool bisUsed = used.Contains(language);
                if (bisUsed && bisAfterSpace)
                {
                    continue;
                }
                yield return new CompletionItem
                {
                    Label = $"!{language}",
                    LabelDetails = new CompletionItemLabelDetails { Description = bisUsed ? "이미 있음" : "대사" },
                    Kind = CompletionItemKind.Text,
                    InsertTextFormat = InsertTextFormat.Snippet,
                    TextEdit = new TextEdit { Range = range, NewText = $"!{language} \"$1\"" },
                    SortText = (bisUsed ? "9" : "1") + (order++).ToString("00", CultureInfo.InvariantCulture)
                };
            }
        }

        private static List<CompletionItem> ConditionItems(ProjectSnapshot? snapshot, string before, int conditionStart, int lineNumber, int column)
        {
            List<CompletionItem> items = new List<CompletionItem>();
            int start = column;
            while (start > conditionStart && before[start - 1] != ' ' && before[start - 1] != '[')
            {
                start--;
            }
            string current = before.Substring(start);
            if (before.Substring(conditionStart).Count(c => c == '"') % 2 == 1)
            {
                return items;
            }
            LspRange range = LspUtil.Range(lineNumber, start, column - start);
            int partIndex = before.Substring(conditionStart, start - conditionStart).Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

            if (partIndex == 1)
            {
                foreach (string op in new[] { "==", "!=", "<", ">", "<=", ">=" })
                {
                    items.Add(new CompletionItem { Label = op, Kind = CompletionItemKind.Operator, TextEdit = new TextEdit { Range = range, NewText = op } });
                }
                return items;
            }
            if (snapshot?.System == null || (current.Length > 0 && !current.StartsWith("!", StringComparison.Ordinal) && !current.StartsWith("\"", StringComparison.Ordinal)))
            {
                return items;
            }
            foreach (GlobalVariableEntry variable in snapshot.System.Variables.Values)
            {
                items.Add(new CompletionItem
                {
                    Label = $"!GV_{variable.Name}",
                    Detail = $"{variable.Type} = {variable.InitialValue}",
                    Kind = CompletionItemKind.Variable,
                    TextEdit = new TextEdit { Range = range, NewText = $"!GV_{variable.Name}" }
                });
            }
            return items;
        }

        private static IEnumerable<CompletionItem> VariableItems(SystemCatalog system, LspRange range)
        {
            foreach (GlobalVariableEntry variable in system.Variables.Values)
            {
                string operations = variable.Type == "Int" || variable.Type == "RealNumber" ? "Plus,Minus,Set" : "Set";
                yield return new CompletionItem
                {
                    Label = $"!GV_{variable.Name}",
                    LabelDetails = new CompletionItemLabelDetails { Description = $"{variable.Type} = {variable.InitialValue}" },
                    Detail = "고르면 이 전역 변수를 바꿉니다",
                    Kind = CompletionItemKind.Variable,
                    InsertTextFormat = InsertTextFormat.Snippet,
                    TextEdit = new TextEdit { Range = range, NewText = $"!GV_{variable.Name}_${{1|{operations}|}}_\"${{2:{variable.InitialValue}}}\"" }
                };
            }
        }

        private static List<CompletionItem> MarkupItems(string before, int lineNumber, int column)
        {
            int quote = before.LastIndexOf('"');
            int start = column;
            for (int index = column - 1; index > quote; index--)
            {
                char c = before[index];
                if (c == '<' || c == '{' || c == '[' || c == '*')
                {
                    start = index;
                    break;
                }
                if (c == ' ' || c == '>' || c == '}' || c == ']')
                {
                    break;
                }
            }
            LspRange range = LspUtil.Range(lineNumber, start, column - start);
            int order = 0;
            return VisualWaveSpec.TextMarkups.Select(markup => new CompletionItem
            {
                Label = markup.Label,
                Documentation = new MarkupContent { Kind = MarkupKind.Markdown, Value = markup.Doc },
                Kind = CompletionItemKind.Snippet,
                InsertTextFormat = InsertTextFormat.Snippet,
                TextEdit = new TextEdit { Range = range, NewText = markup.Snippet },
                FilterText = markup.Snippet.Substring(0, Math.Min(markup.Snippet.Length, markup.Snippet.IndexOf('$') > 0 ? markup.Snippet.IndexOf('$') : markup.Snippet.Length)),
                SortText = (order++).ToString("00", CultureInfo.InvariantCulture)
            }).ToList();
        }

        // ---------------------------------------------------------------- .vwsor / .vwsmr

        private static List<CompletionItem> ResourceFileItems(string path, string line, int lineNumber, int column)
        {
            string before = line.Substring(0, column);
            List<CompletionItem> items = new List<CompletionItem>();
            if (before.TrimStart().StartsWith("#", StringComparison.Ordinal) && before.Trim().IndexOf(' ') < 0)
            {
                int start = before.IndexOf('#');
                LspRange range = LspUtil.Range(lineNumber, start, line.TrimEnd().Length - start);
                foreach (string section in ResourceCatalog.SectionNames.Concat(ResourceCatalog.CharacterSubSections))
                {
                    items.Add(new CompletionItem
                    {
                        Label = section,
                        Kind = CompletionItemKind.Module,
                        TextEdit = new TextEdit { Range = range, NewText = section }
                    });
                }
            }
            else if (before.TrimStart().StartsWith("CH_", StringComparison.Ordinal) && before.EndsWith("!", StringComparison.Ordinal))
            {
                ProjectSnapshot? snapshot = VisualWaveProject.For(path)?.Snapshot();
                LspRange range = LspUtil.Range(lineNumber, column - 1, 1);
                foreach (string language in snapshot?.System?.Languages.Keys ?? (IEnumerable<string>)new[] { "LA_KO" })
                {
                    items.Add(new CompletionItem
                    {
                        Label = $"!{language}",
                        Kind = CompletionItemKind.Text,
                        InsertTextFormat = InsertTextFormat.Snippet,
                        TextEdit = new TextEdit { Range = range, NewText = $"!{language} \"$1\"" }
                    });
                }
            }
            return items;
        }

        private static List<CompletionItem> SystemFileItems(string line, int lineNumber, int column)
        {
            string before = line.Substring(0, column);
            List<CompletionItem> items = new List<CompletionItem>();
            if (before.TrimStart().StartsWith("#", StringComparison.Ordinal))
            {
                int start = before.IndexOf('#');
                LspRange range = LspUtil.Range(lineNumber, start, line.TrimEnd().Length - start);
                foreach (string section in new[] { "#GlobalVariable", "#Language" })
                {
                    items.Add(new CompletionItem { Label = section, Kind = CompletionItemKind.Module, TextEdit = new TextEdit { Range = range, NewText = section } });
                }
            }
            else if (before.EndsWith("!", StringComparison.Ordinal) || before.EndsWith("!Type_", StringComparison.Ordinal))
            {
                int start = before.LastIndexOf('!');
                LspRange range = LspUtil.Range(lineNumber, start, column - start);
                (string Type, string Value)[] types = { ("Int", "0"), ("RealNumber", "0.0"), ("String", ""), ("Bool", "False") };
                foreach (var (type, value) in types)
                {
                    items.Add(new CompletionItem
                    {
                        Label = $"!Type_{type}",
                        Kind = CompletionItemKind.TypeParameter,
                        InsertTextFormat = InsertTextFormat.Snippet,
                        TextEdit = new TextEdit { Range = range, NewText = $"!Type_{type} \"${{1:{value}}}\"" }
                    });
                }
            }
            return items;
        }
    }
}
