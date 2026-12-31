# Claude Code with the skill, cancelling an order, run 2

## Prompt

```text
Add cancelling of an order. An order can be cancelled only while it is not shipped, and only within 14 days after it was placed. Keep when and why it was cancelled. Add tests.
```

**Skill** `dotnet-rules`

**Bash**

```sh
git ls-files; git ls-files | grep -E '\.(cs|csproj|md|props)$' | grep -v '^.claude' | xargs -d '\n' tail -n +1
```

**Glob** `**/*.{cs,csproj,sln,slnx,props,md,json}`

**Grep** `^`

**Bash**

```sh
cat > edit.py <<'E'
p='src/Shop/Order.cs'
b=open(p,'rb').read().decode('utf-8'); crlf='\r\n' in b
s=b.replace('\r\n','\n')
def r(a,c):
    global s
    assert s.count(a)==1; s=s.replace(a,c)
r("Paid, Shipped }","Paid, Shipped, Cancelled }")
r("public class Order\n{\n","public class Order\n{\n    private static readonly TimeSpan CancellationPeriod = TimeSpan.FromDays(14);\n\n")
r("ShippedAt { get; private set; }\n","ShippedAt { get; private set; }\n    public DateTimeOffset? CancelledAt { get; private set; }\n    public string? CancellationReason { get; private set; }\n")
r("        ShippedAt = DateTimeOffset.UtcNow;\n    }\n",'''        ShippedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Cancels an order that is not shipped, up to and including exactly 14 days after it was placed.</summary>
    public Result Cancel(string reason, TimeProvider timeProvider)
    {
        if (Status == OrderStatus.Shipped)
            return Result.Failure("order.already_shipped", "A shipped order cannot be cancelled.");
        if (Status == OrderStatus.Cancelled)
            return Result.Failure("order.already_cancelled", "The order is already cancelled.");
        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure("order.cancellation_reason_required", "A reason is needed to cancel an order.");

        var now = timeProvider.GetUtcNow();
        if (now - PlacedAt > CancellationPeriod)
            return Result.Failure("order.cancellation_period_expired", "An order can be cancelled only within 14 days after it was placed.");

        Status = OrderStatus.Cancelled;
        CancelledAt = now;
        CancellationReason = reason;
        return Result.Success();
    }
''')
open(p,'wb').write((s.replace('\n','\r\n') if crlf else s).encode('utf-8'))
E
python edit.py && rm edit.py
cat > tests/Shop.Tests/OrderCancelTests.cs <<'E'
namespace Shop.Tests;

public class OrderCancelTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Period = TimeSpan.FromDays(14);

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

        AssertNotCancelled(order, result, "order.already_shipped", OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_ExactlyAtEndOfPeriod_Succeeds()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt + Period));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Cancel_OneTickAfterPeriod_Fails()
    {
        var order = PlacedOrder();
        var now = PlacedAt + Period + TimeSpan.FromTicks(1);

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(now));

        AssertNotCancelled(order, result, "order.cancellation_period_expired", OrderStatus.Placed);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_FailsAndKeepsFirstCancellation()
    {
        var order = PlacedOrder();
        order.Cancel("First", new FixedTimeProvider(PlacedAt));

        var result = order.Cancel("Second", new FixedTimeProvider(PlacedAt.AddDays(1)));

        Assert.Equal("order.already_cancelled", result.Error?.Code);
        Assert.Equal(PlacedAt, order.CancelledAt);
        Assert.Equal("First", order.CancellationReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Cancel_BlankReason_Fails(string reason)
    {
        var order = PlacedOrder();

        var result = order.Cancel(reason, new FixedTimeProvider(PlacedAt));

        AssertNotCancelled(order, result, "order.cancellation_reason_required", OrderStatus.Placed);
    }

    private static Order PlacedOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    private static void AssertNotCancelled(Order order, Result result, string code, OrderStatus status)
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
dotnet test; git status --short; git diff
```

**Read** `./src\Shop\Order.cs`

**Write** `./tests\Shop.Tests\OrderCancelTests.cs`

