using Framework.Support;
using Microsoft.Playwright;

namespace Framework.Pages;

/// <summary>
/// Shared behaviour for page objects.
///
/// Deliberately thin. Playwright locators already auto-wait and retry, so wrapping
/// every action in a custom wait helper adds indirection without adding reliability.
/// What belongs here is behaviour that is genuinely cross-cutting: navigation,
/// readiness checks and logging.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page) => Page = page;

    /// <summary>Path this page lives at, relative to BaseUrl.</summary>
    protected abstract string Path { get; }

    /// <summary>A locator that is present only when this page has finished rendering.</summary>
    protected abstract ILocator ReadyIndicator { get; }

    public async Task GotoAsync()
    {
        Log.Debug($"Navigating to {Path}");
        await Page.GotoAsync(Path);
        await WaitUntilReadyAsync();
    }

    public async Task WaitUntilReadyAsync()
    {
        await ReadyIndicator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });
    }

    public Task<bool> IsDisplayedAsync() => ReadyIndicator.IsVisibleAsync();
}
