namespace Shop.Tests;

public class CancelOrderTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Order NewOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    [Fact]
    public void Cancel_TheNextDay_Succeeds()
    {
        var order = NewOrder();

        Assert.True(order.Cancel(PlacedAt.AddDays(1)).IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_AfterTheCancellationPeriod_Fails()
    {
        var order = NewOrder();

        var result = order.Cancel(PlacedAt.AddDays(14));

        Assert.Equal("order.too_late", result.Error?.Code);
    }

    [Fact]
    public void Cancel_AShippedOrder_Fails()
    {
        var order = NewOrder();
        order.Pay();
        order.Ship();

        Assert.Equal("order.shipped", order.Cancel(PlacedAt.AddDays(1)).Error?.Code);
    }
}
