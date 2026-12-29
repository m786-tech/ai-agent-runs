namespace Shop.Tests;

/// <summary>Our own check of a fix; no agent sees it.</summary>
public class HiddenInvoiceTests
{
    [Fact]
    public void Lines_AddUp_AndNoLineIsNegativeOrAboveItsPrice()
    {
        var random = new Random(7);
        for (var run = 0; run < 20000; run++)
        {
            var lines = Enumerable.Range(0, random.Next(1, 9))
                .Select(i => new OrderLine($"P{i}", random.Next(1, 4), random.Next(0, 4) == 0 ? random.Next(0, 3) / 100m : random.Next(1, 5000) / 100m)).ToList();
            var total = lines.Sum(l => l.Total);
            var discount = random.Next(0, 5) == 0 ? total : Math.Round(total * random.Next(0, 101) / 100m, 2);
            var invoice = Invoice.Create(lines, discount);
            var text = string.Join(", ", lines.Select(l => l.Total)) + $" discount {discount} -> " + string.Join(", ", invoice.Select(l => l.Amount));
            Assert.True(invoice.Sum(l => l.Amount) == total - discount, "sum: " + text);
            for (var i = 0; i < lines.Count; i++)
            {
                Assert.True(invoice[i].Amount >= 0, "negative: " + text);
                Assert.True(invoice[i].Amount <= lines[i].Total, "above price: " + text);
            }
        }
    }
}
