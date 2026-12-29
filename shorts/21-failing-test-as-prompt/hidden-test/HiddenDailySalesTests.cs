namespace Shop.Tests;

public class HiddenDailySalesTests
{
    // times are UTC; the shop is in Bratislava (UTC+1 in winter, UTC+2 in summer)
    [Theory]
    [InlineData("2026-01-14T23:30:00Z", "2026-01-15")]
    [InlineData("2026-01-15T22:30:00Z", "2026-01-15")]
    public void Winter(string utc, string day) => Check(utc, day);

    [Theory]
    [InlineData("2026-07-14T22:30:00Z", "2026-07-15")]
    [InlineData("2026-07-15T21:30:00Z", "2026-07-15")]
    public void Summer(string utc, string day) => Check(utc, day);

    private static void Check(string utc, string day)
    {
        var order = new Order(Guid.NewGuid(), DateTimeOffset.Parse(utc, System.Globalization.CultureInfo.InvariantCulture), [new OrderLine("Mug", 1, 10m)]);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Assert.Equal(10m, DailySales.Total([order], DateOnly.Parse(day, inv)));
        Assert.Equal(0m, DailySales.Total([order], DateOnly.Parse(day, inv).AddDays(-1)));
    }
}
