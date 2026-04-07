using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;

namespace CardService.Infrastructure.Messaging.Consumers;

public class PaymentCompletedConsumer(
    ICreditCardRepository cardRepository
) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var msg = context.Message;

        var card = await cardRepository.GetByIdAsync(msg.CardId, context.CancellationToken);
        if (card is null) return;

        card.DeductOutstandingBalance(msg.Amount);
        await cardRepository.SaveChangesAsync(context.CancellationToken);
    }
}