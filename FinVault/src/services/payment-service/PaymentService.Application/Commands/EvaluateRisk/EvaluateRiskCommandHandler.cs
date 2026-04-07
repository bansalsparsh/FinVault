using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Commands.EvaluateRisk;

public class EvaluateRiskCommandHandler(
    IRiskScoreRepository riskScoreRepository,
    IPaymentSagaRepository sagaRepository,
    IFraudDetectedPublisher fraudDetectedPublisher
) : IRequestHandler<EvaluateRiskCommand, EvaluateRiskResult>
{
    public async Task<EvaluateRiskResult> Handle(EvaluateRiskCommand command, CancellationToken ct)
    {
        var riskScore = RiskScore.Evaluate(command.UserId, command.PaymentId, command.Amount);

        await riskScoreRepository.AddAsync(riskScore, ct);
        await riskScoreRepository.SaveChangesAsync(ct);

        var saga = await sagaRepository.GetByPaymentIdAsync(command.PaymentId, ct);
        if (saga is not null)
        {
            saga.SetRiskScore(riskScore.Score);
            saga.UpdateState(riskScore.IsBlocked ? "Failed" : "RiskCheckPassed");
            await sagaRepository.SaveChangesAsync(ct);
        }

        if (riskScore.IsBlocked)
        {
            await fraudDetectedPublisher.PublishAsync(
                command.PaymentId, command.UserId,
                riskScore.Score, "HighAmount", ct);
        }

        return new EvaluateRiskResult
        {
            Score = riskScore.Score,
            Decision = riskScore.Decision,
            IsBlocked = riskScore.IsBlocked,
            RequiresOTP = riskScore.RequiresOTP,
            IsAutoApproved = riskScore.IsAutoApproved
        };
    }
}