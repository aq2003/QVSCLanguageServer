using Microsoft.Extensions.Logging;
using MyLanguageServer.Services;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;
using Serilog.Core;

namespace MyLanguageServer.Handlers;

/// <summary>
/// Отслеживает открытие, изменение и закрытие текстовых документов.
/// Поддерживает инкрементальную синхронизацию (TextDocumentSyncKind.Full для простоты).
/// </summary>
public class TextDocumentHandler : TextDocumentSyncHandlerBase
{
    private readonly ILanguageServerFacade _server;

    private readonly ILogger<TextDocumentHandler> _logger;

    private readonly TextDocumentService _documentService;

    public TextDocumentSyncKind Change { get; } = TextDocumentSyncKind.Full;

    // Расширение файлов нашего языка
    private readonly TextDocumentSelector _textDocumentSelector = new TextDocumentSelector(
        new TextDocumentFilter
        {
            Pattern = "**/*.ql"
        }
    );

    public TextDocumentHandler(ILanguageServerFacade server, ILogger<TextDocumentHandler> logger, TextDocumentService documentService)
    {
       logger.LogDebug("TextDocumentHandler.ctor started...");

        _server = server;
        _logger = logger;
        _documentService = documentService;

        _logger.LogDebug("TextDocumentHandler.ctor finished");
    }

    protected override TextDocumentSyncRegistrationOptions CreateRegistrationOptions(TextSynchronizationCapability capability, ClientCapabilities clientCapabilities)
    {
        _logger.LogDebug("TextDocumentHandler.CreateRegistrationOptions started...");

        TextDocumentSyncRegistrationOptions options = new TextDocumentSyncRegistrationOptions()
        {
            DocumentSelector = _textDocumentSelector,
            Change = Change,
            Save = new SaveOptions() { IncludeText = true }
        };

        _logger.LogDebug("TextDocumentHandler.CreateRegistrationOptions finished");

        return options;
    }

    public override TextDocumentAttributes GetTextDocumentAttributes(DocumentUri uri) => new TextDocumentAttributes(uri, "ql");

    public override Task<MediatR.Unit> Handle(DidOpenTextDocumentParams request, CancellationToken token)
    {
        _logger.LogDebug("TextDocumentHandler.Handle(DidOpenTextDocumentParams) started...");

        _documentService.UpdateDocument(request.TextDocument.Uri, request.TextDocument.Text);
        PublishDiagnostics(request.TextDocument.Uri);

        _logger.LogDebug("TextDocumentHandler.Handle(DidOpenTextDocumentParams) finished");

        return MediatR.Unit.Task;
    }

    public override Task<MediatR.Unit> Handle(DidChangeTextDocumentParams notification, CancellationToken token)
    {
        _logger.LogDebug("TextDocumentHandler.Handle(DidChangeTextDocumentParams) started...");

        // При Full-синхронизации в ContentChanges[0].Text приходит весь документ
        if (notification.ContentChanges.Count() > 0)
        {
            var text = notification.ContentChanges.First().Text;
            _documentService.UpdateDocument(notification.TextDocument.Uri, text);
            PublishDiagnostics(notification.TextDocument.Uri);
        }

        _logger.LogDebug("TextDocumentHandler.Handle(DidChangeTextDocumentParams) finished");

        return MediatR.Unit.Task;
    }

    public override Task<MediatR.Unit> Handle(DidSaveTextDocumentParams request, CancellationToken token)
    {
        _logger.LogDebug("TextDocumentHandler.Handle(DidSaveTextDocumentParams) started...");

        PublishDiagnostics(request.TextDocument.Uri);

        _logger.LogDebug("TextDocumentHandler.Handle(DidSaveTextDocumentParams) finished");

        return MediatR.Unit.Task;
    }

    public override Task<MediatR.Unit> Handle(DidCloseTextDocumentParams request, CancellationToken token)
    {
        _logger.LogDebug("TextDocumentHandler.Handle(DidCloseTextDocumentParams) started...");

        _documentService.RemoveDocument(request.TextDocument.Uri);

        _logger.LogDebug("TextDocumentHandler.Handle(DidCloseTextDocumentParams) finished");

        return MediatR.Unit.Task;
    }

    private void PublishDiagnostics(DocumentUri uri)
    {
        var text = _documentService.GetDocument(uri);
        var diagnostics = new List<Diagnostic>();

        // ---- Заглушка: простая диагностика ----
        // Здесь можно подключить лексер/парсер и собрать реальные ошибки.
        // Пока просто ищем строки с "TODO"
        if (text != null)
        {
            var lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var todoIndex = lines[i].IndexOf("TODO", StringComparison.OrdinalIgnoreCase);
                if (todoIndex >= 0)
                {
                    diagnostics.Add(new Diagnostic
                    {
                        Range = new OmniSharp.Extensions.LanguageServer.Protocol.Models.Range(
                            new Position(i, todoIndex),
                            new Position(i, todoIndex + 4)
                        ),
                        Severity = DiagnosticSeverity.Information,
                        Source = "QL",
                        Message = "Найден TODO — не забыть исправить!"
                    });
                }
            }
        }

        _server.TextDocument.PublishDiagnostics(new PublishDiagnosticsParams
        {
            Uri = uri,
            Diagnostics = new Container<Diagnostic>(diagnostics)
        });
    }
}
