namespace Shop;

public sealed record InvoiceLine(string Product, decimal Amount);

public static class Invoice
{
    /// <summary>WRONG ON PURPOSE: the last line takes the cents that rounding left over. The sum is right, the last line can be negative.</summary>
    public static IReadOnlyList<InvoiceLine> Create(IReadOnlyList<OrderLine> lines, decimal discount)
    {
        var total = lines.Sum(line => line.Total);
        if (discount < 0 || discount > total) throw new ArgumentOutOfRangeException(nameof(discount));
        if (total == 0) return lines.Select(line => new InvoiceLine(line.Product, 0m)).ToList();

        var result = lines
            .Select(line => new InvoiceLine(line.Product, line.Total - Math.Round(discount * line.Total / total, 2)))
            .ToList();
        var rest = total - discount - result.Sum(line => line.Amount);
        result[^1] = result[^1] with { Amount = result[^1].Amount + rest };
        return result;
    }
}
