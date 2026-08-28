using Microsoft.Extensions.Configuration;

namespace Framework.Configuration;

/// <summary>
/// Single source of truth for configuration. Resolution order, last wins:
///   appsettings.json  ->  appsettings.{TEST_ENV}.json  ->  environment variables
/// Environment variables use the standard double-underscore nesting convention,
/// for example TEST__CREDENTIALS__PASSWORD.
/// </summary>
public static class TestConfiguration
{
    private static readonly Lazy<TestSettings> Lazy = new(Build);

    public static TestSettings Settings => Lazy.Value;

    private static TestSettings Build()
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENV") ?? "local";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "TEST__")
            .Build();

        return configuration.Get<TestSettings>() ?? new TestSettings();
    }
}
