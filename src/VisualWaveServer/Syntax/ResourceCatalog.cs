using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace VisualWaveServer.Syntax
{
    public enum Severity
    {
        Error,
        Warning,
        Information,
        Hint
    }

    /// <summary>LSP와 상관없이 문법 검사 결과를 담는다.</summary>
    public sealed class Finding
    {
        public Finding(int line, int start, int length, Severity severity, string message, string code = "")
        {
            Line = line;
            Start = start;
            Length = Math.Max(1, length);
            Severity = severity;
            Message = message;
            Code = code;
        }

        public int Line { get; }
        public int Start { get; }
        public int Length { get; }
        public Severity Severity { get; }
        public string Message { get; }
        public string Code { get; }
    }

    /// <summary>어떤 파일의 몇째 줄인지.</summary>
    public sealed class SourceLocation
    {
        public SourceLocation(string filePath, int line, int start, int length)
        {
            FilePath = filePath;
            Line = line;
            Start = start;
            Length = length;
        }

        public string FilePath { get; }
        public int Line { get; }
        public int Start { get; }
        public int Length { get; }
    }

    /// <summary>.vwsor의 섹션 (#BG, #CH ...).</summary>
    public enum ResourceSection
    {
        None,
        BG,
        CH,
        LineBG,
        BranchBG,
        BGM,
        SFX,
        PPEFBG,
        PPEFITEM,
        CGEF,
        CAMERAEF,
        CUSTOMEF,
        PRESET,
        POSTPROCESSING
    }

    public sealed class ResourceEntry
    {
        public ResourceEntry(ResourceSection section, ulong id, string path, string alias, SourceLocation location)
        {
            Section = section;
            Id = id;
            Path = path;
            Alias = alias;
            Location = location;
        }

        public ResourceSection Section { get; }
        public ulong Id { get; }
        public string Path { get; }
        public string Alias { get; }
        public SourceLocation Location { get; }

        /// <summary>별칭이 없으면 파일 이름.</summary>
        public string DisplayName => string.IsNullOrWhiteSpace(Alias) ? System.IO.Path.GetFileNameWithoutExtension(Path) : Alias;
    }

    public sealed class CharacterEntry
    {
        public CharacterEntry(ulong id)
        {
            Id = id;
        }

        public ulong Id { get; }
        public Dictionary<string, string> Names { get; } = new Dictionary<string, string>();
        public SourceLocation? NameLocation { get; set; }
        public SortedDictionary<ulong, ResourceEntry> Expressions { get; } = new SortedDictionary<ulong, ResourceEntry>();

        /// <summary>보여줄 이름. 한국어 이름을 먼저 쓰고, 변수로 정한 이름이나 빈 이름이면 첫 표정의 별칭을 쓴다.</summary>
        public string DisplayName
        {
            get
            {
                string name = Names.TryGetValue("LA_KO", out string? korean) ? korean : Names.Values.FirstOrDefault() ?? string.Empty;
                if (name.StartsWith("!", StringComparison.Ordinal))
                {
                    return $"[{name.Substring(1)}]";
                }
                return name;
            }
        }

        public string Describe(ulong? expression)
        {
            List<string> parts = new List<string>();
            string name = DisplayName;
            if (!string.IsNullOrEmpty(name) && !name.StartsWith("[", StringComparison.Ordinal))
            {
                parts.Add(name);
            }

            ResourceEntry? face = null;
            if (expression.HasValue)
            {
                Expressions.TryGetValue(expression.Value, out face);
            }
            else if (Expressions.Count > 0)
            {
                face = Expressions.Values.First();
            }
            if (face != null && !string.IsNullOrWhiteSpace(face.Alias) && (expression.HasValue || parts.Count == 0))
            {
                parts.Add(face.Alias);
            }
            if (parts.Count == 0 && !string.IsNullOrEmpty(name))
            {
                parts.Add(name);
            }
            return string.Join(" · ", parts);
        }
    }

    public sealed class PresetEntry
    {
        public PresetEntry(ulong id, double x, double y, double z, SourceLocation location)
        {
            Id = id;
            X = x;
            Y = y;
            Z = z;
            Location = location;
        }

        public ulong Id { get; }
        public double X { get; }
        public double Y { get; }
        public double Z { get; }
        public SourceLocation Location { get; }
        public string Describe() => string.Create(CultureInfo.InvariantCulture, $"({X}, {Y}, {Z})");
    }

    public sealed class CharacterSetEntry
    {
        public CharacterSetEntry(ulong id, double width, double height, SourceLocation location)
        {
            Id = id;
            Width = width;
            Height = height;
            Location = location;
        }

        public ulong Id { get; }
        public double Width { get; }
        public double Height { get; }
        public SourceLocation Location { get; }
        public string Describe() => string.Create(CultureInfo.InvariantCulture, $"{Width} × {Height}");
    }

    /// <summary>.vwsor을 코어(ScenarioResourceInterface)와 같은 규칙으로 읽는다.</summary>
    public sealed class ResourceCatalog
    {
        private static readonly Dictionary<string, ResourceSection> SectionHeaders = new Dictionary<string, ResourceSection>
        {
            ["#BG"] = ResourceSection.BG,
            ["#CH"] = ResourceSection.CH,
            ["#LineBG"] = ResourceSection.LineBG,
            ["#BranchBG"] = ResourceSection.BranchBG,
            ["#BGM"] = ResourceSection.BGM,
            ["#SFX"] = ResourceSection.SFX,
            ["#PPEFBG"] = ResourceSection.PPEFBG,
            ["#PPEFITEM"] = ResourceSection.PPEFITEM,
            ["#CGEF"] = ResourceSection.CGEF,
            ["#CAMERAEF"] = ResourceSection.CAMERAEF,
            ["#CUSTOMEF"] = ResourceSection.CUSTOMEF,
            ["#PRESET"] = ResourceSection.PRESET,
            ["#POSTPROCESSING"] = ResourceSection.POSTPROCESSING
        };

        public static IEnumerable<string> SectionNames => SectionHeaders.Keys;
        public static readonly string[] CharacterSubSections = { "##CH_DETAIL", "##CH_NAME", "##CH_BASIC" };

        public string FilePath { get; private set; } = string.Empty;
        public Dictionary<ResourceSection, SortedDictionary<ulong, ResourceEntry>> Entries { get; } = new Dictionary<ResourceSection, SortedDictionary<ulong, ResourceEntry>>();
        public SortedDictionary<ulong, CharacterEntry> Characters { get; } = new SortedDictionary<ulong, CharacterEntry>();
        public SortedDictionary<ulong, PresetEntry> Presets { get; } = new SortedDictionary<ulong, PresetEntry>();
        public SortedDictionary<ulong, CharacterSetEntry> CharacterSets { get; } = new SortedDictionary<ulong, CharacterSetEntry>();
        public List<Finding> Findings { get; } = new List<Finding>();

        /// <summary>섹션 머리 줄의 위치 (개요 표시용).</summary>
        public List<(string Header, int Line)> SectionLines { get; } = new List<(string, int)>();

        public ResourceEntry? Find(ResourceSection section, ulong id)
        {
            return Entries.TryGetValue(section, out var table) && table.TryGetValue(id, out ResourceEntry? entry) ? entry : null;
        }

        public IEnumerable<ResourceEntry> All(ResourceSection section)
        {
            return Entries.TryGetValue(section, out var table) ? table.Values : Enumerable.Empty<ResourceEntry>();
        }

        public static ResourceCatalog Parse(string filePath, string text)
        {
            ResourceCatalog catalog = new ResourceCatalog { FilePath = filePath };
            string[] lines = ScenarioDocument.SplitLines(text);

            ResourceSection section = ResourceSection.None;
            string characterSubSection = string.Empty;
            for (int index = 0; index < lines.Length; index++)
            {
                string raw = lines[index];
                string trimmed = raw.Trim();
                int indent = raw.Length - raw.TrimStart().Length;
                if (trimmed.Length == 0 || trimmed.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                if (SectionHeaders.TryGetValue(trimmed, out ResourceSection header))
                {
                    section = header;
                    characterSubSection = string.Empty;
                    catalog.SectionLines.Add((trimmed, index));
                    continue;
                }

                if (section == ResourceSection.CH && CharacterSubSections.Contains(trimmed))
                {
                    characterSubSection = trimmed;
                    continue;
                }

                if (trimmed.StartsWith("#", StringComparison.Ordinal))
                {
                    catalog.Error(index, indent, trimmed.Length, $"알 수 없는 섹션 '{trimmed}'입니다. 사용할 수 있는 섹션: {string.Join(", ", SectionHeaders.Keys)}" +
                        (section == ResourceSection.CH ? $", 그리고 #CH 안에서 {string.Join(", ", CharacterSubSections)}" : string.Empty));
                    continue;
                }

                SourceLocation location = new SourceLocation(filePath, index, indent, trimmed.Length);
                string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                switch (section)
                {
                    case ResourceSection.None:
                        catalog.Error(index, indent, trimmed.Length, "섹션(#BG, #CH ...) 앞에 적은 줄입니다. 코어가 이 파일을 읽지 못합니다.");
                        break;

                    case ResourceSection.CH:
                        catalog.ParseCharacterLine(characterSubSection, raw, trimmed, parts, location);
                        break;

                    case ResourceSection.PRESET:
                        catalog.ParsePreset(raw, parts, location);
                        break;

                    default:
                        catalog.ParseSimpleEntry(section, raw, parts, location);
                        break;
                }
            }

            return catalog;
        }

        private void ParseSimpleEntry(ResourceSection section, string raw, string[] parts, SourceLocation location)
        {
            if (!TryParseId(parts[0], raw, location, out ulong id))
            {
                return;
            }
            if (parts.Length < 2)
            {
                Error(location.Line, location.Start, location.Length, "경로가 없습니다. `번호 경로 [별칭]` 꼴로 적어야 합니다.");
                return;
            }

            string path = parts[1];
            string[] extensions = ExtensionsFor(section);
            if (!CheckPath(path, extensions, raw, location))
            {
                return;
            }

            string alias = string.Join(" ", parts.Skip(2));
            if (!Entries.TryGetValue(section, out var table))
            {
                table = new SortedDictionary<ulong, ResourceEntry>();
                Entries[section] = table;
            }
            if (table.TryGetValue(id, out ResourceEntry? existing))
            {
                int start = raw.IndexOf(parts[0], StringComparison.Ordinal);
                Error(location.Line, start, parts[0].Length, $"#{section}에 번호 {parts[0]}가 이미 있습니다 ({existing.Location.Line + 1}번째 줄). 코어가 이 파일을 읽지 못합니다.");
                return;
            }
            table[id] = new ResourceEntry(section, id, path, alias, location);
        }

        private void ParseCharacterLine(string subSection, string raw, string trimmed, string[] parts, SourceLocation location)
        {
            switch (subSection)
            {
                case "##CH_DETAIL":
                    {
                        // CHSet_1 (1619/2311)
                        string[] head = parts[0].Split('_');
                        if (head.Length < 2 || !ulong.TryParse(head[1], NumberStyles.None, CultureInfo.InvariantCulture, out ulong setId))
                        {
                            Error(location.Line, location.Start, parts[0].Length, "`CHSet_번호 (가로/세로)` 꼴로 적어야 합니다.");
                            return;
                        }
                        if (parts.Length < 2 || !TryParseVector(parts[1], 2, out double[] size))
                        {
                            Error(location.Line, location.Start, location.Length, "크기는 `(가로/세로)` 꼴의 숫자로 적어야 합니다. 예: CHSet_1 (1619/2311)");
                            return;
                        }
                        if (CharacterSets.ContainsKey(setId))
                        {
                            Error(location.Line, location.Start, parts[0].Length, $"CHSet_{setId}가 이미 있습니다. 코어가 이 파일을 읽지 못합니다.");
                            return;
                        }
                        CharacterSets[setId] = new CharacterSetEntry(setId, size[0], size[1], location);
                    }
                    break;

                case "##CH_NAME":
                    {
                        // CH_00 !LA_KO "하늘" !LA_EN "Sky"
                        string[] head = parts[0].Split('_');
                        if (head.Length < 2 || head[0] != "CH" || !ulong.TryParse(head[1], NumberStyles.None, CultureInfo.InvariantCulture, out ulong characterId))
                        {
                            Error(location.Line, location.Start, parts[0].Length, "`CH_번호 !LA_KO \"이름\"` 꼴로 적어야 합니다.");
                            return;
                        }

                        CharacterEntry character = GetCharacter(characterId);
                        if (character.NameLocation != null)
                        {
                            Error(location.Line, location.Start, parts[0].Length, $"CH_{head[1]}의 이름이 이미 있습니다 ({character.NameLocation.Line + 1}번째 줄). 코어가 이 파일을 읽지 못합니다.");
                            return;
                        }
                        character.NameLocation = location;

                        List<Token> tokens = ScenarioDocument.SplitTokens(raw, location.Line);
                        for (int index = 1; index < tokens.Count; index++)
                        {
                            Token token = tokens[index];
                            if (!token.Value.StartsWith("!LA_", StringComparison.Ordinal))
                            {
                                continue;
                            }
                            string language = token.Value.Substring(1);
                            string name = index + 1 < tokens.Count ? tokens[index + 1].Value.Trim('"') : string.Empty;
                            if (!character.Names.ContainsKey(language))
                            {
                                character.Names[language] = name;
                            }
                            else
                            {
                                Error(location.Line, token.Start, token.Length, $"{language} 이름을 두 번 적었습니다. 코어가 이 파일을 읽지 못합니다.");
                            }
                        }
                        if (character.Names.Count == 0)
                        {
                            Error(location.Line, location.Start, location.Length, "이름이 없습니다. 적어도 `!LA_KO \"이름\"` 하나는 있어야 합니다.");
                        }
                    }
                    break;

                case "##CH_BASIC":
                    {
                        // 00 01 MainGame/Character/.../X.prefab 별칭
                        if (!TryParseId(parts[0], raw, location, out ulong characterId))
                        {
                            return;
                        }
                        if (parts.Length < 3)
                        {
                            Error(location.Line, location.Start, location.Length, "`캐릭터번호 표정번호 경로 [별칭]` 꼴로 적어야 합니다. 그림이 없으면 경로에 None.");
                            return;
                        }
                        int expressionStart = raw.IndexOf(parts[1], raw.IndexOf(parts[0], StringComparison.Ordinal) + parts[0].Length, StringComparison.Ordinal);
                        if (!ulong.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out ulong expression))
                        {
                            Error(location.Line, expressionStart, parts[1].Length, $"표정 번호 '{parts[1]}'가 숫자가 아닙니다.");
                            return;
                        }

                        string path = parts[2];
                        if (path != "None")
                        {
                            string[] extensions = VisualWaveSpec.ImageExtensions.Concat(VisualWaveSpec.PrefabExtensions).ToArray();
                            if (!CheckPath(path, extensions, raw, location))
                            {
                                return;
                            }
                        }

                        CharacterEntry character = GetCharacter(characterId);
                        if (character.Expressions.TryGetValue(expression, out ResourceEntry? existing))
                        {
                            Error(location.Line, location.Start, expressionStart + parts[1].Length - location.Start,
                                $"캐릭터 {parts[0]}의 표정 {parts[1]}이 이미 있습니다 ({existing.Location.Line + 1}번째 줄). 코어가 이 파일을 읽지 못합니다.");
                            return;
                        }
                        character.Expressions[expression] = new ResourceEntry(ResourceSection.CH, expression, path, string.Join(" ", parts.Skip(3)), location);
                    }
                    break;

                default:
                    Error(location.Line, location.Start, location.Length, "#CH 안에서는 먼저 ##CH_DETAIL, ##CH_NAME, ##CH_BASIC 중 하나를 적어야 합니다.");
                    break;
            }
        }

        private void ParsePreset(string raw, string[] parts, SourceLocation location)
        {
            if (!TryParseId(parts[0], raw, location, out ulong id))
            {
                return;
            }
            if (parts.Length < 2 || !TryParseVector(parts[1], 3, out double[] position))
            {
                Error(location.Line, location.Start, location.Length, "위치는 `(x/y/z)` 꼴의 숫자로 적어야 합니다. 예: 13 (0.0/-4.25/0.0)");
                return;
            }
            if (Presets.ContainsKey(id))
            {
                Error(location.Line, location.Start, parts[0].Length, $"프리셋 {parts[0]}이 이미 있습니다. 코어가 이 파일을 읽지 못합니다.");
                return;
            }
            Presets[id] = new PresetEntry(id, position[0], position[1], position[2], location);
        }

        private CharacterEntry GetCharacter(ulong id)
        {
            if (!Characters.TryGetValue(id, out CharacterEntry? character))
            {
                character = new CharacterEntry(id);
                Characters[id] = character;
            }
            return character;
        }

        private bool TryParseId(string part, string raw, SourceLocation location, out ulong id)
        {
            if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < 0)
            {
                id = 0;
                Error(location.Line, location.Start, part.Length, $"번호 '{part}'가 숫자가 아닙니다. 줄은 번호로 시작해야 합니다.");
                return false;
            }
            id = (ulong)value;
            return true;
        }

        private bool CheckPath(string path, string[] extensions, string raw, SourceLocation location)
        {
            int start = raw.IndexOf(path, StringComparison.Ordinal);
            string extension = System.IO.Path.GetExtension(path);
            if (string.IsNullOrEmpty(extension))
            {
                Error(location.Line, start, path.Length, $"경로에 확장자가 없습니다. 쓸 수 있는 확장자: {string.Join(" ", extensions)}");
                return false;
            }
            if (!extensions.Contains(extension))
            {
                bool bisCaseOnly = extensions.Contains(extension.ToLowerInvariant());
                Error(location.Line, start, path.Length, bisCaseOnly
                    ? $"확장자 '{extension}'는 소문자로 적어야 합니다. 코어는 대소문자를 구분합니다."
                    : $"이 섹션에서 쓸 수 없는 확장자 '{extension}'입니다. 쓸 수 있는 확장자: {string.Join(" ", extensions)}");
                return false;
            }
            if (path.IndexOfAny(System.IO.Path.GetInvalidPathChars()) >= 0)
            {
                Error(location.Line, start, path.Length, "경로에 쓸 수 없는 글자가 있습니다.");
                return false;
            }
            return true;
        }

        private static bool TryParseVector(string text, int count, out double[] values)
        {
            values = Array.Empty<double>();
            string inner = text.Replace("(", string.Empty).Replace(")", string.Empty);
            string[] pieces = inner.Split('/');
            if (pieces.Length < count)
            {
                return false;
            }
            values = new double[count];
            for (int index = 0; index < count; index++)
            {
                if (!double.TryParse(pieces[index], NumberStyles.Float, CultureInfo.InvariantCulture, out values[index]))
                {
                    return false;
                }
            }
            return true;
        }

        public static string[] ExtensionsFor(ResourceSection section)
        {
            switch (section)
            {
                case ResourceSection.BG:
                case ResourceSection.CGEF:
                    return VisualWaveSpec.ImageExtensions.Concat(VisualWaveSpec.VideoExtensions).ToArray();
                case ResourceSection.BGM:
                case ResourceSection.SFX:
                    return VisualWaveSpec.AudioExtensions;
                case ResourceSection.PPEFBG:
                case ResourceSection.PPEFITEM:
                    return VisualWaveSpec.ImageExtensions;
                default:
                    return VisualWaveSpec.PrefabExtensions;
            }
        }

        private void Error(int line, int start, int length, string message)
        {
            Findings.Add(new Finding(line, start, length, Severity.Error, message));
        }
    }

    public sealed class GlobalVariableEntry
    {
        public GlobalVariableEntry(string name, string type, string initialValue, SourceLocation location)
        {
            Name = name;
            Type = type;
            InitialValue = initialValue;
            Location = location;
        }

        public string Name { get; }
        /// <summary>Int, RealNumber, String, Bool.</summary>
        public string Type { get; }
        public string InitialValue { get; }
        public SourceLocation Location { get; }
    }

    /// <summary>.vwsmr (#GlobalVariable, #Language)을 코어(SystemResourceInterface)와 같은 규칙으로 읽는다.</summary>
    public sealed class SystemCatalog
    {
        public static readonly string[] Types = { "Int", "RealNumber", "String", "Bool" };

        public string FilePath { get; private set; } = string.Empty;
        public Dictionary<string, GlobalVariableEntry> Variables { get; } = new Dictionary<string, GlobalVariableEntry>();
        public Dictionary<string, SourceLocation> Languages { get; } = new Dictionary<string, SourceLocation>();
        public List<Finding> Findings { get; } = new List<Finding>();
        public List<(string Header, int Line)> SectionLines { get; } = new List<(string, int)>();

        public static SystemCatalog Parse(string filePath, string text)
        {
            SystemCatalog catalog = new SystemCatalog { FilePath = filePath };
            string[] lines = ScenarioDocument.SplitLines(text);
            string section = string.Empty;
            for (int index = 0; index < lines.Length; index++)
            {
                string raw = lines[index];
                string trimmed = raw.Trim();
                int indent = raw.Length - raw.TrimStart().Length;
                if (trimmed.Length == 0 || trimmed.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                if (trimmed == "#GlobalVariable" || trimmed == "#Language")
                {
                    section = trimmed;
                    catalog.SectionLines.Add((trimmed, index));
                    continue;
                }

                SourceLocation location = new SourceLocation(filePath, index, indent, trimmed.Length);
                switch (section)
                {
                    case "#GlobalVariable":
                        catalog.ParseVariable(raw, trimmed, location);
                        break;

                    case "#Language":
                        if (!trimmed.StartsWith("LA", StringComparison.Ordinal))
                        {
                            catalog.Error(location, "언어는 LA로 시작해야 합니다. 예: LA_KO");
                        }
                        else if (catalog.Languages.ContainsKey(trimmed))
                        {
                            catalog.Error(location, $"{trimmed}가 이미 있습니다. 코어가 이 파일을 읽지 못합니다.");
                        }
                        else
                        {
                            catalog.Languages[trimmed] = location;
                        }
                        break;

                    default:
                        catalog.Error(location, trimmed.StartsWith("#", StringComparison.Ordinal)
                            ? $"알 수 없는 섹션 '{trimmed}'입니다. #GlobalVariable 또는 #Language를 쓸 수 있습니다."
                            : "섹션(#GlobalVariable, #Language) 앞에 적은 줄입니다. 코어가 이 파일을 읽지 못합니다.");
                        break;
                }
            }
            return catalog;
        }

        private void ParseVariable(string raw, string trimmed, SourceLocation location)
        {
            // 코어는 공백 하나로만 나눈다: 이름 !Type_X "값"
            string[] parts = trimmed.Split(' ');
            if (parts.Length < 3)
            {
                Error(location, "`이름 !Type_Int \"값\"` 꼴로 적어야 합니다. 이름, 타입, 값은 공백 한 칸씩으로 나눕니다.");
                return;
            }

            string type = parts[1].StartsWith("!Type_", StringComparison.Ordinal) ? parts[1].Substring(6) : string.Empty;
            string value = parts[2].Replace("\"", string.Empty);
            bool bisValid;
            switch (type)
            {
                case "Int":
                    bisValid = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
                    break;
                case "RealNumber":
                    bisValid = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
                    break;
                case "String":
                    bisValid = true;
                    break;
                case "Bool":
                    bisValid = bool.TryParse(value, out _);
                    break;
                default:
                    Error(new SourceLocation(location.FilePath, location.Line, raw.IndexOf(parts[1], StringComparison.Ordinal), parts[1].Length),
                        $"알 수 없는 타입 '{parts[1]}'입니다. !Type_Int, !Type_RealNumber, !Type_String, !Type_Bool 중 하나를 씁니다.");
                    return;
            }
            if (!bisValid)
            {
                Error(location, $"초기값 '{parts[2]}'를 {type}로 읽을 수 없습니다.");
                return;
            }
            if (type == "String" && parts.Length > 3)
            {
                Findings.Add(new Finding(location.Line, location.Start, location.Length, Severity.Warning,
                    "코어는 공백으로 나눈 세 번째 조각까지만 읽습니다. 문자열 초기값에 공백이 있으면 첫 단어만 들어갑니다."));
            }
            if (Variables.ContainsKey(parts[0]))
            {
                Error(location, $"변수 {parts[0]}이 이미 있습니다. 코어가 이 파일을 읽지 못합니다.");
                return;
            }
            Variables[parts[0]] = new GlobalVariableEntry(parts[0], type, value, location);
        }

        private void Error(SourceLocation location, string message)
        {
            Findings.Add(new Finding(location.Line, location.Start, location.Length, Severity.Error, message));
        }
    }
}
