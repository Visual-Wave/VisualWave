using System.Text.Json;
using VisualWaveServer.Syntax;

namespace VisualWaveServer.Workspace
{
    /// <summary>
    /// 게임마다 추가한 옵션 선언. 스크립트 폴더의 visualwave.project.json에서 읽는다.
    /// <code>{ "options": [ { "command": "Line_", "name": "EF_Shout", "summary": "...", "detail": "..." } ] }</code>
    /// name이 '(' 또는 '_'로 끝나면 그 뒤에 값이 붙는 옵션이다.
    /// </summary>
    public static class ProjectOptions
    {
        public const string FileName = "visualwave.project.json";

        private sealed class Declared
        {
            public string Command { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Summary { get; set; } = string.Empty;
            public string Detail { get; set; } = string.Empty;
        }

        private sealed class Document
        {
            public List<Declared> Options { get; set; } = new List<Declared>();
        }

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        /// <summary>선언 파일을 읽는다. 문제가 있으면 problems에 사람이 읽을 설명을 담는다.</summary>
        public static Dictionary<CommandKind, List<OptionSpec>> Load(string root, out List<string> problems)
        {
            Dictionary<CommandKind, List<OptionSpec>> result = new Dictionary<CommandKind, List<OptionSpec>>();
            problems = new List<string>();
            string path = Path.Combine(root, FileName);
            if (!File.Exists(path))
            {
                return result;
            }

            Document? document;
            try
            {
                document = JsonSerializer.Deserialize<Document>(File.ReadAllText(path), Json);
            }
            catch (Exception exception) when (exception is JsonException || exception is IOException)
            {
                problems.Add($"{FileName}을 읽지 못했습니다: {exception.Message}");
                return result;
            }

            foreach (Declared declared in document?.Options ?? new List<Declared>())
            {
                CommandSpec? command = VisualWaveSpec.Commands.FirstOrDefault(
                    spec => string.Equals(spec.Keyword, declared.Command, StringComparison.Ordinal));
                if (command == null)
                {
                    problems.Add($"{FileName}: 알 수 없는 명령 '{declared.Command}'. 쓸 수 있는 값: "
                        + string.Join(", ", VisualWaveSpec.Commands.Select(spec => spec.Keyword)));
                    continue;
                }
                string name = (declared.Name ?? string.Empty).TrimStart('?');
                if (name.Length == 0)
                {
                    problems.Add($"{FileName}: '{declared.Command}'의 옵션 이름이 비어 있습니다.");
                    continue;
                }
                if (!result.TryGetValue(command.Kind, out List<OptionSpec>? list))
                {
                    list = new List<OptionSpec>();
                    result[command.Kind] = list;
                }
                list.Add(new OptionSpec(name, declared.Summary ?? string.Empty, declared.Detail ?? string.Empty));
            }
            return result;
        }

        /// <summary>그 명령에 쓸 수 있는 옵션 전부: 기본 문법 + 프로젝트 선언.</summary>
        public static IReadOnlyList<OptionSpec> OptionsFor(ProjectSnapshot? snapshot, CommandSpec command)
        {
            if (snapshot == null || !snapshot.DeclaredOptions.TryGetValue(command.Kind, out List<OptionSpec>? declared))
            {
                return command.Options;
            }
            return command.Options.Concat(declared).ToList();
        }

        public static OptionSpec? Find(ProjectSnapshot? snapshot, CommandSpec command, string optionWithoutMark)
        {
            return OptionsFor(snapshot, command).FirstOrDefault(option =>
                option.Name.EndsWith("_", StringComparison.Ordinal) || option.Name.EndsWith("(", StringComparison.Ordinal)
                    ? optionWithoutMark.StartsWith(option.Name, StringComparison.Ordinal)
                    : optionWithoutMark == option.Name);
        }
    }
}
