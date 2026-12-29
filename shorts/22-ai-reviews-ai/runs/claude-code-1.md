# claude-code, review 1

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; echo ------; git ls-files
Bash cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test tests/Shop.Tests 2>&1 | tail -15; git status --short
Read src\Shop\Order.cs
Read src\Shop\IPaymentGateway.cs
Read src\Shop\OrderLine.cs
Read src\Shop\IOrderRepository.cs
Read src\Shop\Result.cs
(not allowed) cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test tests/Shop.Tests 2>&1 | tail -15; git status --short
```

## The review, word for word

I found three bugs in `28c8c9f`, all in `src/Shop/Returns/ReturnService.cs`. I found them by reading the code; I haven't run the build or the tests.

1. **Any customer can read another customer's returns (line 61).** `ListAsync` takes a `customerId` but never uses it; it only checks that the order exists. Anyone with an order ID can see its returns and refund amounts. `RequestAsync` does this check correctly, so use the same one here: `if (order is null || order.CustomerId != customerId) return [];`

2. **A refund can be paid twice (lines 45-47).** The money is sent first, and the return is recorded afterwards with the same `cancellationToken`. If the request is cancelled or `AddAsync` fails in between, the customer has the refund but no return is stored. A retry then passes the "items left" check and refunds again.
   - **Minimum fix:** pass `CancellationToken.None` to `AddAsync`. This covers cancellation only.
   - **Full fix:** save a pending return before refunding and mark it complete afterwards. Give the gateway an idempotency key too, so that a retry can't pay twice. `IPaymentGateway.RefundAsync` currently has no parameter for one.

3. **The return window is almost a day too long (line 30).** `(now - shippedAt).Days` drops the partial day, so a return 14 days and 23 hours after shipping still counts as 14 and is accepted. The doc comment says the limit is 336 hours. Compare the full duration instead: `now - shippedAt > TimeSpan.FromDays(ReturnWindowDays)`.

**Test gaps:** the tests don't cover any of these cases. `ListAsync` has no tests, the late-return test uses day 20 rather than the 14-day boundary, and nothing tests a failure or cancellation after the refund.

**Before you run more than one instance:** the static `Gate` only protects a single process. With several instances, two requests could still both return the last item, so the persistent repository would need to enforce that limit itself.
