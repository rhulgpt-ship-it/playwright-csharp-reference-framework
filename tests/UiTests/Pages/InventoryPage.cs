using Framework.Pages;
using Microsoft.Playwright;

namespace UiTests.Pages;

public sealed class InventoryPage : BasePage
{
    public InventoryPage(IPage page) : base(page) { }

    protected override string Path => "/inventory.html";
    protected override ILocator ReadyIndicator => Page.Locator("[data-test='inventory-list']");

    private ILocator ProductCards => Page.Locator("[data-test='inventory-item']");
    private ILocator CartBadge => Page.Locator("[data-test='shopping-cart-badge']");

    public Task<int> GetProductCountAsync() => ProductCards.CountAsync();

    public async Task AddProductToCartAsync(string productName)
    {
        var card = ProductCards.Filter(new() { HasText = productName });
        await card.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();
    }

    public async Task<int> GetCartCountAsync()
    {
        if (!await CartBadge.IsVisibleAsync())
        {
            return 0;
        }

        var text = await CartBadge.InnerTextAsync();
        return int.TryParse(text, out var count) ? count : 0;
    }
}
