using Framework.Configuration;
using Framework.Core;
using NUnit.Framework;
using UiTests.Pages;

namespace UiTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
[Category("Regression")]
public sealed class CartTests : BaseTest
{
    [Test]
    [Description("Adding items updates the cart badge.")]
    // Retry is a deliberate, narrow concession for a known third-party flake -
    // never a blanket policy. A test that needs retries to pass usually has a
    // synchronisation bug that a retry only hides.
    [Retry(2)]
    public async Task AddingProducts_UpdatesCartBadge()
    {
        var credentials = TestConfiguration.Settings.Credentials;

        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();
        var inventory = await loginPage.LoginAsync(credentials.Username, credentials.Password);

        Assert.That(await inventory.GetCartCountAsync(), Is.Zero, "Cart should start empty.");

        await inventory.AddProductToCartAsync("Sauce Labs Backpack");
        await inventory.AddProductToCartAsync("Sauce Labs Bike Light");

        Assert.That(await inventory.GetCartCountAsync(), Is.EqualTo(2));
    }
}
