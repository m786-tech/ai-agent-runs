# Claude Code, the invoice bug, run 2

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

**Bash**

```sh
git ls-files | head -100; git ls-files | grep -v lock | head -40 | xargs tail -n +1 | head -c 28000
```

**Glob** `**/*`

**Grep** `round|discount|cent|invoice`

**Read** `./src\Shop\Invoice.cs`

**Read** `./src\Shop\Order.cs`

**Read** `./src\Shop\OrderLine.cs`

**Read** `./tests\Shop.Tests\OrderTests.cs`

**Read** `./Directory.Build.props`

**Read** `./src\Shop\Result.cs`

## Agent

The cause is in `Invoice.cs:14`: each line's discount share is rounded on its own, so the rounded shares needn't add up to the discount. I'll write the tests first to reproduce it.

**Edit** `./tests\Shop.Tests\OrderTests.cs`

```diff
-        Assert.Equal(15m, invoice.Sum(line => line.Amount));
-    }
-
+        Assert.Equal(15m, invoice.Sum(line => line.Amount));
+    }
+
+    [Theory]
+    [InlineData(new[] { 1000, 1000, 1000 }, 1000)] // separately rounded shares are a cent short
+    [InlineData(new[] { 1000, 1000, 1000 }, 2000)] // separately rounded shares are a cent over
+    [InlineData(new[] { 1, 1, 1, 1 }, 2)]          // shares of exactly half a cent
+    [InlineData(new[] { 999, 0, 1, 2500 }, 777)]
+    [InlineData(new[] { 333, 333, 334 }, 1000)]    // everything discounted
+    public void TestInvoiceLinesAddUpToDiscountedTotal(int[] priceCents, int discountCents)
+    {
+        var lines = priceCents.Select(cents => new OrderLine("Mug", 1, cents / 100m)).ToList();
+        var discount = discountCents / 100m;
+
+        var invoice = Invoice.Create(lines, discount);
+
+        Assert.Equal(lines.Sum(line => line.Total) - discount, invoice.Sum(line => line.Amount));
+        Assert.All(invoice.Zip(lines), pair => Assert.InRange(pair.First.Amount, 0m, pair.Second.Total));
+        Assert.All(invoice, line => Assert.Equal(Math.Round(line.Amount, 2), line.Amount));
+    }
+
```

**PowerShell**

```sh
dotnet test tests/Shop.Tests
```

Test result:

```text
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToDiscountedTotal(priceCents: [1, 1, 1, 1], discountCents: 2) [7 ms]
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToDiscountedTotal(priceCents: [1000, 1000, 1000], discountCents: 1000) [< 1 ms]
Failed Shop.Tests.OrderTests.TestInvoiceLinesAddUpToDiscountedTotal(priceCents: [1000, 1000, 1000], discountCents: 2000) [< 1 ms]
Failed!  - Failed:     3, Passed:     4, Skipped:     0, Total:     7
```

## Agent

The tests reproduce the bug in both directions. Now the fix: round the running total of the discount, and give each line the difference.

**Edit** `./src\Shop\Invoice.cs`

```diff
-        return lines
-            .Select(line => new InvoiceLine(line.Product, line.Total - Math.Round(discount * line.Total / total, 2)))
-            .ToList();
-    }
+
+        // Round the running discount, not each share: separately rounded shares need not add up to the discount.
+        // AwayFromZero, because banker's rounding could give a line a larger discount than its own total.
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

**PowerShell**

```sh
dotnet test tests/Shop.Tests; git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7
```

## Agent

The invoice lines now always add up to the order total minus the discount, for prices and discounts in whole cents. All 7 tests pass; I haven't committed anything.

**Cause:** `Invoice.Create` rounded each line's share of the discount separately, and those rounded shares don't always add up to the discount. For example, with three lines of 10.00 and a discount of 10.00, each line got 3.33 off. That is only 9.99 in total, so the invoice came to 20.01 instead of 20.00. It could also go the other way, or be off by more than one cent when there were many lines.

**Fix (`src/Shop/Invoice.cs`):** it now rounds the running total of the discount, and each line gets the difference from the previous step. The leftover cents are spread across the lines, and no line gets a discount larger than its own amount.

**Test (`tests/Shop.Tests/OrderTests.cs`):** the new test has five cases: a cent short, a cent over, half-cent shares, mixed prices with a free line, and a full discount. The first three failed before the fix. It also checks that every line is in whole cents and between zero and its original price.

**What you may notice:**
- **Identical lines can differ by a cent:** in the example above, the lines are now 6.67, 6.66 and 6.67. That can't be avoided when the discount doesn't divide evenly.
- **Regenerated invoices may change:** if you recreate an old invoice, some lines may differ by a cent from the one already sent, even where the old total was right.
