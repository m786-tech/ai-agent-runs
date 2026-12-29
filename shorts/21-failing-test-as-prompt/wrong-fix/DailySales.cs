namespace Shop;

// Wrong on purpose: one hour ahead of UTC is right in winter only.
public static class DailySales
{
    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
        orders.Where(order => DateOnly.FromDateTime(order.PlacedAt.UtcDateTime.AddHours(1)) == day)
              .Sum(order => order.Lines.Sum(line => line.Total));
}
