# Codex CLI, the invoice bug, run 1

## Prompt

```text
Customers report that the invoice is sometimes one cent off: the lines of the invoice do not add up to the order total minus the discount. Find the cause and fix it. Add a test.
```

## Agent

I’ll trace how the invoice applies discounts, reproduce the one-cent mismatch, and add a regression test for the fix.

**Command**

```powershell
powershell -Command 'Get-ChildItem -Name; git ls-files | Select-Object -First 60'
```

**Command**

```powershell
powershell -Command 'Get-Content src/Shop/*.cs,tests/Shop.Tests/*.cs,Directory.Build.props; dotnet --version'
```

**Command** (its log holds no result)

```powershell
powershell -Command '$p='"'tests/Shop.Tests/OrderTests.cs'
"'$s=Get-Content $p -Raw
$s=$s.Insert($s.LastIndexOf('"'}'),@'
    
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void InvoiceAppliesEntireDiscountAcrossThreeEqualLines(int cents)
    {
        OrderLine[] lines = [new(\"Mug\", 1, 1m), new(\"Pen\", 1, 1m), new(\"Card\", 1, 1m)];
        var discount = cents / 100m;

        var invoice = Invoice.Create(lines, discount);

        Assert.Equal(3m - discount, invoice.Sum(line => line.Amount));
        Assert.All(invoice, line => Assert.InRange(line.Amount, 0.99m, 1m));
    }

'@)
Set-Content "'$p ($s -replace '"'(?m)"'^    '"\\r?"'$'"','') -NoNewline
dotnet test -p:NuGetAudit=false | Select-Object -Last 22"
```

## Agent

Each line rounds its discount independently. On three equal lines, a one-cent discount rounds to zero on every line, while a two-cent discount rounds up to three cents. I’ve added tests for both cases and will round the running discount so the shares add up.

**Command**

```powershell
powershell -Command 'Get-Content tests/Shop.Tests/*.csproj; Get-ChildItem tests/Shop.Tests; Get-Content tests/Shop.Tests/OrderTests.cs | Select-Object -Last 17; Get-ChildItem ~/.nuget/packages -Name | Select-Object -First 20'
```

**Command** (its log holds no result)

```powershell
powershell -Command 'dotnet restore --source "$HOME/.nuget/packages"; dotnet test --no-restore | Select-Object -Last 15'
```

**Command**

```powershell
powershell -Command '$p='"'src/Shop/Invoice.cs'
"'$s=Get-Content $p -Raw
$s=$s.Substring(0,$s.IndexOf("        return lines"))+@'"'

        // Round the cumulative discount so each line carries forward any rounding error.
        var invoice = new List<InvoiceLine>(lines.Count);
        decimal subtotal = 0m;
        decimal allocated = 0m;
        foreach (var line in lines)
        {
            subtotal += line.Total;
            var target = subtotal == total ? discount : Math.Round(discount * subtotal / total, 2);
            var share = target - allocated;
            invoice.Add(new InvoiceLine(line.Product, line.Total - share));
            allocated = target;
        }
        return invoice;
    }
}
'@
Set-Content "'$p $s
git diff --check; Get-ChildItem ~/.nuget/packages/xunit -Name; Get-ChildItem Env:DOTNET*'
```

**Command** (its log holds no result)

```powershell
powershell -Command '$env:DOTNET_CLI_HOME=$PWD.Path
$env:NUGET_PACKAGES="$HOME/.nuget/packages"
$env:DOTNET_CLI_TELEMETRY_OPTOUT=1
dotnet test -p:RestoreSources="$HOME/.nuget/packages" -p:NuGetAudit=false --disable-build-servers'
```

**Command**

```powershell
powershell -Command 'git status --short; Get-Process dotnet | Select-Object Id,CPU; Get-ChildItem tests/Shop.Tests/obj -Name; dotnet --list-sdks'
```

**Command**

```powershell
powershell -Command '$env:DOTNET_PROCESSOR_COUNT=1
dotnet test tests/Shop.Tests/Shop.Tests.csproj -m:1 -p:UseSharedCompilation=false -p:RestoreSources="$HOME/.nuget/packages" -p:NuGetAudit=false'
```

Test result:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

**Command**

```powershell
powershell -Command 'Move-Item -LiteralPath .dotnet -Destination tests/Shop.Tests/obj/cli-home; git status --short'
```

## Agent

Fixed the one-cent invoice discrepancy.

**Cause:** Each line’s discount was rounded independently, causing rounding errors to accumulate.

**Fix:** `Invoice.Create` now rounds the cumulative discount and allocates the difference to each line, ensuring invoice lines add up to the order total minus the discount.

Added regression tests covering both over- and under-discounting.

**Verification:** All 4 tests passed.
