namespace Shop;

public static class InvoiceNumber
{
    public static string For(Order order, int sequence) =>
        $"{order.PlacedAt.UtcDateTime.Year}-{sequence:D5}";
}
