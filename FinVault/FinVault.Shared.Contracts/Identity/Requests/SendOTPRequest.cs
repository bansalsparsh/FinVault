namespace FinVault.Shared.Contracts.Identity.Requests;

public class SendOTPRequest
{
    public Guid UserId { get; set; }
    public string Purpose { get; set; } = default!;
}