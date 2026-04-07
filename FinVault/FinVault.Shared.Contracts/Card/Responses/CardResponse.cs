namespace FinVault.Shared.Contracts.Card.Responses;

public class CardResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string MaskedNumber { get; set; } = default!;
    public string CardholderName { get; set; } = default!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string IssuerName { get; set; } = default!;
    public decimal CreditLimit { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int BillingCycleStartDay { get; set; }
    public bool IsDefault { get; set; }
    public bool IsVerified { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}