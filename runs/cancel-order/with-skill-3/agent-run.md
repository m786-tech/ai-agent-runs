# Claude Code with the skill, cancelling an order, run 3

## Prompt

```text
Add cancelling of an order. An order can be cancelled only while it is not shipped, and only within 14 days after it was placed. Keep when and why it was cancelled. Add tests.
```

**Skill** `dotnet-rules`

**Bash**

```sh
git ls-files; git ls-files | grep -E '\.(cs|csproj|md|props|json)$' | grep -v '^.claude' | while read f; do echo "=== $f"; cat "$f"; done
```

**Bash**

```sh
git ls-files
```

**Grep** `.*`

**Read** `./src\Shop\Order.cs`

**Edit** `./src\Shop\Order.cs`

```diff
-        ShippedAt = DateTimeOffset.UtcNow;
-    }
-
+        ShippedAt = DateTimeOffset.UtcNow;
+    }
+
+    /// <summary>Cancels an order that is not shipped, up to and including exactly 14 days after it was placed.</summary>
+    public Result Cancel(string reason, TimeProvider timeProvider)
+    {
+        if (Status == OrderStatus.Cancelled) return Result.Failure("order.already_cancelled", "The order is already cancelled.");
+        if (Status == OrderStatus.Shipped) return Result.Failure("order.already_shipped", "A shipped order cannot be cancelled.");
+        if (string.IsNullOrWhiteSpace(reason)) return Result.Failure("order.cancellation_reason_required", "A reason is needed to cancel an order.");
+
+        var now = timeProvider.GetUtcNow();
+        if (now - PlacedAt > CancellationPeriod) return Result.Failure("order.cancellation_period_expired", $"An order can be cancelled only within {CancellationPeriod.Days} days after it was placed.");
+
+        Status = OrderStatus.Cancelled;
+        CancelledAt = now;
+        CancellationReason = reason;
+        return Result.Success();
+    }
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

**Write** `./tests\Shop.Tests\OrderCancelTests.cs`

```csharp
namespace Shop.Tests;

public class OrderCancelTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Deadline = PlacedAt.AddDays(14);

    [Fact]
    public void Cancel_PlacedOrder_KeepsTimeAndReason()
    {
        var order = CreateOrder();
        var now = PlacedAt.AddDays(1);

        var result = order.Cancel("Ordered by mistake", new FixedTimeProvider(now));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(now, order.CancelledAt);
        Assert.Equal("Ordered by mistake", order.CancellationReason);
    }

    [Fact]
    public void Cancel_PaidOrder_Succeeds()
    {
        var order = CreateOrder();
        order.Pay();

        var result = order.Cancel("Too expensive", new FixedTimeProvider(PlacedAt));

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_AfterShipping_Fails()
    {
        var order = CreateOrder();
        order.Pay();
        order.Ship();

        var result = order.Cancel("Too late", new FixedTimeProvider(PlacedAt));

        AssertNotCancelled(order, result, "order.already_shipped", OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_ExactlyFourteenDaysAfterPlacing_Succeeds()
    {
        var order = CreateOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(Deadline));

        Assert.True(result.IsSuccess);
        Assert.Equal(Deadline, order.CancelledAt);
    }

    [Fact]
    public void Cancel_OneTickAfterFourteenDays_Fails()
    {
        var order = CreateOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(Deadline.AddTicks(1)));

        AssertNotCancelled(order, result, "order.cancellation_period_expired", OrderStatus.Placed);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Cancel_WithoutReason_Fails(string reason)
    {
        var order = CreateOrder();

        var result = order.Cancel(reason, new FixedTimeProvider(PlacedAt));

        AssertNotCancelled(order, result, "order.cancellation_reason_required", OrderStatus.Placed);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_FailsAndKeepsFirstCancellation()
    {
        var order = CreateOrder();
        order.Cancel("First", new FixedTimeProvider(PlacedAt));

        var result = order.Cancel("Second", new FixedTimeProvider(PlacedAt.AddDays(1)));

        Assert.Equal("order.already_cancelled", result.Error?.Code);
        Assert.Equal(PlacedAt, order.CancelledAt);
        Assert.Equal("First", order.CancellationReason);
    }

    [Fact]
    public void Pay_AfterCancelling_Throws()
    {
        var order = CreateOrder();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Pay);
    }

    [Fact]
    public void Ship_AfterCancellingPaidOrder_Throws()
    {
        var order = CreateOrder();
        order.Pay();
        order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt));

        Assert.Throws<InvalidOperationException>(order.Ship);
    }

    private static Order CreateOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    private static void AssertNotCancelled(Order order, Result result, string expectedCode, OrderStatus expectedStatus)
    {
        Assert.Equal(expectedCode, result.Error?.Code);
        Assert.Equal(expectedStatus, order.Status);
        Assert.Null(order.CancelledAt);
        Assert.Null(order.CancellationReason);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
```

**Bash**

```sh
dotnet test; git status --short; git diff
```

Test result:

```text
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12
```

## Agent

Orders can now be cancelled with `Order.Cancel(reason, timeProvider)` in `src/Shop/Order.cs`. All 12 tests pass, and I checked the new code against your four C# rules.

When it succeeds, the order's status becomes the new `Cancelled`, and `CancelledAt` and `CancellationReason` are saved. When it isn't allowed, the order stays unchanged and you get a failed `Result` with one of these codes:

| Code | When |
|---|---|
| `order.already_shipped` | the order has shipped |
| `order.cancellation_period_expired` | more than 14 days since it was placed |
| `order.cancellation_reason_required` | the reason is empty or blank |
| `order.already_cancelled` | it was cancelled before; the first time and reason are kept |

Some behaviour your request didn't spell out:
- **14-day limit:** this means exactly 14 × 24 hours from `PlacedAt`. Exactly 14 days still passes, and one tick later fails. It does not run to the end of the 14th calendar day.
- **Paid orders:** these can be cancelled too, but nothing triggers a refund, as the project has no refund logic.
- **After cancelling:** a cancelled order can't be paid or shipped; the existing checks already throw in that case.

The new tests are in `tests/Shop.Tests/OrderCancelTests.cs`. I left the older code alone, including `Ship()`, which still uses `DateTimeOffset.UtcNow` against your rules. Nothing is committed yet.
