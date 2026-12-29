namespace Shop;

public interface IPaymentGateway
{
    /// <summary>Sends money back to the card that paid the order.</summary>
    Task RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken);
}
