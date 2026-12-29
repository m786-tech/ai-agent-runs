I’ll read the ticket, trace the affected code, and test the fix.

The comparison excluded orders of exactly 50.00. I made it inclusive and added a regression test. The test runner hasn’t returned yet, so I’ll also check the fee directly around the threshold.

Fixed the shipping threshold so orders of **50.00 or more ship free**. Added a regression test for exactly 50.00.

Verified the fee calculation directly.

| Order total | Shipping |
|---|---:|
| 49.99 | 4.90 |
| 50.00 | Free |
| 50.01 | Free |

The full `dotnet test` run stalled, so the complete test suite remains unverified.
