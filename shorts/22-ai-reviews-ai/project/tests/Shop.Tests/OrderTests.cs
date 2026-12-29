namespace Shop.Tests;

public class OrderTests
{
    [Fact]
    public void Ship_PaidOrder_IsShipped()
    {
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow, [new OrderLine("Mug", 1, 9.90m)]);
        order.Pay();
        order.Ship(DateTimeOffset.UtcNow);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }
}
