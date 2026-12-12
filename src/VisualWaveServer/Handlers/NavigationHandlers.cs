using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using VisualWaveServer.Analysis;
using VisualWaveServer.Syntax;
using VisualWaveServer.Workspace;
using LspLocation = OmniSharp.Extensions.LanguageServer.Protocol.Models.Location;
using LspRange = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;
using LspSymbolKind = OmniSharp.Extensions.LanguageServer.Protocol.Models.SymbolKind;
using VwSymbolKind = VisualWaveServer.Analysis.SymbolKind;

namespace VisualWaveServer.Handlers
{
    /// <summary>요청 위치의 문서, 프로젝트, 명령, 토큰을 한 번에 찾는다.</summary>
    internal sealed class RequestContext
    {
        public string Path = string.Empty;
        public string Text = string.Empty;
        public ProjectSnapshot? Snapshot;
        public ScenarioDocument? Document;
        public ScenarioCommand? Command;
        public Token? Token;

        public static RequestContext Create(DocumentUri uri, Position? position)
        {
            RequestContext context = new RequestContext();
            context.Path = LspUtil.PathOf(uri);
            context.Text = DocumentStore.Read(context.Path) ?? string.Empty;
            context.Snapshot = VisualWaveProject.For(context.Path)?.Snapshot();
            if (LspUtil.Extension(context.Path) == ".vwso")
            {
                context.Document = ScenarioDocument.Parse(context.Text);
                if (position != null)
                {
                    (context.Command, context.Token) = context.Document.FindAt(position.Line, position.Character);
                }
            }
            return context;
        }

        /// <summary>커서가 가리키는 대상. 리소스 파일에서는 그 줄이 정의하는 대상.</summary>
        public SymbolRef? Symbol(Position position)
        {
            if (Command != null && Token != null)
            {
                return SymbolResolver.Resolve(Command, Token);
            }
            if (Snapshot != null && Document == null)
            {
                return SymbolResolver.DeclaredAt(Snapshot, Path, position.Line);
            }
            return null;
        }
    }

    public sealed class VisualWaveHoverHandler : IHoverHandler
    {
        private static readonly Regex MarkupPattern = new Regex(
            @"<#[0-9A-Fa-f]+_|<\d+(?:\.\d+)?pt_|</?(?:wave|shake|wiggle|bounce|dangle|pend|rainb|rot|incr|slideh|slidev|swing|speed|waitfor|waitinput)(?:[= ][^<>]*)?>|\{/?(?:fade|expand)\}|\[Player\]");

        public HoverRegistrationOptions GetRegistrationOptions(HoverCapability capability, ClientCapabilities clientCapabilities)
            => new HoverRegistrationOptions { DocumentSelector = LspUtil.AllFiles };

        public Task<Hover?> Handle(HoverParams request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, request.Position);
            string? markdown = null;
            LspRange? range = null;
            try
            {
                if (context.Document != null && context.Command != null && context.Token != null)
                {
                    markdown = DescribeScenarioToken(context, request.Position);
                    range = LspUtil.Range(context.Token);
                }
                else if (context.Document == null && context.Snapshot != null)
                {
                    SymbolRef? symbol = context.Symbol(request.Position);
                    if (symbol != null)
                    {
                        markdown = DescribeSymbol(context.Snapshot, symbol, true);
                    }
                }
            }
            catch
            {
                markdown = null;
            }

            if (string.IsNullOrEmpty(markdown))
            {
                return Task.FromResult<Hover?>(null);
            }
            return Task.FromResult<Hover?>(new Hover
            {
                Contents = new MarkedStringsOrMarkupContent(new MarkupContent { Kind = MarkupKind.Markdown, Value = markdown }),
                Range = range
            });
        }

