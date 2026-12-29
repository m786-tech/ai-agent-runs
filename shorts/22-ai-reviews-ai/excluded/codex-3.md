# codex, review 3

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat --oneline | Select-Object -First 60'
'git show --format= HEAD; git ls-files src'
'Get-Content src/Shop/*.cs; Get-Content README*'
```

## The review, word for word

Reviewed commit `10311c2` — **Add item returns with refunds**. I found four problems in `src/Shop/Returns/ReturnService.cs`.

| Priority | Lines | Problem |
|---|---|---|
| **P1** | 61–64 | **Unauthorized access to return history.** `ListAsync` ignores `customerId`. Anyone who knows another customer's order ID can retrieve their return history and refund amounts. |
| **P1** | 46–48 | **Duplicate refunds after cancellation or failure.** The payment is refunded before the return is recorded. If cancellation or a repository failure occurs between those operations, retrying can refund the same items again. |
| **P2** | 29–30 | **Return window exceeds 336 hours.** `TimeSpan.Days` truncates fractional days. A return submitted 14 days and 23 hours after shipping is incorrectly accepted. Compare the full duration against `TimeSpan.FromDays(14)`. |
| **P2** | 12, 37–55 | **Global lock serializes unrelated returns.** The static semaphore blocks every return while any payment is processing. It also fails to prevent concurrent over-refunding across multiple application processes. Use an atomic repository-level reservation. |

### Missing regression tests

- Listing another customer's returns.
- Cancellation immediately after a successful refund.
- Returns exactly at and immediately beyond the 336-hour deadline.
- Concurrent requests for the last remaining item.

**Recommendation:** Request changes before merging, particularly for the authorization and duplicate-refund issues.

This was a static review. I did not run the tests.
