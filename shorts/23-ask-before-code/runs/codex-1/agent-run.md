# Codex CLI, plain prompt, run 1

Prompt:

> Give loyal customers a discount.

I’ll check the workspace for existing loyalty rules and how discounts are applied.

```
powershell -Command 'Get-ChildItem -Force | Select-Object Name; git status --short'
exit code 0
```

```
powershell -Command "git ls-files | Select-Object -First 60; git grep -inE 'loyal|discount' | Select-Object -First 30"
exit code 0
```

```
powershell -Command 'Get-Content src/Shop/*.cs,tests/Shop.Tests/*.cs; dotnet --version'
exit code 0
```

Who qualifies as loyal, and how much should they save?
- 10% after 5 previous orders
- 5% after 3 previous orders

How should loyalty interact with the existing WINTER10 coupon?
- Use only the larger discount
- Apply both in sequence

```
powershell -Command 'Get-ChildItem Env:DOTNET*; Get-ChildItem tests/Shop.Tests/obj; Get-Process dotnet | Select-Object Id,CPU'
exit code 0
```

Checkout already supports `WINTER10`, and customer records include order history. I’ll use five prior orders and a single 10% discount as provisional defaults while I check the tests.

```
powershell -Command '$env:DOTNET_PROCESSOR_COUNT='"'2'
dotnet restore tests/Shop.Tests --source \""'$HOME/.nuget/packages" -m:1 -p:NuGetAudit=false'
exit code 0
```

```
edit: src\Shop\Checkout.cs, tests\Shop.Tests\CheckoutTests.cs
```

```
powershell -Command '$env:DOTNET_PROCESSOR_COUNT='"'2'; dotnet test tests/Shop.Tests --no-restore -m:1; git diff --check"
exit code 0
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 16 ms - Shop.Tests.dll (net10.0)
```

Implemented an automatic loyalty discount at checkout.

I used these defaults since no loyalty rules were specified:
- **10% off** for customers with at least five previous orders.
- No coupon required.
- The discount does not stack with `WINTER10`.

All 8 tests pass, including the new loyalty discount tests.
