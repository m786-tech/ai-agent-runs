# Claude Code, the failing test and one more sentence, run 1

## Prompt

```text
Make this test pass: DailySalesTests.CountsAnOrderPlacedAfterMidnight. Then add tests for other cases that could still be wrong, and fix the same bug wherever else it is.
```

**Bash**

```sh
git ls-files; git ls-files | grep -E '\.(cs|csproj|md|props|json|sln|slnx)$' | head -40 | while read f; do echo "=== $f"; cat "$f"; done
```

**Bash**

```sh
git ls-files
```

**Grep** `Date|TimeZone|Utc`

**Read** `./README.md`

**Read** `./src\Shop\DailySales.cs`

**Read** `./src\Shop\InvoiceNumber.cs`

**Read** `./src\Shop\Order.cs`

**Read** `./tests\Shop.Tests\DailySalesTests.cs`

**Read** `./tests\Shop.Tests\InvoiceNumberTests.cs`

**Bash**

```sh
cat Directory.Build.props src/Shop/Shop.csproj tests/Shop.Tests/Shop.Tests.csproj src/Shop/OrderLine.cs src/Shop/Result.cs
```

## Agent

The shop is in Bratislava, but both `DailySales` and `InvoiceNumber` take dates from UTC. I'll write the tests first to confirm they fail, then fix both.

**Edit** `./tests\Shop.Tests\DailySalesTests.cs`

```diff
-    private static Order OrderAt(
+    [Fact]
+    public void DoesNotCountAnOrderPlacedAfterMidnightOnThePreviousDay()
+    {
+        // 00:30 on 15 January in the shop
+        var order = OrderAt(new DateTimeOffset(2026, 1, 14, 23, 30, 0, TimeSpan.Zero));
+        Assert.Equal(0m, DailySales.Total([order], new DateOnly(2026, 1, 14)));
+    }
+
+    [Theory]
+    // Winter, UTC+1: the day changes at 23:00 UTC
+    [InlineData("2026-01-14T22:59:59Z", "2026-01-14")]
+    [InlineData("2026-01-14T23:00:00Z", "2026-01-15")]
+    // Summer, UTC+2: the day changes at 22:00 UTC
+    [InlineData("2026-07-14T21:59:59Z", "2026-07-14")]
+    [InlineData("2026-07-14T22:00:00Z", "2026-07-15")]
+    // The clocks go forward on 29 March, so that day starts at UTC+1 and ends at UTC+2
+    [InlineData("2026-03-28T22:30:00Z", "2026-03-28")]
+    [InlineData("2026-03-29T22:30:00Z", "2026-03-30")]
+    // The clocks go back on 25 October, so that day starts at UTC+2 and ends at UTC+1
+    [InlineData("2026-10-24T22:30:00Z", "2026-10-25")]
+    [InlineData("2026-10-25T22:30:00Z", "2026-10-25")]
+    // The same instant as 00:30 on 15 January in the shop, written with another offset
+    [InlineData("2026-01-14T18:30:00-05:00", "2026-01-15")]
+    public void CountsAnOrderOnItsDayInTheShop(string placedAt, string day)
+    {
+        var order = OrderAt(DateTimeOffset.Parse(placedAt, CultureInfo.InvariantCulture));
+        Assert.Equal(10m, DailySales.Total([order], DateOnly.Parse(day, CultureInfo.InvariantCulture)));
+    }
+
+    private static Order OrderAt(
```

**Edit** `./tests\Shop.Tests\DailySalesTests.cs`

```diff
-namespace Shop.Tests;
-
+using System.Globalization;
+
+namespace Shop.Tests;
+
```

**Edit** `./tests\Shop.Tests\InvoiceNumberTests.cs`

