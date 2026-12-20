namespace eShop.Ordering.API.Application.Queries;

public class OrderQueries(OrderingContext context)
    : IOrderQueries
{
    public async Task<Order> GetOrderAsync(int id)
    {
        var order = await context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
      
        if (order is null)
            throw new KeyNotFoundException();

        return new Order
        {
            OrderNumber = order.Id,
            Date = order.OrderDate,
            Description = order.Description,
            City = order.Address.City,
            Country = order.Address.Country,
            State = order.Address.State,
            Street = order.Address.Street,
            Zipcode = order.Address.ZipCode,
            Status = order.OrderStatus.ToString(),
            Total = order.GetTotal(),
            SalesTax = order.GetSalesTax(),
            GrandTotal = order.GetGrandTotal(),
            OrderItems = order.OrderItems.Select(oi => new Orderitem
            {
                ProductName = oi.ProductName,
                Units = oi.Units,
                UnitPrice = (double)oi.UnitPrice,
                PictureUrl = oi.PictureUrl
            }).ToList()
        };
    }

    public async Task<IEnumerable<OrderSummary>> GetOrdersFromUserAsync(string userId)
    {
        var summaries = await context.Orders
            .Where(o => o.Buyer.IdentityGuid == userId)  
            .Select(o => new
            {
                OrderNumber = o.Id,
                Date = o.OrderDate,
                Status = o.OrderStatus.ToString(),
                Total = o.OrderItems.Sum(oi => oi.UnitPrice * oi.Units)
            })
            .ToListAsync();

        // Sales tax and grand total are calculated in memory (EF cannot translate them to SQL),
        // using the same rate and rounding as Order.GetSalesTax() / Order.GetGrandTotal().
        return summaries.Select(o =>
        {
            var salesTax = Math.Round(o.Total * global::eShop.Ordering.Domain.AggregatesModel.OrderAggregate.Order.SalesTaxRate, 2, MidpointRounding.AwayFromZero);
            return new OrderSummary
            {
                OrderNumber = o.OrderNumber,
                Date = o.Date,
                Status = o.Status,
                Total = (double)o.Total,
                SalesTax = (double)salesTax,
                GrandTotal = (double)(o.Total + salesTax)
            };
        }).ToList();
    } 
    
    public async Task<IEnumerable<CardType>> GetCardTypesAsync() => 
        await context.CardTypes.Select(c=> new CardType { Id = c.Id, Name = c.Name }).ToListAsync();
}
