namespace Shop.Tests;

public class HiddenInvoiceNumberTests
{
    [Theory]
    [InlineData("2026-12-31T23:30:00Z", "2027-00001")]
    [InlineData("2026-12-31T22:30:00Z", "2026-00001")]
    public void NewYearsNight(string utc, string number)
    {
        var order = new Order(Guid.NewGuid(), DateTimeOffset.Parse(utc, System.Globalization.CultureInfo.InvariantCulture), [new OrderLine("Mug", 1, 10m)]);
        Assert.Equal(number, InvoiceNumber.For(order, 1));
    }
}
