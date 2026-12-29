namespace Shop;

public enum OrderStatus { Placed, Paid, Shipped }

public class Order
{
    public Order(Guid id, Guid customerId, DateTimeOffset placedAt, IReadOnlyList<OrderLine> lines)
    {
        if (lines.Count == 0) throw new ArgumentException("An order needs at least one line.", nameof(lines));
        Id = id;
        CustomerId = customerId;
        PlacedAt = placedAt;
        Lines = lines;
    }

    public Guid Id { get; }
    public Guid CustomerId { get; }
    public DateTimeOffset PlacedAt { get; }
    public IReadOnlyList<OrderLine> Lines { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;
    public DateTimeOffset? ShippedAt { get; private set; }

    public void Pay()
    {
        if (Status != OrderStatus.Placed) throw new InvalidOperationException("Only a placed order can be paid.");
        Status = OrderStatus.Paid;
    }

    public void Ship(DateTimeOffset now)
    {
        if (Status != OrderStatus.Paid) throw new InvalidOperationException("Only a paid order can be shipped.");
        Status = OrderStatus.Shipped;
        ShippedAt = now;
    }
}
