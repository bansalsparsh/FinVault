using BillingService.Application.Commands.UpdateBillStatus;
using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using MediatR;

namespace BillingService.Infrastructure.Messaging.Consumers;

public class PaymentCompletedConsumer(IMediator mediator) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new UpdateBillStatusCommand(
            BillId: msg.BillId,
            UserId: msg.UserId,
            AmountPaid: msg.Amount
        ), context.CancellationToken);
    }
}