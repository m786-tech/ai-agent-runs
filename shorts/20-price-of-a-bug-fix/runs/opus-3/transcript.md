# opus-3: claude-opus-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash** (not allowed, did not run)

~~~
git ls-files | head -100; git ls-files | grep -iE 'invoice|discount|order|money|package.json|pyproject|README|CLAUDE' | head -20 | xargs -d '\n' cat
~~~

**Glob**

~~~
**/*
~~~

**Grep**

~~~
discount|round|cents
~~~

**Read**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Read**

~~~
<project>\src\Shop\OrderLine.cs
~~~

**Read**

~~~
<project>\src\Shop\Order.cs
~~~

**Read**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**Read**

~~~
<project>\tests\Shop.Tests\Shop.Tests.csproj
~~~

**Read**

~~~
<project>\Directory.Build.props
~~~

**Edit**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Edit**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**PowerShell**

~~~
dotnet test tests/Shop.Tests/Shop.Tests.csproj; git status --short
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 19 ms - Shop.Tests.dll (net10.0)
~~~

I found the cause and fixed it: the invoice lines now add up to the order total minus the discount. All 4 tests pass. I didn't run the new test against the old code, and nothing is committed yet.

**Cause:** `Invoice.Create` rounded each line's share of the discount to cents separately, and nothing made the rounded shares add up to the full discount. For example, a 10.00 discount over three 10.00 lines became 3 × 3.33 = 9.99, so the invoice came to 20.01 instead of 20.00.

**Fix** (`src/Shop/Invoice.cs`): it now rounds the running discount after each line, and each line gets the difference from the previous one. The last line always brings the running discount to the full amount, so no cent is lost or added. Each line stays within a cent of its exact share.

**Test** (`tests/Shop.Tests/OrderTests.cs`): the new test splits discounts of 10 and 20 over three equal lines, covering both the case where shares round down and the case where they round up.

- **Identical lines can differ by a cent:** in the example, the discounts are 3.33, 3.34 and 3.33. This can't be avoided when the discount doesn't divide evenly.
- **Discounts must be in whole cents:** a discount like 3.333 (say, from an unrounded percentage) is still rounded to 3.33 on the invoice. If your callers calculate percentage discounts, they should round the discount before using it for both the invoice and the order total.
