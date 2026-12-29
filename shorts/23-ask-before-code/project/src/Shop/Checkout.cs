namespace Shop;

public static class Checkout
{
    /// <summary>What the customer pays for the lines in the cart.</summary>
    public static decimal Total(Customer customer, IReadOnlyList<OrderLine> lines, string? couponCode)
    {
        var total = lines.Sum(line => line.Total);
        if (couponCode == "WINTER10") total -= Math.Round(total * 0.10m, 2);
        return total;
    }
}
