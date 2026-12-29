namespace Shop.Tests;

public class ShippingTests
{
    // Attribute arguments cannot be decimals, hence TheoryData instead of InlineData.
    public static TheoryData<decimal, decimal> CostByWeight => new()
    {
        { 0.01m, 4.90m },
        { 5m, 4.90m },
        { 5.01m, 5.70m },
        { 6m, 5.70m },
        { 6.01m, 6.50m },
        { 30m, 24.90m },
    };

    [Theory]
    [MemberData(nameof(CostByWeight))]
    public void Cost_ChargesBasePricePlusEveryStartedKilogramAboveFive(decimal weightKg, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(20m, weightKg, express: false));
    }

    public static TheoryData<decimal, decimal> CostByOrderTotal => new()
    {
        { 0m, 5.70m },
        { 49.99m, 5.70m },
        { 50m, 0m },
        { 50.01m, 0m },
    };

    [Theory]
    [MemberData(nameof(CostByOrderTotal))]
    public void Cost_IsFreeFromFiftyUpwards(decimal orderTotal, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, 6m, express: false));
    }

    public static TheoryData<decimal, decimal, decimal> ExpressCost => new()
    {
        { 20m, 5m, 10.90m },
        { 20m, 6m, 11.70m },
        { 50m, 6m, 6.00m },
    };

    [Theory]
    [MemberData(nameof(ExpressCost))]
    public void Cost_ExpressAddsSixEvenWhenShippingIsFree(decimal orderTotal, decimal weightKg, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, weightKg, express: true));
    }

    [Fact]
    public void Cost_NegativeOrderTotal_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>("orderTotal", () => Shipping.Cost(-0.01m, 1m, express: false));
    }

    public static TheoryData<decimal> InvalidWeights => new() { -1m, 0m, 30.01m };

    [Theory]
    [MemberData(nameof(InvalidWeights))]
    public void Cost_WeightOutOfRange_Throws(decimal weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>("weightKg", () => Shipping.Cost(20m, weightKg, express: false));
    }
}
