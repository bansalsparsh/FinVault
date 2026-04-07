using System.Security.Cryptography;
using IdentityService.Domain.Interfaces;

namespace IdentityService.Infrastructure.Services;

public class OTPService(IEmailService emailService) : IOTPService
{
    public string GenerateCode()
    {
        return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
    }

    public string HashCode(string rawCode)
    {
        return BCrypt.Net.BCrypt.HashPassword(rawCode, 12);
    }

    public bool VerifyCode(string rawCode, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(rawCode, hash);
    }

    public async Task SendAsync(string email, string code, string purpose, CancellationToken ct = default)
    {
        var subject = purpose switch
        {
            "Login" => "FinVault — Your Login OTP",
            "PasswordReset" => "FinVault — Password Reset OTP",
            "Payment" => "FinVault — Payment Verification OTP",
            _ => "FinVault — Your OTP"
        };

        var body = $@"
            <div style='font-family: Segoe UI, sans-serif; max-width: 600px; margin: 0 auto;'>
                <h2 style='color: #1a1a2e;'>FinVault</h2>
                <p>Your OTP for <strong>{purpose}</strong> is:</p>
                <h1 style='color: #4361ee; letter-spacing: 8px;'>{code}</h1>
                <p>This OTP expires in <strong>5 minutes</strong>.</p>
                <p style='color: #999; font-size: 12px;'>If you did not request this, please ignore this email.</p>
            </div>";

        await emailService.SendAsync(email, subject, body, ct);
    }
}