namespace FinVault.Shared.Contracts.Identity.Responses;

public class UserProfileResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Role { get; set; } = default!;
    public bool IsEmailVerified { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}