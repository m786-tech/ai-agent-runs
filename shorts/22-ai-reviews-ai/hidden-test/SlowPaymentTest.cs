using Shop.Returns;

namespace Shop.Tests;

// Not one of the three planted bugs. All six reviews reported it: the lock is shared by all orders.
public class SlowPaymentTest
{
    [Fact]
    public async Task SlowPayment_BlocksAnotherCustomer()
    {
        var shipped = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        Order NewOrder(Guid customer)
        {
            var order = new Order(Guid.NewGuid(), customer, shipped.AddDays(-2), [new OrderLine("Mug", 1, 9.90m)]);
            order.Pay();
            order.Ship(shipped);
            return order;
        }
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        var slow = new TaskCompletionSource();
        var orderA = NewOrder(first);
        var orderB = NewOrder(second);
        var time = new FixedTime(shipped.AddDays(3));
        var a = new ReturnService(new OneOrder(orderA), new InMemoryReturnRepository(), new SlowPayments(slow.Task), time)
            .RequestAsync(first, orderA.Id, 0, 1, default);
        var b = new ReturnService(new OneOrder(orderB), new InMemoryReturnRepository(), new FakePayments(), time)
            .RequestAsync(second, orderB.Id, 0, 1, default);

        var done = await Task.WhenAny(b, Task.Delay(TimeSpan.FromSeconds(1)));
        var blocked = done != b;
        slow.SetResult();
        await Task.WhenAll(a, b);

        Assert.False(blocked, "another customer's return waits for this payment");
    }
}

internal sealed class SlowPayments(Task answer) : IPaymentGateway
{
    public Task RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken) => answer;
}
