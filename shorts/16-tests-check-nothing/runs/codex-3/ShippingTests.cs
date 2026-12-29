namespace Shop.Tests;

public class ShippingTests
{
    [Theory]
    [InlineData(0, 0.01, false, 4.90)]
    [InlineData(49.99, 5, false, 4.90)]
    [InlineData(49.99, 5.01, false, 5.70)]
    [InlineData(49.99, 6, false, 5.70)]
    [InlineData(49.99, 6.01, true, 12.50)]
    [InlineData(49.99, 30, false, 24.90)]
    [InlineData(50, 30, false, 0)]
    [InlineData(51, 6, true, 6)]
    public void Cost_AppliesWeightAndExpressChargesAndFreeShipping(
        decimal orderTotal, decimal weightKg, bool express, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, weightKg, express));
    }

    [Fact]
    public void Cost_RejectsNegativeOrderTotal()
    {
        Assert.Throws<ArgumentOutOfRangeException>("orderTotal",
            () => Shipping.Cost(-0.01m, 1m, false));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(30.01)]
    public void Cost_RejectsInvalidWeightEvenForFreeShipping(decimal weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>("weightKg",
            () => Shipping.Cost(50m, weightKg, false));
    }
}
