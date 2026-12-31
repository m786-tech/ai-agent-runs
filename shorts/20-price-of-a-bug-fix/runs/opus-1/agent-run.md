# opus-1: claude-opus-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
git ls-files | head -100; grep -rniE "discount|round|cent" --exclude-dir=.git --exclude-dir=node_modules . | head -80
~~~

**Bash**

~~~
cat src/Shop/*.cs tests/Shop.Tests/* Directory.Build.props src/Shop/Shop.csproj; dotnet test 2>&1 | tail -15
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 19 ms - Shop.Tests.dll (net10.0)
~~~

The cause is that each line's discount share is rounded independently, so the rounding errors can add up to a cent or more. I'll add the tests first and check that they fail.

**Bash** (not allowed, did not run)

~~~
python - <<'E'
p='tests/Shop.Tests/OrderTests.cs'
s=open(p,newline='').read()
nl='\r\n' if '\r\n' in s else '\n'
i=s.rstrip().rindex('}')
t='''
    [Theory]
    [InlineData(new[] { 10.0, 10.0, 10.0 }, 10.0)]
    [InlineData(new[] { 10.0, 10.0, 10.0 }, 20.0)]
    [InlineData(new[] { 0.01, 0.01, 0.01, 0.01 }, 0.02)]
    [InlineData(new[] { 19.99, 0.0, 5.49, 3.33 }, 7.77)]
    [InlineData(new[] { 19.99, 5.49, 3.33 }, 28.81)]
    public void TestInvoiceLinesAddUpToTotalMinusDiscount(double[] prices, double discount)
    {
        var lines = prices.Select(price => new OrderLine("Mug", 1, (decimal)price)).ToList();

        var invoice = Invoice.Create(lines, (decimal)discount);

        Assert.Equal(lines.Sum(line => line.Total) - (decimal)discount, invoice.Sum(line => line.Amount));
        Assert.All(invoice.Zip(lines), pair => Assert.InRange(pair.First.Amount, 0m, pair.Second.Total));
    }
'''.replace('\n',nl)
open(p,'w',newline='').write(s[:i]+t+s[i:])
E
dotnet test 2>&1 | grep -E "FAIL|Expected|Actual|Failed!|Passed!|error"
python - <<'E'
p='src/Shop/Invoice.cs'
s=open(p,newline='').read()
nl='\r\n' if '\r\n' in s else '\n'
a=s.index('        return lines'+nl); b=s.index('            .ToList();'+nl,a)+len('            .ToList();'+nl)
n='''
        // Rounding each share on its own loses or gains cents. Round the running discount instead, and give
        // each line the difference, so that the shares always add up to the whole discount.
        // AwayFromZero matters: banker's rounding could give a line a share larger than its total.
        var invoice = new List<InvoiceLine>(lines.Count);
        var runningTotal = 0m;
        var discounted = 0m;
        foreach (var line in lines)
        {
            runningTotal += line.Total;
            var runningDiscount = Math.Round(discount * runningTotal / total, 2, MidpointRounding.AwayFromZero);
            invoice.Add(new InvoiceLine(line.Product, line.Total - (runningDiscount - discounted)));
            discounted = runningDiscount;
        }
        return invoice;
'''.replace('\n',nl)
open(p,'w',newline='').write(s[:a]+n+s[b:])
E
echo ---- AFTER; dotnet test 2>&1 | grep -E "FAIL|Expected|Actual|Failed!|Passed!|error"; git diff --stat; git status --short
~~~

Using the edit tools instead, one step at a time.

**Read**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**Read**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Edit**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**Bash**

~~~
dotnet test
~~~

Test result:

~~~
Failed!  - Failed:     3, Passed:     4, Skipped:     0, Total:     7, Duration: 25 ms - Shop.Tests.dll (net10.0)
~~~

The bug is reproduced in both directions. Now the fix.

**Edit**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Bash**

~~~
dotnet test
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 17 ms - Shop.Tests.dll (net10.0)
~~~

The invoice lines now add up exactly to the order total minus the discount. All 7 tests pass; I haven't committed anything.

**Cause:** `Invoice.Create` rounded each line's share of the discount separately, and the rounding errors added up. With three €10 lines and a €10 discount, each line got 3.33 off, so only 9.99 was deducted and the invoice came to 20.01 instead of 20.00. It could also go a cent under, and with more lines the gap could be bigger than one cent.

**Fix (`src/Shop/Invoice.cs`):** the code now rounds the running discount after each line, and each line gets the difference from the previous figure. The last running figure is the whole discount, so no cents are lost or gained.

**Test (`tests/Shop.Tests/OrderTests.cs`):** the new test covers five price and discount combinations. It checks that the lines add up and that no line goes below zero or above its original price. Three of the five failed before the fix.

**What to expect:**
- **Identical lines can differ by a cent:** the example above now gives 6.67, 6.66 and 6.67. That can't be avoided when the discount doesn't divide evenly.
- **Regenerated invoices may change:** if you recreate an old invoice, individual lines can shift by a cent, even where the total was already right.
- **Discounts must be in whole cents:** a discount like 1.005 (say, from a percentage calculation) is still rounded to cents, so round it before calling `Invoice.Create`.
