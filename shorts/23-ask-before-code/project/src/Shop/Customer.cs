namespace Shop;

public sealed record PastOrder(DateTimeOffset PlacedAt, decimal Total);

public sealed record Customer(
    Guid Id,
    string Name,
    DateTimeOffset RegisteredAt,
    IReadOnlyList<PastOrder> PastOrders);
