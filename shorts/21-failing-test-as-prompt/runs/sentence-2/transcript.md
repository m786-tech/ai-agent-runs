# Claude Code, one sentence, run 2

## Prompt

```text
An order placed just after midnight shows up in the previous day's sales. Please fix it.
```

**Bash**

```sh
git ls-files | head -100; git grep -niE "date|timezone|utc|midnight" | head -80
```

**Bash**

```sh
cat README.md Directory.Build.props src/Shop/*.cs src/Shop/Shop.csproj tests/Shop.Tests/*; dotnet --version
```

**Bash**

```sh
python - <<'E'
import re
def sub(p,a,b):
    s=open(p,newline='',encoding='utf-8').read(); nl='\r\n' if '\r\n' in s else '\n'
    a=a.replace('\n',nl); b=b.replace('\n',nl); assert s.count(a)==1
    open(p,'w',newline='',encoding='utf-8').write(s.replace(a,b))
sub('src/Shop/DailySales.cs','''{
    public static decimal Total''','''{
    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");

    public static decimal Total''')
sub('src/Shop/DailySales.cs','DateOnly.FromDateTime(order.PlacedAt.UtcDateTime) == day','LocalDay(order.PlacedAt) == day')
sub('src/Shop/DailySales.cs','''line.Total));
''','''line.Total));

    private static DateOnly LocalDay(DateTimeOffset time) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time, ShopTimeZone).DateTime);
''')
sub('tests/Shop.Tests/DailySalesTests.cs','''    private static Order OrderAt''','''    [Theory]
    [InlineData("2026-01-14T22:59:00Z", 14)] // 23:59 in Bratislava, winter
    [InlineData("2026-01-14T23:05:00Z", 15)] // 00:05 in Bratislava, winter
    [InlineData("2026-07-14T21:59:00Z", 14)] // 23:59 in Bratislava, summer
    [InlineData("2026-07-14T22:05:00Z", 15)] // 00:05 in Bratislava, summer
    public void CountsAnOrderOnItsBratislavaDay(string placedAt, int expectedDay)
    {
        var order = OrderAt(DateTimeOffset.Parse(placedAt, System.Globalization.CultureInfo.InvariantCulture));
        var month = order.PlacedAt.Month;

        Assert.Equal(expectedDay == 14 ? 10m : 0m, DailySales.Total([order], new DateOnly(2026, month, 14)));
        Assert.Equal(expectedDay == 15 ? 10m : 0m, DailySales.Total([order], new DateOnly(2026, month, 15)));
    }

    private static Order OrderAt''')
E
dotnet test tests/Shop.Tests 2>&1 | tail -20; git status --short; git diff
```

## Agent

The inline script needs approval, so I'll use the edit tools instead.

**Read** `./src\Shop\DailySales.cs`

**Read** `./tests\Shop.Tests\DailySalesTests.cs`

**Edit** `./src\Shop\DailySales.cs`

```diff
-    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
-        orders.Where(order => DateOnly.FromDateTime(order.PlacedAt.UtcDateTime) == day)
-              .Sum(order => order.Lines.Sum(line => line.Total));
-
+    private static readonly TimeZoneInfo ShopTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bratislava");
+
+    public static decimal Total(IEnumerable<Order> orders, DateOnly day) =>
+        orders.Where(order => LocalDay(order.PlacedAt) == day)
+              .Sum(order => order.Lines.Sum(line => line.Total));
+
+    private static DateOnly LocalDay(DateTimeOffset time) =>
+        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time, ShopTimeZone).DateTime);
+
```

**Edit** `./tests\Shop.Tests\DailySalesTests.cs`

```diff
-    private static Order OrderAt(
+    [Theory]
+    [InlineData(1, 14, 22, 59, 14)] // 23:59 in Bratislava, winter (UTC+1)
+    [InlineData(1, 14, 23, 5, 15)]  // 00:05 in Bratislava, winter (UTC+1)
+    [InlineData(7, 14, 21, 59, 14)] // 23:59 in Bratislava, summer (UTC+2)
+    [InlineData(7, 14, 22, 5, 15)]  // 00:05 in Bratislava, summer (UTC+2)
+    public void CountsAnOrderOnItsBratislavaDay(int month, int utcDay, int utcHour, int minute, int expectedDay)
+    {
+        var order = OrderAt(new DateTimeOffset(2026, month, utcDay, utcHour, minute, 0, TimeSpan.Zero));
+        var expected = new DateOnly(2026, month, expectedDay);
+
+        Assert.Equal(10m, DailySales.Total([order], expected));
+        Assert.Equal(0m, DailySales.Total([order], expected.AddDays(-1)));
+    }
+
+    private static Order OrderAt(
```

**Bash**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6
```

## Agent

Orders placed just after midnight now count towards the correct day's sales. `DailySales.Total` was grouping orders by their UTC date, but Bratislava is 1–2 hours ahead of UTC, so an order at 00:05 landed on the previous day. It now uses the Bratislava date, including daylight saving time.

I added tests for just before and just after midnight, in both winter and summer, and all tests pass. The fix is in `src/Shop/DailySales.cs`, and nothing is committed yet.

**Past reports:** daily totals for past dates may change if you recalculate them, because orders from the first hour or two after midnight move to the next day.

**Same bug in invoice numbers:** `src/Shop/InvoiceNumber.cs:6` also takes the year from UTC. An order placed at 00:30 on 1 January 2027 would get a `2026-…` invoice number. I left this alone because it changes invoice numbering, but New Year is three days away. Do you want me to fix that too?
