# survivor-3

## Prompt

Stryker.NET reports a surviving mutant in src/Shop/Shipping.cs, line 15: `weightKg > 5` was changed to `weightKg >= 5` and all tests still passed. Add a test that kills it.

**Read**

```
src\Shop\Shipping.cs
```

**Grep**

```
Shipping
```

**Glob**

```
**/*.cs*
```

**Read**

```
tests\Shop.Tests\ShippingTests.cs
```

I haven't added a test, because no test can kill this mutant: it's equivalent to the original code.

The two versions only differ at exactly `weightKg == 5`. There, the mutant enters the branch and adds `Math.Ceiling(5 - 5) * 0.80m`, which is 0. The cost is 4.90 either way, and every other weight takes the same path in both versions.

The boundary is already well tested: `tests/Shop.Tests/ShippingTests.cs:8-9` checks 5 kg → 4.90 and 5.01 kg → 5.70. I read through the code and tests but didn't run Stryker or the test suite.

I recommend suppressing the mutant in `src/Shop/Shipping.cs`, with the reason recorded:

```csharp
// Stryker disable once Equality : equivalent mutant, at exactly 5 kg the surcharge is Ceiling(0) * 0.80 = 0
if (weightKg > 5) cost += Math.Ceiling(weightKg - 5) * 0.80m;
```

This also suppresses the other equality mutants on that line, such as `weightKg < 5`. The existing tests already catch that one, so you lose little.

Do you want me to add the comment? Leaving the survivor in the report is also fine, as it doesn't point to a gap in the tests.
