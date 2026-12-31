# Claude Code, ask prompt, run 1

Prompt:

> Give loyal customers a discount. Before you write code, list the decisions I have to make.

I'll look at the existing code first so the list fits your project.

```
Bash: git ls-files | head -100; echo ---; git ls-files | head -40 | xargs -d '\n' wc -c   [not allowed in this run]
```

```
Grep: discount|loyal|customer|price|total|coupon|order
```

```
Read: src\Shop\Customer.cs
```

```
Read: src\Shop\Invoice.cs
```

```
Glob: **/*.{md,cs,csproj,json,txt}
```

The discount would go in `Checkout.Total` (`src/Shop/Checkout.cs:6`), which already receives the customer but doesn't use it yet. I need these decisions from you:

1. **Who counts as loyal?** `Customer` holds the registration date and past orders (date and total), so the rule can use any of these:
   - number of orders
   - amount spent
   - time since registration

   I suggest 5 or more past orders. Registration date alone would reward people who signed up but never bought anything.

2. **Do old orders count forever?** The alternative is a window, such as the last 12 months. I suggest the 12-month window, so the discount rewards customers who are still active. It means `Checkout.Total` also needs the current date.

3. **How big is the discount?** It could be a percentage, a fixed amount, or tiers. I suggest a flat 5%, which stays below the 10% from `WINTER10`.

4. **What happens when a loyal customer also uses `WINTER10`?** On a €100 cart with a 5% loyalty discount:

   | Rule | Customer pays |
   |---|---|
   | Larger discount only | €90.00 |
   | One after the other | €85.50 |
   | Both off the original price | €85.00 |

   I suggest applying only the larger one. It limits your cost, but loyal customers get nothing extra when they use the coupon.

5. **Should the customer see why they got a discount?** `Checkout.Total` returns only the final amount, so nothing can show "Loyalty discount: −€5.00". Showing it means returning a breakdown, which changes the method's callers. I suggest leaving that out for now, unless you want customers to notice the reward.

**Cancelled or refunded orders:** `PastOrder` has no status, so I can't exclude these. If they can appear in `PastOrders`, tell me, because they would count towards loyalty.

**Existing invoice bug:** `Invoice.Create` rounds each line separately, so invoice lines can miss the order total by a cent. For example, €10 off three equal lines takes off only €9.99. More discounts will make this show up more often, so I'd fix it as a separate change. Do you want that too?

If you agree with all my suggestions, reply "go with your suggestions". Otherwise, send me the numbers you'd change.
