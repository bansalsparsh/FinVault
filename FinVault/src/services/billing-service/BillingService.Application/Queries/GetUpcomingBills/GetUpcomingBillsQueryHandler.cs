using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Responses;
using MediatR;

namespace BillingService.Application.Queries.GetUpcomingBills;

public class GetUpcomingBillsQueryHandler(
    IBillRepository billRepository
) : IRequestHandler<GetUpcomingBillsQuery, List<BillResponse>>
{
    public async Task<List<BillResponse>> Handle(GetUpcomingBillsQuery query, CancellationToken ct)
    {
        var bills = await billRepository.GetUpcomingBillsAsync(query.UserId, ct);

        return bills.Select(b => new BillResponse
        {
            Id = b.Id,
            UserId = b.UserId,
            CardId = b.CardId,
            TotalAmount = b.TotalAmount,
            MinimumDue = b.MinimumDue,
            AmountPaid = b.AmountPaid,
            DueDate = b.DueDate,
            BillingMonth = b.BillingMonth,
            Status = b.Status,
            CreatedAt = b.CreatedAt
        }).ToList();
    }
}