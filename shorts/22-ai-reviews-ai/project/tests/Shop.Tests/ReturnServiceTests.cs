using Shop.Returns;

namespace Shop.Tests;

public class ReturnServiceTests
{
    private static readonly DateTimeOffset Shipped = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly Guid _customer = Guid.NewGuid();
    private readonly FakePayments _payments = new();
    private readonly Order _order;

    public ReturnServiceTests()
    {
        _order = new Order(Guid.NewGuid(), _customer, Shipped.AddDays(-2), [new OrderLine("Mug", 2, 9.90m)]);
        _order.Pay();
        _order.Ship(Shipped);
    }

    private ReturnService ServiceAt(DateTimeOffset now) =>
        new(new OneOrder(_order), new InMemoryReturnRepository(), _payments, new FixedTime(now));

    [Fact]
    public async Task Request_WithinPeriod_RefundsTheItems()
    {
        var result = await ServiceAt(Shipped.AddDays(3)).RequestAsync(_customer, _order.Id, 0, 2, default);

        Assert.True(result.IsSuccess);
        Assert.Equal([19.80m], _payments.Refunds);
    }

    [Fact]
    public async Task Request_MoreThanLeft_Fails()
    {
        var service = ServiceAt(Shipped.AddDays(3));
        await service.RequestAsync(_customer, _order.Id, 0, 2, default);

        var result = await service.RequestAsync(_customer, _order.Id, 0, 1, default);

        Assert.Equal("return.quantity", result.Error?.Code);
    }

    [Fact]
    public async Task Request_AfterPeriod_Fails()
    {
        var result = await ServiceAt(Shipped.AddDays(20)).RequestAsync(_customer, _order.Id, 0, 1, default);

        Assert.Equal("return.too_late", result.Error?.Code);
    }

    [Fact]
    public async Task Request_OtherCustomer_Fails()
    {
        var result = await ServiceAt(Shipped.AddDays(3)).RequestAsync(Guid.NewGuid(), _order.Id, 0, 1, default);

        Assert.Equal("order.not_found", result.Error?.Code);
        Assert.Empty(_payments.Refunds);
    }
}
