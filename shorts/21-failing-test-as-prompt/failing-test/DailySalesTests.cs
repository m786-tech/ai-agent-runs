namespace Shop.Tests;

public class DailySalesTests
{
    [Fact]
    public void CountsAnOrderPlacedAtNoon()
    {
        var order = OrderAt(new DateTimeOffset(2026, 1, 15, 11, 0, 0, TimeSpan.Zero));
        Assert.Equal(10m, DailySales.Total([order], new DateOnly(2026, 1, 15)));
    }

    [Fact]
    public void CountsAnOrderPlacedAfterMidnight()
    {
        // 00:30 on 15 January in the shop
        var order = OrderAt(new DateTimeOffset(2026, 1, 14, 23, 30, 0, TimeSpan.Zero));
        Assert.Equal(10m, DailySales.Total([order], new DateOnly(2026, 1, 15)));
    }

    private static Order OrderAt(DateTimeOffset placedAt) =>
        new(Guid.NewGuid(), placedAt, [new OrderLine("Mug", 1, 10m)]);
}
