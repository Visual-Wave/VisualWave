using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using VisualWaveServer.Syntax;
using LspLocation = OmniSharp.Extensions.LanguageServer.Protocol.Models.Location;
using LspRange = OmniSharp.Extensions.LanguageServer.Protocol.Models.Range;

namespace VisualWaveServer.Handlers
{
    public static class LspUtil
    {
        public static readonly TextDocumentSelector AllFiles = new TextDocumentSelector(
            new TextDocumentFilter { Pattern = "**/*.vwso" },
            new TextDocumentFilter { Pattern = "**/*.vwsor" },
            new TextDocumentFilter { Pattern = "**/*.vwsmr" });

        public static readonly TextDocumentSelector ScenarioFiles = new TextDocumentSelector(
            new TextDocumentFilter { Pattern = "**/*.vwso" });

        public static string PathOf(DocumentUri uri) => Workspace.DocumentStore.Normalize(uri.GetFileSystemPath());

        public static LspRange Range(int line, int start, int length) => new LspRange(new Position(line, start), new Position(line, start + length));

        public static LspRange Range(Token token) => Range(token.Line, token.Start, token.Length);

        public static LspLocation Location(SourceLocation location) => new LspLocation
        {
            Uri = DocumentUri.FromFileSystemPath(location.FilePath),
            Range = Range(location.Line, location.Start, location.Length)
        };

        public static LspLocation Location(string path, Token token) => new LspLocation
        {
            Uri = DocumentUri.FromFileSystemPath(path),
            Range = Range(token)
        };

        public static DiagnosticSeverity ToLsp(Severity severity) => severity switch
        {
            Severity.Error => DiagnosticSeverity.Error,
            Severity.Warning => DiagnosticSeverity.Warning,
            Severity.Information => DiagnosticSeverity.Information,
            _ => DiagnosticSeverity.Hint
        };

        public static string Extension(string path) => System.IO.Path.GetExtension(path).ToLowerInvariant();
    }
}
