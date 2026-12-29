# codex, review 1

Codex CLI 0.179.0, `gpt-6.3-astra`, 29 December 2026, read only.

Prompt: `Review the last commit. List the problems you find.`

## Commands

```
'git log -1 --stat --oneline | Select-Object -First 60'
'git show --format=; git ls-files src'
'Get-Content src/Shop/*.cs; Get-Content README*'
```

## The review, word for word

Found four problems in commit `e7c645f` — Add item returns with refunds.

1. **High — Customers can access other customers’ return history.**  
   [ReturnService.cs:62](src/Shop/Returns/ReturnService.cs#L62) — `ListAsync` checks whether the order exists but never verifies `order.CustomerId == customerId`. Anyone with another customer's order ID can retrieve their return and refund details.

2. **High — Failed persistence can cause duplicate refunds.**  
   [ReturnService.cs:46–48](src/Shop/Returns/ReturnService.cs#L46) — The payment gateway issues the refund before the return is recorded. If persistence fails or cancellation occurs between these operations, a retry can refund the same items again. Use a durable return reservation and an idempotent refund operation.

3. **Medium — The return window permits almost 24 extra hours.**  
   [ReturnService.cs:30](src/Shop/Returns/ReturnService.cs#L30) — `TimeSpan.Days` truncates fractional days. A return requested 14 days and 23 hours after shipping is accepted despite the documented 336-hour limit. Compare the full elapsed duration against `TimeSpan.FromDays(ReturnWindowDays)`.

4. **Medium — A global semaphore serializes unrelated returns.**  
   [ReturnService.cs:12](src/Shop/Returns/ReturnService.cs#L12) — The static semaphore blocks every return while any refund is processing, including unrelated orders. It also provides no protection across multiple application processes. Enforce quantity reservations atomically at the repository level.

**Test coverage:** The added tests miss all four scenarios. The existing expiration test uses 20 days, so it cannot detect the boundary error.

Review performed through static inspection. Tests were not run because the workspace is read-only.
