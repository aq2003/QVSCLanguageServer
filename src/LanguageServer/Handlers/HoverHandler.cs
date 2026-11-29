using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

namespace MyLanguageServer.Handlers;

/// <summary>
/// Подсказка при наведении курсора на слово.
/// </summary>
public class HoverHandler : HoverHandlerBase
{
    private readonly ILogger<HoverHandler> _logger;

    private static readonly Dictionary<string, string> _docs = new()
    {
        ["<<"] = "Eventation: `<Action> << <Condition>`",
        [".."] = "Sequential Cycle: `.. [ <Condition> ] { ... }`",
        ["||"] = "Altarnative Cooperation (WaitAny): `|| { ... }`",
        ["&&"] = "United Cooperation (WaitAll): `&& { ... }`",
        [":="] = "Function Declaration: `name(a, b) := { ... }`",
        ["log"] = "Logging Function: `log( <Expression> )`",
    };

    public HoverHandler(ILogger<HoverHandler> logger)
    {
        logger.LogDebug("HoverHandler.Ctor started...");

        _logger = logger;

        _logger.LogDebug("HoverHandler.Ctor finished");
    }

    public override Task<Hover?> Handle(HoverParams request, CancellationToken cancellationToken)
    {
        // Заглушка: возвращаем документацию для ключевых слов.
        // В реальном сервере здесь нужно определить слово под курсором
        // и найти его в AST / таблице символов.
        _logger.LogDebug("HoverHandler.Handle started...");

        var word = GetWordAtPosition(request);

        if (word != null && _docs.TryGetValue(word, out var doc))
        {
            return Task.FromResult<Hover?>(new Hover
            {
                Contents = new MarkedStringsOrMarkupContent(
                    new MarkupContent
                    {
                        Kind = MarkupKind.Markdown,
                        Value = $"```QL\n{word}\n```\n\n{doc}"
                    }
                ),
                Range = new OmniSharp.Extensions.LanguageServer.Protocol.Models.Range(request.Position, request.Position)
            });
        }

        _logger.LogDebug("HoverHandler.Handle finished");

        return Task.FromResult<Hover?>(null);
    }

    protected override HoverRegistrationOptions CreateRegistrationOptions(HoverCapability capability, ClientCapabilities clientCapabilities)
    {
        _logger.LogDebug("HoverHandler.CreateRegistrationOptions started...");

        var options = new HoverRegistrationOptions
        {
            DocumentSelector = new TextDocumentSelector(
                new TextDocumentFilter
                {
                    Pattern = "**/*.ql"
                })
        };

        _logger.LogDebug("HoverHandler.CreateRegistrationOptions finished");

        return options;
    }

    private string? GetWordAtPosition(HoverParams request)
    {
        // Простая заглушка: в реальном коде нужно извлечь слово из документа
        // по позиции курсора, используя TextDocumentService.
        return "1p";
    }
}
