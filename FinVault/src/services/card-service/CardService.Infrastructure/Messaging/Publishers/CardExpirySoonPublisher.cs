using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Events;
using MassTransit;

namespace CardService.Infrastructure.Messaging.Publishers;

public class CardExpirySoonPublisher(IPublishEndpoint publishEndpoint) : ICardExpirySoonPublisher
{
    public async Task PublishAsync(Guid cardId, Guid userId, string maskedNumber,
        int expiryMonth, int expiryYear, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new CardExpirySoonEvent(
            CardId: cardId,
            UserId: userId,
            MaskedNumber: maskedNumber,
            ExpiryMonth: expiryMonth,
            ExpiryYear: expiryYear,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}