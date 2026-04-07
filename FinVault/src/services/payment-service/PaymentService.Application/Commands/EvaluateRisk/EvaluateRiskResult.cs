namespace PaymentService.Application.Commands.EvaluateRisk;

public class EvaluateRiskResult
{
    public decimal Score { get; set; }
    public string Decision { get; set; } = default!;
    public bool IsBlocked { get; set; }
    public bool RequiresOTP { get; set; }
    public bool IsAutoApproved { get; set; }
}