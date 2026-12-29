Implemented an automatic loyalty discount at checkout.

I assumed the following rules:
- **10% off** for customers with at least five previous orders.
- Loyalty discounts do not stack with `WINTER10`.
- Discounts are rounded to the nearest cent.

All 8 tests pass, including the new loyalty eligibility and coupon tests.
