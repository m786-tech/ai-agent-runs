using Microsoft.EntityFrameworkCore;
using Shop.Web.Data;

namespace Shop.Web.Orders;

public sealed record OrderRow(int Number, DateTime PlacedAt, string Customer, int Items, decimal Total);

public class OrderListService(ShopDb db)
{
    public async Task<IReadOnlyList<OrderRow>> GetAsync()
    {
        var orders = await db.Orders
            .Include(order => order.Customer)
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync();

        var rows = new List<OrderRow>();
        foreach (var order in orders)
        {
            var lines = await LinesOf(order.Id);
            rows.Add(new OrderRow(
                order.Id,
                order.PlacedAt,
                order.Customer.Name,
                lines.Sum(line => line.Quantity),
                lines.Sum(line => line.Quantity * line.UnitPrice)));
        }
        return rows;
    }

    private Task<List<OrderLine>> LinesOf(int orderId) =>
        db.OrderLines.Where(line => line.OrderId == orderId).ToListAsync();
}
