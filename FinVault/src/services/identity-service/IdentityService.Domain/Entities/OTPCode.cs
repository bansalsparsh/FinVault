namespace IdentityService.Domain.Entities;

public class OTPCode
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string CodeHash { get; private set; } = default!;
    public string Purpose { get; private set; } = default!;
    public DateTimeOffset ExpiresAt { get; private set; }
    public bool IsUsed { get; private set; } = false;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private OTPCode() { }

    public static OTPCode Create(Guid userId, string codeHash, string purpose)
    {
        return new OTPCode
        {
            UserId = userId,
            CodeHash = codeHash,
            Purpose = purpose,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5)
        };
    }

    public void MarkUsed()
    {
        IsUsed = true;
    }

    public bool IsExpired() => DateTimeOffset.UtcNow >= ExpiresAt;
    public bool IsValid() => !IsUsed && !IsExpired();
}