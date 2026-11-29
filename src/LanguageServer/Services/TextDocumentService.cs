using Microsoft.Extensions.Logging;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Client.Capabilities;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.Capabilities;

namespace MyLanguageServer.Services;

/// <summary>
/// Хранит содержимое всех открытых документов.
/// TextDocumentSyncHandler обновляет его, а остальные хендлеры читают.
/// </summary>
public class TextDocumentService
{
    private readonly Dictionary<string, string> _documents = new();

    private readonly ILogger<TextDocumentService> _logger;

    public TextDocumentService(ILogger<TextDocumentService> logger)
    {
        _logger = logger;

        _logger.LogDebug("TextDocumentService.ctor started...");
        _logger.LogDebug("TextDocumentService.ctor finished");
    }

    public void UpdateDocument(DocumentUri uri, string text)
    {
        _logger.LogDebug("TextDocumentService.UpdateDocument started...");

        _documents[uri.ToString()] = text;

        _logger.LogDebug("TextDocumentService.UpdateDocument finished");
    }

    public void RemoveDocument(DocumentUri uri)
    {
        _logger.LogDebug("TextDocumentService.RemoveDocument started...");

        _documents.Remove(uri.ToString());

        _logger.LogDebug("TextDocumentService.RemoveDocument finished");
    }

    public string? GetDocument(DocumentUri uri)
    {
        return _documents.TryGetValue(uri.ToString(), out var text) ? text : null;
    }

    public IReadOnlyDictionary<string, string> GetAllDocuments() => _documents;
}
