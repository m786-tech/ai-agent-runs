# Claude Code, one sentence, run 1

## Prompt

```text
An order placed just after midnight shows up in the previous day's sales. Please fix it.
```

**Bash**

```sh
git ls-files | head -100; git grep -nIiE "date|timezone|utc|midnight" | head -80
```

**Glob** `**/*`

**Grep** `date|timezone|utc|midnight`

**Read** `./src\Shop\DailySales.cs`

**Read** `./tests\Shop.Tests\DailySalesTests.cs`

**Read** `./src\Shop\InvoiceNumber.cs`

**Read** `./README.md`

**Grep** `.`

## Agent

The daily total groups orders by UTC date, but the shop runs on Bratislava time (UTC+1/+2). I'll fix that and add tests.

**Edit** `./src\Shop\DailySales.cs`

```diff
-    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
-        orders.Where(order => DateOnly.FromDateTime(order.PlacedAt.UtcDateTime) == day)
-              .Sum(order => order.Lines.Sum(line => line.Total));
-
+    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");
+
+    /// <summary>Total sales for a calendar day in the shop's local time.</summary>
+    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
+        orders.Where(order => LocalDate(order.PlacedAt) == day)
+              .Sum(order => order.Lines.Sum(line => line.Total));
+
+    private static DateOnly LocalDate(DateTimeOffset instant) =>
+        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, ShopTimeZone).DateTime);
+
```

**Edit** `./tests\Shop.Tests\DailySalesTests.cs`

```diff
-    private static Order OrderAt(
+    [Theory]
+    [InlineData("2026-01-14T22:59:00Z", 14)] // 23:59 in winter (UTC+1)
+    [InlineData("2026-01-14T23:05:00Z", 15)] // 00:05 in winter (UTC+1)
+    [InlineData("2026-07-14T21:59:00Z", 14)] // 23:59 in summer (UTC+2)
+    [InlineData("2026-07-14T22:05:00Z", 15)] // 00:05 in summer (UTC+2)
+    public void CountsAnOrderOnItsLocalDay(string placedAt, int expectedDay)
+    {
+        var instant = DateTimeOffset.Parse(placedAt, System.Globalization.CultureInfo.InvariantCulture);
+        var order = OrderAt(instant);
+        var day = new DateOnly(instant.Year, instant.Month, expectedDay);
+
+        Assert.Equal(10m, DailySales.Total([order], day));
+        Assert.Equal(0m, DailySales.Total([order], day.AddDays(-1)));
+        Assert.Equal(0m, DailySales.Total([order], day.AddDays(1)));
+    }
+
+    private static Order OrderAt(
```

**PowerShell**

```sh
dotnet test ExampleShop.slnx
```

Test result:

```text
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6
```

## Agent

Orders placed just after midnight now count towards the correct day's sales. All tests pass, including new ones for just before and just after midnight in both winter and summer.

`DailySales.Total` was grouping orders by their UTC date, but Bratislava is 1–2 hours ahead of UTC. Anything ordered between midnight and 1:00 (2:00 in summer) therefore landed on the previous day. It now uses the `Europe/Bratislava` date, including daylight saving changes. The fix is in `src/Shop/DailySales.cs`, and I haven't committed it.

**Same problem in invoice numbers:** `src/Shop/InvoiceNumber.cs:6` takes the year from UTC too. An order placed at 00:30 on 1 January 2027 would get a `2026-…` invoice number. I left this alone because it changes invoice numbering, but New Year is three days away. Do you want me to fix it the same way?
