using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Responses;
using MediatR;

namespace BillingService.Application.Queries.GetBills;

public class GetBillsQueryHandler(
    IBillRepository billRepository
) : IRequestHandler<GetBillsQuery, List<BillResponse>>
{
    public async Task<List<BillResponse>> Handle(GetBillsQuery query, CancellationToken ct)
    {
        var bills = await billRepository.GetByUserIdAsync(query.UserId, ct);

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