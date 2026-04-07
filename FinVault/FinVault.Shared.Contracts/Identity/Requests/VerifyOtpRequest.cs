namespace FinVault.Shared.Contracts.Identity.Requests;

public class VerifyOtpRequest
{
    public Guid UserId { get; set; }
    public string Code { get; set; } = default!;
    public string Purpose { get; set; } = default!;
}