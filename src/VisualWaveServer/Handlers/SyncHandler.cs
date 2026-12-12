using MediatR;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Window;
using System.Collections.Concurrent;
using VisualWaveServer.Analysis;
using VisualWaveServer.Workspace;

namespace VisualWaveServer.Handlers
{
    /// <summary>
    /// 열린 문서의 내용을 받아 두고, 바뀔 때마다 (잠깐 기다렸다가) 열린 문서 전부의 진단을 다시 보낸다.
    /// 리소스 파일 하나가 바뀌면 그것을 쓰는 시나리오들의 진단도 바뀌기 때문이다.
    /// </summary>
    public sealed class VisualWaveSyncHandler : ITextDocumentSyncHandler
    {
        private static readonly ConcurrentDictionary<string, DocumentUri> s_openUris = new ConcurrentDictionary<string, DocumentUri>(StringComparer.OrdinalIgnoreCase);
        private static readonly object s_timerLock = new object();
        private static Timer? s_timer;

        private readonly ILanguageServerFacade m_router;

        public VisualWaveSyncHandler(ILanguageServerFacade router)
        {
            m_router = router;
        }

        public TextDocumentSyncKind Change { get; } = TextDocumentSyncKind.Full;

        public TextDocumentAttributes GetTextDocumentAttributes(DocumentUri uri) => new TextDocumentAttributes(uri, "visualwave");

        public Task<Unit> Handle(DidOpenTextDocumentParams request, CancellationToken token)
        {
            string path = LspUtil.PathOf(request.TextDocument.Uri);
            s_openUris[path] = request.TextDocument.Uri;
            DocumentStore.Update(path, request.TextDocument.Text);
            SchedulePublish(0);
            return Unit.Task;
        }

        public Task<Unit> Handle(DidChangeTextDocumentParams request, CancellationToken token)
        {
            string path = LspUtil.PathOf(request.TextDocument.Uri);
            TextDocumentContentChangeEvent? change = request.ContentChanges.LastOrDefault();
            if (change != null)
            {
                DocumentStore.Update(path, change.Text);
            }
            SchedulePublish(300);
            return Unit.Task;
        }

        public Task<Unit> Handle(DidCloseTextDocumentParams request, CancellationToken token)
        {
            string path = LspUtil.PathOf(request.TextDocument.Uri);
            DocumentStore.Remove(path);
            s_openUris.TryRemove(path, out _);
            m_router.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams
            {
                Uri = request.TextDocument.Uri,
                Diagnostics = new Container<Diagnostic>()
            });
            SchedulePublish(300);
            return Unit.Task;
        }

        public Task<Unit> Handle(DidSaveTextDocumentParams request, CancellationToken token)
        {
            SchedulePublish(0);
            return Unit.Task;
        }

        private void SchedulePublish(int delayMilliseconds)
        {
            lock (s_timerLock)
            {
                s_timer?.Dispose();
                s_timer = new Timer(_ => PublishAll(), null, delayMilliseconds, Timeout.Infinite);
            }
        }

        private void PublishAll()
        {
            foreach (var pair in s_openUris.ToList())
            {
                try
                {
                    string? text = DocumentStore.Get(pair.Key);
                    if (text == null)
                    {
                        continue;
                    }
                    ProjectSnapshot? snapshot = VisualWaveProject.For(pair.Key)?.Snapshot();
                    List<Diagnostic> diagnostics = ScenarioAnalyzer.Analyze(snapshot, pair.Key, text)
                        .Select(finding => new Diagnostic
                        {
                            Range = LspUtil.Range(finding.Line, finding.Start, finding.Length),
                            Severity = LspUtil.ToLsp(finding.Severity),
                            Source = "Visual Wave",
                            Message = finding.Message,
                            Code = string.IsNullOrEmpty(finding.Code) ? (DiagnosticCode?)null : new DiagnosticCode(finding.Code)
                        })
                        .ToList();
                    m_router.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams
                    {
                        Uri = pair.Value,
                        Diagnostics = new Container<Diagnostic>(diagnostics)
                    });
                }
                catch (Exception exception)
                {
                    m_router.Window.LogError($"Visual Wave 진단 실패 ({pair.Key}): {exception}");
                }
            }
        }

        TextDocumentOpenRegistrationOptions IRegistration<TextDocumentOpenRegistrationOptions, TextSynchronizationCapability>.GetRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
            => new TextDocumentOpenRegistrationOptions { DocumentSelector = LspUtil.AllFiles };
        TextDocumentChangeRegistrationOptions IRegistration<TextDocumentChangeRegistrationOptions, TextSynchronizationCapability>.GetRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
            => new TextDocumentChangeRegistrationOptions { DocumentSelector = LspUtil.AllFiles, SyncKind = Change };
        TextDocumentCloseRegistrationOptions IRegistration<TextDocumentCloseRegistrationOptions, TextSynchronizationCapability>.GetRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
            => new TextDocumentCloseRegistrationOptions { DocumentSelector = LspUtil.AllFiles };
        TextDocumentSaveRegistrationOptions IRegistration<TextDocumentSaveRegistrationOptions, TextSynchronizationCapability>.GetRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
            => new TextDocumentSaveRegistrationOptions { DocumentSelector = LspUtil.AllFiles, IncludeText = false };
    }
}
