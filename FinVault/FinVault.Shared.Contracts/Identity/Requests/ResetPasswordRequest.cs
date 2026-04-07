namespace FinVault.Shared.Contracts.Identity.Requests;

public class ResetPasswordRequest
{
    public Guid UserId { get; set; }
    public string NewPassword { get; set; } = default!;
}