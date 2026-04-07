namespace FinVault.Shared.Contracts.Billing.Responses;

public class BillSummaryResponse
{
    public string BillingMonth { get; set; } = default!;
    public Guid CardId { get; set; }
    public decimal TotalBilled { get; set; }
    public decimal TotalPaid { get; set; }
}