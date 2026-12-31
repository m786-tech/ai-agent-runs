# Claude Code, plain prompt, run 3

Prompt:

> Give loyal customers a discount.

```
Bash: git ls-files | head -100; grep -rniE "loyal|discount|customer" . --exclude-dir=.git --exclude-dir=node_modules | head -60
```

```
Bash: tail -n +1 src/Shop/*.cs src/Shop/*.csproj tests/Shop.Tests/* Directory.Build.props
```

I haven't changed anything yet, because the code doesn't define "loyal" and the answer affects what people pay. The discount would go in `Checkout.Total` (`src/Shop/Checkout.cs:6`), which already receives the customer but doesn't use it.

I need three decisions from you:

1. **Who counts as loyal?** `Customer` has the registration date and past orders (date and total), so it could be based on order count, total spend, account age or recent activity. I suggest **5 or more past orders**.
2. **How big is the discount?** I suggest **5% off the order total**.
3. **Does it combine with the `WINTER10` coupon (10% off)?** I suggest **no: the customer gets whichever discount is larger**. With these numbers, a loyal customer using the coupon would pay the same as anyone else using it. If you'd rather combine them, I'd need to know whether that means 15% off or one discount applied after the other (14.5%).

Reply "go" to accept all three suggestions, or tell me what to change. I'll then implement it and add tests, including the cutoff and the coupon case.
