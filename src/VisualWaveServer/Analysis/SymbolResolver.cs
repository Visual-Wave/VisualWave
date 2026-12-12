using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using VisualWaveServer.Syntax;
using VisualWaveServer.Workspace;

namespace VisualWaveServer.Analysis
{
    public enum SymbolKind
    {
        Resource,
        Character,
        Face,
        Preset,
        CharacterSet,
        Scene,
        Language,
        Variable
    }

    /// <summary>토큰이 가리키는 것. Key가 같으면 같은 대상이다.</summary>
    public sealed class SymbolRef
    {
        public SymbolKind Kind { get; init; }
        public ResourceSection Section { get; init; }
        public ulong Id { get; init; }
        public ulong? SubId { get; init; }
        public SceneKey Scene { get; init; }
        public string Name { get; init; } = string.Empty;

        public string Key => Kind switch
        {
            SymbolKind.Resource => $"{Section}:{Id}",
            SymbolKind.Character => $"CHAR:{Id}",
            SymbolKind.Face => $"FACE:{Id}:{SubId}",
            SymbolKind.Preset => $"PS:{Id}",
            SymbolKind.CharacterSet => $"SZ:{Id}",
            SymbolKind.Scene => $"SCENE:{Scene}",
            SymbolKind.Language => $"LA:{Name}",
            SymbolKind.Variable => $"GV:{Name}",
            _ => string.Empty
        };

        /// <summary>참조 찾기에서 이 대상을 쓴 것으로 볼지. 캐릭터는 그 캐릭터의 모든 표정 사용을 포함한다.</summary>
        public bool Covers(SymbolRef other)
        {
            if (Key == other.Key)
            {
                return true;
            }
            return Kind == SymbolKind.Character && other.Kind == SymbolKind.Face && other.Id == Id;
        }
    }

    public static class SymbolResolver
    {
        private static readonly Regex VariableInCondition = new Regex(@"!GV_([^\s\]""]+)");

        public static ResourceSection SectionOf(CommandKind kind) => kind switch
        {
            CommandKind.Background => ResourceSection.BG,
            CommandKind.CGEffect => ResourceSection.CGEF,
            CommandKind.BGM => ResourceSection.BGM,
            CommandKind.SFX => ResourceSection.SFX,
            CommandKind.LineBackground => ResourceSection.LineBG,
            CommandKind.BranchBackground => ResourceSection.BranchBG,
            CommandKind.CustomEffect => ResourceSection.CUSTOMEF,
            CommandKind.CameraEffect => ResourceSection.CAMERAEF,
            CommandKind.PropEffect => ResourceSection.PPEFBG,
            _ => ResourceSection.None
        };

        public static string SectionTitle(ResourceSection section) => section switch
        {
            ResourceSection.BG => "배경",
            ResourceSection.CH => "캐릭터",
            ResourceSection.LineBG => "대사창",
            ResourceSection.BranchBG => "선택지 창",
            ResourceSection.BGM => "배경음",
            ResourceSection.SFX => "효과음",
            ResourceSection.PPEFBG => "프롭 연출 배경",
            ResourceSection.PPEFITEM => "프롭 연출 아이템",
            ResourceSection.CGEF => "CG",
            ResourceSection.CAMERAEF => "카메라 연출",
            ResourceSection.CUSTOMEF => "장면 전환 연출",
            ResourceSection.PRESET => "위치 프리셋",
            ResourceSection.POSTPROCESSING => "후처리",
            _ => section.ToString()
        };

        /// <summary>시나리오의 토큰이 가리키는 대상. 아무것도 가리키지 않으면 null.</summary>
        public static SymbolRef? Resolve(ScenarioCommand command, Token token)
        {
            switch (token.Kind)
            {
                case TokenKind.Head:
                case TokenKind.Number:
                    return ResolveHead(command);

                case TokenKind.Option:
                    {
                        string value = token.Value.Substring(1);
                        if (value.StartsWith("PS_", StringComparison.Ordinal) && TryNumber(value.Substring(3), out ulong preset))
                        {
                            return new SymbolRef { Kind = SymbolKind.Preset, Id = preset };
                        }
                        if (value.StartsWith("SZ_", StringComparison.Ordinal) && TryNumber(value.Substring(3), out ulong size))
                        {
                            return new SymbolRef { Kind = SymbolKind.CharacterSet, Id = size };
                        }
                        if (value.StartsWith("JMP_", StringComparison.Ordinal) && SceneKey.TryParse(value.Substring(4), out SceneKey scene, out _))
                        {
                            return new SymbolRef { Kind = SymbolKind.Scene, Scene = scene };
                        }
                        if (value.StartsWith("CD_", StringComparison.Ordinal))
                        {
                            Match match = VariableInCondition.Match(value);
                            if (match.Success)
                            {
                                return new SymbolRef { Kind = SymbolKind.Variable, Name = match.Groups[1].Value };
                            }
                        }
                        return null;
                    }

                case TokenKind.LanguageTag:
                    return new SymbolRef { Kind = SymbolKind.Language, Name = token.Value.Substring(1) };

                case TokenKind.GlobalVariable:
                    {
                        string name = VariableName(token.Value);
                        return name.Length > 0 ? new SymbolRef { Kind = SymbolKind.Variable, Name = name } : null;
                    }

                case TokenKind.CustomInput:
                    if (command.Kind == CommandKind.LineBackground && command.GetHeadNumbers() is { Count: > 0 } ids && ids[0] == 1
                        && TryNumber(token.Value, out ulong character))
                    {
                        return new SymbolRef { Kind = SymbolKind.Character, Id = character };
                    }
                    return null;

                default:
                    return null;
            }
        }