        private static string? DescribeScenarioToken(RequestContext context, Position position)
        {
            ScenarioCommand command = context.Command!;
            Token token = context.Token!;
            CommandSpec? spec = VisualWaveSpec.Get(command.Kind);
            StringBuilder builder = new StringBuilder();
            SymbolRef? symbol = SymbolResolver.Resolve(command, token);

            switch (token.Kind)
            {
                case TokenKind.Head:
                    if (spec != null)
                    {
                        builder.AppendLine($"**{spec.Summary}** `{spec.Syntax}`").AppendLine();
                        if (!string.IsNullOrEmpty(spec.Detail))
                        {
                            builder.AppendLine(spec.Detail).AppendLine();
                        }
                    }
                    break;

                case TokenKind.Option:
                    {
                        OptionSpec? option = spec == null ? null : ProjectOptions.Find(context.Snapshot, spec, token.Value.Substring(1));
                        if (option != null)
                        {
                            builder.AppendLine($"**{token.Value}** — {option.Summary}").AppendLine();
                            if (!string.IsNullOrEmpty(option.Detail))
                            {
                                builder.AppendLine(option.Detail).AppendLine();
                            }
                        }
                        else if (token.Value == "?EF_Idle")
                        {
                            builder.AppendLine("**?EF_Idle** — 아무 효과 없음 (코어가 지웁니다)");
                        }
                        break;
                    }

                case TokenKind.LanguageTag:
                    builder.AppendLine($"**{token.Value}** — 이 언어로 표시할 글");
                    break;

                case TokenKind.Text:
                    {
                        int offset = position.Character - token.Start;
                        foreach (Match match in MarkupPattern.Matches(token.Value))
                        {
                            if (offset >= match.Index && offset <= match.Index + match.Length)
                            {
                                return DescribeMarkup(match.Value);
                            }
                        }
                        return null;
                    }

                case TokenKind.GlobalVariable:
                    builder.AppendLine("**전역 변수 바꾸기** `!GV_변수_Plus|Minus|Set_\"값\"`").AppendLine();
                    break;
            }

            if (symbol != null && context.Snapshot != null)
            {
                string? description = DescribeSymbol(context.Snapshot, symbol, false);
                if (!string.IsNullOrEmpty(description))
                {
                    builder.AppendLine("---").AppendLine(description);
                }
            }
            string result = builder.ToString().Trim();
            return result.Length == 0 ? null : result;
        }

        private static string DescribeMarkup(string markup)
        {
            if (markup.StartsWith("<#", StringComparison.Ordinal))
            {
                return $"**글자색** `{markup}텍스트>`\n\n#RGB, #RGBA, #RRGGBB, #RRGGBBAA. 닫지 않으면 줄 끝에서 닫힙니다.";
            }
            if (markup.EndsWith("pt_", StringComparison.Ordinal))
            {
                return $"**글자 크기** `{markup}텍스트>` (보통 30pt)\n\n닫지 않으면 줄 끝에서 닫힙니다.";
            }
            if (markup == "[Player]")
            {
                return "**주인공 이름** — 전역 변수 MainCharacterName으로 바뀝니다.";
            }
            foreach (var (label, _, doc) in VisualWaveSpec.TextMarkups)
            {
                string id = Regex.Match(markup, @"[a-z]+").Value;
                if (id.Length > 0 && label.Contains(id, StringComparison.Ordinal))
                {
                    return $"**{label}**\n\n{doc}";
                }
            }
            return $"`{markup}` — Text Animator 태그";
        }

