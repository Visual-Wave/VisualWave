namespace VisualWaveServer.Analysis
{
    public sealed record CheckReport(IReadOnlyList<string> Lines, int Files, int Errors, int Warnings);

    /// <summary>폴더 안 스크립트 전부를 검사한다. --check와 MCP가 같이 쓴다.</summary>
    public static class ProjectCheck
    {
        private static readonly string[] Extensions = { ".vwso", ".vwsor", ".vwsmr" };

        public static CheckReport Run(string folder)
        {
            List<string> lines = new List<string>();
            if (!Directory.Exists(folder))
            {
                lines.Add($"폴더가 없습니다: {folder}");
                return new CheckReport(lines, 0, 1, 0);
            }
            List<string> files = Directory.EnumerateFiles(folder, "*.*", SearchOption.AllDirectories)
                .Where(path => Extensions.Contains(Path.GetExtension(path), StringComparer.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
            int errors = 0;
            int warnings = 0;
            HashSet<string> optionProblems = new HashSet<string>(StringComparer.Ordinal);
            foreach (string file in files)
            {
                string path = Workspace.DocumentStore.Normalize(file);
                string text = File.ReadAllText(path);
                Workspace.ProjectSnapshot? snapshot = Workspace.VisualWaveProject.For(path)?.Snapshot();
                foreach (string problem in snapshot?.OptionProblems ?? new List<string>())
                {
                    if (optionProblems.Add(problem))
                    {
                        errors++;
                        lines.Add("Error " + problem);
                    }
                }
                foreach (Syntax.Finding finding in ScenarioAnalyzer.Analyze(snapshot, path, text))
                {
                    if (finding.Severity == Syntax.Severity.Error) errors++;
                    if (finding.Severity == Syntax.Severity.Warning) warnings++;
                    lines.Add($"{Path.GetRelativePath(folder, path)}({finding.Line + 1},{finding.Start + 1}) {finding.Severity} {finding.Code}: {finding.Message}");
                }
            }
            lines.Add($"파일 {files.Count}개, 오류 {errors}개, 경고 {warnings}개");
            return new CheckReport(lines, files.Count, errors, warnings);
        }
    }
}
