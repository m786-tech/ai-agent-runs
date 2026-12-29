namespace Shop;

public static class Shipping
{
    public const decimal FreeFrom = 50m;
    public const decimal Price = 4.90m;

    public static decimal Fee(decimal orderTotal) => orderTotal > FreeFrom ? 0m : Price;
}
