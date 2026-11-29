using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLanguageServer.Handlers;
using MyLanguageServer.Services;
using Newtonsoft.Json.Linq;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using OmniSharp.Extensions.LanguageServer.Protocol.Server.WorkDone;
using OmniSharp.Extensions.LanguageServer.Server;
using Serilog;
using Serilog.Core;
using System.ComponentModel;
using System.Reactive;

namespace MyLanguageServer;

public class MyLanguageServer
{
    public static string LocalLowPath { get => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); }
    public static string LogFileName { get => Path.Combine(LocalLowPath, nameof(MyLanguageServer), "Log", "language-server.log"); }

    private ILanguageServer? _server;

    protected LanguageServerOptions? _options;

    protected Serilog.ILogger? _logger;

    static IObserver<WorkDoneProgressReport> workDone = null!;

    /// <summary>
    /// Constructor by degfault
    /// </summary>
    public MyLanguageServer() { }

    /// <summary>
    /// Initializes the <see cref="MyLanguageServer"/> object with given <see cref="LanguageServerOptions"/> set
    /// </summary>
    /// <param name="options">A set of <see cref="LanguageServerOptions"/> to initialize</param>
    public MyLanguageServer(LanguageServerOptions options) => _options = options;

    /// <summary>
    /// Default inizializator. Initialezes an actual server stdin/stdout streams
    /// </summary>
    /// <returns>Inizialized by default <see cref="LanguageServerOptions"/> object</returns>
    protected LanguageServerOptions Init()
    {
        // Initializing Serilog before to create ServiceCollection
        if (_logger == null)
        {
            _logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    path: LogFileName,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        _logger.Debug("MyLanguageServer.Init started...");

        _options = new LanguageServerOptions();
        _options = _options.WithInput(Console.OpenStandardInput());
        _options = _options.WithOutput(Console.OpenStandardOutput());
        _options = _options.ConfigureLogging(x => x
                        .AddSerilog(_logger)
                        .AddLanguageProtocolLogging()
                        .SetMinimumLevel(LogLevel.Trace)
                    );
        _options = _options.WithServices(services => services.AddTransient<TextDocumentService>());
        _options = _options.WithServices(x => x.AddLogging(b => b.SetMinimumLevel(LogLevel.Trace)));
        _options = _options.WithHandler<CompletionHandler>();
        _options = _options.WithHandler<HoverHandler>();
        _options = _options.WithHandler<TextDocumentHandler>();
        _options = _options.OnInitialize(OnInitializeAsync);
        _options = _options.OnInitialized(OnInitializedAsync);
        _options = _options.OnStarted(OnStartedAsync);

        _logger.Debug("MyLanguageServer.Init finished");

        return _options;
    }

    public async Task RunAsync()
    {
        try
        {
            _logger?.Information("MyLanguageServer.RunAsync started...");

            _server = await LanguageServer.From((_options == null) ? Init() : _options).ConfigureAwait(false);

            await _server.WaitForExit;
        }
        catch (InvalidOperationException ex)
        {
            _logger?.Error(ex, "Ошибка DI: {Message}", ex.Message);
        }

        _logger?.Information("MyLanguageServer.RunAsync finished");
    }

    public ILanguageServer? Server { get { return _server; } }

    protected async static Task OnStartedAsync(ILanguageServer languageServer, CancellationToken token)
    {
        var logger = languageServer.Services.GetService<Serilog.ILogger>();
        logger?.Debug("MyLanguageServer.OnStartedAsync started...");

        using var manager = await languageServer.WorkDoneManager.Create(new WorkDoneProgressBegin { Title = "Doing some work..." }).ConfigureAwait(false);

        manager.OnNext(new WorkDoneProgressReport { Message = "doing things..." });
        await Task.Delay(1000).ConfigureAwait(false);
        manager.OnNext(new WorkDoneProgressReport { Message = "doing things... 1234" });
        await Task.Delay(1000).ConfigureAwait(false);
        manager.OnNext(new WorkDoneProgressReport { Message = "doing things... 56789" });

        var configuration = await languageServer.Configuration.GetConfiguration(
            new ConfigurationItem
            {
                Section = "typescript",
            }, new ConfigurationItem
            {
                Section = "terminal",
            }
        ).ConfigureAwait(false);

        var baseConfig = new JObject();
        foreach (var config in languageServer.Configuration.AsEnumerable())
        {
            baseConfig.Add(config.Key, config.Value);
        }

        logger?.Information("MyLanguageServer.OnStarted Base Config: {@Config}", baseConfig);

        var scopedConfig = new JObject();
        foreach (var config in configuration.AsEnumerable())
        {
            scopedConfig.Add(config.Key, config.Value);
        }

        logger?.Information("MyLanguageServer.OnStarted Scoped Config: {@Config}", scopedConfig);

        logger?.Debug("MyLanguageServer.OnStartedAsync finished");
    }

    protected static async Task OnInitializeAsync(ILanguageServer server, InitializeParams request, CancellationToken cancellationToken)
    {
        var logger = server.Services.GetService<Serilog.ILogger>();
        logger?.Debug("MyLanguageServer.OnInitializeAsync started...");

        var manager = server.WorkDoneManager.For(
            request, new WorkDoneProgressBegin
            {
                Title = "Server is starting...",
                Percentage = 10,
            }
        );
        workDone = manager;

        await Task.Delay(2000).ConfigureAwait(false);

        manager.OnNext(
            new WorkDoneProgressReport
            {
                Percentage = 20,
                Message = "loading in progress"
            }
        );

        logger?.Debug("MyLanguageServer.OnInitializeAsync finished");
    }

    protected static async Task OnInitializedAsync(ILanguageServer server, InitializeParams request, InitializeResult response, CancellationToken cancellationToken)
    {
        workDone.OnNext(
            new WorkDoneProgressReport
            {
                Percentage = 40,
                Message = "loading almost done",
            }
        );

        await Task.Delay(2000).ConfigureAwait(false);

        workDone.OnNext(
            new WorkDoneProgressReport
            {
                Message = "loading done",
                Percentage = 100,
            }
        );
        workDone.OnCompleted();
    }
}
