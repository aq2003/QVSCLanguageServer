using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyLanguageServer.Handlers;
using MyLanguageServer.Services;
//using OmniSharp.Extensions.LanguageServer.Client.Processes;
using OmniSharp.Extensions.LanguageServer;
using OmniSharp.Extensions.LanguageServer.Client;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Client;
using OmniSharp.Extensions.LanguageServer.Protocol.Document;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Server;
using Serilog;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Reactive.Threading.Tasks;

namespace MyLanguageServer.Tests;

[TestClass]
public class LspClientIntegrationTests
{
    protected string WorkspaceRoot => Path.GetDirectoryName(GetType().Assembly.Location)!;

    public static string LocalLowPath { get => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); }
    public static string LogFileName { get => Path.Combine(LocalLowPath, nameof(MyLanguageServer), nameof(LspClientIntegrationTests) + ".Log", "test.log"); }

    Serilog.ILogger? logger;

    void ServerProcess()
    {

    }

    [TestMethod]
    public async Task Server_Starts_And_HandlesHover()
    {
        using var timeout =
            new CancellationTokenSource(TimeSpan.FromSeconds(30));

        //using var loggerFactory =
        //    LoggerFactory.Create(logging =>
        //    {
        //        logging
        //            .SetMinimumLevel(LogLevel.Debug)
        //            .AddConsole();
        //    });

        var solutionRoot = FindSolutionRoot();
        var serverProject = Path.Combine(solutionRoot, "src", "LanguageServer", "LanguageServer.csproj");
        var workspaceRoot = Path.Combine(Path.GetTempPath(), "LanguageServer.Tests", Guid.NewGuid().ToString("N"));
        var documentPath = Path.Combine(WorkspaceRoot, "Test.ql");

        // Initializing Serilog before creation ServiceCollection
        logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                path: LogFileName,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        //Directory.CreateDirectory(workspaceRoot);
        //await File.WriteAllTextAsync(documentPath, "hello world", timeout.Token);
        //
        var processStartInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = solutionRoot,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            RedirectStandardInput = true
        };
        processStartInfo.ArgumentList.Add("run");
        processStartInfo.ArgumentList.Add("--project");
        processStartInfo.ArgumentList.Add(serverProject);
        processStartInfo.ArgumentList.Add("--no-build");

        using var serverProcess = Process.Start(processStartInfo);

        /*
        LanguageServerOptions server_options = new LanguageServerOptions()
                .WithInput(Console.OpenStandardInput())
                .WithOutput(Console.OpenStandardOutput())
                .ConfigureLogging(x => x
                    .AddSerilog(Log.Logger)
                    .AddLanguageProtocolLogging()
                    .SetMinimumLevel(LogLevel.Debug)
                )
                .WithServices(services =>
                {
                    // Registering a general document service
                    services.AddSingleton<TextDocumentService>();
                })
                //.WithHandler<TextDocumentHandler>()
                .WithHandler<CompletionHandler>()
                .WithHandler<HoverHandler>()
            ;

        var server = new MyLanguageServer(server_options);
        var _ = server.RunAsync();
        */

        using LanguageClient client = await LanguageClient.From(options =>
        options
            .WithInput(/*Console.OpenStandardInput()*/serverProcess?.StandardOutput.BaseStream)
            .WithOutput(/*Console.OpenStandardOutput()*/serverProcess?.StandardInput.BaseStream)
            //.WithRootPath(WorkspaceRoot)
            .ConfigureLogging(
                        x => x
                            .AddSerilog(logger)
                            .AddLanguageProtocolLogging()
                            .SetMinimumLevel(LogLevel.Trace)
            )
            .WithUnhandledExceptionHandler(OnUnhandledException)
            .WithMaximumRequestTimeout(TimeSpan.FromSeconds(30))//, 
                                                                //.WithServices(services =>
                                                                //{
                                                                //    // Регистрируем общий сервис документов
                                                                //    services.AddSingleton<TextDocumentService>();
                                                                //})
                                                                //.WithHandler<TextDocumentHandler>()
                                                                //.WithHandler<CompletionHandler>()
                                                                //.WithHandler<HoverHandler>()
            , timeout.Token
        );

        try
        {
        //    await client.Initialize(
        //workspaceRoot: workspaceRoot,
        //initializationOptions: new
        //{
        //    testMode = true
        //},
        //token: timeout.Token);

            //await Observable.FromAsync(client.Initialize)
            //                     .ForkJoin(Observable.FromAsync(server.Server.Initialize), (_, _) => (client: client!, server: server!))
            //                     .ToTask(timeout.Token);

            client.TextDocument
                .DidOpenTextDocument(
                new DidOpenTextDocumentParams
                {
                    TextDocument = new TextDocumentItem
                    {
                        Uri = DocumentUri.FromFileSystemPath(documentPath),
                        LanguageId = "ql",
                        Version = 1
                        //, Text = "hello world"
                    }
                }
                //, timeout.Token
                );

            HoverParams hover_params = new HoverParams() { Position = new Position(1, 4) };
            var hover = await client.TextDocument.RequestHover(hover_params, cancellationToken: timeout.Token);

            Assert.IsNotNull(hover, "client.TextDocument.RequestHover returned null");

            var hoverText = hover!.Contents.ToString();

            Assert.IsTrue(hoverText.Contains("MyLanguageServer"));
            Assert.IsTrue(hoverText.Contains("Hover information"));
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested)
        {
            // Ожидаемый таймаут в тесте — можно либо считать успехом (не завис), либо упасть с понятным сообщением
            Assert.Fail("RequestHover has expired timeout");
            logger.Error("RequestHover has expired timeout");
        }
        finally
        {
            await client.Shutdown();
            serverProcess?.Kill();
            serverProcess?.WaitForExit();
        }

    }

    private static string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("*.sln").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Solution-файл не найден.");
    }

    protected void OnUnhandledException(Exception e)
    {
        logger?.Error(e.Message);

    }
}
