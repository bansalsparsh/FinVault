using MediatR;

namespace PaymentService.Application.Commands.EvaluateRisk;

public record EvaluateRiskCommand(
    Guid PaymentId,
    Guid UserId,
    decimal Amount
) : IRequest<EvaluateRiskResult>;