# Codex CLI, the invoice bug, run 2

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

## Agent

I’ll trace how the invoice applies discounts, reproduce the one-cent difference, and add a regression test with the fix.

**Command**

```powershell
powershell -Command 'git status --short; git ls-files | Select-Object -First 60'
```

**Command**

```powershell
powershell -Command 'Get-Content src/Shop/*.cs,tests/Shop.Tests/OrderTests.cs,Directory.Build.props'
```

**Edit** `./tests\Shop.Tests\OrderTests.cs`

**Command** (its log holds no result)

```powershell
powershell -Command 'dotnet test --no-restore | Select-Object -Last 18'
```

**Command**

```powershell
powershell -Command 'Get-Content tests/Shop.Tests/Shop.Tests.csproj; Get-ChildItem tests/Shop.Tests; dotnet --list-sdks'
```

**Command**

```powershell
powershell -Command '$env:DOTNET_CLI_TELEMETRY_OPTOUT='"'1'; dotnet test -p:NuGetAudit=false --source "'$HOME'"\\.nuget\\packages"
```

Test result:

```text
error MSB1001: Unknown switch.
```

**Command**

```powershell
powershell -Command '$env:DOTNET_CLI_TELEMETRY_OPTOUT='"'1'; dotnet test -p:NuGetAudit=false -p:RestoreSources="'$HOME'"\\.nuget\\packages -m:1"
```

Test result:

```text
Failed Shop.Tests.OrderTests.InvoiceAppliesEntireDiscountAcrossThreeEqualLines(discountCents: 2) [222 ms]
Failed Shop.Tests.OrderTests.InvoiceAppliesEntireDiscountAcrossThreeEqualLines(discountCents: 1) [< 1 ms]
Failed!  - Failed:     2, Passed:     2, Skipped:     0, Total:     4
```

## Agent

I reproduced both directions of the error. Across three equal lines, rounding each share independently loses a one-cent discount and turns a two-cent discount into three cents. I’ll round the running discount so each line accounts for rounding on earlier lines.

**Edit** `./src\Shop\Invoice.cs`

**Command**

```powershell
powershell -Command '$env:DOTNET_CLI_TELEMETRY_OPTOUT='"'1'; dotnet test -p:NuGetAudit=false -p:RestoreSources="'$HOME'"\\.nuget\\packages -m:1 | Select-Object -Last 2; git diff --check; git status --short"
```

Test result:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

## Agent

Fixed the invoice rounding bug in `Invoice.cs`.

**Cause:** Rounding each line’s discount independently could make the combined discount one cent too high or too low.

**Fix:** Round the cumulative discount and allocate the difference to each line, ensuring invoice lines add up to the order total minus the discount.

Added regression tests covering both rounding directions. Both failed before the fix and passed afterward.

**Verification:** All 4 tests pass.
