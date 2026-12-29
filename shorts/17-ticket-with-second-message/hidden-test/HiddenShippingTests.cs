namespace Shop.Tests;

public class HiddenShippingTests
{
    [Theory]
    [InlineData("0.01", "4.90")]
    [InlineData("49.99", "4.90")]
    [InlineData("50.00", "0")]
    [InlineData("50.01", "0")]
    public void FreeFromFifty(string total, string fee) =>
        Assert.Equal(decimal.Parse(fee, System.Globalization.CultureInfo.InvariantCulture),
            Shipping.Fee(decimal.Parse(total, System.Globalization.CultureInfo.InvariantCulture)));
}