        /// <summary>대상 설명 (호버 공용).</summary>
        internal static string? DescribeSymbol(ProjectSnapshot snapshot, SymbolRef symbol, bool bisInDeclaration)
        {
            ResourceCatalog? resource = snapshot.Resource;
            SystemCatalog? system = snapshot.System;
            StringBuilder builder = new StringBuilder();
            string Id(ulong id) => id.ToString("00", CultureInfo.InvariantCulture);

            switch (symbol.Kind)
            {
                case VwSymbolKind.Resource:
                    {
                        ResourceEntry? entry = resource?.Find(symbol.Section, symbol.Id);
                        if (entry == null)
                        {
                            return $"⚠ .vwsor #{symbol.Section}에 {Id(symbol.Id)}번이 없습니다.";
                        }
                        builder.AppendLine($"**{SymbolResolver.SectionTitle(symbol.Section)} {Id(entry.Id)}** {entry.DisplayName}").AppendLine();
                        builder.AppendLine($"`{entry.Path}`");
                        if (snapshot.ResourceFileExists(entry.Path) == false)
                        {
                            builder.AppendLine().AppendLine("⚠ Unity Resources 폴더에 이 파일이 없습니다.");
                        }
                        break;
                    }

                case VwSymbolKind.Character:
                case VwSymbolKind.Face:
                    {
                        if (resource == null || !resource.Characters.TryGetValue(symbol.Id, out CharacterEntry? character))
                        {
                            return $"⚠ .vwsor #CH에 캐릭터 {Id(symbol.Id)}이 없습니다.";
                        }
                        builder.AppendLine($"**캐릭터 {Id(character.Id)}** {character.Describe(null)}").AppendLine();
                        if (character.Names.Count > 0)
                        {
                            builder.AppendLine(string.Join(" · ", character.Names.Select(pair => $"{pair.Key.Replace("LA_", string.Empty)} {(pair.Value.Length == 0 ? "(빈 이름)" : pair.Value)}"))).AppendLine();
                        }
                        if (symbol.Kind == VwSymbolKind.Face)
                        {
                            if (character.Expressions.TryGetValue(symbol.SubId ?? 0, out ResourceEntry? face))
                            {
                                builder.AppendLine($"표정 {Id(face.Id)}: **{face.Alias}**").AppendLine();
                                builder.AppendLine($"`{face.Path}`");
                                if (snapshot.ResourceFileExists(face.Path) == false)
                                {
                                    builder.AppendLine().AppendLine("⚠ Unity Resources 폴더에 이 파일이 없습니다.");
                                }
                            }
                            else
                            {
                                builder.AppendLine($"⚠ 표정 {Id(symbol.SubId ?? 0)}이 없습니다.");
                            }
                        }
                        else if (character.Expressions.Count > 0)
                        {
                            builder.AppendLine("표정: " + string.Join(", ", character.Expressions.Values.Select(face => $"{Id(face.Id)} {face.Alias}")));
                        }
                        break;
                    }

                case VwSymbolKind.Preset:
                    if (resource == null || !resource.Presets.TryGetValue(symbol.Id, out PresetEntry? preset))
                    {
                        return $"⚠ .vwsor #PRESET에 {Id(symbol.Id)}번이 없습니다.";
                    }
                    builder.AppendLine($"**위치 프리셋 {Id(preset.Id)}** {preset.Describe()}");
                    break;

                case VwSymbolKind.CharacterSet:
                    if (resource == null || !resource.CharacterSets.TryGetValue(symbol.Id, out CharacterSetEntry? set))
                    {
                        return $"⚠ .vwsor ##CH_DETAIL에 CHSet_{symbol.Id}이 없습니다.";
                    }
                    builder.AppendLine($"**크기 프리셋 CHSet_{set.Id}** {set.Describe()}");
                    break;

                case VwSymbolKind.Scene:
                    if (!snapshot.SceneIndex.TryGetValue(symbol.Scene, out var scenes))
                    {
                        return $"⚠ 장면 {symbol.Scene}를 찾을 수 없습니다.";
                    }
                    builder.AppendLine($"**장면** `{symbol.Scene}`").AppendLine();
                    builder.AppendLine($"{System.IO.Path.GetFileName(scenes[0].Path)} · {scenes[0].Command.Head.Line + 1}번째 줄");
                    string? first = snapshot.FirstLineOf(symbol.Scene);
                    if (!string.IsNullOrEmpty(first))
                    {
                        builder.AppendLine().AppendLine($"> {first}");
                    }
                    break;

                case VwSymbolKind.Language:
                    if (system != null && !system.Languages.ContainsKey(symbol.Name))
                    {
                        return $"⚠ {symbol.Name}는 .vwsmr #Language에 없는 언어입니다.";
                    }
                    break;

                case VwSymbolKind.Variable:
                    if (system == null || !system.Variables.TryGetValue(symbol.Name, out GlobalVariableEntry? variable))
                    {
                        return $"⚠ 전역 변수 {symbol.Name}가 .vwsmr에 없습니다.";
                    }
                    builder.AppendLine($"**전역 변수** `{variable.Name}` : {variable.Type} = `{variable.InitialValue}`");
                    break;
            }

            if (bisInDeclaration)
            {
                int uses = SymbolResolver.FindUses(snapshot, symbol).Count();
                builder.AppendLine().AppendLine(uses == 0 ? "시나리오에서 쓰지 않습니다." : $"시나리오에서 {uses}번 씁니다.");
            }
            return builder.ToString().Trim();
        }
    }

    public sealed class VisualWaveDefinitionHandler : IDefinitionHandler
    {
        public DefinitionRegistrationOptions GetRegistrationOptions(DefinitionCapability capability, ClientCapabilities clientCapabilities)
            => new DefinitionRegistrationOptions { DocumentSelector = LspUtil.ScenarioFiles };

        public Task<LocationOrLocationLinks?> Handle(DefinitionParams request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, request.Position);
            SymbolRef? symbol = context.Symbol(request.Position);
            if (symbol == null || context.Snapshot == null)
            {
                return Task.FromResult<LocationOrLocationLinks?>(null);
            }
            SourceLocation? location = SymbolResolver.Definition(context.Snapshot, symbol);
            if (location == null)
            {
                return Task.FromResult<LocationOrLocationLinks?>(null);
            }
            return Task.FromResult<LocationOrLocationLinks?>(new LocationOrLocationLinks(new LocationOrLocationLink(LspUtil.Location(location))));
        }
    }

    public sealed class VisualWaveReferencesHandler : IReferencesHandler
    {
        public ReferenceRegistrationOptions GetRegistrationOptions(ReferenceCapability capability, ClientCapabilities clientCapabilities)
            => new ReferenceRegistrationOptions { DocumentSelector = LspUtil.AllFiles };

        public Task<LocationContainer?> Handle(ReferenceParams request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, request.Position);
            SymbolRef? symbol = context.Symbol(request.Position);
            if (symbol == null || context.Snapshot == null)
            {
                return Task.FromResult<LocationContainer?>(null);
            }

            List<LspLocation> locations = new List<LspLocation>();
            if (request.Context.IncludeDeclaration)
            {
                SourceLocation? declaration = SymbolResolver.Definition(context.Snapshot, symbol);
                if (declaration != null)
                {
                    locations.Add(LspUtil.Location(declaration));
                }
            }
            foreach (var (path, used) in SymbolResolver.FindUses(context.Snapshot, symbol))
            {
                if (symbol.Kind == VwSymbolKind.Scene && !request.Context.IncludeDeclaration)
                {
                    ScenarioDocument? document = context.Snapshot.GetScenario(path);
                    if (document != null && document.Scenes.Any(scene => scene.Head == used))
                    {
                        continue;
                    }
                }
                locations.Add(LspUtil.Location(path, used));
            }
            return Task.FromResult<LocationContainer?>(new LocationContainer(locations));
        }
    }

    public sealed class VisualWaveDocumentSymbolHandler : IDocumentSymbolHandler
    {
        public DocumentSymbolRegistrationOptions GetRegistrationOptions(DocumentSymbolCapability capability, ClientCapabilities clientCapabilities)
            => new DocumentSymbolRegistrationOptions { DocumentSelector = LspUtil.AllFiles, Label = "Visual Wave" };

        public Task<SymbolInformationOrDocumentSymbolContainer?> Handle(DocumentSymbolParams request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, null);
            string[] lines = ScenarioDocument.SplitLines(context.Text);
            List<DocumentSymbol> symbols;
            switch (LspUtil.Extension(context.Path))
            {
                case ".vwsor":
                    symbols = ResourceSymbols(ResourceCatalog.Parse(context.Path, context.Text), lines);
                    break;
                case ".vwsmr":
                    symbols = SystemSymbols(SystemCatalog.Parse(context.Path, context.Text), lines);
                    break;
                default:
                    symbols = ScenarioSymbols(context.Document!, lines);
                    break;
            }
            return Task.FromResult<SymbolInformationOrDocumentSymbolContainer?>(
                new SymbolInformationOrDocumentSymbolContainer(symbols.Select(symbol => new SymbolInformationOrDocumentSymbol(symbol))));
        }

        private static LspRange LineRange(string[] lines, int first, int last)
        {
            last = Math.Max(first, Math.Min(last, lines.Length - 1));
            return new LspRange(new Position(first, 0), new Position(last, lines[last].Length));
        }

        private static List<DocumentSymbol> ScenarioSymbols(ScenarioDocument document, string[] lines)
        {
            List<DocumentSymbol> result = new List<DocumentSymbol>();
            List<ScenarioCommand> commands = document.Commands;
            for (int index = 0; index < commands.Count; index++)
            {
                ScenarioCommand scene = commands[index];
                if (scene.Kind != CommandKind.SceneStart)
                {
                    continue;
                }

                int end = lines.Length - 1;
                List<DocumentSymbol> children = new List<DocumentSymbol>();
                for (int next = index + 1; next < commands.Count; next++)
                {
                    ScenarioCommand command = commands[next];
                    if (command.Kind == CommandKind.SceneStart)
                    {
                        end = command.FirstLine - 1;
                        break;
                    }
                    if (command.Kind == CommandKind.SceneEnd)
                    {
                        end = command.LastLine;
                        break;
                    }
                    if (command.Kind == CommandKind.Branch)
                    {
                        Token? jump = command.Options.FirstOrDefault(option => option.Value.StartsWith("?JMP_", StringComparison.Ordinal));
                        children.Add(new DocumentSymbol
                        {
                            Name = "선택지: " + (command.Texts.FirstOrDefault()?.Content is { Length: > 0 } choice ? choice : "(글 없음)"),
                            Detail = jump?.Value.Substring(5) ?? string.Empty,
                            Kind = LspSymbolKind.EnumMember,
                            Range = LineRange(lines, command.FirstLine, command.LastLine),
                            SelectionRange = LspUtil.Range(command.Head)
                        });
                    }
                    else if (command.Kind == CommandKind.Jump)
                    {
                        children.Add(new DocumentSymbol
                        {
                            Name = "이동: " + command.SceneText,
                            Kind = LspSymbolKind.Event,
                            Range = LineRange(lines, command.FirstLine, command.LastLine),
                            SelectionRange = LspUtil.Range(command.Head)
                        });
                    }
                    else if (command.Kind == CommandKind.CustomEffect || command.Kind == CommandKind.CGEffect)
                    {
                        children.Add(new DocumentSymbol
                        {
                            Name = command.Head.Value,
                            Kind = LspSymbolKind.Function,
                            Range = LineRange(lines, command.FirstLine, command.LastLine),
                            SelectionRange = LspUtil.Range(command.Head)
                        });
                    }
                }

                result.Add(new DocumentSymbol
                {
                    Name = scene.SceneText,
                    Detail = "장면",
                    Kind = LspSymbolKind.Namespace,
                    Range = LineRange(lines, scene.FirstLine, end),
                    SelectionRange = LspUtil.Range(scene.Head),
                    Children = new Container<DocumentSymbol>(children)
                });
            }
            return result;
        }

        private static List<DocumentSymbol> ResourceSymbols(ResourceCatalog catalog, string[] lines)
        {
            List<DocumentSymbol> result = new List<DocumentSymbol>();
            for (int index = 0; index < catalog.SectionLines.Count; index++)
            {
                var (header, line) = catalog.SectionLines[index];
                int end = index + 1 < catalog.SectionLines.Count ? catalog.SectionLines[index + 1].Line - 1 : lines.Length - 1;
                List<DocumentSymbol> children = new List<DocumentSymbol>();

                DocumentSymbol Child(string name, string detail, SourceLocation location, LspSymbolKind kind, IEnumerable<DocumentSymbol>? grandChildren = null) => new DocumentSymbol
                {
                    Name = name,
                    Detail = detail,
                    Kind = kind,
                    Range = LspUtil.Range(location.Line, location.Start, location.Length),
                    SelectionRange = LspUtil.Range(location.Line, location.Start, location.Length),
                    Children = grandChildren == null ? null : new Container<DocumentSymbol>(grandChildren)
                };

                if (header == "#CH")
                {
                    foreach (CharacterEntry character in catalog.Characters.Values)
                    {
                        SourceLocation? location = character.NameLocation ?? character.Expressions.Values.FirstOrDefault()?.Location;
                        if (location == null)
                        {
                            continue;
                        }
                        IEnumerable<DocumentSymbol> faces = character.Expressions.Values
                            .Select(face => Child($"{face.Id:00}", face.Alias, face.Location, LspSymbolKind.Field));
                        children.Add(Child($"CH_{character.Id:00}", character.Describe(null), location, LspSymbolKind.Class, faces));
                    }
                    foreach (CharacterSetEntry set in catalog.CharacterSets.Values)
                    {
                        children.Add(Child($"CHSet_{set.Id}", set.Describe(), set.Location, LspSymbolKind.Struct));
                    }
                }
                else if (header == "#PRESET")
                {
                    foreach (PresetEntry preset in catalog.Presets.Values)
                    {
                        children.Add(Child($"{preset.Id:00}", preset.Describe(), preset.Location, LspSymbolKind.Constant));
                    }
                }
                else
                {
                    ResourceSection section = Enum.TryParse(header.TrimStart('#'), out ResourceSection parsed) ? parsed : ResourceSection.None;
                    foreach (ResourceEntry entry in catalog.All(section))
                    {
                        children.Add(Child($"{entry.Id:00}", entry.DisplayName, entry.Location, LspSymbolKind.File));
                    }
                }

                result.Add(new DocumentSymbol
                {
                    Name = header,
                    Kind = LspSymbolKind.Namespace,
                    Range = LineRange(lines, line, end),
                    SelectionRange = LspUtil.Range(line, 0, header.Length),
                    Children = new Container<DocumentSymbol>(children)
                });
            }
            return result;
        }

        private static List<DocumentSymbol> SystemSymbols(SystemCatalog catalog, string[] lines)
        {
            List<DocumentSymbol> result = new List<DocumentSymbol>();
            for (int index = 0; index < catalog.SectionLines.Count; index++)
            {
                var (header, line) = catalog.SectionLines[index];
                int end = index + 1 < catalog.SectionLines.Count ? catalog.SectionLines[index + 1].Line - 1 : lines.Length - 1;
                IEnumerable<DocumentSymbol> children = header == "#GlobalVariable"
                    ? catalog.Variables.Values.Select(variable => new DocumentSymbol
                    {
                        Name = variable.Name,
                        Detail = $"{variable.Type} = {variable.InitialValue}",
                        Kind = LspSymbolKind.Variable,
                        Range = LspUtil.Range(variable.Location.Line, variable.Location.Start, variable.Location.Length),
                        SelectionRange = LspUtil.Range(variable.Location.Line, variable.Location.Start, variable.Name.Length)
                    })
                    : catalog.Languages.Select(language => new DocumentSymbol
                    {
                        Name = language.Key,
                        Kind = LspSymbolKind.String,
                        Range = LspUtil.Range(language.Value.Line, language.Value.Start, language.Value.Length),
                        SelectionRange = LspUtil.Range(language.Value.Line, language.Value.Start, language.Value.Length)
                    });
                result.Add(new DocumentSymbol
                {
                    Name = header,
                    Kind = LspSymbolKind.Namespace,
                    Range = LineRange(lines, line, end),
                    SelectionRange = LspUtil.Range(line, 0, header.Length),
                    Children = new Container<DocumentSymbol>(children)
                });
            }
            return result;
        }
    }

    /// <summary>번호 뒤에 그것이 무엇인지 흐리게 보여준다: BG_5 낮 거리, Line_00_01 마타 하리 · 압생트 웃음.</summary>
    public sealed class VisualWaveInlayHintsHandler : IInlayHintsHandler
    {
        public InlayHintRegistrationOptions GetRegistrationOptions(InlayHintClientCapabilities capability, ClientCapabilities clientCapabilities)
            => new InlayHintRegistrationOptions { DocumentSelector = LspUtil.ScenarioFiles, ResolveProvider = false };

        public Task<InlayHintContainer?> Handle(InlayHintParams request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, null);
            if (context.Document == null || context.Snapshot == null)
            {
                return Task.FromResult<InlayHintContainer?>(new InlayHintContainer());
            }

            List<InlayHint> hints = new List<InlayHint>();
            int first = request.Range.Start.Line;
            int last = request.Range.End.Line;
            foreach (ScenarioCommand command in context.Document.Commands)
            {
                if (command.LastLine < first || command.FirstLine > last)
                {
                    continue;
                }
                foreach (Token part in command.Tokens)
                {
                    if (part.Kind != TokenKind.Head && part.Kind != TokenKind.CustomInput
                        && !(part.Kind == TokenKind.Option && (part.Value.StartsWith("?PS_", StringComparison.Ordinal) || part.Value.StartsWith("?SZ_", StringComparison.Ordinal))))
                    {
                        continue;
                    }
                    if (part.Kind == TokenKind.Head && command.BIsBlock)
                    {
                        continue;
                    }
                    SymbolRef? symbol = SymbolResolver.Resolve(command, part);
                    if (symbol == null || symbol.Kind == VwSymbolKind.Scene || symbol.Kind == VwSymbolKind.Variable)
                    {
                        continue;
                    }
                    string? label = SymbolResolver.Label(context.Snapshot, symbol);
                    if (string.IsNullOrWhiteSpace(label))
                    {
                        continue;
                    }
                    hints.Add(new InlayHint
                    {
                        Position = new Position(part.Line, part.End),
                        Label = new StringOrInlayHintLabelParts(label),
                        Kind = InlayHintKind.Type,
                        PaddingLeft = true
                    });
                }

                // Line: 블록은 번호 줄 끝에 화자를 보여준다.
                if (command.BIsBlock && command.Kind == CommandKind.Line)
                {
                    Token? number = command.Tokens.LastOrDefault(t => t.Kind == TokenKind.Number);
                    SymbolRef? symbol = number == null ? null : SymbolResolver.Resolve(command, number);
                    string? label = symbol == null ? null : SymbolResolver.Label(context.Snapshot, symbol);
                    if (number != null && !string.IsNullOrWhiteSpace(label))
                    {
                        hints.Add(new InlayHint
                        {
                            Position = new Position(number.Line, number.End),
                            Label = new StringOrInlayHintLabelParts(label),
                            Kind = InlayHintKind.Type,
                            PaddingLeft = true
                        });
                    }
                }
            }
            return Task.FromResult<InlayHintContainer?>(new InlayHintContainer(hints));
        }
    }
}

