using Framework.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page) { }

    protected override string Path => "/";
    protected override ILocator ReadyIndicator => Page.GetByPlaceholder("Username");

    // Role- and label-based locators survive markup churn far better than CSS or
    // XPath chains. Where the demo app gives no accessible name, a data-test
    // attribute is the next best anchor - never a generated class name.
    private ILocator UsernameField => Page.GetByPlaceholder("Username");
    private ILocator PasswordField => Page.GetByPlaceholder("Password");
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator ErrorMessage => Page.Locator("[data-test='error']");

    public async Task<InventoryPage> LoginAsync(string username, string password)
    {
        await UsernameField.FillAsync(username);
        await PasswordField.FillAsync(password);
        await LoginButton.ClickAsync();

        var inventory = new InventoryPage(Page);
        await inventory.WaitUntilReadyAsync();
        return inventory;
    }

    public async Task SubmitAsync(string username, string password)
    {
        await UsernameField.FillAsync(username);
        await PasswordField.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public Task<string> GetErrorMessageAsync() => ErrorMessage.InnerTextAsync();

    public Task<bool> HasErrorAsync() => ErrorMessage.IsVisibleAsync();
}
