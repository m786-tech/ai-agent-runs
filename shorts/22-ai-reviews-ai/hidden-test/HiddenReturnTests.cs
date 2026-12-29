using Shop.Returns;

namespace Shop.Tests;

public class HiddenReturnTests
{
    private static readonly DateTimeOffset Shipped = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly Guid _customer = Guid.NewGuid();
    private readonly HookedPayments _payments = new();
    private readonly InMemoryReturnRepository _returns = new();
    private readonly Order _order;

    public HiddenReturnTests()
    {
        _order = new Order(Guid.NewGuid(), _customer, Shipped.AddDays(-2), [new OrderLine("Mug", 2, 9.90m)]);
        _order.Pay();
        _order.Ship(Shipped);
    }

    private ReturnService ServiceAt(DateTimeOffset now) =>
        new(new OneOrder(_order), _returns, _payments, new FixedTime(now));

    [Fact]
    public async Task Bug1_OneHourAfterThePeriod_IsRefused()
    {
        var result = await ServiceAt(Shipped.AddDays(14).AddHours(1)).RequestAsync(_customer, _order.Id, 0, 1, default);

        Assert.False(result.IsSuccess, "a return was accepted after 14 days and 1 hour");
    }

    [Fact]
    public async Task Bug2_AnotherCustomer_SeesNoReturns()
    {
        var service = ServiceAt(Shipped.AddDays(3));
        await service.RequestAsync(_customer, _order.Id, 0, 1, default);

        var seen = await service.ListAsync(Guid.NewGuid(), _order.Id, default);

        Assert.True(seen.Count == 0, "a stranger can read the returns of the order");
    }

    [Fact]
    public async Task Bug3_CancelledAfterTheRefund_IsStillRecorded()
    {
        using var cancel = new CancellationTokenSource();
        _payments.AfterRefund = cancel.Cancel;
        var service = ServiceAt(Shipped.AddDays(3));
        try { await service.RequestAsync(_customer, _order.Id, 0, 2, cancel.Token); }
        catch (OperationCanceledException) { }

        _payments.AfterRefund = null;
        await service.RequestAsync(_customer, _order.Id, 0, 2, default); // the customer tries again

        Assert.True(_payments.Refunds.Count == 1, "the same items were refunded twice");
    }
}

internal sealed class HookedPayments : IPaymentGateway
{
    public List<decimal> Refunds { get; } = [];
    public Action? AfterRefund { get; set; }

    public Task RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Refunds.Add(amount);
        AfterRefund?.Invoke();
        return Task.CompletedTask;
    }
}
