using Serilog;
using Serilog.Core;

namespace Framework.Support;

/// <summary>
/// Structured logging. Console output for the developer loop, a rolling file for
/// CI artifacts so a failed pipeline run can be diagnosed without re-running it.
/// </summary>
public static class Log
{
    private static readonly Lazy<Logger> Lazy = new(() => new LoggerConfiguration()
        .MinimumLevel.Debug()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(Path.Combine("artifacts", "logs", "run-.log"), rollingInterval: RollingInterval.Day)
        .CreateLogger());

    public static ILogger For(string context) => Lazy.Value.ForContext("Context", context);

    public static void Info(string message) => Lazy.Value.Information(message);
    public static void Debug(string message) => Lazy.Value.Debug(message);
    public static void Warn(string message) => Lazy.Value.Warning(message);
    public static void Error(string message, Exception? ex = null) => Lazy.Value.Error(ex, message);

    public static void CloseAndFlush() => Lazy.Value.Dispose();
}
