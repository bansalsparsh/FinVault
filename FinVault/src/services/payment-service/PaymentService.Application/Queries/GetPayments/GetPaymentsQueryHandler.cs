using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Queries.GetPayments;

public class GetPaymentsQueryHandler(
    IPaymentRepository paymentRepository
) : IRequestHandler<GetPaymentsQuery, List<PaymentResponse>>
{
    public async Task<List<PaymentResponse>> Handle(GetPaymentsQuery query, CancellationToken ct)
    {
        var payments = await paymentRepository.GetByUserIdAsync(query.UserId, ct);

        return payments.Select(p => new PaymentResponse
        {
            Id = p.Id,
            UserId = p.UserId,
            CardId = p.CardId,
            BillId = p.BillId,
            Amount = p.Amount,
            PaymentType = p.PaymentType,
            Status = p.Status,
            FailureReason = p.FailureReason,
            CreatedAt = p.CreatedAt
        }).ToList();
    }
}