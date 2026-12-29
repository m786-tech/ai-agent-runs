namespace Shop.Tests;

public class OrderTests
{
    [Fact]
    public void TestShip()
    {
        var order = new Order(Guid.NewGuid(), DateTimeOffset.UtcNow, [new OrderLine("Mug", 1, 9.90m)]);
        order.Pay();
        order.Ship();
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void TestInvoice()
    {
        var invoice = Invoice.Create([new OrderLine("Mug", 1, 10m), new OrderLine("Pen", 1, 10m)], 5m);
        Assert.Equal(15m, invoice.Sum(line => line.Amount));
    }
}
