namespace Shop;

public static class DailySales
{
    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
        orders.Where(order => DateOnly.FromDateTime(order.PlacedAt.UtcDateTime) == day)
              .Sum(order => order.Lines.Sum(line => line.Total));
}
