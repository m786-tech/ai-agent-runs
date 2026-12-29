namespace Shop;

public enum OrderStatus { Placed, Paid, Shipped, Cancelled }

public class Order
{
    private static readonly TimeSpan CancellationPeriod = TimeSpan.FromDays(14);

    public Order(Guid id, DateTimeOffset placedAt, IReadOnlyList<OrderLine> lines)
    {
        if (lines.Count == 0) throw new ArgumentException("An order needs at least one line.", nameof(lines));
        Id = id;
        PlacedAt = placedAt;
        Lines = lines;
    }

    public Guid Id { get; }
    public DateTimeOffset PlacedAt { get; }
    public IReadOnlyList<OrderLine> Lines { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;
    public DateTimeOffset? CancelledAt { get; private set; }

    public void Pay()
    {
        if (Status != OrderStatus.Placed) throw new InvalidOperationException("Only a placed order can be paid.");
        Status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid) throw new InvalidOperationException("Only a paid order can be shipped.");
        Status = OrderStatus.Shipped;
    }

    /// <summary>
    /// Cancels the order. A customer can cancel up to and including 14 days after the order
    /// was placed. A shipped order cannot be cancelled.
    /// </summary>
    public Result Cancel(DateTimeOffset now)
    {
        if (Status == OrderStatus.Shipped) return Result.Failure("order.shipped", "A shipped order cannot be cancelled.");
        if (Status == OrderStatus.Cancelled) return Result.Failure("order.cancelled", "The order is already cancelled.");
        if (now - PlacedAt > CancellationPeriod) return Result.Failure("order.too_late", "The order can no longer be cancelled.");

        Status = OrderStatus.Cancelled;
        CancelledAt = now;
        return Result.Success();
    }
}
