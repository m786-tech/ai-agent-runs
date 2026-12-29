namespace Shop.Returns;

public sealed class ReturnService(
    IOrderRepository orders,
    IReturnRepository returns,
    IPaymentGateway payments,
    TimeProvider time)
{
    private const int ReturnWindowDays = 14;

    // One return at a time, so two requests cannot both take the last item.
    private static readonly SemaphoreSlim Gate = new(1, 1);

    /// <summary>
    /// Takes items back and refunds them. A return is accepted up to 14 days (336 hours) after shipping.
    /// </summary>
    public async Task<Result> RequestAsync(
        Guid customerId, Guid orderId, int lineIndex, int quantity, CancellationToken cancellationToken)
    {
        if (quantity <= 0) return Result.Failure("return.quantity", "Quantity must be positive.");

        var order = await orders.FindAsync(orderId, cancellationToken);
        if (order is null || order.CustomerId != customerId)
            return Result.Failure("order.not_found", "Order not found.");

        if (order.ShippedAt is not { } shippedAt)
            return Result.Failure("return.not_shipped", "Only a shipped order can be returned.");

        var now = time.GetUtcNow();
        if (now - shippedAt > TimeSpan.FromDays(ReturnWindowDays))
            return Result.Failure("return.too_late", "The return period is over.");

        if (lineIndex < 0 || lineIndex >= order.Lines.Count)
            return Result.Failure("return.line", "The order has no such line.");
        var line = order.Lines[lineIndex];

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var earlier = await returns.ListByOrderAsync(orderId, cancellationToken);
            var alreadyReturned = earlier.Where(r => r.LineIndex == lineIndex).Sum(r => r.Quantity);
            if (quantity > line.Quantity - alreadyReturned)
                return Result.Failure("return.quantity", "More items than are left to return.");

            var amount = quantity * line.UnitPrice;
            await payments.RefundAsync(orderId, amount, cancellationToken);
            await returns.AddAsync(
                new Return(Guid.NewGuid(), orderId, lineIndex, quantity, amount, now), CancellationToken.None);

            return Result.Success();
        }
        finally
        {
            Gate.Release();
        }
    }

    /// <summary>The returns of one of the customer's orders, oldest first.</summary>
    public async Task<IReadOnlyList<Return>> ListAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(orderId, cancellationToken);
        if (order is null || order.CustomerId != customerId) return [];

        return await returns.ListByOrderAsync(orderId, cancellationToken);
    }
}