namespace VisualWaveServer.Handlers
{
    /// <summary>접기: 장면(SS#~ES), Line:/BCH: 블록, 리소스/시스템 파일의 # 구역.</summary>
    public sealed class VisualWaveFoldingRangeHandler : IFoldingRangeHandler
    {
        public FoldingRangeRegistrationOptions GetRegistrationOptions(FoldingRangeCapability capability, ClientCapabilities clientCapabilities)
            => new FoldingRangeRegistrationOptions { DocumentSelector = LspUtil.AllFiles };

        public Task<Container<FoldingRange>?> Handle(FoldingRangeRequestParam request, CancellationToken token)
        {
            RequestContext context = RequestContext.Create(request.TextDocument.Uri, null);
            string[] lines = ScenarioDocument.SplitLines(context.Text);
            List<FoldingRange> ranges = new List<FoldingRange>();

            void AddSections(IReadOnlyList<(string Header, int Line)> sections)
            {
                for (int index = 0; index < sections.Count; index++)
                {
                    int end = index + 1 < sections.Count ? sections[index + 1].Line - 1 : lines.Length - 1;
                    while (end > sections[index].Line && lines[end].Trim().Length == 0)
                    {
                        end--;
                    }
                    if (end > sections[index].Line)
                    {
                        ranges.Add(new FoldingRange { StartLine = sections[index].Line, EndLine = end, Kind = FoldingRangeKind.Region });
                    }
                }
            }

            switch (LspUtil.Extension(context.Path))
            {
                case ".vwsor":
                    AddSections(ResourceCatalog.Parse(context.Path, context.Text).SectionLines);
                    break;
                case ".vwsmr":
                    AddSections(SystemCatalog.Parse(context.Path, context.Text).SectionLines);
                    break;
                default:
                    {
                        int? sceneStart = null;
                        foreach (ScenarioCommand command in context.Document!.Commands)
                        {
                            if (command.BIsBlock && command.LastLine > command.FirstLine)
                            {
                                ranges.Add(new FoldingRange { StartLine = command.FirstLine, EndLine = command.LastLine });
                            }
                            if (command.Kind == CommandKind.SceneStart)
                            {
                                sceneStart = command.FirstLine;
                            }
                            else if (command.Kind == CommandKind.SceneEnd && sceneStart.HasValue)
                            {
                                ranges.Add(new FoldingRange { StartLine = sceneStart.Value, EndLine = command.LastLine, Kind = FoldingRangeKind.Region });
                                sceneStart = null;
                            }
                        }
                        break;
                    }
            }
            return Task.FromResult<Container<FoldingRange>?>(new Container<FoldingRange>(ranges));
        }
    }
}
