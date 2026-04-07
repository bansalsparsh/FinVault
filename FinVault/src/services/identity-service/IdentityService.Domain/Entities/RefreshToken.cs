namespace IdentityService.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTimeOffset ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; } = false;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string hashedToken, int expiryDays = 7)
    {
        return new RefreshToken
        {
            UserId = userId,
            Token = hashedToken,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(expiryDays)
        };
    }

    public void Revoke()
    {
        IsRevoked = true;
    }

    public bool IsExpired() => DateTimeOffset.UtcNow >= ExpiresAt;
    public bool IsValid() => !IsRevoked && !IsExpired();
}