# claude-code, review 2

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; git ls-files
Bash cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15
Read src\Shop\Order.cs
Read src\Shop\IPaymentGateway.cs
Read src\Shop\OrderLine.cs
Read src\Shop\IOrderRepository.cs
Read src\Shop\Result.cs
(not allowed) cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15
```

## The review, word for word

I found three bugs in the last commit (`172309a`, "Add item returns with refunds"). I reviewed it by reading the code and did not run the tests.

1. **Any customer can read another customer's returns** (`src/Shop/Returns/ReturnService.cs:61`). `ListAsync` takes a `customerId` but never uses it; it only checks that the order exists. Anyone with an order ID can see that order's returned quantities and refund amounts. `RequestAsync` does this correctly, so use the same check here: `order is null || order.CustomerId != customerId`.

2. **A refund can go out without being recorded, allowing a second refund** (`src/Shop/Returns/ReturnService.cs:45-47`). The return is saved after the refund, using the caller's cancellation token.
   - **Cause:** If the request is cancelled between the two calls, `AddAsync` throws. The customer has been paid, but no return exists.
   - **Effect:** A retry passes the "left to return" check and refunds the same items again. A failed save has the same result.
   - **Fix:** At a minimum, pass `CancellationToken.None` to `AddAsync`. To cover failed saves and crashes too, save a pending return before refunding and mark it complete afterwards, ideally with an idempotency key on the gateway call.

3. **The return window is almost a day too long** (`src/Shop/Returns/ReturnService.cs:30`). `TimeSpan.Days` drops the partial day, so `Days > 14` only becomes true at 15 full days. Returns are accepted until just under 360 hours, not the documented 336. Compare the full duration instead: `now - shippedAt > TimeSpan.FromDays(ReturnWindowDays)`.

**Test gaps:** the tests don't cover any of these cases.
- `ListAsync` has no tests at all.
- The late-return test uses day 20, so it misses the boundary. Add cases at exactly 14 days and just after.
- `FakePayments.AfterRefund` looks intended for simulating cancellation after a refund, but no test uses it.

**Before running multiple instances:** the static `SemaphoreSlim` only protects a single process, and it also makes returns for unrelated orders wait on each other during the gateway call. That works with the in-memory repository, but a shared database would need a per-order lock or a concurrency check there.
