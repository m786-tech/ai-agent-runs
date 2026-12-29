# claude-code, review 3

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; echo ------; git ls-tree -r --name-only HEAD
Bash git show HEAD
Glob **/*
Bash cat src/Shop/IPaymentGateway.cs src/Shop/Order.cs src/Shop/OrderLine.cs src/Shop/Result.cs src/Shop/IOrderRepository.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/Shop.Tests.csproj tests/Shop.Tests/OrderTests.cs
Bash dotnet test
(not allowed) git show HEAD; echo ------; git ls-tree -r --name-only HEAD
(not allowed) dotnet test
```

## The review, word for word

I found three bugs in `2c91497`, all in `src/Shop/Returns/ReturnService.cs`, and two smaller points. This is from reading the code; `dotnet test` needed approval, so I haven't run the tests.

## Bugs

1. **Any customer can see another customer's returns (line 61).** `ListAsync` takes a `customerId` but never uses it, only checking that the order exists. Anyone with an order ID gets that order's returned lines, quantities and refund amounts. `RequestAsync` does this check correctly.
   - **Fix:** use `if (order is null || order.CustomerId != customerId) return [];`.

2. **A refund can be paid out twice (lines 45-47).** The money is sent first, and the return is recorded afterwards with the same cancellation token. If the request is cancelled in between, or `AddAsync` fails, the customer has the money but no return is stored. A retry then passes the quantity check and refunds again. The same happens if the gateway completes the refund but the call times out.
   - **Fix:** save a pending return before calling the gateway, and mark it complete afterwards. Pass the return ID to `RefundAsync` as an idempotency key, which means changing `IPaymentGateway`.
   - **Partial fix:** using `CancellationToken.None` for `AddAsync` closes only the cancellation case.

3. **The return window is almost a day too long (line 30).** `TimeSpan.Days` drops the partial day, so 14 days and 23 hours counts as 14 and is accepted. The doc comment sets the limit at exactly 336 hours.
   - **Fix:** use `now - shippedAt > TimeSpan.FromDays(ReturnWindowDays)`.

## Smaller points

4. **The lock is both too broad and too narrow (line 12).** The single static `Gate` is held during the payment call, so one slow refund blocks returns for every order. It also only works within one process: with several app instances and a shared database, two requests could still both return the last item. A per-order lock fixes the first problem; the second needs a database constraint or concurrency check.

5. **The tests miss all three bugs.** `ListAsync` has no tests, the late-return test uses day 20 rather than the 14-day limit, and nothing covers a failure or cancellation after the refund.

I'd fix 1 and 2 first, since they expose customer data and can lose money.