        private static SymbolRef? ResolveHead(ScenarioCommand command)
        {
            if (command.Kind == CommandKind.SceneStart || command.Kind == CommandKind.Jump)
            {
                return SceneKey.TryParse(command.SceneText, out SceneKey scene, out _) ? new SymbolRef { Kind = SymbolKind.Scene, Scene = scene } : null;
            }
            if (command.Kind == CommandKind.GlobalVariable)
            {
                string name = VariableName(command.Head.Value);
                return name.Length > 0 ? new SymbolRef { Kind = SymbolKind.Variable, Name = name } : null;
            }

            List<ulong>? numbers = command.GetHeadNumbers();
            if (numbers == null || numbers.Count == 0)
            {
                return null;
            }

            switch (command.Kind)
            {
                case CommandKind.Character:
                    return new SymbolRef { Kind = SymbolKind.Face, Id = numbers[0], SubId = numbers.Count > 1 ? numbers[1] : 0 };
                case CommandKind.Line:
                    return numbers.Count > 1
                        ? new SymbolRef { Kind = SymbolKind.Face, Id = numbers[0], SubId = numbers[1] }
                        : new SymbolRef { Kind = SymbolKind.Character, Id = numbers[0] };
                case CommandKind.DeleteCharacter:
                    return new SymbolRef { Kind = SymbolKind.Character, Id = numbers[0] };
                default:
                    ResourceSection section = SectionOf(command.Kind);
                    return section == ResourceSection.None ? null : new SymbolRef { Kind = SymbolKind.Resource, Section = section, Id = numbers[0] };
            }
        }

        /// <summary>!GV_이름_Set_"값"의 이름. 코어처럼 첫 밑줄까지.</summary>
        public static string VariableName(string token)
        {
            string body = token.StartsWith("!GV_", StringComparison.Ordinal) ? token.Substring(4) : token;
            int end = body.IndexOfAny(new[] { '_', ' ', '"', ']' });
            return end < 0 ? body : body.Substring(0, end);
        }

