using Framework.Configuration;
using Framework.Support;
using Microsoft.Playwright;

namespace Framework.Core;

/// <summary>
/// Owns the expensive, process-wide Playwright and Browser instances.
/// One browser process is shared across the whole run; isolation between tests
/// comes from a fresh BrowserContext per test, not a fresh browser - that is the
/// difference between a suite that takes four minutes and one that takes forty.
/// </summary>
public static class BrowserFactory
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public static async Task<IBrowser> GetBrowserAsync()
    {
        if (_browser is not null)
        {
            return _browser;
        }

        await Gate.WaitAsync();
        try
        {
            if (_browser is not null)
            {
                return _browser;
            }

            var settings = TestConfiguration.Settings;
            _playwright = await Playwright.CreateAsync();

            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = settings.Headless,
                SlowMo = settings.SlowMoMs > 0 ? settings.SlowMoMs : (float?)null
            };

            var browserType = settings.Browser.ToLowerInvariant() switch
            {
                "firefox" => _playwright.Firefox,
                "webkit" => _playwright.Webkit,
                "chromium" => _playwright.Chromium,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(settings.Browser),
                    settings.Browser,
                    "Supported browsers are chromium, firefox and webkit.")
            };

            Log.Info($"Launching {settings.Browser} (headless: {settings.Headless})");
            _browser = await browserType.LaunchAsync(launchOptions);
            return _browser;
        }
        finally
        {
            Gate.Release();
        }
    }

    public static async Task DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }
}
