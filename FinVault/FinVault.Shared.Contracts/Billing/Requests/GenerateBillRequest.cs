namespace FinVault.Shared.Contracts.Billing.Requests;

public class GenerateBillRequest
{
    public Guid CardId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public string BillingMonth { get; set; } = default!;
}