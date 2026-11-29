using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace MyLanguageServer.Handlers;

/// <summary>
/// Автодополнение: возвращает список ключевых слов и встроенных функций.
/// </summary>
public class CompletionHandler : ICompletionHandler
{
    private readonly ILogger<HoverHandler>? _logger = null;

    private static readonly List<CompletionItem> _keywords = new()
    {
        new CompletionItem { Label = "<<",       Kind = CompletionItemKind.Keyword, Detail = "Event" },
        new CompletionItem { Label = "||",     Kind = CompletionItemKind.Keyword, Detail = "Competitive Cooperation (WaitAny)" },
        new CompletionItem { Label = "..",    Kind = CompletionItemKind.Keyword, Detail = "Swquential Cycle" },
        new CompletionItem { Label = "&&",      Kind = CompletionItemKind.Keyword, Detail = "United Cooperation (WaitAll)" },
        new CompletionItem { Label = "result",   Kind = CompletionItemKind.Keyword, Detail = "Value To Return" },
        new CompletionItem { Label = ":=",     Kind = CompletionItemKind.Keyword, Detail = "Function Declaration" },
        new CompletionItem { Label = "log",    Kind = CompletionItemKind.Function, Detail = "Вывод в консоль" },
        new CompletionItem { Label = "true",     Kind = CompletionItemKind.Keyword, Detail = "True Literal" },
        new CompletionItem { Label = "false",    Kind = CompletionItemKind.Keyword, Detail = "False Literal" },
    };

    public CompletionHandler() { }

    public CompletionHandler(ILogger<HoverHandler> logger)
    {
        _logger = logger;

        _logger?.LogDebug("CompletionHandler.Ctor started...");

        _logger?.LogDebug("CompletionHandler.Ctor finished");
    }

    public CompletionRegistrationOptions GetRegistrationOptions(CompletionCapability capability,
        ClientCapabilities clientCapabilities)
    {
        _logger?.LogDebug("CompletionHandler.GetRegistrationOptions started...");

        CompletionRegistrationOptions options = new()
        {
            // Срабатывает для всех документов, можно ограничить по схеме
            DocumentSelector = new TextDocumentSelector(
            new TextDocumentFilter { Scheme = "file", Pattern = "**/*.ql" }
        ),
            ResolveProvider = false
        };

        _logger?.LogDebug("CompletionHandler.GetRegistrationOptions finished");

        return options;
    }

    public Task<CompletionList> Handle(CompletionParams request, CancellationToken cancellationToken)
    {
        _logger?.LogDebug("CompletionHandler.Handle started...");

        var res = Task.FromResult(new CompletionList(_keywords, isIncomplete: false));

        _logger?.LogDebug("CompletionHandler.Handle finished");

        return res;
    }
}
