namespace CardService.Domain.Interfaces;

public interface ICardAddedPublisher
{
    Task PublishAsync(Guid cardId, Guid userId, string maskedNumber, CancellationToken ct = default);
}