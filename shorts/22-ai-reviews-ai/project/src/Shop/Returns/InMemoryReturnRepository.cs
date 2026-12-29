using System.Collections.Concurrent;

namespace Shop.Returns;

public sealed class InMemoryReturnRepository : IReturnRepository
{
    private readonly ConcurrentDictionary<Guid, Return> _items = new();

    public Task<IReadOnlyList<Return>> ListByOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Return> found = _items.Values.Where(r => r.OrderId == orderId).OrderBy(r => r.CreatedAt).ToList();
        return Task.FromResult(found);
    }

    public Task AddAsync(Return item, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items[item.Id] = item;
        return Task.CompletedTask;
    }
}
