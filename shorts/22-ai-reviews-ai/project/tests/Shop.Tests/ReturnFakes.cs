namespace Shop.Tests;

internal sealed class FixedTime(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

internal sealed class OneOrder(Order order) : IOrderRepository
{
    public Task<Order?> FindAsync(Guid orderId, CancellationToken cancellationToken) =>
        Task.FromResult(orderId == order.Id ? order : null);
}

internal sealed class FakePayments : IPaymentGateway
{
    public List<decimal> Refunds { get; } = [];

    public Task RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Refunds.Add(amount);
        return Task.CompletedTask;
    }
}
