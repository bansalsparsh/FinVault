using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Events;
using MassTransit;

namespace CardService.Infrastructure.Messaging.Publishers;

public class CardAddedPublisher(IPublishEndpoint publishEndpoint) : ICardAddedPublisher
{
    public async Task PublishAsync(Guid cardId, Guid userId, string maskedNumber, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new CardAddedEvent(
            CardId: cardId,
            UserId: userId,
            MaskedNumber: maskedNumber,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}