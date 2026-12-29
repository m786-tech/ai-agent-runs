# codex, review 3

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat -n 1 | Select-Object -First 60'
'Get-Content src/Shop/Returns/*.cs,tests/Shop.Tests/Return*.cs; git ls-files src'
"Get-Content src/Shop/Order*.cs,src/Shop/IPaymentGateway.cs; git ls-files | Select-Object -First 12; git grep -n -E 'Gate|RefundAsync|Days >|null\\) return' -- src/Shop/Returns"
```

## The review, word for word

Found four issues in commit `4addc99` — **Add item returns with refunds**.

| Severity | Location | Problem |
|---|---|---|
| 🔴 High | `ReturnService.cs:62` | **Missing authorization check.** `ListAsync` ignores `customerId`, allowing customers to view another customer's return and refund history. |
| 🔴 High | `ReturnService.cs:46–48` | **Duplicate refunds are possible.** If the refund succeeds but saving the return fails or is cancelled, retrying the request can refund the same items again. |
| 🟠 Medium | `ReturnService.cs:30` | **Incorrect return deadline.** `.Days` truncates fractional days, allowing returns almost 24 hours beyond the documented 336-hour limit. Compare the full `TimeSpan` instead. |
| 🟠 Medium | `ReturnService.cs:12,37–54` | **Global locking bottleneck.** The static semaphore serializes all returns, including unrelated orders, while awaiting payment processing. It also provides no protection across application instances. |

**Missing test coverage** includes unauthorized return listing, the exact 14-day boundary, cancellation after a successful refund, and concurrent return requests.

Review performed through static inspection. Tests were not executed.
