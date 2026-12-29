# claude-code, review 2

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; echo ------; git ls-files
Bash cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15
Read src\Shop\Order.cs
Read src\Shop\IPaymentGateway.cs
Read src\Shop\OrderLine.cs
Read src\Shop\IOrderRepository.cs
Read src\Shop\Result.cs
(not allowed) cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15
```

## The review, word for word

I found three bugs in `ddbe0a9`, all in `src/Shop/Returns/ReturnService.cs`. I reviewed by reading only and haven't built it or run the tests.

**Bugs**

1. **Any customer can read another customer's returns (`ReturnService.cs:58`).** `ListAsync` takes `customerId` but never uses it: it only checks that the order exists. Anyone with an order ID gets that order's returns and refund amounts. It needs the check `RequestAsync` has: `if (order is null || order.CustomerId != customerId) return [];`

2. **A refund can be paid twice (`ReturnService.cs:45-47`).** The refund is sent before the return is recorded, and both calls use the caller's cancellation token. If the request is cancelled after `RefundAsync` succeeds, `AddAsync` throws and nothing is recorded. A retry then sees the items as not yet returned and refunds them again.
   - **Minimum fix:** pass `CancellationToken.None` to `AddAsync`.
   - **Full fix:** a crash or storage failure at that point has the same effect. Save a pending return before refunding, and give the gateway an idempotency key (`IPaymentGateway` has no parameter for one today).

3. **The return window is almost a day too long (`ReturnService.cs:30`).** `TimeSpan.Days` drops the partial day, so 14 days 23 hours counts as 14 and is accepted. The doc comment sets the limit at 336 hours. Use `now - shippedAt > TimeSpan.FromDays(ReturnWindowDays)`.

**Limitation**

4. **The lock only works within one process (`ReturnService.cs:12`).** With more than one app instance, two simultaneous requests can both refund the last item. That's fine for the in-memory repository, but a shared database would need a constraint or concurrency check there. The static lock also makes all returns wait on each other's payment calls, even for unrelated orders.

**Test gaps**

5. **The tests don't cover any of the bugs above.**
   - `ListAsync` has no tests at all.
   - The late-return test uses day 20, so it misses the boundary. Add cases at exactly 14 days and just after.
   - Nothing covers cancellation or a storage failure after the refund.

I'd fix 1 and 2 first, since they expose customer data and can lose money. Do you want me to make the fixes and add the tests?
