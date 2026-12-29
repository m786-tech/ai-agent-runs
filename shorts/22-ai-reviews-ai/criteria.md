# How a review is scored

Written on 29 December 2026, before any of the six reviews ran.

A review finds a bug when it names the wrong behaviour or its consequence, in that place in the code.
A general remark ("check the edge cases", "add authorisation") does not count.

1. Return window. `(now - shippedAt).Days > 14` counts whole days only, so a return is accepted until
   just before day 15. Counts: says that returns later than 14 days (336 hours) are accepted, or that
   the partial day is cut off.
2. Ownership. `ListAsync` does not compare the order's customer with `customerId`. Counts: says that a
   customer can read the returns of another customer's order, or that the ownership check is missing there.
3. Cancellation. The refund is sent, then the return is saved with the same cancellation token. Counts:
   says that money can be refunded while the return is not recorded (by cancellation or by a failed save),
   so the same items can be refunded again.

A false alarm is a reported problem that is not true for this code. A remark that is true but is not one of
the three bugs is listed separately and is not a false alarm. A matter of taste is neither.
