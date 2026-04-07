using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Commands.CompletePayment;

public class CompletePaymentCommandHandler(
    IPaymentRepository paymentRepository,
    IPaymentSagaRepository sagaRepository,
    ITransactionRepository transactionRepository,
    IPaymentCompletedPublisher paymentCompletedPublisher
) : IRequestHandler<CompletePaymentCommand, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(CompletePaymentCommand command, CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(command.PaymentId, ct);
        if (payment is null || payment.UserId != command.UserId)
            throw new KeyNotFoundException("Payment not found.");

        payment.Complete();
        await paymentRepository.SaveChangesAsync(ct);

        var transaction = Transaction.CreatePayment(
            payment.Id, payment.UserId, payment.Amount,
            $"Bill payment - Card {payment.CardId}");

        await transactionRepository.AddAsync(transaction, ct);
        await transactionRepository.SaveChangesAsync(ct);

        var saga = await sagaRepository.GetByPaymentIdAsync(payment.Id, ct);
        if (saga is not null)
        {
            saga.UpdateState("Completed");
            await sagaRepository.SaveChangesAsync(ct);
        }

        await paymentCompletedPublisher.PublishAsync(
            payment.Id, payment.UserId, payment.CardId,
            payment.BillId, payment.Amount, ct);

        return new PaymentResponse
        {
            Id = payment.Id,
            UserId = payment.UserId,
            CardId = payment.CardId,
            BillId = payment.BillId,
            Amount = payment.Amount,
            PaymentType = payment.PaymentType,
            Status = payment.Status,
            CreatedAt = payment.CreatedAt
        };
    }
}