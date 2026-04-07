namespace FinVault.Shared.Contracts.Billing.Requests;

public class SchedulePaymentRequest
{
    public Guid BillId { get; set; }
    public decimal Amount { get; set; }
    public DateTimeOffset ScheduledDate { get; set; }
}