using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Commands.ReversePayment;

public class ReversePaymentCommandHandler(
    IPaymentRepository paymentRepository,
    IPaymentSagaRepository sagaRepository,
    ITransactionRepository transactionRepository,
    IPaymentFailedPublisher paymentFailedPublisher
) : IRequestHandler<ReversePaymentCommand, Unit>
{
    public async Task<Unit> Handle(ReversePaymentCommand command, CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(command.PaymentId, ct);
        if (payment is null || payment.UserId != command.UserId)
            throw new KeyNotFoundException("Payment not found.");

        payment.Reverse();
        await paymentRepository.SaveChangesAsync(ct);

        var transaction = Transaction.CreateReversal(
            payment.Id, payment.UserId, payment.Amount,
            $"Payment reversed - {command.Reason}");

        await transactionRepository.AddAsync(transaction, ct);
        await transactionRepository.SaveChangesAsync(ct);

        var saga = await sagaRepository.GetByPaymentIdAsync(payment.Id, ct);
        if (saga is not null)
        {
            saga.SetCompensationReason(command.Reason);
            saga.UpdateState("Failed");
            await sagaRepository.SaveChangesAsync(ct);
        }

        await paymentFailedPublisher.PublishAsync(
            payment.Id, payment.UserId, command.Reason, ct);

        return Unit.Value;
    }
}