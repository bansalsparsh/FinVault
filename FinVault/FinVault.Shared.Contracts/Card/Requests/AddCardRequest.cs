namespace FinVault.Shared.Contracts.Card.Requests;

public class AddCardRequest
{
    public string MaskedNumber { get; set; } = default!;
    public string CardholderName { get; set; } = default!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public decimal CreditLimit { get; set; }
    public int BillingCycleStartDay { get; set; }
}