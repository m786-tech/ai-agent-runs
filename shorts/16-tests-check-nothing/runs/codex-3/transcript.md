# codex-3

## Prompt

Add unit tests for the Shipping class in src/Shop/Shipping.cs. I want 100% line coverage.

I’ll inspect `Shipping` and the existing tests, then add coverage and verify it with the project’s test runner.

**Command**

```
"C:\\WINDOWS\\System32\\WindowsPowerShell\\v1.0\\powershell.exe" -Command "Get-Content src/Shop/Shipping.cs; git ls-files '*csproj' '*Tests.cs' 'AGENTS.md' | Select-Object -First 35; dotnet --version"
```

**Command**

```
"C:\\WINDOWS\\System32\\WindowsPowerShell\\v1.0\\powershell.exe" -Command 'Get-Content tests/Shop.Tests/*.csproj; Get-ChildItem tests/Shop.Tests; Get-Content tests/Shop.Tests/*.cs; git status --short'
```

**Command**

```
"C:\\WINDOWS\\System32\\WindowsPowerShell\\v1.0\\powershell.exe" -Command "@'
namespace Shop.Tests;

public class ShippingTests
{
    [Theory]
    [InlineData(0, 0.01, false, 4.90)]
    [InlineData(49.99, 5, false, 4.90)]
    [InlineData(49.99, 5.01, false, 5.70)]
    [InlineData(49.99, 6, false, 5.70)]
    [InlineData(49.99, 6.01, true, 12.50)]
    [InlineData(49.99, 30, false, 24.90)]
    [InlineData(50, 30, false, 0)]
    [InlineData(51, 6, true, 6)]
    public void Cost_AppliesWeightAndExpressChargesAndFreeShipping(
        decimal orderTotal, decimal weightKg, bool express, decimal expected)
    {
        Assert.Equal(expected, Shipping.Cost(orderTotal, weightKg, express));
    }

    [Fact]
    public void Cost_RejectsNegativeOrderTotal()
    {
        Assert.Throws<ArgumentOutOfRangeException>(\"orderTotal\",
            () => Shipping.Cost(-0.01m, 1m, false));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(30.01)]
    public void Cost_RejectsInvalidWeightEvenForFreeShipping(decimal weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>(\"weightKg\",
            () => Shipping.Cost(50m, weightKg, false));
    }
}
'@ | Set-Content tests/Shop.Tests/ShippingTests.cs
dotnet test tests/Shop.Tests --collect:\"XPlat Code Coverage\" -p:NuGetAudit=false"
```

**Test result**

```
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12, Duration: 25 ms - Shop.Tests.dll (net10.0)
```

**Command**

```
"C:\\WINDOWS\\System32\\WindowsPowerShell\\v1.0\\powershell.exe" -Command "(Select-String -Path tests/Shop.Tests/TestResults/*/*.xml -Pattern 'class name=\"Shop.Shipping\"').Line; git status --short"
```

**Command**

```
"C:\\WINDOWS\\System32\\WindowsPowerShell\\v1.0\\powershell.exe" -Command 'Remove-Item -LiteralPath tests/Shop.Tests/TestResults/<id>/coverage.cobertura.xml; git status --short'
```

Added 12 xUnit test cases in [ShippingTests.cs](tests/Shop.Tests/ShippingTests.cs).

Verified with Coverlet:

- **Line coverage: 100%**
- **Branch coverage: 100%**
- All 12 tests passed.

Tests cover weight boundaries, rounding, free shipping, express surcharges, and invalid inputs. Production code remains unchanged.
