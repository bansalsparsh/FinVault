namespace FinVault.Shared.Contracts.Payment.Requests;

public class InitiatePaymentRequest
{
    public Guid CardId { get; set; }
    public Guid BillId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = default!;
}