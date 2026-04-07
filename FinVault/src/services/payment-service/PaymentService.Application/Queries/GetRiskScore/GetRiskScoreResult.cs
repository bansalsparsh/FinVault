namespace PaymentService.Application.Queries.GetRiskScore;

public class GetRiskScoreResult
{
    public decimal Score { get; set; }
    public string Decision { get; set; } = default!;
}