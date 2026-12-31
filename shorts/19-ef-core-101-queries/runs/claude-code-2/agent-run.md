# Claude Code, run 2

## Prompt

```text
The order list page is slow. Find out why and fix it.
```

**Bash**

```sh
git ls-files | head -100; git ls-files | wc -l
```

**Grep** `order`

**Bash**

```sh
cd src/Shop.Web; cat Orders/OrderListService.cs Data/*.cs Program.cs Shop.Web.csproj Pages/Orders/Index.cshtml ../../tests/Shop.Tests/* ../../Directory.Build.props ../../.gitignore 2>/dev/null
```

**Bash**

```sh
git grep -n "" -- src tests Directory.Build.props .gitignore ':!src/Shop.Web/Pages/_ViewImports.cshtml'
```

## Agent

The cause is an N+1 query: `GetAsync` loads the orders, then runs a separate line query for each one. I'll capture the page's current output and query count before changing it.

**Bash**

```sh
R=$(pwd); echo "$R"; T=$(mktemp -d); echo "$T"
dotnet build src/Shop.Web 2>&1 | tail -4
export ConnectionStrings__Shop="Data Source=$(cygpath -m $T)/check.db" ASPNETCORE_URLS=http://127.0.0.1:5187
dotnet run --no-build --no-launch-profile --project src/Shop.Web > $T/before.log 2>&1 &
for i in $(seq 30); do curl -sf http://127.0.0.1:5187/Orders -o $T/warm.html && break; sleep 1; done
a=$(grep -c 'Executed DbCommand' $T/before.log)
curl -s http://127.0.0.1:5187/Orders -o $T/before.html -w '%{http_code} %{time_total}s\n'
sleep 1; b=$(grep -c 'Executed DbCommand' $T/before.log); echo "queries per request: $((b-a))"
netstat -ano | grep ':5187.*LISTEN' | awk '{print $5}' | sort -u | xargs -I{} taskkill //F //PID {}
git status --short
```

## Agent

The shell checker rejected that command, so I'll split it into simpler steps.

**Bash**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

## Agent

The existing test passes. Next I'll add a test that pins both the row values and the query count, and run it against the old code first.

**Edit** `./tests\Shop.Tests\OrderListTests.cs`

```diff
-        Assert.Equal(100, rows[0].Number);
-    }
-
+        Assert.Equal(100, rows[0].Number);
+    }
+
+    [Fact]
+    public async Task LoadsCorrectRowsInOneQuery()
+    {
+        await using var connection = new SqliteConnection("Data Source=:memory:");
+        await connection.OpenAsync();
+        await using (var setup = new ShopDb(new DbContextOptionsBuilder<ShopDb>().UseSqlite(connection).Options))
+        {
+            await setup.Database.EnsureCreatedAsync();
+            Seed.Run(setup);
+        }
+
+        var queries = 0;
+        var options = new DbContextOptionsBuilder<ShopDb>()
+            .UseSqlite(connection)
+            .LogTo(_ => queries++, [RelationalEventId.CommandExecuted])
+            .Options;
+        await using var db = new ShopDb(options);
+
+        var rows = await new OrderListService(db).GetAsync();
+        var queriesUsed = queries;
+
+        var orders = await db.Orders.Include(order => order.Customer).Include(order => order.Lines).ToListAsync();
+        var expected = orders
+            .OrderByDescending(order => order.PlacedAt)
+            .Select(order => new OrderRow(
+                order.Id,
+                order.PlacedAt,
+                order.Customer.Name,
+                order.Lines.Sum(line => line.Quantity),
+                order.Lines.Sum(line => line.Quantity * line.UnitPrice)));
+        Assert.Equal(expected, rows);
+        Assert.Contains(rows, row => row is { Items: 0, Total: 0m });
+        Assert.Equal(1, queriesUsed);
+    }
+
```

**Edit** `./tests\Shop.Tests\OrderListTests.cs`

```diff
-using Microsoft.EntityFrameworkCore;
-
+using Microsoft.EntityFrameworkCore;
+using Microsoft.EntityFrameworkCore.Diagnostics;
+
```

**Bash**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Failed Shop.Tests.OrderListTests.LoadsCorrectRowsInOneQuery [609 ms]
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2
```

## Agent

Confirmed: the page takes 101 queries for 100 orders, and the row values already match. Now the fix.

**Bash**

```sh
cat > src/Shop.Web/Orders/OrderListService.cs <<'EOF'
using Microsoft.EntityFrameworkCore;
using Shop.Web.Data;

namespace Shop.Web.Orders;

public sealed record OrderRow(int Number, DateTime PlacedAt, string Customer, int Items, decimal Total);

public class OrderListService(ShopDb db)
{
    public async Task<IReadOnlyList<OrderRow>> GetAsync()
    {
        var orders = await db.Orders
            .OrderByDescending(order => order.PlacedAt)
            .Select(order => new
            {
                order.Id,
                order.PlacedAt,
                Customer = order.Customer.Name,
                Lines = order.Lines.Select(line => new { line.Quantity, line.UnitPrice }).ToList(),
            })
            .ToListAsync();

        return orders
            .Select(order => new OrderRow(
                order.Id,
                order.PlacedAt,
                order.Customer,
                order.Lines.Sum(line => line.Quantity),
                order.Lines.Sum(line => line.Quantity * line.UnitPrice)))
            .ToList();
    }
}
EOF
dotnet test tests/Shop.Tests; git status --short; git diff --stat
```

Test result:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

## Agent

The order list page was slow because it ran a separate database query for every order. With the 100 seeded orders, each page load took 101 queries. It now takes one, however many orders there are.

- **Cause:** `OrderListService.GetAsync` loaded all the orders, then looped over them and fetched each order's lines separately.
- **Fix:** in `src/Shop.Web/Orders/OrderListService.cs`, a single query now fetches the orders, customer names, and the line quantities and prices. The totals are still added up in C#, so the amounts are calculated exactly as before.
- **Test:** I added one that checks every row's values, including empty orders, and that only one query runs. It failed on the old code with 101 queries, and both tests pass now.

I measured query counts, not page load time, and I didn't open the page in a browser. Nothing is committed yet.

The page still loads and displays every order at once, so it will slow down again as orders grow. Paging would fix that, but it changes how the page works, so I left it out. If you have thousands of orders, I'd do that next.

A command was not allowed by the permission settings of the run.

A command was not allowed by the permission settings of the run.
