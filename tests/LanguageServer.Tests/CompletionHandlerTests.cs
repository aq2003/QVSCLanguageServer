using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;

using MyLanguageServer.Handlers;
using System.Collections.Generic;

namespace MyLanguageServer.Tests;

[TestClass]
public class CompletionHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsKeywordList()
    {
        var handler = new CompletionHandler();

        var request = new CompletionParams
        {
            TextDocument = new TextDocumentIdentifier { Uri = new DocumentUri(scheme: null, authority: null, path: @"file:///Test.ql", query: null, fragment: null) },
            Position = new Position(0, 0)
        };

        var result = await handler.Handle(request, System.Threading.CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.Count() >= 7);
        Assert.IsTrue(result.Any(i => i.Label == "<<"));
        Assert.IsTrue(result.Any(i => i.Label == "||"));
    }
}
