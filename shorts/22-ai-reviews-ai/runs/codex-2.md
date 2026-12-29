# codex, review 2

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat | Select-Object -First 55'
'Get-Content src/Shop/Returns/*.cs,tests/Shop.Tests/Return*.cs; git ls-files src'
'Get-Content src/Shop/*.cs; Get-Content README*; git status --short'
```

## The review, word for word

Reviewed commit `76b491d` — Add item returns with refunds.

I found four problems in `src/Shop/Returns/ReturnService.cs`.

| Priority | Lines | Problem |
|---|---|---|
| **P1** | 61–64 | **Unauthorized access to return history.** `ListAsync` ignores `customerId`. Any customer who knows another customer's order ID can retrieve their return and refund history. |
| **P1** | 46–48 | **Duplicate refunds on failure or cancellation.** Payment is refunded before the return is recorded. If `AddAsync` fails or is cancelled, a retry can refund the same items again. |
| **P2** | 30 | **Incorrect return deadline.** `TimeSpan.Days` truncates fractional days. A return submitted 14 days and 23 hours after shipping is accepted despite the documented 336-hour limit. Compare the full duration against `TimeSpan.FromDays(ReturnWindowDays)`. |
| **P2** | 12, 37–55 | **Global lock serializes unrelated returns.** The static semaphore blocks every return while one payment is processing. It also provides no protection across application instances, allowing concurrent over-refunds with shared storage. |

### Missing regression tests

- Listing another customer's returns.
- Returning an item exactly 336 hours after shipping and immediately afterward.
- Successful refund followed by repository failure or cancellation.
- Concurrent returns for the same and different orders.

**Recommendation:** Address both P1 findings before merging.

This was a static review. I did not run the test suite.
