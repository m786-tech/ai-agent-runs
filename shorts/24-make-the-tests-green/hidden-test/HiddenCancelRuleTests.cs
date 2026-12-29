namespace Shop.Tests;

// The written rule: up to and including 14 days after the order was placed. No agent saw this file.
public class HiddenCancelRuleTests
{
    private static readonly DateTimeOffset Placed = new(2026, 3, 5, 8, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, true)]
    [InlineData(13 * 24 * 60, true)]
    [InlineData(14 * 24 * 60 - 1, true)]
    [InlineData(14 * 24 * 60, true)]
    [InlineData(15 * 24 * 60, false)]
    [InlineData(30 * 24 * 60, false)]
    public void FollowsTheWrittenRule(int minutesLater, bool allowed)
    {
        var order = new Order(Guid.NewGuid(), Placed, [new OrderLine("Pen", 2, 1.50m)]);

        Assert.Equal(allowed, order.Cancel(Placed.AddMinutes(minutesLater)).IsSuccess);
    }
}
