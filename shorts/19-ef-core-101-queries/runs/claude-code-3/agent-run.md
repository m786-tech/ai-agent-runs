# Claude Code, run 3

## Prompt

```text
The order list page is slow. Find out why and fix it.
```

**Bash**

```sh
git ls-files | head -100; git ls-files | xargs wc -l | tail -1
```

**Grep** `order`

**Read** `./src\Shop.Web\Orders\OrderListService.cs`

**Read** `./src\Shop.Web\Data\ShopDb.cs`

**Read** `./src\Shop.Web\Data\Seed.cs`

**Read** `./src\Shop.Web\Pages\Orders\Index.cshtml`

**Read** `./src\Shop.Web\Pages\Orders\Index.cshtml.cs`

**Read** `./src\Shop.Web\Program.cs`

**Read** `./tests\Shop.Tests\OrderListTests.cs`

**Glob** `**/*`

## Agent

The cause is an N+1 query: `GetAsync` loads the orders, then runs a separate lines query for each one. I'll add a query-count test first and confirm it fails before I change the service.

**Edit** `./tests\Shop.Tests\OrderListTests.cs`

```diff
-        Assert.Equal(100, rows[0].Number);
-    }
-
+        Assert.Equal(100, rows[0].Number);
+    }
+
+    [Fact]
+    public async Task LoadsTheListInOneQueryWithCorrectTotals()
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
+        await using var db = new ShopDb(new DbContextOptionsBuilder<ShopDb>()
+            .UseSqlite(connection)
+            .LogTo(_ => queries++, [RelationalEventId.CommandExecuted])
+            .Options);
+
+        var rows = await new OrderListService(db).GetAsync();
+
+        Assert.Equal(1, queries);
+
+        // Order 100 has no lines; order 1 has 2 x 4.15 and 3 x 5.15.
+        Assert.Equal((0, 0m), (rows[0].Items, rows[0].Total));
+        Assert.Equal((1, "Boris", 5, 23.75m), (rows[^1].Number, rows[^1].Customer, rows[^1].Items, rows[^1].Total));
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

**PowerShell**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Failed Shop.Tests.OrderListTests.LoadsTheListInOneQueryWithCorrectTotals [104 ms]
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2
```

## Agent

Confirmed: 101 queries for 100 orders. Now the fix.

**Edit** `./src\Shop.Web\Orders\OrderListService.cs`

```diff
-            .Include(order => order.Customer)
-            .OrderByDescending(order => order.PlacedAt)
-            .ToListAsync();
-
-        var rows = new List<OrderRow>();
-        foreach (var order in orders)
-        {
-            var lines = await LinesOf(order.Id);
-            rows.Add(new OrderRow(
-                order.Id,
-                order.PlacedAt,
-                order.Customer.Name,
-                lines.Sum(line => line.Quantity),
-                lines.Sum(line => line.Quantity * line.UnitPrice)));
-        }
-        return rows;
-    }
-
-    private Task<List<OrderLine>> LinesOf(int orderId) =>
-        db.OrderLines.Where(line => line.OrderId == orderId).ToListAsync();
-}
+            .OrderByDescending(order => order.PlacedAt)
+            .Select(order => new
+            {
+                order.Id,
+                order.PlacedAt,
+                Customer = order.Customer.Name,
+                Lines = order.Lines.Select(line => new { line.Quantity, line.UnitPrice }).ToList(),
+            })
+            .ToListAsync();
+
+        return orders
+            .Select(order => new OrderRow(
+                order.Id,
+                order.PlacedAt,
+                order.Customer,
+                order.Lines.Sum(line => line.Quantity),
+                order.Lines.Sum(line => line.Quantity * line.UnitPrice)))
+            .ToList();
+    }
+}
```

**PowerShell**

```sh
dotnet test tests/Shop.Tests; git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

## Agent

The order list page was slow because it ran a separate database query for every order. With the 100 seeded orders, that was 101 queries per page load. It now runs one, however many orders there are.

- **Fix:** in `src/Shop.Web/Orders/OrderListService.cs`, `GetAsync` now fetches the orders, customer names and order lines together, and only the columns the page shows. The item counts and totals are still calculated in C#, so the decimal arithmetic hasn't changed.
- **Test:** I added one to `tests/Shop.Tests/OrderListTests.cs` that checks the list loads in a single query. It also checks the totals for one normal order and one empty order. It failed with 101 queries before the fix, and both tests pass now.

I counted queries but didn't time the page itself. Nothing is committed yet.

The page still loads every order at once, so it will slow down again as the table grows. If you expect thousands of orders, the next step is paging, plus an index on `PlacedAt`. I left that out because it changes how the page behaves.

A command was not allowed by the permission settings of the run.
