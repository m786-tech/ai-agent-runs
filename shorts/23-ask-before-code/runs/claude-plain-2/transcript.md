# Claude Code, plain prompt, run 2

Prompt:

> Give loyal customers a discount.

```
Bash: git ls-files | head -100; grep -rniE "loyal|discount|customer" . --exclude-dir=.git --exclude-dir=node_modules | head -60
```

```
Bash: tail -n +1 src/Shop/*.cs tests/Shop.Tests/* Directory.Build.props src/Shop/Shop.csproj
```

I haven't changed anything yet, because the code doesn't define "loyal" or a discount amount, and those rules decide what people get charged. The discount itself would be a small change in `Checkout.Total` (`src/Shop/Checkout.cs:6`), which already receives the customer but doesn't use it.

I need three decisions from you:

1. **Who counts as loyal?** `Customer` has the registration date and past orders (date and total), so it could be based on order count, total spend, account age, or recent activity. I suggest 5 or more past orders.
2. **How big is the discount?** I suggest 5% off the order, so it stays below the 10% `WINTER10` coupon.
3. **What happens when a loyal customer also uses `WINTER10`?** The discounts could add up, or only the larger one could apply. I suggest the larger one, so you never give away more than you planned on a single order.

With those suggestions, a loyal customer with a €20 cart would pay €19, or €18 with `WINTER10`.

Reply "go" to use these suggestions, or send me your own rules. I'll then add the discount, with tests for the loyalty cutoff and the coupon combination.
