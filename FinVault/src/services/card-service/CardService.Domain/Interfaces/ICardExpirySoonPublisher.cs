namespace CardService.Domain.Interfaces;

public interface ICardExpirySoonPublisher
{
    Task PublishAsync(Guid cardId, Guid userId, string maskedNumber,
        int expiryMonth, int expiryYear, CancellationToken ct = default);
}