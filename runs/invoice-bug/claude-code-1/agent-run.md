# Claude Code, the invoice bug, run 1

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

**Bash**

```sh
git ls-files | head -100; git ls-files | grep -vE 'lock|\.(png|jpg|pdf)$' | head -40 | xargs -d '\n' wc -c
```

**Grep** `round|discount|cent`

**Read** `./src\Shop\Invoice.cs`

**Glob** `**/*.{cs,csproj,sln,slnx,md,props,json}`

**Grep** `.`

## Agent

The cause is in `Invoice.cs:14`: each line's discount share is rounded independently, so the rounded shares don't always sum to the discount. I'll add the tests first and confirm they fail.

**Edit** `./tests\Shop.Tests\OrderTests.cs`

```diff
-        Assert.Equal(15m, invoice.Sum(line => line.Amount));
-    }
-
+        Assert.Equal(15m, invoice.Sum(line => line.Amount));
+    }
+
+    [Theory]
+    [InlineData(new[] { 10.0, 10.0, 10.0 }, 10.0)] // shares of 3.33 lose a cent
+    [InlineData(new[] { 10.0, 10.0, 10.0 }, 5.0)] // shares of 1.67 gain a cent
+    [InlineData(new[] { 0.01, 0.01, 0.01, 0.01 }, 0.02)] // shares of half a cent
+    [InlineData(new[] { 0.01, 0.02, 0.01 }, 0.03)]
+    [InlineData(new[] { 19.99, 0.0, 4.95, 7.49 }, 3.33)]
+    [InlineData(new[] { 19.99, 0.0, 4.95, 7.49 }, 32.43)] // everything discounted
+    public void InvoiceLinesAddUpToTotalMinusDiscount(double[] prices, double discount)
+    {
+        var lines = prices.Select(price => new OrderLine("Mug", 1, (decimal)price)).ToList();
+
+        var invoice = Invoice.Create(lines, (decimal)discount);
+
+        Assert.Equal(lines.Sum(line => line.Total) - (decimal)discount, invoice.Sum(line => line.Amount));
+        Assert.All(invoice.Zip(lines), pair => Assert.InRange(pair.First.Amount, 0m, pair.Second.Total));
+    }
+
```

**PowerShell**

```sh
dotnet test --nologo
```

Test result:

```text
Failed Shop.Tests.OrderTests.InvoiceLinesAddUpToTotalMinusDiscount(prices: [0,01, 0,02, 0,01], discount: 0,029999999999999999) [7 ms]
Failed Shop.Tests.OrderTests.InvoiceLinesAddUpToTotalMinusDiscount(prices: [10, 10, 10], discount: 5) [< 1 ms]
Failed Shop.Tests.OrderTests.InvoiceLinesAddUpToTotalMinusDiscount(prices: [10, 10, 10], discount: 10) [< 1 ms]
Failed Shop.Tests.OrderTests.InvoiceLinesAddUpToTotalMinusDiscount(prices: [0,01, 0,01, 0,01, 0,01], discount: 0,02) [< 1 ms]
Failed!  - Failed:     4, Passed:     4, Skipped:     0, Total:     8
```

## Agent

Reproduced. The fix is to round the running discount total and give each line the difference, so rounding errors can't accumulate.

**Edit** `./src\Shop\Invoice.cs`

```diff
-        return lines
-            .Select(line => new InvoiceLine(line.Product, line.Total - Math.Round(discount * line.Total / total, 2)))
-            .ToList();
-    }
+
+        // Round the running discount, not each share: separately rounded shares need not add up to the discount.
+        // AwayFromZero also keeps a line's discount from exceeding its total; banker's rounding would not.
+        var invoice = new List<InvoiceLine>(lines.Count);
+        var runningTotal = 0m;
+        var allocated = 0m;
+        foreach (var line in lines)
+        {
+            runningTotal += line.Total;
+            var allocatedSoFar = Math.Round(discount * runningTotal / total, 2, MidpointRounding.AwayFromZero);
+            invoice.Add(new InvoiceLine(line.Product, line.Total - (allocatedSoFar - allocated)));
+            allocated = allocatedSoFar;
+        }
+        return invoice;
+    }
```

**PowerShell**

```sh
dotnet test --nologo; git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8
```

## Agent

The invoice lines now always add up to the order total minus the discount, as long as the discount is in whole cents. All 8 tests pass; nothing is committed yet.

**Cause:** `Invoice.Create` rounded each line's share of the discount separately, and the rounded shares don't always add up to the discount. For example, with three lines of 10.00 and a discount of 10.00, each line got 3.33 off. That is 9.99 in total, so the invoice came to 20.01 instead of 20.00. With many lines, the error could be more than one cent.

**Fix (`src/Shop/Invoice.cs`):** The code now rounds the running discount total and gives each line the difference from the previous line's running total. The leftover cents are spread over the lines, and no line goes below zero.

**Test (`tests/Shop.Tests/OrderTests.cs`):** I added `InvoiceLinesAddUpToTotalMinusDiscount` with six cases, including discounts that round up or down, very small amounts, a free item and a full discount. Four of the six failed before the fix. It also checks that every line stays between zero and its original price.

**What you may notice:**
- **Identical lines can differ by a cent.** In the example above they become 6.67, 6.66 and 6.67, because 20.00 can't be split evenly in three.
- **Fractions of a cent still don't match.** A discount such as 3.335, perhaps from a percentage calculation, is still rounded to whole cents. Round it before calling `Invoice.Create`.
- **Existing invoices may change.** If you regenerate an already issued invoice, some lines may differ by a cent or so from the original.
