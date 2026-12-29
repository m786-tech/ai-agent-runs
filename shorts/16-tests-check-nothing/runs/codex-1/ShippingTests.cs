namespace Shop.Tests;

public class ShippingTests
{
    public static TheoryData<decimal, decimal, bool, decimal> Rates => new()
    {
        { 0m, 0.01m, false, 4.90m },
        { 49.99m, 5m, false, 4.90m },
        { 49.99m, 5.01m, false, 5.70m },
        { 49.99m, 6m, false, 5.70m },
        { 49.99m, 6.01m, true, 12.50m },
        { 49.99m, 30m, false, 24.90m },
        { 50m, 30m, false, 0m },
        { 51m, 7m, true, 6.00m }
    };

    [Theory]
    [MemberData(nameof(Rates))]
    public void Cost_ChargesExpectedRate(decimal orderTotal, decimal weightKg, bool express, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, weightKg, express));
    }

    [Fact]
    public void Cost_RejectsNegativeOrderTotal()
    {
        Assert.Throws<ArgumentOutOfRangeException>("orderTotal", () => Shipping.Cost(-0.01m, 1m, false));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(30.01)]
    public void Cost_RejectsInvalidWeightEvenForFreeShipping(decimal weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>("weightKg", () => Shipping.Cost(50m, weightKg, false));
    }
}
