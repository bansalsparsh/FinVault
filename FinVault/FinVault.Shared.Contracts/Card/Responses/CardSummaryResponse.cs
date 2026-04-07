namespace FinVault.Shared.Contracts.Card.Responses;

public class CardSummaryResponse
{
    public Guid Id { get; set; }
    public string MaskedNumber { get; set; } = default!;
    public string IssuerName { get; set; } = default!;
    public decimal OutstandingBalance { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsDefault { get; set; }
    public decimal UtilizationPercent { get; set; }
}