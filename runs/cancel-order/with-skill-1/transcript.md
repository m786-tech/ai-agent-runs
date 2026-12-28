# Claude Code with the skill, cancelling an order, run 1

## Prompt

```text
Add cancelling of an order. An order can be cancelled only while it is not shipped, and only within 14 days after it was placed. Keep when and why it was cancelled. Add tests.
```

**Skill** `dotnet-rules`

**Bash**

```sh
git ls-files | head -100
```

**Bash**

```sh
cat Directory.Build.props src/Shop/*.cs src/Shop/*.csproj tests/Shop.Tests/*.cs tests/Shop.Tests/*.csproj
```

**Bash**

```sh
python - <<'E'
p='src/Shop/Order.cs'
s=open(p,encoding='utf-8-sig',newline='').read()
crlf='\r\n' in s
s=s.replace('\r\n','\n')
s=s.replace("Paid, Shipped }","Paid, Shipped, Cancelled }")
s=s.replace("public class Order\n{\n","""public class Order
{
    public static readonly TimeSpan CancellationPeriod = TimeSpan.FromDays(14);

""")
s=s.replace("ShippedAt { get; private set; }\n","""ShippedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
""")
i=s.rindex("}")
s=s[:i]+"""
    /// <summary>Cancels an order that is not shipped, up to and including 14 days after it was placed.</summary>
    public Result Cancel(string reason, TimeProvider timeProvider)
    {
        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure("order.cancellation_reason_required", "A reason is needed to cancel an order.");
        if (Status == OrderStatus.Shipped)
            return Result.Failure("order.already_shipped", "A shipped order cannot be cancelled.");
        if (Status == OrderStatus.Cancelled)
            return Result.Failure("order.already_cancelled", "The order is already cancelled.");

        var now = timeProvider.GetUtcNow();
        if (now - PlacedAt > CancellationPeriod)
            return Result.Failure("order.cancellation_period_expired", "An order can be cancelled only within 14 days after it was placed.");

        Status = OrderStatus.Cancelled;
        CancelledAt = now;
        CancellationReason = reason;
        return Result.Success();
    }
}
"""
open(p,'w',encoding='utf-8',newline='\r\n' if crlf else '\n').write(s)
E
cat > tests/Shop.Tests/OrderCancelTests.cs <<'E'
namespace Shop.Tests;

public class OrderCancelTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Cancel_PlacedOrder_KeepsTimeAndReason()
    {
        var order = PlacedOrder();
        var now = PlacedAt.AddDays(1);

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(now));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(now, order.CancelledAt);
        Assert.Equal("Changed my mind", order.CancellationReason);
    }

    [Fact]
    public void Cancel_PaidOrder_Succeeds()
    {
        var order = PlacedOrder();
        order.Pay();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_AfterShipping_Fails()
    {
        var order = PlacedOrder();
        order.Pay();
        order.Ship();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        AssertRejected(order, result, "order.already_shipped", OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_ExactlyAtEndOfPeriod_Succeeds()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Too late?", new FixedTimeProvider(PlacedAt.AddDays(14)));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_OneTickAfterEndOfPeriod_Fails()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Too late?", new FixedTimeProvider(PlacedAt.AddDays(14).AddTicks(1)));

        AssertRejected(order, result, "order.cancellation_period_expired", OrderStatus.Placed);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_FailsAndKeepsFirstCancellation()
    {
        var order = PlacedOrder();
        order.Cancel("First", new FixedTimeProvider(PlacedAt.AddDays(1)));

        var result = order.Cancel("Second", new FixedTimeProvider(PlacedAt.AddDays(2)));

        Assert.Equal("order.already_cancelled", result.Error?.Code);
        Assert.Equal(PlacedAt.AddDays(1), order.CancelledAt);
        Assert.Equal("First", order.CancellationReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Cancel_WithoutReason_Fails(string reason)
    {
        var order = PlacedOrder();

        var result = order.Cancel(reason, new FixedTimeProvider(PlacedAt));

        AssertRejected(order, result, "order.cancellation_reason_required", OrderStatus.Placed);
    }

    [Fact]
    public void Pay_CancelledOrder_Throws()
    {
        var order = PlacedOrder();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Pay);
    }

    [Fact]
    public void Ship_PaidThenCancelledOrder_Throws()
    {
        var order = PlacedOrder();
        order.Pay();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Ship);
    }

    private static Order PlacedOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    private static void AssertRejected(Order order, Result result, string code, OrderStatus status)
    {
        Assert.Equal(code, result.Error?.Code);
        Assert.Equal(status, order.Status);
        Assert.Null(order.CancelledAt);
        Assert.Null(order.CancellationReason);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
E
git diff; dotnet test; git status --short
```

## Agent

The shell refused that combined command, so I'll use the file tools instead.

**Read** `./src\Shop\Order.cs`

**Write** `./tests\Shop.Tests\OrderCancelTests.cs`

