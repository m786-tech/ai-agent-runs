# opus-2: claude-opus-5-6, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash** (not allowed, did not run)

~~~
git ls-files | head -100; git ls-files | grep -v -i lock | head -30 | xargs tail -n +1
~~~

**Bash**

~~~
git ls-files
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
<project>\src\Shop\Order.cs
~~~

**Read**

~~~
<project>\src\Shop\OrderLine.cs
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

**Read**

~~~
<project>\src\Shop\Result.cs
~~~

**Edit**

~~~
<project>\src\Shop\Invoice.cs
~~~

**Edit**

~~~
<project>\tests\Shop.Tests\OrderTests.cs
~~~

**Bash**

~~~
dotnet test tests/Shop.Tests
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 16 ms - Shop.Tests.dll (net10.0)
~~~

The one-cent error is fixed: invoice lines now always add up to the order total minus the discount, for prices and discounts in whole cents. All tests pass, including the new ones.

**Cause:** `Invoice.Create` rounded each line's share of the discount separately. For example, a €10 discount over three €10 lines gave three shares of 3.33. Only 9.99 was taken off, so the invoice came to 20.01 instead of 20.00.

**Fix (`src/Shop/Invoice.cs`):** the code now rounds the discount accumulated so far, and each line gets the difference from the previous line. The last line brings that to exactly the full discount. No line can go below zero or above its original price.

**Test (`tests/Shop.Tests/OrderTests.cs`):** `TestInvoiceAddsUpWhenSharesAreRounded` covers shares that round down, shares that round up, and one-cent lines. I didn't run it against the old code.

**What changes on invoices:**
- Identical lines can differ by a cent, such as 6.67, 6.66 and 6.67, because the extra cent has to go somewhere.
- If you regenerate an old invoice, single lines may shift by a cent, even where the sum was already right.

I haven't committed the changes.
