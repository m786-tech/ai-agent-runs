# codex, review 2

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat --oneline | Select-Object -First 60'
'Get-Content src/Shop/Returns/*.cs,tests/Shop.Tests/Return*.cs; git ls-files src'
"Get-Content src/Shop/Order*.cs,src/Shop/IPaymentGateway.cs; git status --short; Select-String -Path src/Shop/Returns/ReturnService.cs -Pattern 'Days >|RefundAsync|order is null|WaitAsync'"
```

## The review, word for word

Reviewed commit `5c2c68f` — Add item returns with refunds.

I found four problems in `src/Shop/Returns/ReturnService.cs`.

1. **High — Duplicate refunds after cancellation or persistence failure (lines 46–48).** The payment gateway issues the refund before the return is recorded. If cancellation or a repository failure occurs between those operations, retrying can refund the same items again. Use durable return records and idempotent refund processing.

2. **High — Customers can read other customers’ returns (line 62).** `ListAsync` checks whether the order exists but ignores `customerId`. Anyone with another customer's order ID can retrieve their return history and refund amounts. Apply the ownership check already used in `RequestAsync`.

3. **Medium — Return window extends by almost 24 hours (line 30).** `TimeSpan.Days` truncates fractional days. A request 14 days and 23 hours after shipping is accepted despite the documented 336-hour limit. Compare the full elapsed duration against `TimeSpan.FromDays(ReturnWindowDays)`.

4. **Medium — Global semaphore serializes unrelated returns (lines 12, 37–54).** Every return waits for every other return, including external payment calls. A stalled payment gateway request blocks all customers. The semaphore also provides no protection across application processes. Use atomic repository-level quantity reservation.

**Test coverage:** The added tests miss all four scenarios. The existing `FakePayments.AfterRefund` hook makes the cancellation bug particularly straightforward to reproduce.

Review performed through static inspection. Tests were not run.
