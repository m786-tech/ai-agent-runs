namespace Shop.Returns;

public sealed record Return(Guid Id, Guid OrderId, int LineIndex, int Quantity, decimal Refunded, DateTimeOffset CreatedAt);
