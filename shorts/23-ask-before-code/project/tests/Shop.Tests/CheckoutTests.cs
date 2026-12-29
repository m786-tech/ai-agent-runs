namespace Shop.Tests;

public class CheckoutTests
{
    private static readonly Customer NewCustomer = new(Guid.NewGuid(), "Ben", DateTimeOffset.UtcNow, []);

    [Fact]
    public void TestNoCoupon() =>
        Assert.Equal(20m, Checkout.Total(NewCustomer, [new OrderLine("Mug", 2, 10m)], null));

    [Fact]
    public void TestCoupon() =>
        Assert.Equal(18m, Checkout.Total(NewCustomer, [new OrderLine("Mug", 2, 10m)], "WINTER10"));
}
