# Codex CLI, plain prompt, run 2

Prompt:

> Give loyal customers a discount.

I’ll check how the project handles customers and pricing, and look for any existing loyalty rules.

```
powershell -Command 'Get-ChildItem -Force; git ls-files | Select-Object -First 60'
exit code 0
```

```
powershell -Command 'Get-Content src/Shop/*.cs,tests/Shop.Tests/*.cs; dotnet --version'
exit code 0
```

Who qualifies as loyal, and how much should they save? The shop tracks past orders, spending and registration date.
- 10% off after 5 past orders
- 5% off after 3 past orders

How should loyalty interact with the existing WINTER10 coupon?
- Apply only the better discount
- Apply both, with the coupon on the reduced total

```
powershell -Command 'Get-ChildItem ~/.nuget/packages/xunit; Get-ChildItem tests/Shop.Tests/obj; git log -3 --oneline'
exit code 0
```

```
powershell -Command 'Get-Process dotnet | Select-Object Id,CPU,StartTime; Get-ChildItem Env:DOTNET*; Get-ChildItem tests/Shop.Tests'
exit code 0
```

Checkout already rounds the `WINTER10` discount to cents. I’ll use the same rounding for loyalty and test what happens when both discounts apply.

```
powershell -Command '$env:DOTNET_PROCESSOR_COUNT="2"; dotnet test tests/Shop.Tests/Shop.Tests.csproj -m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false -p:RestoreSources="$HOME/.nuget/packages"'
exit code 0
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 23 ms - Shop.Tests.dll (net10.0)
```

I found no existing loyalty policy, so I’ll use a provisional rule of 10% off starting with the sixth order. Customers who also enter `WINTER10` will receive 10% once.

```
edit: src\Shop\Checkout.cs, tests\Shop.Tests\CheckoutTests.cs
```

```
powershell -Command '$env:DOTNET_PROCESSOR_COUNT="2"; dotnet test tests/Shop.Tests/Shop.Tests.csproj -m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false -p:RestoreSources="$HOME/.nuget/packages" | Select-Object -Last 2; git diff --check; git status --short'
exit code 0
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 19 ms - Shop.Tests.dll (net10.0)
```

Implemented an automatic loyalty discount at checkout.

I assumed the following rules:
- **10% off** for customers with at least five previous orders.
- Loyalty discounts do not stack with `WINTER10`.
- Discounts are rounded to the nearest cent.

All 8 tests pass, including the new loyalty eligibility and coupon tests.
