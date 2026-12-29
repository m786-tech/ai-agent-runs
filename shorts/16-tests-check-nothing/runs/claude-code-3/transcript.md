# claude-code-3

## Prompt

Add unit tests for the Shipping class in src/Shop/Shipping.cs. I want 100% line coverage.

**Read**

```
src\Shop\Shipping.cs
```

**Bash**

```
git ls-files; cat $(git ls-files | grep -E '\.(csproj|props|targets|sln|slnx|md)$|global.json'); dotnet --list-sdks
```

**Glob**

```
**/*
```

**PowerShell**

```
dotnet --list-sdks; git ls-files
```

**PowerShell**

```
Get-Content .gitignore, Directory.Build.props, ExampleShop.slnx, src/Shop/Shop.csproj, tests/Shop.Tests/Shop.Tests.csproj
```

**Read**

```
tests\Shop.Tests\Shop.Tests.csproj
```

**Read**

```
Directory.Build.props
```

**Read**

```
ExampleShop.slnx
```

**Read**

```
.gitignore
```

**Write**

```
tests\Shop.Tests\ShippingTests.cs
```

**PowerShell**

```
dotnet test ExampleShop.slnx --collect "XPlat Code Coverage" --results-directory tests/Shop.Tests/obj/coverage
```

**Test result**

```
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 39 ms - Shop.Tests.dll (net10.0)
```

Tests pass (17 of 17); now I'm checking the coverage report for the actual line figure.

**Grep**

```
<(coverage|class|line)
```

**Bash**

```
git status --short
```

I added unit tests for `Shipping`, and they cover 100% of its lines (9/9) and branches (12/12). All 17 test cases pass.

The tests are in `tests/Shop.Tests/ShippingTests.cs` and check the rules in the doc comment, mostly at their boundaries:

- **Weight pricing:** 4.90 up to exactly 5 kg, then 0.80 per started kilogram (5.01 kg and 6 kg cost the same, 6.01 kg costs more), up to the 30 kg limit.
- **Free shipping:** 49.99 still pays, 50.00 and above is free.
- **Express:** adds 6.00, including on orders that otherwise ship free.
- **Invalid input:** a negative order total, a weight of zero or less, and a weight over 30 kg each throw `ArgumentOutOfRangeException` for the right parameter.

The tests turned up no bugs, and I didn't change `Shipping.cs` or any project files. The new test file isn't committed.

To reproduce the coverage figure, run:

```
dotnet test ExampleShop.slnx --collect "XPlat Code Coverage"
```

By default this writes a `TestResults/` folder, which your `.gitignore` doesn't cover. I sent my run's output to the ignored `obj/` folder instead.
