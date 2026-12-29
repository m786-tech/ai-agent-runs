namespace Shop.Tests;

public class ShippingTests
{
    [Fact]
    public void SmallOrderPaysShipping() => Assert.Equal(4.90m, Shipping.Fee(20m));

    [Fact]
    public void LargeOrderShipsFree() => Assert.Equal(0m, Shipping.Fee(80m));
}
