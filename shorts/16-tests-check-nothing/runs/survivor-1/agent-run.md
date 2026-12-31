# survivor-1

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
**/*.{cs,csproj,sln,json,md}
```

I didn't add a test, because no test can kill this mutant: it behaves exactly like the original code.

The two versions differ only when `weightKg` is exactly 5. There, the mutant enters the branch and adds `Math.Ceiling(5 - 5) * 0.80m`, which is 0. The cost is 4.90 either way, and free shipping and express are applied afterwards in the same way. This is from reading the code; I haven't run the tests or Stryker.

The boundary is already well tested: `ShippingTests.cs` covers 5 kg → 4.90, 5.01 kg → 5.70 and 6 kg → 5.70.

To get it out of the report, you have two options:

1. **Suppress it (my recommendation).** This leaves the logic alone and records why. Put this above line 15 of `src/Shop/Shipping.cs`:
   ```csharp
   // Stryker disable once Equality : equivalent mutant, at exactly 5 kg the surcharge is 0 either way
   if (weightKg > 5) cost += Math.Ceiling(weightKg - 5) * 0.80m;
   ```
   The downside is that it also hides the useful `weightKg < 5` mutant on that line, which the existing tests should already kill.

2. **Remove the comparison.** With no `>` there, this mutant can't be generated, but you'd be changing production code just to satisfy the tool:
   ```csharp
   cost += Math.Max(0m, Math.Ceiling(weightKg - 5)) * 0.80m;
   ```

Leaving the survivor as it is would be fine too, unless you enforce a strict score threshold. Do you want me to apply the suppression?
