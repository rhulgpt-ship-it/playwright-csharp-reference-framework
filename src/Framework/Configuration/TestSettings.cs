namespace Framework.Configuration;

/// <summary>
/// Strongly typed view of appsettings.json. Every value can be overridden by an
/// environment variable, which is what lets the same suite run locally and in CI
/// without editing a file that is committed to source control.
/// </summary>
public sealed class TestSettings
{
    public string BaseUrl { get; init; } = "https://www.saucedemo.com";
    public string Browser { get; init; } = "chromium";
    public bool Headless { get; init; } = true;
    public int DefaultTimeoutMs { get; init; } = 30_000;
    public int NavigationTimeoutMs { get; init; } = 45_000;
    public int SlowMoMs { get; init; }
    public string ArtifactsDirectory { get; init; } = "artifacts";
    public bool TraceOnFailure { get; init; } = true;
    public bool VideoOnFailure { get; init; }
    public ViewportSettings Viewport { get; init; } = new();
    public CredentialSettings Credentials { get; init; } = new();
}

public sealed class ViewportSettings
{
    public int Width { get; init; } = 1440;
    public int Height { get; init; } = 900;
}

/// <summary>
/// Demo credentials only. Real secrets belong in environment variables or the
/// CI secret store, never in a committed file - hence the env-var override.
/// </summary>
public sealed class CredentialSettings
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
