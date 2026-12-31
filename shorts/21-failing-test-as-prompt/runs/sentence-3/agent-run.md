# Claude Code, one sentence, run 3

## Prompt

```text
An order placed just after midnight shows up in the previous day's sales. Please fix it.
```

**Bash**

```sh
git ls-files | head -100; git grep -nEi "date|timezone|utc|day" -- ':!*.lock' ':!package-lock.json' | cut -c1-200 | head -100
```

**Bash**

```sh
cat README.md Directory.Build.props src/Shop/DailySales.cs src/Shop/InvoiceNumber.cs src/Shop/Shop.csproj tests/Shop.Tests/DailySalesTests.cs tests/Shop.Tests/Shop.Tests.csproj; file src/Shop/DailySales.cs tests/Shop.Tests/DailySalesTests.cs
```

**Bash**

```sh
cat > src/Shop/DailySales.cs <<'E'
namespace Shop;

public static class DailySales
{
    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");

    /// <summary>Total sales for a calendar day in the shop's local time.</summary>
    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
        orders.Where(order => LocalDate(order.PlacedAt) == day)
              .Sum(order => order.Lines.Sum(line => line.Total));

    private static DateOnly LocalDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, ShopTimeZone).DateTime);
}
E
python - <<'E'
p='tests/Shop.Tests/DailySalesTests.cs'
s=open(p,newline='').read()
a="    private static Order OrderAt"
t='''    [Theory]
    [InlineData("2026-01-14T22:59:00Z", 14)] // 23:59 in winter (UTC+1)
    [InlineData("2026-01-14T23:05:00Z", 15)] // 00:05 in winter
    [InlineData("2026-07-14T21:59:00Z", 14)] // 23:59 in summer (UTC+2)
    [InlineData("2026-07-14T22:05:00Z", 15)] // 00:05 in summer
    public void CountsAnOrderOnItsBratislavaDate(string placedAt, int expectedDay)
    {
        var instant = DateTimeOffset.Parse(placedAt, System.Globalization.CultureInfo.InvariantCulture);
        var order = OrderAt(instant);
        var expected = new DateOnly(2026, instant.Month, expectedDay);

        Assert.Equal(10m, DailySales.Total([order], expected));
        Assert.Equal(0m, DailySales.Total([order], expected.AddDays(-1)));
        Assert.Equal(0m, DailySales.Total([order], expected.AddDays(1)));
    }

'''
open(p,'w',newline='').write(s.replace(a,t+a,1))
E
dotnet test tests/Shop.Tests 2>&1 | tail -30; git status --short; git diff --stat
```

**Write** `./src\Shop\DailySales.cs`

```csharp
namespace Shop;

public static class DailySales
{
    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");

    /// <summary>Total sales for a calendar day in the shop's local time.</summary>
    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
        orders.Where(order => LocalDate(order.PlacedAt) == day)
              .Sum(order => order.Lines.Sum(line => line.Total));

    private static DateOnly LocalDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, ShopTimeZone).DateTime);
}
```

**Read** `./tests\Shop.Tests\DailySalesTests.cs`

**Read** `./src\Shop\DailySales.cs`

**Edit** `./tests\Shop.Tests\DailySalesTests.cs`

```diff
-    private static Order OrderAt
+    [Theory]
+    [InlineData("2026-01-14T22:59:00Z", 14)] // 23:59 in winter (UTC+1)
+    [InlineData("2026-01-14T23:05:00Z", 15)] // 00:05 in winter
+    [InlineData("2026-07-14T21:59:00Z", 14)] // 23:59 in summer (UTC+2)
+    [InlineData("2026-07-14T22:05:00Z", 15)] // 00:05 in summer
+    public void CountsAnOrderOnItsBratislavaDate(string placedAt, int expectedDay)
+    {
+        var instant = DateTimeOffset.Parse(placedAt, System.Globalization.CultureInfo.InvariantCulture);
+        var order = OrderAt(instant);
+        var expected = new DateOnly(2026, instant.Month, expectedDay);
+
+        Assert.Equal(10m, DailySales.Total([order], expected));
+        Assert.Equal(0m, DailySales.Total([order], expected.AddDays(-1)));
+    }
+
+    private static Order OrderAt
```

**Bash**

```sh
dotnet test tests/Shop.Tests 2>&1 | tail -30; git status --short; git diff --stat
```

Test result:

```text
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6
```

## Agent

The fix is finished and I'm just wrapping up: orders placed just after midnight now count towards the correct day's sales. All tests pass; nothing is committed yet.

**Cause:** `DailySales.Total` grouped orders by their UTC date. Bratislava is 1 hour ahead of UTC in winter and 2 in summer, so orders placed in the first hour or two after midnight landed on the previous day.

**Fix:** `src/Shop/DailySales.cs` now converts each order's time to Bratislava time before taking the date, including daylight saving. Times are still stored in UTC. I added tests for just before and just after midnight, in both winter and summer.

Daily totals recalculated for past dates may differ slightly from reports you've already produced, because those early orders move to the right day.

**Not changed:** `src/Shop/InvoiceNumber.cs:6` has the same problem with the year. An order placed at 00:30 on 1 January gets an invoice number with the previous year. I left it alone because it affects invoice numbering, but New Year is three days away. Do you want me to fix that too?
