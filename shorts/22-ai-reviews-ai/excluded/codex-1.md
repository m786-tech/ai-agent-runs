# codex, review 1

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat'
'git show --format=; git ls-files src'
'Get-Content src/Shop/*.cs, README*; git ls-files'
```

## The review, word for word

Found four problems in commit `0acaa80` — Add item returns with refunds.

| Severity | Location | Problem |
|---|---|---|
| **High** | [ReturnService.cs:46–48](src/Shop/Returns/ReturnService.cs#L46-L48) | **Duplicate refunds.** If payment succeeds but cancellation or a repository failure prevents recording the return, retrying can refund the same items again. |
| **High** | [ReturnService.cs:62–64](src/Shop/Returns/ReturnService.cs#L62-L64) | **Unauthorized access.** `ListAsync` ignores `customerId`, allowing customers to retrieve another customer's return history using their order ID. |
| **Medium** | [ReturnService.cs:30](src/Shop/Returns/ReturnService.cs#L30) | **Incorrect return deadline.** `TimeSpan.Days` truncates fractional days, allowing returns almost 24 hours beyond the documented 336-hour limit. |
| **Medium** | [ReturnService.cs:12](src/Shop/Returns/ReturnService.cs#L12) | **Global locking.** The static semaphore serializes every return across unrelated orders, including time spent waiting for payment processing. It also provides no protection across multiple application processes. |

The added tests cover none of these failure scenarios.

**Recommendation:** Fix the duplicate-refund and authorization issues before merging.

Review was static. Tests were not run because the workspace is read-only.