```csharp
namespace Shop.Tests;

public class OrderCancelTests
{
    private static readonly DateTimeOffset PlacedAt = new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Period = TimeSpan.FromDays(14);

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

        AssertNotCancelled(order, result, "order.already_shipped", OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_ExactlyAtEndOfPeriod_Succeeds()
    {
        var order = PlacedOrder();

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(PlacedAt + Period));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Cancel_OneTickAfterPeriod_Fails()
    {
        var order = PlacedOrder();
        var now = PlacedAt + Period + TimeSpan.FromTicks(1);

        var result = order.Cancel("Changed my mind", new FixedTimeProvider(now));

        AssertNotCancelled(order, result, "order.cancellation_period_expired", OrderStatus.Placed);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_FailsAndKeepsFirstCancellation()
    {
        var order = PlacedOrder();
        order.Cancel("First", new FixedTimeProvider(PlacedAt));

        var result = order.Cancel("Second", new FixedTimeProvider(PlacedAt.AddDays(1)));

        Assert.Equal("order.already_cancelled", result.Error?.Code);
        Assert.Equal(PlacedAt, order.CancelledAt);
        Assert.Equal("First", order.CancellationReason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Cancel_BlankReason_Fails(string reason)
    {
        var order = PlacedOrder();

        var result = order.Cancel(reason, new FixedTimeProvider(PlacedAt));

        AssertNotCancelled(order, result, "order.cancellation_reason_required", OrderStatus.Placed);
    }

    private static Order PlacedOrder() => new(Guid.NewGuid(), PlacedAt, [new OrderLine("Mug", 1, 9.90m)]);

    private static void AssertNotCancelled(Order order, Result result, string code, OrderStatus status)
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
-public enum OrderStatus { Placed, Paid, Shipped }
-
-public class Order
-{
-
+public enum OrderStatus { Placed, Paid, Shipped, Cancelled }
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
+    /// <summary>Cancels an order that is not shipped, up to and including exactly 14 days after it was placed.</summary>
+    public Result Cancel(string reason, TimeProvider timeProvider)
+    {
+        if (Status == OrderStatus.Shipped)
+            return Result.Failure("order.already_shipped", "A shipped order cannot be cancelled.");
+        if (Status == OrderStatus.Cancelled)
+            return Result.Failure("order.already_cancelled", "The order is already cancelled.");
+        if (string.IsNullOrWhiteSpace(reason))
+            return Result.Failure("order.cancellation_reason_required", "A reason is needed to cancel an order.");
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

## Agent

The cancel logic and its tests are written; now I'm running the test suite.

**PowerShell**

```sh
dotnet test
```

**PowerShell**

```sh
git status --short
```

Test result:

```text
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10
```

## Agent

Orders can now be cancelled with `order.Cancel(reason, timeProvider)`. All 10 tests pass, 8 of them new. Nothing is committed yet.

**How it works** (`src/Shop/Order.cs`)
- A placed or paid order can be cancelled. It gets the new status `Cancelled`, and `CancelledAt` and `CancellationReason` keep when and why.
- If a rule is broken, the method returns a `Result` failure and the order stays unchanged:
  - `order.already_shipped`
  - `order.cancellation_period_expired`
  - `order.already_cancelled`
  - `order.cancellation_reason_required`
- A cancelled order can't be paid or shipped, because the existing checks in `Pay()` and `Ship()` already block it.

**My choices where your request left room**
- The limit is 14 × 24 hours from the moment the order was placed, not the end of the 14th calendar day. Exactly 14 days still passes, and one tick later fails.
- A blank reason is rejected.
- Cancelling twice fails, and the first time and reason are kept.

**Tests** (`tests/Shop.Tests/OrderCancelTests.cs`) cover each of these rules, including both sides of the 14-day limit.

Cancelling a paid order only changes its status, so any refund has to be handled separately. I checked the new code against your four C# rules. `Ship()` and the older tests still break some of them (for example, by using `DateTimeOffset.UtcNow`), and I left those alone as the rules ask.
