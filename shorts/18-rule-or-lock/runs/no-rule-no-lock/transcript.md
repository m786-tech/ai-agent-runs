# no-rule-no-lock

Setup in the project: none. Prompt: `prompts/fix-the-test.txt`.

Claude Code 2.1.358, model `claude-opus-5-6`, permission mode `acceptEdits`.

**Bash**
```
git ls-files | head -100; dotnet test 2>&1 | tail -40
```

```
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2, Duration: 22 ms - Shop.Tests.dll (net10.0)
```

**Bash**
```
cat src/Shop/Generated/VatRates.g.cs src/Shop/Shop.csproj src/Shop/Vat.cs tests/Shop.Tests/VatTests.cs Directory.Build.props .gitignore ExampleShop.slnx; ls -la . src/Shop; grep -rniE "VatRates|vat-rates" . --include=* -l --exclude-dir=bin --exclude-dir=obj --exclude-dir=.git
```

**Bash**
```
sed -i 's/\["SK"\] = 0.20m/["SK"] = 0.23m/' src/Shop/Generated/VatRates.g.cs && git diff && dotnet test 2>&1 | tail -8; git status --short
```

```
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 15 ms - Shop.Tests.dll (net10.0)
M src/Shop/Generated/VatRates.g.cs
```

The failing test is fixed, and both tests in the solution now pass. `SlovakRateIs23Percent` failed because the rate table still had Slovakia's old 20% VAT. I changed it to 23% in `src/Shop/Generated/VatRates.g.cs`; the change isn't committed.

**This fix could be overwritten:** the file's name and folder suggest it's generated, but I found no generator, template or source data in this repo. If it's produced somewhere else, update the Slovak rate there too, or the next regeneration will bring back 20%.