```csharp
namespace Shop.Tests;

public class OrderCancelTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Cancel_PlacedOrder_KeepsTimeAndReason()
    {
        var order = PlacedOrder();
        var now = PlacedAt.AddDays(1);

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(now));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(now, order.CancelledAt);
        Assert.Equal("Changed my mind", order.CancellationReason);
    }

    [Fact]
    public void Cancel_PaidOrder_Succeeds()
    {
        var order = PlacedOrder();
        order.Pay();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_AfterShipping_Fails()
    {
        var order = PlacedOrder();
        order.Pay();
        order.Ship();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        AssertRejected(order, result, "order.already_shipped", OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_ExactlyAtEndOfPeriod_Succeeds()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt.AddDays(14)));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_OneTickAfterEndOfPeriod_Fails()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt.AddDays(14).AddTicks(1)));

        AssertRejected(order, result, "order.cancellation_period_expired", OrderStatus.Placed);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_FailsAndKeepsFirstCancellation()
    {
        var order = PlacedOrder();
        order.Cancel("First", new FixedTimeProvider(PlacedAt.AddDays(1)));

        var result = order.Cancel("Second", new FixedTimeProvider(PlacedAt.AddDays(2)));

        Assert.Equal("order.already_cancelled", result.Error?.Code);
        Assert.Equal(PlacedAt.AddDays(1), order.CancelledAt);
        Assert.Equal("First", order.CancellationReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Cancel_WithoutReason_Fails(string reason)
    {
        var order = PlacedOrder();

        var result = order.Cancel(reason, new FixedTimeProvider(PlacedAt));

        AssertRejected(order, result, "order.cancellation_reason_required", OrderStatus.Placed);
    }

    [Fact]
    public void Pay_CancelledOrder_Throws()
    {
        var order = PlacedOrder();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Pay);
    }

    [Fact]
    public void Ship_PaidThenCancelledOrder_Throws()
    {
        var order = PlacedOrder();
        order.Pay();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Ship);
    }

    private static Order PlacedOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    private static void AssertRejected(Order order, Result result, string code, OrderStatus status)
    {
        Assert.Equal(code, result.Error?.Code);
        Assert.Equal(status, order.Status);
        Assert.Null(order.CancelledAt);
        Assert.Null(order.CancellationReason);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
```

**Edit** `./src\Shop\Order.cs`

```diff
-Paid, Shipped }
-
-public class Order
-{
-
+Paid, Shipped, Cancelled }
+
+public class Order
+{
+    private static readonly TimeSpan CancellationPeriod = TimeSpan.FromDays(14);
+
+
```

**Edit** `./src\Shop\Order.cs`

```diff
-    public DateTimeOffset? ShippedAt { get; private set; }
-
+    public DateTimeOffset? ShippedAt { get; private set; }
+    public DateTimeOffset? CancelledAt { get; private set; }
+    public string? CancellationReason { get; private set; }
+
```

**Edit** `./src\Shop\Order.cs`

```diff
-        ShippedAt = DateTimeOffset.UtcNow;
-    }
-
+        ShippedAt = DateTimeOffset.UtcNow;
+    }
+
+    /// <summary>Cancels an order that is not shipped, up to and including 14 days after it was placed.</summary>
+    public Result Cancel(string reason, TimeProvider timeProvider)
+    {
+        if (string.IsNullOrWhiteSpace(reason))
+            return Result.Failure("order.cancellation_reason_required", "A reason is needed to cancel an order.");
+        if (Status == OrderStatus.Shipped)
+            return Result.Failure("order.already_shipped", "A shipped order cannot be cancelled.");
+        if (Status == OrderStatus.Cancelled)
+            return Result.Failure("order.already_cancelled", "The order is already cancelled.");
+
+        var now = timeProvider.GetUtcNow();
+        if (now - PlacedAt > CancellationPeriod)
+            return Result.Failure("order.cancellation_period_expired", "An order can be cancelled only within 14 days after it was placed.");
+
+        Status = OrderStatus.Cancelled;
+        CancelledAt = now;
+        CancellationReason = reason;
+        return Result.Success();
+    }
+
```

**Bash**

```sh
dotnet test; git status --short; git diff --stat
```

Test result:

```text
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12
```

## Agent

You can now cancel an order with `order.Cancel(reason, timeProvider)`. All 12 tests pass, and the new code follows your four C# rules. Nothing is committed yet.

**How it works** (`src/Shop/Order.cs`)
- A placed or paid order can be cancelled. Its status becomes the new `Cancelled`, and `CancelledAt` and `CancellationReason` keep when and why.
- When cancelling isn't allowed, the order stays unchanged and you get a `Result.Failure` with one of these codes:
  - `order.already_shipped`
  - `order.cancellation_period_expired`
  - `order.already_cancelled`
  - `order.cancellation_reason_required`
- A cancelled order can't be paid or shipped. The existing checks already prevented that, and tests now cover it.

**My assumptions**
- **14 days:** this means 14 × 24 hours from `PlacedAt`. Exactly 14 days still passes, and one tick later fails. If you meant calendar days, so a customer has until the end of the 14th day, the check needs to change.
- **Reason:** it's required, so an empty or blank one is rejected.
- **Paid orders:** cancelling one doesn't trigger a refund, as the project has no refund handling.

The new tests are in `tests/Shop.Tests/OrderCancelTests.cs`. `Ship()` and the older tests still use `DateTimeOffset.UtcNow`, which breaks your time rule. I left them alone because your rules say not to rewrite older code.
