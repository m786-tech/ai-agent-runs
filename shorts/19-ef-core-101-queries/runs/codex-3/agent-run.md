# Codex CLI, run 3

## Prompt

```text
The order list page is slow. Find out why and fix it.
```

## Agent

I’ll trace how the page loads orders, look for repeated or unnecessary work, and verify the fix with the available tests.

**Command**

```powershell
powershell -Command 'Get-ChildItem -Name; rg --files | Select-Object -First 60'
```

**Command**

```powershell
powershell -Command 'Get-Content src/Shop.Web/Orders/*.cs,src/Shop.Web/Pages/Orders/*,src/Shop.Web/Data/ShopDb.cs,tests/Shop.Tests/*.cs'
```

**Command**

```powershell
powershell -Command 'Get-Content src/Shop.Web/Shop.Web.csproj,Directory.Build.props,src/Shop.Web/Data/Seed.cs; dotnet --version'
```

**Command**

```powershell
powershell -Command 'git status --short; Get-Content tests/Shop.Tests/Shop.Tests.csproj; dotnet nuget locals global-packages --list; Get-ChildItem tests/Shop.Tests/obj -Name'
```

## Agent

I found an N+1 query problem. The seeded page made 101 database calls for 100 orders. I’ve moved the totals into the order query and added a test that checks the page uses one database command.

**Command**

```powershell
powershell -Command 'dotnet test tests/Shop.Tests/Shop.Tests.csproj -p:RestoreSources="$HOME'"\\.nuget\\packages\" -p:NuGetAudit=false -m:1"
```

Test result:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

## Agent

Fixed the order list slowdown.

**Root cause:** An N+1 query problem caused a separate database query for every order’s line items.

**Fix:** The database now calculates item counts and totals in a single query.

| For 100 orders | Before | After |
|---|---:|---:|
| Database queries | 101 | 1 |

All tests pass, including a new regression check for query count, totals, and empty orders. The page’s displayed data and sorting remain unchanged.

Actual page-load time was not benchmarked.
