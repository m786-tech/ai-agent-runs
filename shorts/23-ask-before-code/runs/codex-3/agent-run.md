# Codex CLI, plain prompt, run 3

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

Who qualifies as loyal?
- At least 5 previous orders
- At least 3 previous orders
- Registered for at least a year

How much should they save?
- 10%
- 5%
- 15%

How should loyalty interact with WINTER10?
- Apply only the larger discount
- Apply both in sequence

Checkout already rounds the WINTER10 discount to cents. I’ll reuse that rounding rule and test the loyalty threshold and coupon interaction. The baseline test run is waiting on package restore, so I’ll try the local package cache.

```
powershell -Command 'dotnet restore --source "$HOME/.nuget/packages" -p:NuGetAudit=false -v minimal'
exit code 1
```

```
powershell -Command 'dotnet build src/Shop/Shop.csproj --no-restore 2>&1; Get-ChildItem tests/Shop.Tests/obj; Get-Command dotnet'
exit code 0
```

```
powershell -Command 'dotnet restore tests/Shop.Tests/Shop.Tests.csproj --source "$HOME/.nuget/packages" -m:1 -p:NuGetAudit=false'
exit code 0
```

```
powershell -Command 'dotnet test tests/Shop.Tests/Shop.Tests.csproj --no-restore -m:1'
exit code 0
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 22 ms - Shop.Tests.dll (net10.0)
```

All four existing tests passed. I’ll use five previous orders and 10% off as provisional defaults, with a single discount when WINTER10 also applies.

```
edit: src\Shop\Checkout.cs, tests\Shop.Tests\CheckoutTests.cs
```

```
powershell -Command 'dotnet test tests/Shop.Tests/Shop.Tests.csproj --no-restore -m:1; git diff --check; git status --short'
exit code 0
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 20 ms - Shop.Tests.dll (net10.0)
```

Implemented an automatic loyalty discount at checkout.

I used these defaults since no loyalty rules were specified.

- **10% off** for customers with at least five previous orders.
- No coupon required.
- Cannot be combined with `WINTER10`.

All 8 tests pass, including the new loyalty discount tests.
