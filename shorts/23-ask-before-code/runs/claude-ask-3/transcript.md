# Claude Code, ask prompt, run 3

Prompt:

> Give loyal customers a discount. Before you write code, list the decisions I have to make.

I'll look at the existing code first so the list fits your project.

```
Bash: git ls-files | head -100; echo ---; git ls-files | head -100 | xargs -d '\n' wc -c   [not allowed in this run]
```

```
Grep: discount|loyal|customer|price|total|coupon|tax|vat
```

```
Read: src\Shop\Customer.cs
```

```
Read: src\Shop\Invoice.cs
```

```
Read: src\Shop\Order.cs
```

```
Glob: **/*.{cs,md,csproj,json}
```

```
Grep: Invoice\.Create|Checkout\.Total|PastOrder|Refund|Cancel
```

You have three decisions to make, and I've suggested an answer for each.

1. **Who counts as loyal?** `Customer` already has the registration date and past orders (date and total), so the rule could use order count, amount spent, or account age, over all time or a recent period.
   - *Suggestion:* 5 or more orders in the last 12 months. This rewards people who are still buying, whereas account age alone would include people who signed up and never bought.
   - `PastOrder` doesn't record cancellations or refunds, so every order in the list would count.

2. **How big is the discount?** It could be a percentage or a fixed amount, with one level or several tiers, and with or without a cap or minimum order.
   - *Suggestion:* a flat 5% off the whole cart, with no tiers, cap or minimum. The right number depends on your margins, which I can't see.

3. **What happens when a loyal customer also uses `WINTER10`?** They could get both discounts or only the larger one.
   - *Suggestion:* only the larger one, which limits the cost. At 5%, a loyal customer using the coupon would pay the same as anyone else using it. If loyalty should always give something extra, choose both.

Unless you object, I'll also do the following:
- **Apply it automatically:** `Checkout.Total` already receives the customer, so no code is needed at checkout.
- **Count only earlier orders:** the current order won't help a customer qualify.
- **Round as the coupon does:** discounts will be rounded to 2 decimals in the same way.

**Existing invoice bug:** `Invoice.Create` rounds each line's share of the discount separately, so invoices can be a cent or so off the checkout total. For example, a 10.00 discount over three equal lines only takes off 9.99. A loyalty discount would make this happen more often, so I'd fix it in the same change unless you want it kept separate.

Reply "go with your suggestions" or tell me what to change, and I'll write it with tests.
