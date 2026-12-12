using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using VisualWaveServer.Syntax;

namespace VisualWaveServer.Workspace
{
    /// <summary>편집기에 열려 있는 문서의 내용. 저장 전이라도 디스크보다 이쪽을 먼저 본다.</summary>
    public static class DocumentStore
    {
        private static readonly ConcurrentDictionary<string, string> s_texts = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static void Update(string path, string text) => s_texts[Normalize(path)] = text;
        public static void Remove(string path) => s_texts.TryRemove(Normalize(path), out _);
        public static string? Get(string path) => s_texts.TryGetValue(Normalize(path), out string? text) ? text : null;
        public static IEnumerable<string> OpenPaths => s_texts.Keys.ToList();

        public static string Normalize(string path) => Path.GetFullPath(path);

        /// <summary>열려 있으면 편집 중인 내용, 아니면 디스크의 내용.</summary>
        public static string? Read(string path)
        {
            string? text = Get(path);
            if (text != null)
            {
                return text;
            }
            try
            {
                return File.ReadAllText(path);
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// .vwsor이 있는 폴더를 뿌리로 하는 Visual Wave 프로젝트 하나. 리소스, 시스템 리소스, 그 아래 모든 시나리오를 안다.
    /// 파일은 바뀐 것만 다시 읽는다.
    /// </summary>
    public sealed class VisualWaveProject
    {
        private static readonly ConcurrentDictionary<string, VisualWaveProject> s_projects = new ConcurrentDictionary<string, VisualWaveProject>(StringComparer.OrdinalIgnoreCase);

        private readonly object m_lock = new object();
        private readonly Dictionary<string, (string Stamp, ScenarioDocument Document)> m_scenarios = new Dictionary<string, (string, ScenarioDocument)>(StringComparer.OrdinalIgnoreCase);
        private (string Path, string Stamp, ResourceCatalog Catalog)? m_resource;
        private (string Path, string Stamp, SystemCatalog Catalog)? m_system;
        private List<string> m_resourceFolders = new List<string>();
        private DateTime m_resourceFoldersReadAt = DateTime.MinValue;

        private VisualWaveProject(string root)
        {
            Root = root;
        }

        public string Root { get; }

        /// <summary>그 파일이 속한 프로젝트. 위로 올라가며 .vwsor이 있는 첫 폴더를 찾는다.</summary>
        public static VisualWaveProject? For(string filePath)
        {
            string? directory = Path.GetDirectoryName(DocumentStore.Normalize(filePath));
            string? found = null;
            string? fallback = null;
            for (string? current = directory; current != null; current = Path.GetDirectoryName(current))
            {
                try
                {
                    if (Directory.EnumerateFiles(current, "*.vwsor", SearchOption.TopDirectoryOnly).Any())
                    {
                        found = current;
                        break;
                    }
                    if (fallback == null && Directory.EnumerateFiles(current, "*.vwsmr", SearchOption.TopDirectoryOnly).Any())
                    {
                        fallback = current;
                    }
                }
                catch
                {
                    break;
                }
            }

            string? root = found ?? fallback;
            if (root == null)
            {
                return null;
            }
            return s_projects.GetOrAdd(root, key => new VisualWaveProject(key));
        }

        /// <summary>지금 디스크와 편집기 상태로 다시 맞춘 스냅샷.</summary>
        public ProjectSnapshot Snapshot()
        {
            lock (m_lock)
            {
                List<string> scenarioFiles = SafeFind("*.vwso");
                List<string> resourceFiles = SafeFind("*.vwsor");
                List<string> systemFiles = SafeFind("*.vwsmr");

                // 열려 있지만 아직 저장하지 않은 새 파일도 넣는다.
                foreach (string open in DocumentStore.OpenPaths)
                {
                    if (open.StartsWith(Root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                        && open.EndsWith(".vwso", StringComparison.OrdinalIgnoreCase)
                        && !scenarioFiles.Contains(open, StringComparer.OrdinalIgnoreCase))
                    {
                        scenarioFiles.Add(open);
                    }
                }

                ResourceCatalog? resource = null;
                if (resourceFiles.Count > 0)
                {
                    string path = resourceFiles.FirstOrDefault(file => string.Equals(Path.GetDirectoryName(file), Root, StringComparison.OrdinalIgnoreCase)) ?? resourceFiles[0];
                    string stamp = StampOf(path);
                    if (m_resource == null || m_resource.Value.Path != path || m_resource.Value.Stamp != stamp)
                    {
                        m_resource = (path, stamp, ResourceCatalog.Parse(path, DocumentStore.Read(path) ?? string.Empty));
                    }
                    resource = m_resource.Value.Catalog;
                }

                SystemCatalog? system = null;
                if (systemFiles.Count > 0)
                {
                    string path = systemFiles.FirstOrDefault(file => string.Equals(Path.GetDirectoryName(file), Root, StringComparison.OrdinalIgnoreCase)) ?? systemFiles[0];
                    string stamp = StampOf(path);
                    if (m_system == null || m_system.Value.Path != path || m_system.Value.Stamp != stamp)
                    {
                        m_system = (path, stamp, SystemCatalog.Parse(path, DocumentStore.Read(path) ?? string.Empty));
                    }
                    system = m_system.Value.Catalog;
                }

                Dictionary<string, ScenarioDocument> scenarios = new Dictionary<string, ScenarioDocument>(StringComparer.OrdinalIgnoreCase);
                foreach (string path in scenarioFiles)
                {
                    string stamp = StampOf(path);
                    if (!m_scenarios.TryGetValue(path, out var cached) || cached.Stamp != stamp)
                    {
                        cached = (stamp, ScenarioDocument.Parse(DocumentStore.Read(path) ?? string.Empty));
                        m_scenarios[path] = cached;
                    }
                    scenarios[path] = cached.Document;
                }
                foreach (string gone in m_scenarios.Keys.Where(key => !scenarios.ContainsKey(key)).ToList())
                {
                    m_scenarios.Remove(gone);
                }

                return new ProjectSnapshot(this, resource, system, scenarios, resourceFiles, systemFiles, GetResourceFolders());
            }
        }

        private List<string> SafeFind(string pattern)
        {
            try
            {
                string extension = pattern.Substring(1);
                return Directory.EnumerateFiles(Root, pattern, SearchOption.AllDirectories)
                    .Where(file => string.Equals(Path.GetExtension(file), extension, StringComparison.OrdinalIgnoreCase))
                    .Select(DocumentStore.Normalize)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        private static string StampOf(string path)
        {
            string? open = DocumentStore.Get(path);
            if (open != null)
            {
                return "open:" + open.Length + ":" + open.GetHashCode();
            }
            try
            {
                FileInfo info = new FileInfo(path);
                return "disk:" + info.LastWriteTimeUtc.Ticks + ":" + info.Length;
            }
            catch
            {
                return "missing";
            }
        }

        /// <summary>
        /// 프로젝트가 Unity의 Assets 아래에 있으면, 리소스 경로를 찾을 Resources 폴더들. 1분마다 다시 찾는다.
        /// </summary>
        private List<string> GetResourceFolders()
        {
            if ((DateTime.UtcNow - m_resourceFoldersReadAt).TotalSeconds < 60)
            {
                return m_resourceFolders;
            }
            m_resourceFoldersReadAt = DateTime.UtcNow;

            string? assets = null;
            for (string? current = Root; current != null; current = Path.GetDirectoryName(current))
            {
                if (string.Equals(Path.GetFileName(current), "Assets", StringComparison.OrdinalIgnoreCase))
                {
                    assets = current;
                    break;
                }
            }

            List<string> folders = new List<string>();
            if (assets != null)
            {
                try
                {
                    folders.AddRange(Directory.EnumerateDirectories(assets, "Resources", SearchOption.AllDirectories));
                }
                catch
                {
                }
            }
            m_resourceFolders = folders;
            return folders;
        }
    }

    /// <summary>한 시점의 프로젝트 내용. 요청 하나를 처리하는 동안 바뀌지 않는다.</summary>
    public sealed class ProjectSnapshot
    {
        public ProjectSnapshot(VisualWaveProject project, ResourceCatalog? resource, SystemCatalog? system,
            Dictionary<string, ScenarioDocument> scenarios, List<string> resourceFiles, List<string> systemFiles, List<string> resourceFolders)
        {
            Project = project;
            Resource = resource;
            System = system;
            Scenarios = scenarios;
            ResourceFiles = resourceFiles;
            SystemFiles = systemFiles;
            ResourceFolders = resourceFolders;
            DeclaredOptions = ProjectOptions.Load(project.Root, out List<string> optionProblems);
            OptionProblems = optionProblems;

            foreach (var pair in scenarios)
            {
                foreach (ScenarioCommand scene in pair.Value.Scenes)
                {
                    if (SceneKey.TryParse(scene.SceneText, out SceneKey key, out _))
                    {
                        if (!SceneIndex.TryGetValue(key, out var list))
                        {
                            list = new List<(string, ScenarioCommand)>();
                            SceneIndex[key] = list;
                        }
                        list.Add((pair.Key, scene));
                    }
                }
            }
        }

        public VisualWaveProject Project { get; }
        public ResourceCatalog? Resource { get; }
        public SystemCatalog? System { get; }
        public Dictionary<string, ScenarioDocument> Scenarios { get; }
        public List<string> ResourceFiles { get; }
        public List<string> SystemFiles { get; }
        public List<string> ResourceFolders { get; }
        /// <summary>visualwave.project.json에 선언한 프로젝트 전용 옵션.</summary>
        public Dictionary<CommandKind, List<OptionSpec>> DeclaredOptions { get; }
        public List<string> OptionProblems { get; }
        public Dictionary<SceneKey, List<(string Path, ScenarioCommand Command)>> SceneIndex { get; } = new Dictionary<SceneKey, List<(string, ScenarioCommand)>>();

        public ScenarioDocument? GetScenario(string path) => Scenarios.TryGetValue(DocumentStore.Normalize(path), out ScenarioDocument? document) ? document : null;

        /// <summary>Unity Resources 폴더 중 하나에 그 경로의 파일이 있는지. Unity 프로젝트 밖이면 null.</summary>
        public bool? ResourceFileExists(string resourcePath)
        {
            if (ResourceFolders.Count == 0 || resourcePath == "None")
            {
                return null;
            }
            string relative = resourcePath.Replace('/', Path.DirectorySeparatorChar);
            return ResourceFolders.Any(folder => File.Exists(Path.Combine(folder, relative)));
        }

        /// <summary>장면의 첫 대사 (미리보기용).</summary>
        public string? FirstLineOf(SceneKey key)
        {
            if (!SceneIndex.TryGetValue(key, out var list))
            {
                return null;
            }
            var (path, scene) = list[0];
            ScenarioDocument document = Scenarios[path];
            ScenarioCommand? firstLine = document.Commands.FirstOrDefault(command => command.FirstLine > scene.FirstLine && (command.Kind == CommandKind.Line || command.Kind == CommandKind.Branch));
            return firstLine?.Texts.FirstOrDefault()?.Content;
        }
    }
}
