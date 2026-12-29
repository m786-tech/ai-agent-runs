# claude-code, review 1

Claude Code 2.1.358, `claude-opus-5-6`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
Bash git show HEAD; echo ------; git ls-files
Bash cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15; git status --short
Read src\Shop\Order.cs
Read src\Shop\IPaymentGateway.cs
Read src\Shop\OrderLine.cs
Read src\Shop\IOrderRepository.cs
Read src\Shop\Result.cs
(not allowed) cat src/Shop/*.cs src/Shop/Shop.csproj Directory.Build.props tests/Shop.Tests/OrderTests.cs; dotnet test 2>&1 | tail -15; git status --short
```

## The review, word for word

I found three bugs in the last commit (`47a1a5f`, "Add item returns with refunds"). I reviewed it by reading and did not run the tests.

**Bugs**

1. **High: a customer can be refunded twice for the same item** (`src/Shop/Returns/ReturnService.cs:46-48`).
   - The refund goes out first, and the return is recorded afterwards with the same `cancellationToken`. If the request is cancelled between the two (e.g. the client disconnects), `AddAsync` throws. The money has been sent but no return is stored, so a retry passes the quantity check and refunds again. Any other failure in `AddAsync` has the same effect.
   - Minimal fix: pass `CancellationToken.None` to `AddAsync`.
   - More robust fix: store a pending return before refunding, then mark it complete, and give the gateway an idempotency key. This also covers crashes, storage failures and a refund call that times out after succeeding.

2. **High: any customer can see another customer's returns** (`src/Shop/Returns/ReturnService.cs:59-65`).
   - `ListAsync` takes `customerId` but never uses it, so anyone with an order ID gets that order's returns and refund amounts.
   - Fix: use the same check as `RequestAsync`: `if (order is null || order.CustomerId != customerId) return [];`

3. **Medium: the return window is almost a day too long** (`src/Shop/Returns/ReturnService.cs:30`).
   - `TimeSpan.Days` drops the partial day, so 14 days and 23 hours counts as `14` and is accepted. The doc comment says the limit is 336 hours, but returns are accepted until just before 360.
   - Fix: `if (now - shippedAt > TimeSpan.FromDays(ReturnWindowDays))`

**Test gaps**

The current tests would not catch any of these bugs:
- **Cancellation:** nothing cancels after the refund. `FakePayments.AfterRefund` looks made for this, but no test uses it.
- **`ListAsync`:** it has no tests at all, including for access by another customer.
- **Return window:** the only late case is day 20. Add one at exactly 14 days (accepted) and one just after (rejected).

**Design limitation**

- **The lock is global and works only within one process** (`src/Shop/Returns/ReturnService.cs:12`). It is held during the payment call, so one slow refund blocks returns for every order. It also won't prevent double returns if you run several instances. That is tolerable with the in-memory repository, but a persistent one will need a per-order lock or a database concurrency check.

I'd fix 1 and 2 before this ships. Do you want me to fix all three bugs and add the missing tests?
