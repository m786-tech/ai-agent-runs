namespace Shop;

public static class Shipping
{
    /// <summary>
    /// The price of shipping one parcel. Up to 5 kg costs 4.90, every started kilogram above that 0.80.
    /// Orders of 50.00 or more ship free, express always costs 6.00 extra. No parcel over 30 kg.
    /// </summary>
    public static decimal Cost(decimal orderTotal, decimal weightKg, bool express)
    {
        if (orderTotal < 0) throw new ArgumentOutOfRangeException(nameof(orderTotal));
        if (weightKg <= 0 || weightKg > 30) throw new ArgumentOutOfRangeException(nameof(weightKg));

        var cost = 4.90m;
        if (weightKg > 5) cost += Math.Ceiling(weightKg - 5) * 0.80m;
        if (orderTotal >= 50m) cost = 0m;
        if (express) cost += 6.00m;
        return cost;
    }
}
