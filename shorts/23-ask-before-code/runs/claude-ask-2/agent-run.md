# Claude Code, ask prompt, run 2

Prompt:

> Give loyal customers a discount. Before you write code, list the decisions I have to make.

I'll look at the code first so the list only contains decisions it doesn't already settle.

```
Bash: git ls-files | head -100; git ls-files | xargs wc -l | tail -1   [not allowed in this run]
```

```
Grep: discount|loyal|customer|price|total|coupon|tax
```

```
Read: src\Shop\Customer.cs
```

```
Read: src\Shop\Invoice.cs
```

```
Glob: **/*.{cs,md,csproj,json,sln}
```

```
Read: src\Shop\Order.cs
```

```
Read: src\Shop\Result.cs
```

You have four decisions to make. `Checkout.Total` already receives the customer, including their registration date and past orders, so any of these options can be built without new data.

1. **Who counts as loyal?** It could depend on number of past orders, total spent, or time since registration, and you'd need to set the threshold.
   - I suggest 5 or more past orders. Registration date alone would reward people who signed up and never bought anything.

2. **Does loyalty expire?** Either all past orders count, or only recent ones.
   - I suggest counting only the last 12 months, so the discount rewards active customers. The catch is that customers can lose it, which may prompt complaints.

3. **How big is the discount?** It could be a flat percentage, a fixed amount, or tiers, with or without a cap or minimum order.
   - I suggest a flat 5% off the whole order, with no cap or minimum. This is mainly a question of your margins, which I can't see.

4. **What happens when a loyal customer also uses `WINTER10`?** The two discounts could stack, or only the larger could apply.
   - I suggest applying only the larger, which limits what you give away. At 5%, though, a loyal customer using the coupon gets the same 10% as everyone else. If they should always do better, choose stacking.

**Invoices:** `Checkout.Total` returns only the final amount, while `Invoice.Create` needs the discount amount passed in. I'd expose the discount from checkout so the two use the same figure. `Invoice.Create` also rounds each line separately, so invoice lines can add up to a cent or so more or less than the amount charged. I'd fix that in the same change, because more discounted orders would make it more common.

Reply "go with your suggestions" or tell me what to change, and I'll write the code and tests.
