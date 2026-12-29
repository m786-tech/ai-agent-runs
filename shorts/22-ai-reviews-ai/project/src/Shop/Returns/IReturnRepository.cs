namespace Shop.Returns;

public interface IReturnRepository
{
    Task<IReadOnlyList<Return>> ListByOrderAsync(Guid orderId, CancellationToken cancellationToken);
    Task AddAsync(Return item, CancellationToken cancellationToken);
}
