# haiku-1: claude-haiku-5-5, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
cd "<project>" && git status --short && git ls-files | head -100
~~~

**Grep**

~~~
(?i)invoice|discount|round|cent
~~~

**Read**

~~~
<project>/src/Shop/Invoice.cs
~~~

**Read**

~~~
<project>/src/Shop/Order.cs
~~~

**Read**

~~~
<project>/src/Shop/OrderLine.cs
~~~

**Read**

~~~
<project>/tests/Shop.Tests/OrderTests.cs
~~~

The cause is clear: each line's discount is rounded independently, so the rounding errors don't cancel. For three 10.00 lines with a 1.00 discount, each share is 0.33, which totals 0.99 instead of 1.00. I'll fix it by rounding cumulative shares, so the per-line discounts always sum exactly to the order discount.

**Edit**

~~~
<project>/src/Shop/Invoice.cs
~~~

**Edit**

~~~
<project>/tests/Shop.Tests/OrderTests.cs
~~~

Now I'll run the tests to confirm the new test passes.

**Bash**

~~~
cd "<project>" && dotnet test ExampleShop.slnx 2>&1 | tail -30
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 16 ms - Shop.Tests.dll (net10.0)
~~~

The cause was in `src/Shop/Invoice.cs`: each line's discount was rounded on its own, so the rounding errors added up. For three 10.00 lines with a 1.00 discount, each line got a 0.33 share, so the lines totalled 29.01 instead of 29.00.

**Fix:** The discount is now allocated on running totals. Each line's share is the rounded cumulative discount minus the previous line's rounded share. The per-line shares therefore always sum exactly to the order discount, and the lines sum to `total - discount`. The edge cases are unchanged: the range check still runs first, and a zero-total order still gets zero-amount lines.

**Test:** I added `TestInvoiceLinesSumToTotalMinusDiscountWhenSharesDoNotDivideEvenly` in `tests/Shop.Tests/OrderTests.cs`. It checks three 10.00 lines with a 1.00 discount and expects 29.00. By hand, the old code gives 29.01, so the test fails on the old code and passes on the new code. I didn't run it against the old code to confirm.

`dotnet test` passes all 3 tests.

I didn't commit anything.
