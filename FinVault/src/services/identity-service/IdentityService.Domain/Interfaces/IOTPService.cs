namespace IdentityService.Domain.Interfaces;

public interface IOTPService
{
    string GenerateCode();
    string HashCode(string rawCode);
    bool VerifyCode(string rawCode, string hash);
    Task SendAsync(string email, string code, string purpose, CancellationToken ct = default);
}