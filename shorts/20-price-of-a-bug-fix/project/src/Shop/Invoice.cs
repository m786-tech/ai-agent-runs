namespace Shop;

public sealed record InvoiceLine(string Product, decimal Amount);

public static class Invoice
{
    /// <summary>Spreads a discount of the whole order over its lines, by the share of each line.</summary>
    public static IReadOnlyList<InvoiceLine> Create(IReadOnlyList<OrderLine> lines, decimal discount)
    {
        var total = lines.Sum(line => line.Total);
        if (discount < 0 || discount > total) throw new ArgumentOutOfRangeException(nameof(discount));
        if (total == 0) return lines.Select(line => new InvoiceLine(line.Product, 0m)).ToList();
        return lines
            .Select(line => new InvoiceLine(line.Product, line.Total - Math.Round(discount * line.Total / total, 2)))
            .ToList();
    }
}
