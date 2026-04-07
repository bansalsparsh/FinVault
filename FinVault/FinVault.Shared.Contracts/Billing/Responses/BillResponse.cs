namespace FinVault.Shared.Contracts.Billing.Responses;

public class BillResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CardId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal MinimumDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public string BillingMonth { get; set; } = default!;
    public string Status { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
}