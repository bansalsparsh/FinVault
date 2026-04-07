using MediatR;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Queries.GetRiskScore;

public class GetRiskScoreQueryHandler(
    IRiskScoreRepository riskScoreRepository,
    IPaymentRepository paymentRepository
) : IRequestHandler<GetRiskScoreQuery, GetRiskScoreResult>
{
    public async Task<GetRiskScoreResult> Handle(GetRiskScoreQuery query, CancellationToken ct)
    {
        var payment = await paymentRepository.GetByIdAsync(query.PaymentId, ct);
        if (payment is null || payment.UserId != query.UserId)
            throw new KeyNotFoundException("Payment not found.");

        var riskScore = await riskScoreRepository.GetByPaymentIdAsync(query.PaymentId, ct);
        if (riskScore is null)
            throw new KeyNotFoundException("Risk score not found.");

        return new GetRiskScoreResult
        {
            Score = riskScore.Score,
            Decision = riskScore.Decision
        };
    }
}