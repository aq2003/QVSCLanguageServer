using Serilog;

namespace MyLanguageServer;

public static class Program
{
    public static async Task Main(string[] args)
    {
        // Лог пишем в файл, потому что stdin/stdout заняты LSP-протоколом
        string localLowPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string logFileName = Path.Combine(localLowPath, "MyLanguageServer", "Log", "language-server.log");

        Log.Logger = new LoggerConfiguration()
                    .Enrich.FromLogContext()
                    .WriteTo.File(
                        MyLanguageServer.LogFileName, 
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                    )
                    .MinimumLevel.Debug()
                    .CreateLogger();

        Log.Logger.Information("Logger started");

        try
        {
            var server = new MyLanguageServer();
            await server.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Server terminated unexpectedly");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
