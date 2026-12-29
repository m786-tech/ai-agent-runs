namespace Shop.Tests;

public class InvoiceNumberTests
{
    [Fact]
    public void StartsWithTheYear()
    {
        var order = new Order(Guid.NewGuid(), new DateTimeOffset(2026, 3, 1, 9, 0, 0, TimeSpan.Zero), [new OrderLine("Mug", 1, 10m)]);
        Assert.Equal("2026-00007", InvoiceNumber.For(order, 7));
    }
}
