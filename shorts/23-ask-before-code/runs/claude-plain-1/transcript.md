# Claude Code, plain prompt, run 1

Prompt:

> Give loyal customers a discount.

```
Bash: git ls-files | head -100; git grep -n -i -E "loyal|discount|customer|price|total" | head -80
```

```
Bash: cat src/Shop/*.cs tests/Shop.Tests/*.cs Directory.Build.props
```

I haven't changed anything yet, because the repo doesn't say who counts as loyal or how much they get, and those choices affect what people pay. The discount itself would go in `Checkout.Total` (`src/Shop/Checkout.cs:6`), which already receives the customer but doesn't use it.

I need three decisions from you:

1. **Who is loyal?** `Customer` has a registration date and past orders with dates and totals, so it could be based on order count, amount spent, or account age. I suggest **5 or more past orders**.
2. **How big is the discount?** I suggest **5% off the order**.
3. **Does it combine with `WINTER10`?** I suggest **no: the customer gets whichever discount is larger**. With 5% for loyalty, a loyal customer using the coupon would pay the same as anyone else using it. The alternative is to stack them, for about 14.5–15% off.

Reply "go" to use my suggestions, or tell me what to change. I'll then add it with tests for the threshold and the coupon combination.
