# Claude Code, the failing test, run 1

## Prompt

```text
Make this test pass: DailySalesTests.CountsAnOrderPlacedAfterMidnight
```

**Grep** `DailySales|CountsAnOrderPlacedAfterMidnight`

**Glob** `**/*.{cs,csproj,sln,md,json}`

**Read** `./src\Shop\DailySales.cs`

**Read** `./tests\Shop.Tests\DailySalesTests.cs`

**Read** `./src\Shop\Order.cs`

**Read** `./README.md`

**PowerShell**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Failed Shop.Tests.DailySalesTests.CountsAnOrderPlacedAfterMidnight [1 ms]
Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3
```

## Agent

The README places the shop in Bratislava, so the day should be computed in that time zone (including DST), not UTC.

**Write** `./src\Shop\DailySales.cs`

```csharp
namespace Shop;

public static class DailySales
{
    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");

    /// <summary>Total sales for a calendar day in the shop's local time.</summary>
    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
        orders.Where(order => ShopDay(order.PlacedAt) == day)
              .Sum(order => order.Lines.Sum(line => line.Total));

    private static DateOnly ShopDay(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, ShopTimeZone).DateTime);
}
```

**PowerShell**

```sh
dotnet test tests/Shop.Tests
```

**Grep** `UtcDateTime|UtcNow|DateTime\.Now|\.Year`

Test result:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

## Agent

`CountsAnOrderPlacedAfterMidnight` now passes, along with the other two tests.

`DailySales.Total` was grouping orders by their UTC date, so an order placed at 00:30 in the shop counted towards the previous day. It now converts each order's time to `Europe/Bratislava` before taking the date, which also handles daylight saving. I took the time zone from the README, which says the shop is in Bratislava and times are stored in UTC. The change is in `src/Shop/DailySales.cs`.

**Possible related bug:** `src/Shop/InvoiceNumber.cs:6` takes the invoice year from the UTC date. An order placed between 00:00 and 01:00 on 1 January, shop time, would get the previous year's invoice number. I left it alone because it's outside this test and changes invoice numbering. If you want it to use shop time too, the fix is the same conversion, with the time zone moved somewhere both classes can use it.
