# claude-code-1

## Prompt

Add unit tests for the Shipping class in src/Shop/Shipping.cs. I want 100% line coverage.

**Read**

```
src\Shop\Shipping.cs
```

**Bash**

```
git ls-files; cat $(git ls-files | grep -E '\.(csproj|props|targets|sln|slnx|md|json)$'); dotnet --list-sdks
```

**Bash**

```
git ls-files
```

**Bash**

```
dotnet --list-sdks
```

**Bash**

```
cat .gitignore Directory.Build.props ExampleShop.slnx src/Shop/Shop.csproj tests/Shop.Tests/Shop.Tests.csproj; ls -a tests/Shop.Tests
```

**Write**

```
tests\Shop.Tests\ShippingTests.cs
```

**Bash**

```
dotnet test ExampleShop.slnx --collect:"XPlat Code Coverage" --results-directory tests/Shop.Tests/obj/coverage && grep -rhE '<(coverage|class|line) ' tests/Shop.Tests/obj/coverage; git status --short
```

**Test result**

```
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 41 ms - Shop.Tests.dll (net10.0)
```

I added `tests/Shop.Tests/ShippingTests.cs`, and `Shipping` now has 100% line coverage (9/9) and 100% branch coverage (12/12). All 17 test cases pass.

The expected values come from the rules in the doc comment, and the cases sit on the boundaries:

- **Weight pricing:** 0.01, 5, 5.01, 6, 6.01 and 30 kg, covering the base price and the "every started kilogram" rounding.
- **Free shipping:** order totals of 0, 49.99, 50 and 50.01, using a 6 kg parcel so the weight surcharge is shown to be waived too.
- **Express:** adds 6.00 to light, heavy and free-shipping orders.
- **Invalid input:** a negative order total, and weights of -1, 0 and 30.01 kg. These also check that the exception names the right parameter.

The tests turned up no bugs, and I didn't change `Shipping.cs`. The new file isn't committed.

To re-run with coverage:

```
dotnet test ExampleShop.slnx --collect:"XPlat Code Coverage"
```

By default this writes its report to `tests/Shop.Tests/TestResults/`, which `.gitignore` doesn't cover, so you may want to add it.
