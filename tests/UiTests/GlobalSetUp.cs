using Framework.Core;
using Framework.Support;
using NUnit.Framework;

namespace UiTests;

/// <summary>
/// Assembly-level teardown.
///
/// This deliberately does NOT live in BaseTest. [OneTimeTearDown] on a base class
/// runs once per fixture, so the shared browser would be closed as soon as the
/// first fixture finished and every later fixture would fail. A SetUpFixture in
/// the global namespace scope runs exactly once for the whole assembly, which is
/// the only correct place to dispose a process-wide resource.
/// </summary>
[SetUpFixture]
public sealed class GlobalSetUp
{
    [OneTimeSetUp]
    public void BeforeAllTests()
    {
        Log.Info("Test run starting");
    }

    [OneTimeTearDown]
    public async Task AfterAllTestsAsync()
    {
        await BrowserFactory.DisposeAsync();
        Log.Info("Test run complete");
        Log.CloseAndFlush();
    }
}
