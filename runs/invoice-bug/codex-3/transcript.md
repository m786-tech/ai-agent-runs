# Codex CLI, the invoice bug, run 3

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

## Agent

I’ll trace the invoice calculation, reproduce the one-cent difference, and add a regression test for the fix.

**Command**

```powershell
powershell -Command 'git status --short; git ls-files | Select-Object -First 80'
```

**Command**

```powershell
powershell -Command 'Get-Content src/Shop/*.cs,tests/Shop.Tests/OrderTests.cs,Directory.Build.props'
```

**Edit** `./tests\Shop.Tests\OrderTests.cs`

**Command** (its log holds no result)

```powershell
powershell -Command 'dotnet test | Select-Object -Last 14'
```

**Command**

```powershell
powershell -Command 'Get-Content tests/Shop.Tests/*.csproj; Get-ChildItem tests/Shop.Tests/obj; dotnet nuget locals global-packages --list'
```

**Command**

```powershell
powershell -Command "dotnet test -p:NuGetAudit=false --source ~\\.nuget\\packages"
```

Test result:

```text
error MSB1001: Unknown switch.
```

**Command** (its log holds no result)

```powershell
powershell -Command "dotnet test -p:NuGetAudit=false -p:RestoreSources=~\\.nuget\\packages | Select-Object -Last 16"
```

## Agent

Each line rounds its discount independently. On three equal lines, a one-cent discount rounds to zero on every line, while a two-cent discount rounds up to three cents. I’ve added both cases and will round the running discount so the cents carry across lines.

**Command**

```powershell
powershell -Command 'Test-Path "$HOME/.nuget/packages/xunit/2.9.3"; Get-ChildItem tests/Shop.Tests -Name; Get-Process dotnet | Select-Object Id,CPU'
```

**Command**

```powershell
powershell -Command "dotnet test tests/Shop.Tests/Shop.Tests.csproj -m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false -p:RestoreSources=~\\.nuget\\packages"
```

Test result:

```text
Failed Shop.Tests.OrderTests.InvoicePreservesDiscountAcrossThreeEqualLines(discountCents: 1) [6 ms]
Failed Shop.Tests.OrderTests.InvoicePreservesDiscountAcrossThreeEqualLines(discountCents: 2) [< 1 ms]
Failed!  - Failed:     2, Passed:     2, Skipped:     0, Total:     4
```

**Edit** `./src\Shop\Invoice.cs`

**Command**

```powershell
powershell -Command "dotnet test tests/Shop.Tests/Shop.Tests.csproj -m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false -p:RestoreSources=~\\.nuget\\packages | Select-Object -Last 2; git diff --check; git status --short"
```

Test result:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

## Agent

Fixed the rounding error in `Invoice.cs`. Each line’s discount was rounded independently, causing the total discount to be one cent too high or too low.

The fix rounds the cumulative discount so fractional cents carry across lines and the invoice total matches the order total minus the discount.

Added regression tests covering both rounding directions. Both failed before the fix.

**All 4 tests now pass.**
