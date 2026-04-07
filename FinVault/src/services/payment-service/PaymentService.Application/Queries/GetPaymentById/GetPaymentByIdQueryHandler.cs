using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Queries.GetPaymentById;

public class GetPaymentByIdQueryHandler(
    IPaymentRepository paymentRepository
) : IRequestHandler<GetPaymentByIdQuery, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(GetPaymentByIdQuery query, CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(query.PaymentId, ct);
        if (payment is null || payment.UserId != query.UserId)
            throw new KeyNotFoundException("Payment not found.");

        return new PaymentResponse
        {
            Id = payment.Id,
            UserId = payment.UserId,
            CardId = payment.CardId,
            BillId = payment.BillId,
            Amount = payment.Amount,
            PaymentType = payment.PaymentType,
            Status = payment.Status,
            FailureReason = payment.FailureReason,
            CreatedAt = payment.CreatedAt
        };
    }
}