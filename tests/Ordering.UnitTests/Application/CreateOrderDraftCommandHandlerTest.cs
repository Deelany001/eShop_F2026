namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class CreateOrderDraftCommandHandlerTest
{
    [TestMethod]
    public async Task Handle_returns_draft_with_total_sales_tax_and_grand_total()
    {
        var items = new List<BasketItem>
        {
            new() { Id = "1", ProductId = 1, ProductName = "cup", UnitPrice = 10.00m, Quantity = 2, PictureUrl = string.Empty },
            new() { Id = "2", ProductId = 2, ProductName = "plate", UnitPrice = 5.00m, Quantity = 1, PictureUrl = string.Empty },
        };
        var handler = new CreateOrderDraftCommandHandler();

        var draft = await handler.Handle(new CreateOrderDraftCommand("buyerId", items), CancellationToken.None);

        // Total = 2 x $10.00 + 1 x $5.00 = $25.00; tax = 6.5% = $1.625 -> $1.63; grand total = $26.63
        Assert.AreEqual(25.00m, draft.Total);
        Assert.AreEqual(1.63m, draft.SalesTax);
        Assert.AreEqual(26.63m, draft.GrandTotal);
    }

    [TestMethod]
    public async Task Handle_with_no_items_returns_zero_sales_tax_and_grand_total()
    {
        var handler = new CreateOrderDraftCommandHandler();

        var draft = await handler.Handle(new CreateOrderDraftCommand("buyerId", []), CancellationToken.None);

        Assert.AreEqual(0m, draft.Total);
        Assert.AreEqual(0m, draft.SalesTax);
        Assert.AreEqual(0m, draft.GrandTotal);
    }
}
