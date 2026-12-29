# Claude Code, run 1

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

**Read** `./src\Shop.Web\Program.cs`

**Read** `./tests\Shop.Tests\OrderListTests.cs`

**Read** `./src\Shop.Web\Pages\Orders\Index.cshtml`

**Bash**

```sh
git ls-files
```

## Agent

The cause is an N+1 query: `GetAsync` loads the orders, then queries the lines separately for each one. I'll write a test that counts queries first, to confirm it before fixing.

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
+        Assert.Equal(100, rows.Count);
+        // order 100 has no lines; order 1 has 2 x 4.15 and 3 x 5.15
+        Assert.Equal((0, 0m), (rows[0].Items, rows[0].Total));
+        Assert.Equal((5, 23.75m), (rows[^1].Items, rows[^1].Total));
+        Assert.Equal(1, queries);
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
Failed Shop.Tests.OrderListTests.LoadsTheListInOneQueryWithCorrectTotals [78 ms]
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2
```

## Agent

Confirmed: 101 queries for 100 orders. The totals assertions already pass on the old code, so they pin the current behaviour. Now the fix.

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
+            .AsNoTracking()
+            .Include(order => order.Customer)
+            .Include(order => order.Lines)
+            .OrderByDescending(order => order.PlacedAt)
+            .ToListAsync();
+
+        return orders
+            .Select(order => new OrderRow(
+                order.Id,
+                order.PlacedAt,
+                order.Customer.Name,
+                order.Lines.Sum(line => line.Quantity),
+                order.Lines.Sum(line => line.Quantity * line.UnitPrice)))
+            .ToList();
+    }
+}
```

**Bash**

```sh
dotnet test tests/Shop.Tests
```

**Bash**

```sh
git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

## Agent

The order list page was slow because it ran a separate database query for every order. I fixed it: with the 100 seeded orders, the page now runs 1 query instead of 101. Both tests pass, but I counted queries rather than timing the page itself.

- **Cause:** `OrderListService.GetAsync` loaded all the orders, then went back to the database for each order's lines to work out the item count and total. The more orders you had, the slower it got.
- **Fix:** in `src/Shop.Web/Orders/OrderListService.cs`, orders, customers and lines are now loaded together. I also turned off EF's change tracking for this query, since the page only reads the data. The page should show the same content as before, including orders with no lines.
- **Test:** I added one in `OrderListTests.cs` that fails if the list takes more than one query. It also checks the item count and total for an order with lines and one without.

The page still loads and displays every order at once, so it will slow down again as the number of orders grows. Paging would solve that, but it changes how the page works, so I left it out. If you expect thousands of orders, I'd add it next.

Nothing is committed yet.

A command was not allowed by the permission settings of the run.
