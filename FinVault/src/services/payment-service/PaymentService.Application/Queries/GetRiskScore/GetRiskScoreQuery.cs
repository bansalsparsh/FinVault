using MediatR;

namespace PaymentService.Application.Queries.GetRiskScore;

public record GetRiskScoreQuery(
    Guid PaymentId,
    Guid UserId
) : IRequest<GetRiskScoreResult>;