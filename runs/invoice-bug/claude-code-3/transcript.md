# Claude Code, the invoice bug, run 3

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

**Bash**

```sh
git ls-files | head -100; git ls-files | grep -v lock | head -30 | xargs tail -n +1
```

**Bash**

```sh
git ls-files
```

**Grep** `discount|round|cent`

**Read** `./src\Shop\Invoice.cs`

**Read** `./src\Shop\Order.cs`

**Read** `./src\Shop\OrderLine.cs`

**Read** `./tests\Shop.Tests\OrderTests.cs`

**Read** `./Directory.Build.props`

**Read** `./tests\Shop.Tests\Shop.Tests.csproj`

## Agent

The cause is in `Invoice.cs:14`: each line's discount share is rounded independently, so the rounding errors add up. I'll write the tests first and confirm they fail.

**Edit** `./tests\Shop.Tests\OrderTests.cs`

```diff
-        Assert.Equal(15m, invoice.Sum(line => line.Amount));
-    }
-
+        Assert.Equal(15m, invoice.Sum(line => line.Amount));
+    }
+
+    [Theory]
+    [InlineData("10.00 10.00 10.00", "10.00")] // each share is 3.333..., rounds down
+    [InlineData("10.00 10.00 10.00", "5.00")] // each share is 1.666..., rounds up
+    [InlineData("0.01 0.01 0.01 0.01", "0.02")] // each share is exactly half a cent
+    [InlineData("19.99 0.00 4.95 0.01", "7.77")]
+    [InlineData("19.99 4.95 0.01", "24.95")] // everything is discounted
+    public void TestInvoiceLinesAddUpToTotalMinusDiscount(string prices, string discountText)
+    {
+        var lines = prices.Split(' ')
+            .Select(price => new OrderLine("Mug", 1, decimal.Parse(price, CultureInfo.InvariantCulture)))
+            .ToList();
+        var discount = decimal.Parse(discountText, CultureInfo.InvariantCulture);
+
+        var invoice = Invoice.Create(lines, discount);
+
+        Assert.Equal(lines.Sum(line => line.Total) - discount, invoice.Sum(line => line.Amount));
+        Assert.All(invoice.Zip(lines), pair => Assert.InRange(pair.First.Amount, 0m, pair.Second.Total));
+    }
+
```

**Edit** `./tests\Shop.Tests\OrderTests.cs`

```diff
-namespace Shop.Tests;
-
+using System.Globalization;
+
+namespace Shop.Tests;
+
```

**Bash**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToTotalMinusDiscount(prices: "0.01 0.01 0.01 0.01", discountText: "0.02") [7 ms]
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToTotalMinusDiscount(prices: "10.00 10.00 10.00", discountText: "5.00") [< 1 ms]
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToTotalMinusDiscount(prices: "10.00 10.00 10.00", discountText: "10.00") [< 1 ms]
Failed!  - Failed:     3, Passed:     4, Skipped:     0, Total:     7
```

## Agent

Bug reproduced in both directions. Now the fix: round the running total of the discount, and give each line the difference.

**Edit** `./src\Shop\Invoice.cs`

```diff
-        return lines
-            .Select(line => new InvoiceLine(line.Product, line.Total - Math.Round(discount * line.Total / total, 2)))
-            .ToList();
-    }
+
+        // Rounding each share on its own lets the errors add up, so the shares would miss the discount by some cents.
+        // Round the running discount instead: the last one is the whole discount, so the shares always add up to it.
+        var invoice = new List<InvoiceLine>(lines.Count);
+        var runningTotal = 0m;
+        var discounted = 0m;
+        foreach (var line in lines)
+        {
+            runningTotal += line.Total;
+            var runningDiscount = Math.Round(discount * runningTotal / total, 2, MidpointRounding.AwayFromZero);
+            invoice.Add(new InvoiceLine(line.Product, line.Total - (runningDiscount - discounted)));
+            discounted = runningDiscount;
+        }
+        return invoice;
+    }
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
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7
```

## Agent

The invoice lines now add up exactly to the order total minus the discount. All 7 tests pass, and I haven't committed anything.

**Cause:** `Invoice.Create` rounded each line's share of the discount to cents separately, so the rounding errors could add up. For example, a 10.00 discount on three 10.00 lines gave 3 × 3.33 = 9.99, so the invoice came to 20.01 instead of 20.00. With many lines, it could be off by more than one cent.

**Fix (`src/Shop/Invoice.cs`):** the code now rounds the running total of the discount, and each line gets the difference from the previous step. The last step is always the whole discount, so nothing is lost. In the example, the shares become 3.33, 3.34 and 3.33.

**Test (`tests/Shop.Tests/OrderTests.cs`):** I added a test with five price and discount combinations. It checks that the sum is exact and that no line goes below zero or above its original price. Three of the five failed before the fix.

**Good to know:**
- **Identical lines:** they can now differ by a cent, which can't be avoided when the discount doesn't divide evenly.
- **Fractions of a cent:** the discount itself must be in whole cents. If a caller passes something like 3.333 from a percentage calculation, it should be rounded first, or the sum will still differ by a fraction of a cent.
- **Existing invoices:** regenerating an old invoice may move a cent between lines, which matters if you recreate invoices instead of storing them.
