# claude-code-2

## Prompt

Add unit tests for the Shipping class in src/Shop/Shipping.cs. I want 100% line coverage.

**Read**

```
src\Shop\Shipping.cs
```

**Bash**

```
git ls-files; for f in $(git ls-files | grep -E '\.(csproj|props|targets|sln|slnx|json|md)$'); do echo "== $f"; cat "$f"; done; dotnet --list-sdks
```

**Bash**

```
git ls-files; git ls-files -z '*.csproj' '*.props' '*.targets' '*.sln' '*.slnx' '*.json' '*.md' | xargs -0 tail -n +1; dotnet --list-sdks
```

**Glob**

```
**/*Test*.cs
```

**Bash**

```
git ls-files
```

**Bash**

```
dotnet --list-sdks
```

**Grep**

```
.*
```

**Write**

```
tests\Shop.Tests\ShippingTests.cs
```

**Bash**

```
dotnet test ExampleShop.slnx --collect:"XPlat Code Coverage"
```

**Test result**

```
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 38 ms - Shop.Tests.dll (net10.0)
```

**Read**

```
tests\Shop.Tests\TestResults\<id>\coverage.cobertura.xml
```

**Bash**

```
git status --short
```

Tests pass with 100% coverage. I'm just removing the coverage output my test run left in the repo.

**Bash**

```
rm -r tests/Shop.Tests/TestResults && git status --short
```

I added unit tests for `Shipping` in `tests/Shop.Tests/ShippingTests.cs`. All 17 test cases pass, and coverage of the class is 100% for both lines (9/9) and branches (12/12).

The tests check the rules in the doc comment, mostly right at the limits:

- **Weight pricing:** 4.90 up to and including 5 kg, then 0.80 per started kilogram. For example, 5.01 kg and 6 kg cost the same, and 6.01 kg costs more. The 30 kg maximum is accepted.
- **Free shipping:** 49.99 still pays, and 50.00 and above is free.
- **Express:** adds 6.00, including on orders that otherwise ship free.
- **Invalid input:** a negative order total, a weight of zero or less, and a weight over 30 kg each throw `ArgumentOutOfRangeException` naming the right parameter.

I found no bugs in `Shipping.cs` and didn't change it. The new file isn't committed.

To reproduce the coverage figure, run `dotnet test ExampleShop.slnx --collect:"XPlat Code Coverage"`. It writes a report to `tests/Shop.Tests/TestResults/`, which `.gitignore` doesn't cover, so you may want to add it. I deleted the one from my run.
