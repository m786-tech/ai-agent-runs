# sonnet-3: claude-sonnet-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
git ls-files; git log --oneline | head
~~~

**Bash**

~~~
cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/*; cat .gitignore; dotnet --version
~~~

**Bash** (not allowed, did not run)

~~~
python - <<'E'
p='tests/Shop.Tests/OrderTests.cs'
s=open(p,'rb').read().decode('utf-8')
nl='\r\n' if '\r\n' in s else '\n'
t='''
    [Theory]
    [InlineData(10.00, 10.00, 10.00, 10.00)] // shares round down, one cent short
    [InlineData(10.00, 10.00, 10.00, 20.00)] // shares round up, one cent over
    [InlineData(0.01, 0.01, 0.01, 0.02)]     // no line may go below zero
    public void InvoiceLinesAddUpToTotalMinusDiscount(double first, double second, double third, double discount)
    {
        OrderLine[] lines = [new("Mug", 1, (decimal)first), new("Pen", 1, (decimal)second), new("Pad", 1, (decimal)third)];

        var invoice = Invoice.Create(lines, (decimal)discount);

        Assert.Equal(lines.Sum(line => line.Total) - (decimal)discount, invoice.Sum(line => line.Amount));
        Assert.All(invoice, line => Assert.True(line.Amount >= 0));
    }
}
'''.replace('\n',nl)
i=s.rstrip().rfind('}')
open(p,'wb').write((s[:i]+t).encode('utf-8'))
E
dotnet test 2>&1 | tail -20
~~~

The shell script needs approval, so I'll make the edit with the file editing tool instead.

**Read**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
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
Failed!  - Failed:     3, Passed:     2, Skipped:     0, Total:     5, Duration: 33 ms - Shop.Tests.dll (net10.0)
~~~

**Read**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Edit**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Bash**

~~~
dotnet test 2>&1 | tail -5; git status --short
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 17 ms - Shop.Tests.dll (net10.0)
~~~

I fixed the one-cent error, and all 5 tests pass, including 3 new cases that failed before the change. Nothing is committed.

**Cause:** `Invoice.Create` in `src/Shop/Invoice.cs` rounded each line's share of the discount separately, so the rounded shares didn't always add up to the discount. With three lines of 10.00:

| Discount | Each share | Sum of shares | Invoice total | Should be |
|---|---|---|---|---|
| 10.00 | 3.33 | 9.99 | 20.01 | 20.00 |
| 20.00 | 6.67 | 20.01 | 9.99 | 10.00 |

**Fix:** the code now rounds the running total of the discount, and each line gets the difference from the previous step. The shares therefore add up to the whole discount. For three equal lines and a discount of 10.00, they are 3.33, 3.34 and 3.33.

**Test:** `InvoiceLinesAddUpToTotalMinusDiscount` in `tests/Shop.Tests/OrderTests.cs` covers both directions of the error and a very small discount. It checks the sum and that no line goes below zero.

**Things to know:**
- Some lines may now differ by a cent from what the old code gave, even on invoices whose sum was already right. If you regenerate past invoices, they may not match the originals.
- Half cents now round away from zero instead of .NET's default of rounding to the nearest even cent.
- The sum is exact only when prices and the discount have at most two decimal places. Nothing in the code I read enforces that, so if a discount is calculated as a percentage, round it to cents before passing it in.
