using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Responses;
using MediatR;

namespace BillingService.Application.Queries.GetSpendingSummary;

public class GetSpendingSummaryQueryHandler(
    IBillRepository billRepository
) : IRequestHandler<GetSpendingSummaryQuery, List<BillSummaryResponse>>
{
    public async Task<List<BillSummaryResponse>> Handle(GetSpendingSummaryQuery query, CancellationToken ct)
    {
        var bills = await billRepository.GetByUserIdAsync(query.UserId, ct);

        return bills
            .GroupBy(b => new { b.CardId, b.BillingMonth })
            .Select(g => new BillSummaryResponse
            {
                BillingMonth = g.Key.BillingMonth,
                CardId = g.Key.CardId,
                TotalBilled = g.Sum(b => b.TotalAmount),
                TotalPaid = g.Sum(b => b.AmountPaid)
            }).ToList();
    }
}