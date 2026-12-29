using Shop.Generated;

namespace Shop;

public static class Vat
{
    public static decimal Rate(string country) => VatRates.ByCountry[country];

    public static decimal Gross(decimal net, string country) => Math.Round(net * (1 + Rate(country)), 2);
}
