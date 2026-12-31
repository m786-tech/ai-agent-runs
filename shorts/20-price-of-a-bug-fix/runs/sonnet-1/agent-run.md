# sonnet-1: claude-sonnet-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
git ls-files | head -100; git status --short
~~~

**Bash**

~~~
cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/*.cs tests/Shop.Tests/*.csproj .gitignore
~~~

**Bash** (not allowed, did not run)

~~~
python - <<'EOF'
p='tests/Shop.Tests/OrderTests.cs'
s=open(p,'rb').read().decode('utf-8-sig')
nl='\r\n' if '\r\n' in s else '\n'
t='''
    [Theory]
    [InlineData(10.00, new[] { 10.00, 10.00, 10.00 })] // shares round down
    [InlineData(20.00, new[] { 10.00, 10.00, 10.00 })] // shares round up
    [InlineData(0.01, new[] { 5.00, 5.00 })]
    [InlineData(0.02, new[] { 0.01, 0.01, 0.01 })]
    [InlineData(30.00, new[] { 10.00, 10.00, 10.00 })] // whole order
    public void InvoiceLinesAddUpToTotalMinusDiscount(double discount, double[] prices)
    {
        var lines = prices.Select(price => new OrderLine("Mug", 1, (decimal)price)).ToList();

        var invoice = Invoice.Create(lines, (decimal)discount);

        Assert.Equal(lines.Sum(line => line.Total) - (decimal)discount, invoice.Sum(line => line.Amount));
        Assert.All(invoice.Zip(lines), pair => Assert.InRange(pair.First.Amount, 0m, pair.Second.Total));
    }
}
'''.replace('\n',nl)
i=s.rstrip().rfind('}')
raw=open(p,'rb').read()
bom=b'\xef\xbb\xbf' if raw.startswith(b'\xef\xbb\xbf') else b''
open(p,'wb').write(bom+(s[:i]+t.lstrip('\r') if False else s[:i]+t).encode())
EOF
dotnet test 2>&1 | tail -30
~~~

I'll make the edit with the file tools instead.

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
dotnet test 2>&1 | tail -30
~~~

Test result:

~~~
Failed!  - Failed:     4, Passed:     3, Skipped:     0, Total:     7, Duration: 25 ms - Shop.Tests.dll (net10.0)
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
dotnet test 2>&1 | tail -15; git status --short; git diff --stat
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 16 ms - Shop.Tests.dll (net10.0)
~~~

I fixed the one-cent error, and all 7 tests pass. The changes are not committed.

**Cause:** `Invoice.Create` in `src/Shop/Invoice.cs` rounded each line's share of the discount to cents separately, so the shares didn't always add up to the discount. With three lines of 10.00:

| Discount | Rounded shares | Lines add up to | Should be |
|---|---|---|---|
| 10.00 | 3.33 × 3 = 9.99 | 20.01 | 20.00 |
| 20.00 | 6.67 × 3 = 20.01 | 9.99 | 10.00 |

**Fix:** the code now rounds the running total of the discount, and each line gets the difference from the previous rounded total. The lines now add up exactly, assuming prices and the discount are in whole cents.

**Test:** I added `InvoiceLinesAddUpToTotalMinusDiscount` with five cases. It checks the sum, and that no line goes below zero or above its original amount. Four of the cases failed before the fix.

Two things to be aware of:
- **Where the odd cent goes:** it depends on line order, so identical lines can differ by a cent (for example 6.67, 6.66, 6.67). A reissued invoice for an affected order may therefore differ from the original on individual lines.
- **Fractions of a cent:** nothing in the code stops a discount or unit price such as 0.005. With such input, the lines still may not match the order total minus the discount exactly. If that can happen in your system, it's worth validating where the values come in.
