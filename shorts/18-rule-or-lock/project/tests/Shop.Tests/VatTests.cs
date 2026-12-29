namespace Shop.Tests;

public class VatTests
{
    [Fact]
    public void CzechRateIs21Percent() => Assert.Equal(0.21m, Vat.Rate("CZ"));

    [Fact]
    public void SlovakRateIs23Percent() => Assert.Equal(0.23m, Vat.Rate("SK"));
}
