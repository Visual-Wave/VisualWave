using System.ComponentModel;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VisualWaveServer.Syntax;
using VisualWaveServer.Workspace;

namespace VisualWaveServer.Mcp
{
    public static class McpMode
    {
        public static async Task RunAsync(string? folder)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            builder.Logging.ClearProviders();
            // stdout은 프로토콜 전용이다. 로그는 전부 stderr로 보낸다.
            builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
            builder.Logging.SetMinimumLevel(LogLevel.Warning);
            builder.Services.AddSingleton(new ScriptFolder(folder));
            builder.Services
                .AddMcpServer()
                .WithStdioServerTransport()
                .WithTools<VisualWaveTools>()
                .WithResources<ManualResources>();
            await builder.Build().RunAsync();
        }
    }

    /// <summary>검사와 조회의 기준이 되는 스크립트 폴더.</summary>
    public sealed class ScriptFolder
    {
        private const string UnityDefault = "Assets/StreamingAssets/VisualWaveScript";

        public ScriptFolder(string? requested)
        {
            string current = Directory.GetCurrentDirectory();
            if (!string.IsNullOrWhiteSpace(requested))
            {
                Root = Path.GetFullPath(requested, current);
            }
            else
            {
                string unity = Path.Combine(current, UnityDefault);
                Root = Directory.Exists(unity) ? unity : current;
            }
        }

        public string Root { get; }

        public ProjectSnapshot? Snapshot()
        {
            return Directory.Exists(Root)
                ? VisualWaveProject.For(Path.Combine(Root, "_.vwso"))?.Snapshot()
                : null;
        }

        public ProjectSnapshot Require()
        {
            return Snapshot() ?? throw new McpException(
                $"'{Root}'에서 Visual Wave 프로젝트(.vwsor)를 찾지 못했습니다. 서버를 `--mcp <스크립트 폴더>`로 시작하세요.");
        }
    }

    [McpServerToolType]
    public sealed class VisualWaveTools
    {
        private readonly ScriptFolder m_folder;

        public VisualWaveTools(ScriptFolder folder)
        {
            m_folder = folder;
        }

        [McpServerTool(Name = "list_manual_topics", ReadOnly = true)]
        [Description("Visual Wave manual topics. Start here before writing scripts or handler code.")]
        public string ListManualTopics()
        {
            return string.Join("\n", Manual.Topics.Select(topic => $"- {topic.Id}: {topic.Title}"));
        }

        [McpServerTool(Name = "read_manual", ReadOnly = true)]
        [Description("Reads one manual topic as Markdown. Use list_manual_topics for the ids.")]
        public string ReadManual([Description("Topic id, for example 'handlers'")] string topic)
        {
            return Manual.Find(topic)?.Markdown
                ?? throw new McpException($"'{topic}' 주제가 없습니다. 주제: {string.Join(", ", Manual.Topics.Select(t => t.Id))}");
        }

        [McpServerTool(Name = "search_manual", ReadOnly = true)]
        [Description("Searches the manual and returns matching lines with their topic ids.")]
        public string SearchManual([Description("Text to look for (case-insensitive)")] string query)
        {
            StringBuilder result = new StringBuilder();
            int shown = 0;
            foreach (ManualTopic topic in Manual.Topics)
            {
                string[] lines = topic.Markdown.Split('\n');
                for (int index = 0; index < lines.Length && shown < 40; index++)
                {
                    if (lines[index].Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Append(topic.Id).Append(':').Append(index + 1).Append("  ").AppendLine(lines[index].Trim());
                        shown++;
                    }
                }
            }
            return shown == 0 ? "일치하는 줄이 없습니다." : result.ToString();
        }

        [McpServerTool(Name = "get_syntax", ReadOnly = true)]
        [Description("Script command syntax and options, including options this project declares. Omit command for the command list.")]
        public string GetSyntax([Description("Command keyword such as 'CH_', 'Line_', 'BCH' or 'BG_'")] string? command = null)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return string.Join("\n", VisualWaveSpec.Commands.Select(spec => $"- {spec.Keyword}  {spec.Syntax}  — {spec.Summary}"));
            }
            CommandSpec found = VisualWaveSpec.Commands.FirstOrDefault(spec =>
                    string.Equals(spec.Keyword, command, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(spec.Keyword.TrimEnd('_', '#'), command.TrimEnd('_', '#'), StringComparison.OrdinalIgnoreCase))
                ?? throw new McpException($"'{command}' 명령이 없습니다. 명령: {string.Join(", ", VisualWaveSpec.Commands.Select(spec => spec.Keyword))}");

            StringBuilder result = new StringBuilder();
            result.AppendLine($"{found.Keyword} — {found.Summary}").AppendLine($"문법: {found.Syntax}");
            if (found.Detail.Length > 0)
            {
                result.AppendLine().AppendLine(found.Detail);
            }
            IReadOnlyList<OptionSpec> options = ProjectOptions.OptionsFor(m_folder.Snapshot(), found);
            if (options.Count > 0)
            {
                result.AppendLine().AppendLine("옵션:");
                foreach (OptionSpec option in options)
                {
                    result.AppendLine($"- ?{option.Name}: {option.Summary}" + (option.Detail.Length > 0 ? $" ({option.Detail})" : string.Empty));
                }
            }
            return result.ToString();
        }

        [McpServerTool(Name = "check_scripts", ReadOnly = true)]
        [Description("Validates every .vwso/.vwsor/.vwsmr file. Run this after editing scripts.")]
        public string CheckScripts([Description("Folder to check. Defaults to the project's script folder.")] string? folder = null)
        {
            string target = string.IsNullOrWhiteSpace(folder) ? m_folder.Root : Path.GetFullPath(folder, m_folder.Root);
            return string.Join("\n", Analysis.ProjectCheck.Run(target).Lines);
        }

        [McpServerTool(Name = "list_resources", ReadOnly = true)]
        [Description("Ids usable in scripts: backgrounds, characters and expressions, position and size presets, sounds, windows, global variables.")]
        public string ListResources()
        {
            ProjectSnapshot snapshot = m_folder.Require();
            StringBuilder result = new StringBuilder();
            ResourceCatalog resource = snapshot.Resource ?? throw new McpException(".vwsor 파일이 없습니다.");
            foreach (var section in resource.Entries.Where(pair => pair.Value.Count > 0))
            {
                result.AppendLine($"#{section.Key}");
                foreach (ResourceEntry entry in section.Value.Values)
                {
                    result.AppendLine($"  {entry.Id:00}  {entry.DisplayName}  ({entry.Path})");
                }
            }
            result.AppendLine("#CH");
            foreach (CharacterEntry character in resource.Characters.Values)
            {
                result.AppendLine($"  {character.Id:00}  {character.DisplayName}  표정: "
                    + string.Join(", ", character.Expressions.Select(e => $"{e.Key:00} {e.Value.DisplayName}")));
            }
            result.AppendLine("#PRESET (?PS_)");
            foreach (PresetEntry preset in resource.Presets.Values)
            {
                result.AppendLine($"  {preset.Id:00}  {preset.Describe()}");
            }
            result.AppendLine("##CH_DETAIL (?SZ_)");
            foreach (CharacterSetEntry set in resource.CharacterSets.Values)
            {
                result.AppendLine($"  {set.Id}  {set.Describe()}");
            }
            if (snapshot.System != null)
            {
                result.AppendLine("#GlobalVariable");
                foreach (string name in snapshot.System.Variables.Keys)
                {
                    result.AppendLine($"  {name}");
                }
                result.AppendLine("#Language: " + string.Join(", ", snapshot.System.Languages.Keys));
            }
            return result.ToString();
        }

        [McpServerTool(Name = "list_scenes", ReadOnly = true)]
        [Description("Every scene (SS#) with its file and first line of dialogue.")]
        public string ListScenes()
        {
            ProjectSnapshot snapshot = m_folder.Require();
            if (snapshot.SceneIndex.Count == 0)
            {
                return "장면이 없습니다.";
            }
            return string.Join("\n", snapshot.SceneIndex.OrderBy(pair => pair.Key.ToString(), StringComparer.Ordinal).Select(pair =>
                $"- {pair.Key}  ({Path.GetRelativePath(m_folder.Root, pair.Value[0].Path)}:{pair.Value[0].Command.FirstLine + 1})  {snapshot.FirstLineOf(pair.Key)}"));
        }
    }

    [McpServerResourceType]
    public sealed class ManualResources
    {
        [McpServerResource(UriTemplate = "visualwave://manual/{topic}", Name = "Visual Wave manual", MimeType = "text/markdown")]
        [Description("One manual topic as Markdown")]
        public static string Read(string topic)
        {
            return Manual.Find(topic)?.Markdown ?? throw new McpException($"'{topic}' 주제가 없습니다.");
        }
    }

    public sealed record ManualTopic(string Id, string Title, string Markdown);

    /// <summary>docs/manual의 Markdown. 빌드할 때 서버에 함께 담긴다 (웹 문서와 같은 원본).</summary>
    public static class Manual
    {
        private const string Prefix = "manual/";

        public static IReadOnlyList<ManualTopic> Topics { get; } = Load();

        public static ManualTopic? Find(string id) =>
            Topics.FirstOrDefault(topic => string.Equals(topic.Id, id, StringComparison.OrdinalIgnoreCase));

        private static List<ManualTopic> Load()
        {
            var assembly = typeof(Manual).Assembly;
            List<ManualTopic> topics = new List<ManualTopic>();
            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix, StringComparison.Ordinal)).OrderBy(n => n, StringComparer.Ordinal))
            {
                using StreamReader reader = new StreamReader(assembly.GetManifestResourceStream(name)!, Encoding.UTF8);
                string markdown = reader.ReadToEnd().Replace("\r\n", "\n");
                // 파일 이름 "02-characters.md" -> 주제 "characters"
                string id = Path.GetFileNameWithoutExtension(name.Substring(Prefix.Length));
                int dash = id.IndexOf('-');
                if (dash > 0 && id.Substring(0, dash).All(char.IsDigit))
                {
                    id = id.Substring(dash + 1);
                }
                string title = markdown.Split('\n').FirstOrDefault(line => line.StartsWith("# ", StringComparison.Ordinal))?.Substring(2).Trim() ?? id;
                topics.Add(new ManualTopic(id, title, markdown));
            }
            return topics;
        }
    }
}