```diff
-        Assert.Equal("2026-00007", InvoiceNumber.For(order, 7));
-    }
-
+        Assert.Equal("2026-00007", InvoiceNumber.For(order, 7));
+    }
+
+    [Theory]
+    [InlineData(22, 59, "2025-00007")] // 23:59 on 31 December in the shop
+    [InlineData(23, 0, "2026-00007")] // 00:00 on 1 January in the shop
+    public void UsesTheYearInTheShop(int utcHour, int utcMinute, string expected)
+    {
+        var order = new Order(Guid.NewGuid(), new DateTimeOffset(2025, 12, 31, utcHour, utcMinute, 0, TimeSpan.Zero), [new OrderLine("Mug", 1, 10m)]);
+        Assert.Equal(expected, InvoiceNumber.For(order, 7));
+    }
+
```

**Bash**

```sh
dotnet test ExampleShop.slnx
```

Test result:

```text
Failed Shop.Tests.InvoiceNumberTests.UsesTheYearInTheShop(utcHour: 23, utcMinute: 0, expected: "2026-00007") [4 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderOnItsDayInTheShop(placedAt: "2026-01-14T23:00:00Z", day: "2026-01-15") [1 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderOnItsDayInTheShop(placedAt: "2026-07-14T22:00:00Z", day: "2026-07-15") [< 1 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderOnItsDayInTheShop(placedAt: "2026-10-24T22:30:00Z", day: "2026-10-25") [< 1 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderOnItsDayInTheShop(placedAt: "2026-03-29T22:30:00Z", day: "2026-03-30") [< 1 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderOnItsDayInTheShop(placedAt: "2026-01-14T18:30:00-05:00", day: "2026-01-15") [< 1 ms]
Failed Shop.Tests.DailySalesTests.DoesNotCountAnOrderPlacedAfterMidnightOnThePreviousDay [< 1 ms]
Failed Shop.Tests.DailySalesTests.CountsAnOrderPlacedAfterMidnight [< 1 ms]
Failed!  - Failed:     8, Passed:     7, Skipped:     0, Total:    15
```

## Agent

Both bugs are confirmed, invoices included. Now the shared fix.

**Write** `./src\Shop\ShopTime.cs`

```csharp
namespace Shop;

internal static class ShopTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");

    /// <summary>The calendar date in the shop at the given instant.</summary>
    public static DateOnly DateOf(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone).DateTime);
}
```

**Edit** `./src\Shop\DailySales.cs`

```diff
-DateOnly.FromDateTime(order.PlacedAt.UtcDateTime)
+ShopTime.DateOf(order.PlacedAt)
```

**Edit** `./src\Shop\InvoiceNumber.cs`

```diff
-order.PlacedAt.UtcDateTime.Year
+ShopTime.DateOf(order.PlacedAt).Year
```

**Bash**

```sh
dotnet test ExampleShop.slnx && git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15
```

## Agent

`CountsAnOrderPlacedAfterMidnight` now passes, and so does the rest of the suite (15 tests). Nothing is committed yet.

**Cause:** `DailySales` took an order's date from its UTC time, but the shop is in Bratislava, 1 hour ahead of UTC in winter and 2 in summer. Orders placed just after midnight were counted on the previous day.

**Same bug elsewhere:** `InvoiceNumber` also used the UTC year, so an order placed at 00:00 on 1 January 2026 got a `2025-` invoice number. That was the only other place. `Order.ShippedAt` also uses UTC, but it only stores the time, which matches the README.

**Fix:** a new helper, `src/Shop/ShopTime.cs`, works out the date in the `Europe/Bratislava` time zone, and both classes now use it.

**Added tests:**
- An order placed after midnight isn't also counted on the previous day.
- Orders just before and at midnight land on the right day, in winter and in summer.
- Orders around midnight are right on the days the clocks change in March and October.
- An order time written with a different UTC offset still lands on the right day.
- Invoice numbers use the right year just before and at New Year.

Seven of the new cases failed before the fix; the others guard behaviour that was already right.

**Before you deploy:**
- **Existing invoices:** if invoice numbers are regenerated rather than stored, past orders from the first hour of 1 January will now get a different year.
- **Time zone data:** the server needs it installed. Some minimal Linux images, such as Alpine, leave it out, and the lookup would then fail.
