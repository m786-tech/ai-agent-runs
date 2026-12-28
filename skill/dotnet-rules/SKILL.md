---
name: dotnet-rules
description: Our team's rules for C# code. Use whenever you write or change C# code or tests in this repository.
---

# Our C# rules

Older code in this repository breaks some of these rules. Follow the rules, not the older code. Do not rewrite older code you were not asked to change.

1. **Expected failures return `Result`.** A broken business rule returns `Result.Failure("order.code", "message")`. Throw only for a bug of the caller.
2. **Time comes from `TimeProvider`.** Pass it in. Never call `DateTime.Now`, `DateTime.UtcNow` or `DateTimeOffset.UtcNow`, not in tests either.
3. **Test names say the behaviour:** `Cancel_AfterShipping_Fails`, in the form `Method_Situation_Result`.
4. **Test the edge.** For a limit, test the last value that passes and the first one that fails.

Before you finish, run `dotnet test` and check the changed files against these four rules.
