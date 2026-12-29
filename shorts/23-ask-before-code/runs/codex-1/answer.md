Implemented an automatic loyalty discount at checkout.

I used these defaults since no loyalty rules were specified:
- **10% off** for customers with at least five previous orders.
- No coupon required.
- The discount does not stack with `WINTER10`.

All 8 tests pass, including the new loyalty discount tests.
