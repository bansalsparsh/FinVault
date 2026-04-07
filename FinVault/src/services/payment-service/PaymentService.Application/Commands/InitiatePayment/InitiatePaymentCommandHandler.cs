using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Commands.InitiatePayment;

public class InitiatePaymentCommandHandler(
    IPaymentRepository paymentRepository,
    IPaymentSagaRepository sagaRepository,
    IPaymentInitiatedPublisher paymentInitiatedPublisher
) : IRequestHandler<InitiatePaymentCommand, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(InitiatePaymentCommand command, CancellationToken ct)
    {
        var payment = Payment.Create(
            command.UserId,
            command.CardId,
            command.BillId,
            command.Amount,
            command.PaymentType
        );

        await paymentRepository.AddAsync(payment, ct);
        await paymentRepository.SaveChangesAsync(ct);

        var saga = PaymentSaga.Create(payment.Id);
        await sagaRepository.AddAsync(saga, ct);
        await sagaRepository.SaveChangesAsync(ct);

        await paymentInitiatedPublisher.PublishAsync(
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