        public static bool TryNumber(string text, out ulong value)
        {
            return ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>대상이 정의된 곳.</summary>
        public static SourceLocation? Definition(ProjectSnapshot snapshot, SymbolRef symbol)
        {
            ResourceCatalog? resource = snapshot.Resource;
            SystemCatalog? system = snapshot.System;
            switch (symbol.Kind)
            {
                case SymbolKind.Resource:
                    return resource?.Find(symbol.Section, symbol.Id)?.Location;
                case SymbolKind.Character:
                    if (resource != null && resource.Characters.TryGetValue(symbol.Id, out CharacterEntry? character))
                    {
                        return character.NameLocation ?? character.Expressions.Values.FirstOrDefault()?.Location;
                    }
                    return null;
                case SymbolKind.Face:
                    if (resource != null && resource.Characters.TryGetValue(symbol.Id, out CharacterEntry? owner)
                        && owner.Expressions.TryGetValue(symbol.SubId ?? 0, out ResourceEntry? face))
                    {
                        return face.Location;
                    }
                    return null;
                case SymbolKind.Preset:
                    return resource != null && resource.Presets.TryGetValue(symbol.Id, out PresetEntry? preset) ? preset.Location : null;
                case SymbolKind.CharacterSet:
                    return resource != null && resource.CharacterSets.TryGetValue(symbol.Id, out CharacterSetEntry? set) ? set.Location : null;
                case SymbolKind.Scene:
                    if (snapshot.SceneIndex.TryGetValue(symbol.Scene, out var scenes))
                    {
                        var (path, command) = scenes[0];
                        return new SourceLocation(path, command.Head.Line, command.Head.Start, command.Head.Length);
                    }
                    return null;
                case SymbolKind.Language:
                    return system != null && system.Languages.TryGetValue(symbol.Name, out SourceLocation? language) ? language : null;
                case SymbolKind.Variable:
                    return system != null && system.Variables.TryGetValue(symbol.Name, out GlobalVariableEntry? variable) ? variable.Location : null;
                default:
                    return null;
            }
        }

        /// <summary>리소스 파일의 그 줄이 정의하는 대상 (참조 찾기를 리소스 파일에서 시작할 때).</summary>
        public static SymbolRef? DeclaredAt(ProjectSnapshot snapshot, string path, int line)
        {
            ResourceCatalog? resource = snapshot.Resource;
            if (resource != null && string.Equals(resource.FilePath, path, StringComparison.OrdinalIgnoreCase))
            {
                foreach (var table in resource.Entries)
                {
                    foreach (ResourceEntry entry in table.Value.Values)
                    {
                        if (entry.Location.Line == line)
                        {
                            return new SymbolRef { Kind = SymbolKind.Resource, Section = table.Key, Id = entry.Id };
                        }
                    }
                }
                foreach (CharacterEntry character in resource.Characters.Values)
                {
                    if (character.NameLocation?.Line == line)
                    {
                        return new SymbolRef { Kind = SymbolKind.Character, Id = character.Id };
                    }
                    foreach (ResourceEntry face in character.Expressions.Values)
                    {
                        if (face.Location.Line == line)
                        {
                            return new SymbolRef { Kind = SymbolKind.Face, Id = character.Id, SubId = face.Id };
                        }
                    }
                }
                foreach (PresetEntry preset in resource.Presets.Values)
                {
                    if (preset.Location.Line == line)
                    {
                        return new SymbolRef { Kind = SymbolKind.Preset, Id = preset.Id };
                    }
                }
                foreach (CharacterSetEntry set in resource.CharacterSets.Values)
                {
                    if (set.Location.Line == line)
                    {
                        return new SymbolRef { Kind = SymbolKind.CharacterSet, Id = set.Id };
                    }
                }
            }

            SystemCatalog? system = snapshot.System;
            if (system != null && string.Equals(system.FilePath, path, StringComparison.OrdinalIgnoreCase))
            {
                foreach (GlobalVariableEntry variable in system.Variables.Values)
                {
                    if (variable.Location.Line == line)
                    {
                        return new SymbolRef { Kind = SymbolKind.Variable, Name = variable.Name };
                    }
                }
                foreach (var language in system.Languages)
                {
                    if (language.Value.Line == line)
                    {
                        return new SymbolRef { Kind = SymbolKind.Language, Name = language.Key };
                    }
                }
            }
            return null;
        }

        /// <summary>프로젝트의 모든 시나리오에서 그 대상을 쓴 토큰들.</summary>
        public static IEnumerable<(string Path, Token Token)> FindUses(ProjectSnapshot snapshot, SymbolRef symbol)
        {
            foreach (var pair in snapshot.Scenarios)
            {
                foreach (ScenarioCommand command in pair.Value.Commands)
                {
                    foreach (Token token in command.Tokens)
                    {
                        if (token.Kind == TokenKind.Number && token != command.Tokens.First(t => t.Kind == TokenKind.Number))
                        {
                            continue;
                        }
                        SymbolRef? used = Resolve(command, token);
                        if (used != null && symbol.Covers(used))
                        {
                            yield return (pair.Key, token);
                        }
                    }
                }
            }
        }

        /// <summary>인레이 힌트와 호버에 쓰는 짧은 설명. 모르는 대상이면 null.</summary>
        public static string? Label(ProjectSnapshot snapshot, SymbolRef symbol)
        {
            ResourceCatalog? resource = snapshot.Resource;
            if (resource == null)
            {
                return null;
            }
            switch (symbol.Kind)
            {
                case SymbolKind.Resource:
                    return resource.Find(symbol.Section, symbol.Id)?.DisplayName;
                case SymbolKind.Character:
                    return resource.Characters.TryGetValue(symbol.Id, out CharacterEntry? character) ? character.Describe(null) : null;
                case SymbolKind.Face:
                    return resource.Characters.TryGetValue(symbol.Id, out CharacterEntry? owner) && owner.Expressions.ContainsKey(symbol.SubId ?? 0)
                        ? owner.Describe(symbol.SubId ?? 0)
                        : null;
                case SymbolKind.Preset:
                    return resource.Presets.TryGetValue(symbol.Id, out PresetEntry? preset) ? preset.Describe() : null;
                case SymbolKind.CharacterSet:
                    return resource.CharacterSets.TryGetValue(symbol.Id, out CharacterSetEntry? set) ? set.Describe() : null;
                default:
                    return null;
            }
        }
    }
}
