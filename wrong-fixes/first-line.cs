namespace Shop;

public sealed record InvoiceLine(string Product, decimal Amount);

public static class Invoice
{
    /// <summary>WRONG ON PURPOSE: the whole discount goes to the first line. The sum is right, the first line can be negative.</summary>
    public static IReadOnlyList<InvoiceLine> Create(IReadOnlyList<OrderLine> lines, decimal discount)
    {
        var total = lines.Sum(line => line.Total);
        if (discount < 0 || discount > total) throw new ArgumentOutOfRangeException(nameof(discount));
        if (total == 0) return lines.Select(line => new InvoiceLine(line.Product, 0m)).ToList();

        var result = lines.Select(line => new InvoiceLine(line.Product, line.Total)).ToList();
        result[0] = result[0] with { Amount = result[0].Amount - discount };
        return result;
    }
}
