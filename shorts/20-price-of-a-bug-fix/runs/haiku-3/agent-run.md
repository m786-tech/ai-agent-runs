# haiku-3: claude-haiku-5-5, Claude Code 2.1.358, 2026-12-29

## Prompt

Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.

## What the agent did

**Bash**

~~~
cd "<project>" && git status --short && git ls-files && grep -ril "invoice" --exclude-dir=.git . 
~~~

**Bash**

~~~
cd "<project>" && cat src/Shop/Invoice.cs src/Shop/Order.cs src/Shop/OrderLine.cs src/Shop/Result.cs
~~~

**Bash**

~~~
cd "<project>" && cat tests/Shop.Tests/OrderTests.cs tests/Shop.Tests/Shop.Tests.csproj src/Shop/Shop.csproj Directory.Build.props
~~~

The cause looks like per-line rounding of the discount share. Let me confirm the toolchain works and reproduce the failure before changing anything.

**Bash**

~~~
cd "<project>" && dotnet --version && timeout 500000 dotnet test tests/Shop.Tests 2>&1 | tail -15
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 19 ms - Shop.Tests.dll (net10.0)
~~~

The build works and the existing tests pass. Next I'll add a regression test that reproduces the cent: three lines of 10 with a 1.00 discount. Each share is 0.3333…, which rounds to 0.33, so the lines sum to 29.01 instead of 29.00.

**Edit**

~~~
<project>/tests/Shop.Tests/OrderTests.cs
~~~

**Bash**

~~~
cd "<project>" && timeout 500000 dotnet test tests/Shop.Tests 2>&1 | grep -E "Failed|Assert|Expected|Actual|Passed!|error" | head -20
~~~

Test result:

~~~
Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3, Duration: 32 ms - Shop.Tests.dll (net10.0)
~~~

The test reproduces the bug (29.01 instead of 29). Now the fix: round the discount to cents once, then distribute those cents across the lines by largest remainder, so the per-line discounts always sum exactly to the order discount.

**Edit**

~~~
<project>/src/Shop/Invoice.cs
~~~

**Bash**

~~~
cd "<project>" && timeout 500000 dotnet test tests/Shop.Tests 2>&1 | grep -E "warning|error|Failed|Passed!|Expected|Actual" | head -20; git status --short
~~~

Test result:

~~~
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 28 ms - Shop.Tests.dll (net10.0)
~~~

The invoice now adds up to the order total minus the discount. All 3 tests pass, including the new regression test, and the build has no warnings.

**Cause:** `Invoice.Create` in `src/Shop/Invoice.cs` rounded each line's share of the discount to cents separately. When the shares don't divide evenly, the rounded values don't sum to the real discount. Three lines of 10.00 with a 1.00 discount each got 0.33 off, which is 0.99 in total, so the invoice summed to 29.01 instead of 29.00.

**Fix:** The discount is now rounded to cents once. Each line's exact share is floored to whole cents, and the cents lost to flooring go to the lines with the largest remainders, one cent each (ties go to the earlier line). The per-line discounts therefore always sum exactly to the order discount. The zero-total and out-of-range checks are unchanged.

**Test:** `TestInvoiceLinesAddUpToTotalMinusDiscountWhenSharesDoNotDivideEvenly` in `tests/Shop.Tests/OrderTests.cs`. I ran it before the fix and it failed with 29.01 versus the expected 29, then passed after the change.

I haven't committed anything. Only the two files above are modified.
