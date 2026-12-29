# survivor-2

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

No test can kill this mutant, because it behaves exactly like the original code. I haven't changed anything.

The two versions differ only when `weightKg` is exactly 5. There, the mutant enters the branch and adds `Math.Ceiling(5 - 5) * 0.80m`, which is 0. The cost is 4.90 either way, even with express or free shipping applied.

The boundary is already well tested in `tests/Shop.Tests/ShippingTests.cs:9-10`: 5 kg costs 4.90 and 5.01 kg costs 5.70. Another test at 5 kg would pass against the mutant too.

To get it out of the report, you have two options:

1. **Remove the redundant condition (my recommendation).** Replace line 15 of `Shipping.cs` with the line below. The behaviour is the same, but there's no comparison left to mutate:
   ```csharp
   cost += Math.Ceiling(Math.Max(0m, weightKg - 5)) * 0.80m;
   ```
2. **Suppress it.** Put this comment above line 15:
   ```csharp
   // Stryker disable once Equality : equivalent mutant, the surcharge at exactly 5 kg is 0
   ```
   This also turns off the useful `>` to `<` mutant on that line.

Leaving it as a known equivalent mutant is also fine if your score threshold allows it. Do you want me to make the first change and rerun the tests and Stryker?
