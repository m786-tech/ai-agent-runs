namespace Shop.Tests;

public class ShippingTests
{
    public static TheoryData<decimal, decimal> StandardCostByWeight => new()
    {
        { 0.01m, 4.90m },
        { 5m, 4.90m },
        { 5.01m, 5.70m },
        { 6m, 5.70m },
        { 6.01m, 6.50m },
        { 30m, 24.90m },
    };

    [Theory]
    [MemberData(nameof(StandardCostByWeight))]
    public void Cost_charges_base_price_plus_each_started_kilogram_above_five(decimal weightKg, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(10m, weightKg, express: false));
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
    public void Cost_is_free_for_orders_of_fifty_or_more(decimal orderTotal, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, 6m, express: false));
    }

    public static TheoryData<decimal, decimal, decimal> ExpressCost => new()
    {
        { 10m, 1m, 10.90m },
        { 10m, 6m, 11.70m },
        { 50m, 6m, 6.00m },
    };

    [Theory]
    [MemberData(nameof(ExpressCost))]
    public void Cost_adds_express_surcharge_even_when_shipping_is_free(decimal orderTotal, decimal weightKg, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, weightKg, express: true));
    }

    [Fact]
    public void Cost_rejects_negative_order_total()
    {
        Assert.Throws<ArgumentOutOfRangeException>("orderTotal", () => Shipping.Cost(-0.01m, 1m, express: false));
    }

    public static TheoryData<decimal> InvalidWeights => new() { -1m, 0m, 30.01m };

    [Theory]
    [MemberData(nameof(InvalidWeights))]
    public void Cost_rejects_weight_outside_allowed_range(decimal weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>("weightKg", () => Shipping.Cost(10m, weightKg, express: false));
    }
}
