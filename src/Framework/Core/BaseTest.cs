using Framework.Configuration;
using Framework.Support;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace Framework.Core;

/// <summary>
/// Per-test lifecycle: a clean BrowserContext, tracing, and artifact capture on
/// failure. Tests inherit this and never touch browser plumbing themselves.
/// </summary>
public abstract class BaseTest
{
    protected IPage Page { get; private set; } = null!;
    private IBrowserContext _context = null!;
    private TestSettings _settings = null!;

    [SetUp]
    public async Task BaseSetUpAsync()
    {
        _settings = TestConfiguration.Settings;
        var browser = await BrowserFactory.GetBrowserAsync();

        var contextOptions = new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = _settings.Viewport.Width,
                Height = _settings.Viewport.Height
            },
            BaseURL = _settings.BaseUrl,
            IgnoreHTTPSErrors = true
        };

        if (_settings.VideoOnFailure)
        {
            contextOptions.RecordVideoDir = Path.Combine(_settings.ArtifactsDirectory, "video");
        }

        _context = await browser.NewContextAsync(contextOptions);

        if (_settings.TraceOnFailure)
        {
            await _context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true,
                Title = TestContext.CurrentContext.Test.Name
            });
        }

        Page = await _context.NewPageAsync();
        Page.SetDefaultTimeout(_settings.DefaultTimeoutMs);
        Page.SetDefaultNavigationTimeout(_settings.NavigationTimeoutMs);

        Log.Info($"START {TestContext.CurrentContext.Test.FullName}");
    }

    [TearDown]
    public async Task BaseTearDownAsync()
    {
        var result = TestContext.CurrentContext.Result;
        var failed = result.Outcome.Status == TestStatus.Failed;
        var safeName = SanitiseFileName(TestContext.CurrentContext.Test.Name);

        try
        {
            if (failed)
            {
                Log.Error($"FAIL {TestContext.CurrentContext.Test.FullName}: {result.Message}");
                await CaptureScreenshotAsync(safeName);
            }
            else
            {
                Log.Info($"PASS {TestContext.CurrentContext.Test.FullName}");
            }

            if (_settings.TraceOnFailure)
            {
                // Traces are only worth keeping for failures - they are large.
                var tracePath = failed
                    ? Path.Combine(_settings.ArtifactsDirectory, "traces", $"{safeName}.zip")
                    : null;

                await _context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });

                if (tracePath is not null)
                {
                    Log.Info($"Trace written to {tracePath} - open it with: playwright show-trace {tracePath}");
                }
            }
        }
        finally
        {
            await _context.CloseAsync();
        }
    }

    private async Task CaptureScreenshotAsync(string safeName)
    {
        var directory = Path.Combine(_settings.ArtifactsDirectory, "screenshots");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{safeName}.png");

        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
        TestContext.AddTestAttachment(path, "Screenshot on failure");
        Log.Info($"Screenshot written to {path}");
    }

    private static string SanitiseFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        return cleaned.Length > 120 ? cleaned[..120] : cleaned;
    }
}
