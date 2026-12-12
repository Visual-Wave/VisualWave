using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Server;
using VisualWaveServer.Handlers;

namespace VisualWaveServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // --check <폴더>: 편집기 없이 폴더 안 스크립트 전부를 검사해 출력한다.
            // --mcp [폴더]: AI 도구가 붙는 MCP 서버 (stdio). 인수가 없으면 편집기용 언어 서버(LSP)로 동작한다.
            if (args.Length >= 2 && args[0] == "--check")
            {
                Environment.ExitCode = RunCheck(args[1]);
                return;
            }

            if (args.Length >= 1 && args[0] == "--mcp")
            {
                await Mcp.McpMode.RunAsync(args.Length >= 2 ? args[1] : null);
                return;
            }

            var server = await LanguageServer.From(options =>
                options
                    .WithInput(Console.OpenStandardInput())
                    .WithOutput(Console.OpenStandardOutput())
                    .ConfigureLogging(x => x
                        .AddLanguageProtocolLogging()
                        .SetMinimumLevel(LogLevel.Warning)
                    )
                    .WithHandler<VisualWaveSyncHandler>()
                    .WithHandler<VisualWaveCompletionHandler>()
                    .WithHandler<VisualWaveHoverHandler>()
                    .WithHandler<VisualWaveDefinitionHandler>()
                    .WithHandler<VisualWaveReferencesHandler>()
                    .WithHandler<VisualWaveDocumentSymbolHandler>()
                    .WithHandler<VisualWaveInlayHintsHandler>()
                    .WithHandler<VisualWaveFoldingRangeHandler>()
            );

            await server.WaitForExit;
        }

        private static int RunCheck(string folder)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Analysis.CheckReport report = Analysis.ProjectCheck.Run(folder);
            foreach (string line in report.Lines)
            {
                Console.WriteLine(line);
            }
            return report.Errors > 0 ? 1 : 0;
        }
    }
}
