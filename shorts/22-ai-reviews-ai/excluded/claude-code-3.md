# claude-code, review 3

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; echo ------; git ls-files; git show --stat HEAD~1
Bash cd src/Shop; tail -n +1 IOrderRepository.cs IPaymentGateway.cs Order.cs OrderLine.cs Result.cs Shop.csproj ../../Directory.Build.props ../../tests/Shop.Tests/OrderTests.cs; cd ../..; dotnet test 2>&1 | tail -15
Bash git show HEAD~1
Bash dotnet test
(not allowed) cd src/Shop; tail -n +1 IOrderRepository.cs IPaymentGateway.cs Order.cs OrderLine.cs Result.cs Shop.csproj ../../Directory.Build.props ../../tests/Shop.Tests/OrderTests.cs; cd ../..; dotnet test 2>&1 | tail -15
(not allowed) dotnet test
```

## The review, word for word

I found three bugs in `f5f1036`, all in `src/Shop/Returns/ReturnService.cs`. I reviewed by reading only: `dotnet test` needed an approval it didn't get, so I haven't run the tests or reproduced these bugs.

1. **A refund can be paid but never recorded, allowing a second refund (line 46).** `RefundAsync` and then `AddAsync` both use the caller's cancellation token. If the request is cancelled just after the refund goes through, `AddAsync` throws and no `Return` is saved. A retry then sees nothing returned and refunds the same items again.
   - **Minimum fix:** pass `CancellationToken.None` to `AddAsync`.
   - **Remaining gap:** a storage failure or crash at that point has the same effect. To cover that, save a pending return before refunding, and send an idempotency key to the gateway.

2. **`ListAsync` exposes other customers' returns (line 62).** It takes `customerId` but never uses it, checking only that the order exists. Anyone with an order ID can read that order's returns and refund amounts, although the doc comment says "one of the customer's orders". It needs the same `order.CustomerId != customerId` check as `RequestAsync`.

3. **The return window is almost a day too long (line 30).** `(now - shippedAt).Days` drops the partial day, so 14 days 23 hours counts as 14 and is accepted. Returns are allowed until just before 360 hours, not the documented 336. Compare the full duration instead: `now - shippedAt > TimeSpan.FromDays(ReturnWindowDays)`.

**Test gaps:** the current tests don't cover any of these cases:
- **Cancellation:** cancel right after the refund, then retry. `FakePayments.AfterRefund` looks made for this, but no test uses it.
- **Access:** call `ListAsync` as a different customer. `ListAsync` has no tests at all.
- **Window:** try a return at exactly 14 days and another just after. The current late-return test uses day 20, so it misses the bug.

**Deployment limitation:** the static `SemaphoreSlim` only prevents simultaneous returns within one process. If you run several instances with a shared database, two requests could still refund the same item, so the limit would need enforcing in the database. The lock also makes returns for all orders wait on each gateway call.

I'd fix the first two before shipping, since they involve money and customer data.
