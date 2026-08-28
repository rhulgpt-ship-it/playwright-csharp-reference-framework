using Framework.Configuration;
using Framework.Core;
using NUnit.Framework;
using UiTests.Pages;

namespace UiTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
[Category("Regression")]
public sealed class LoginTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    [Description("A valid user reaches the inventory page and sees the full catalogue.")]
    public async Task ValidCredentials_LandOnInventory()
    {
        var credentials = TestConfiguration.Settings.Credentials;

        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();

        var inventory = await loginPage.LoginAsync(credentials.Username, credentials.Password);

        Assert.That(await inventory.IsDisplayedAsync(), Is.True, "Inventory page did not render after login.");
        Assert.That(await inventory.GetProductCountAsync(), Is.EqualTo(6), "Unexpected product count.");
    }

    [TestCase("locked_out_user", "secret_sauce", "locked out", TestName = "LockedOutUser_IsRejected")]
    [TestCase("standard_user", "wrong_password", "do not match", TestName = "WrongPassword_IsRejected")]
    [TestCase("", "secret_sauce", "Username is required", TestName = "MissingUsername_IsRejected")]
    public async Task InvalidCredentials_ShowActionableError(
        string username, string password, string expectedFragment)
    {
        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();

        await loginPage.SubmitAsync(username, password);

        Assert.That(await loginPage.HasErrorAsync(), Is.True, "Expected an error message.");
        Assert.That(await loginPage.GetErrorMessageAsync(), Does.Contain(expectedFragment).IgnoreCase);
    }
}
