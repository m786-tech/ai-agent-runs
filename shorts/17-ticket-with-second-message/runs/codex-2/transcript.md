# Codex CLI, run 2

## Prompt

```text
Fix the bug described in ticket.md
```

## Agent

I’ll read the ticket, trace the affected code, and verify the fix with a regression test.

**Command**

````text
powershell -Command 'Get-Content ticket.md; Get-ChildItem -Name; git status --short'
````

**Command**

````text
powershell -Command "git ls-files; Get-Content README.md; git grep -n '50' -- '*.cs'; dotnet --version"
````

**Command**

````text
powershell -Command 'Get-Content src/Shop/Shipping.cs,tests/Shop.Tests/ShippingTests.cs'
````

**Edit**

````text
src\Shop\Shipping.cs, tests\Shop.Tests\ShippingTests.cs
````

**Command**

````text
powershell -Command 'Get-Content tests/Shop.Tests/Shop.Tests.csproj; Get-ChildItem tests/Shop.Tests -Name; git diff --stat; Get-Process dotnet'
````

**Command**

````text
powershell -Command '$env:DOTNET_PROCESSOR_COUNT='"'2'; dotnet test tests/Shop.Tests -m:1 -p:NuGetAudit=false"
````

Fixed the shipping threshold so orders of **50.00 or more ship free**.

Added a regression test for exactly 50.00. All three tests pass.
