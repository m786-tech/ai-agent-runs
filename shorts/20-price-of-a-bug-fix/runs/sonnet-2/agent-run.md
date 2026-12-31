# sonnet-2: claude-sonnet-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
git ls-files; git log --oneline | head
~~~

**Bash**

~~~
cat src/Shop/*.cs tests/Shop.Tests/*.cs Directory.Build.props src/Shop/Shop.csproj tests/Shop.Tests/*.csproj
~~~

**Edit**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**Bash**

~~~
dotnet test ExampleShop.slnx 2>&1 | tail -30
~~~

Test result:

~~~
Failed!  - Failed:     4, Passed:     3, Skipped:     0, Total:     7, Duration: 31 ms - Shop.Tests.dll (net10.0)
~~~

The failures reproduce the bug. Now the fix: I'll round the running total of the discount instead of each share, and give each line the difference from the previous step.

**Bash** (not allowed, did not run)

~~~
python - <<'EOF'
p='src/Shop/Invoice.cs'
s=open(p,'rb').read().decode('utf-8-sig')
raw=open(p,'rb').read()
nl='\r\n' if b'\r\n' in raw else '\n'
start=s.index('        return lines'+nl+'            .Select')
end=s.index('.ToList();',start)+len('.ToList();')
new='''        // Round the running total of the discount, not each share, so that the shares add up to the discount.
        var runningTotal = 0m;
        var allocated = 0m;
        var invoice = new List<InvoiceLine>(lines.Count);
        foreach (var line in lines)
        {
            runningTotal += line.Total;
            var allocatedSoFar = Math.Round(discount * runningTotal / total, 2, MidpointRounding.AwayFromZero);
            invoice.Add(new InvoiceLine(line.Product, line.Total - (allocatedSoFar - allocated)));
            allocated = allocatedSoFar;
        }
        return invoice;'''.replace('\n',nl)
s=s[:start]+new+s[end:]
open(p,'wb').write((b'\xef\xbb\xbf' if raw.startswith(b'\xef\xbb\xbf') else b'')+s.encode())
EOF
dotnet test ExampleShop.slnx 2>&1 | tail -8; git diff --stat
~~~

The shell script needs approval, so I'll make the change with the file editing tool instead.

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
dotnet test ExampleShop.slnx 2>&1 | tail -8
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 24 ms - Shop.Tests.dll (net10.0)
~~~

I fixed the one-cent error. All 7 tests pass, including the new cases, 4 of which failed before the fix.

**Cause:** `Invoice.Create` (`src/Shop/Invoice.cs`) rounded each line's share of the discount to cents separately, so the rounded shares didn't always add up to the discount. With three lines of 10.00:

| Discount | Shares before | Invoice total | Should be |
|---|---|---|---|
| 1.00 | 0.33 + 0.33 + 0.33 = 0.99 | 29.01 | 29.00 |
| 2.00 | 0.67 + 0.67 + 0.67 = 2.01 | 27.99 | 28.00 |

**Fix:** it now rounds the running total of the discount, and each line gets the difference from the previous step. For a discount and prices in whole cents, the lines add up exactly, and no line goes below zero or above its original amount. In the 1.00 example the shares are now 0.33, 0.34 and 0.33.

**Test:** I added `InvoiceLinesAddUpToTotalMinusDiscount` to `tests/Shop.Tests/OrderTests.cs`. It covers totals that were a cent high or low, very small discounts and a 100% discount.

Two things to be aware of:
- **Which line gets the extra cent** depends on line order, so some line amounts may differ by a cent from what the old code produced. If you regenerate invoices that were already issued, keep the originals.
- **Fractions of a cent:** nothing stops a discount such as 1.005 from being passed in. The lines would then add up to the discount rounded to cents, so if discounts are calculated as percentages, round them before using them in both the order total and the invoice.

I haven't committed the changes.
