using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Responses;
using MediatR;

namespace BillingService.Application.Queries.GetBillById;

public class GetBillByIdQueryHandler(
    IBillRepository billRepository
) : IRequestHandler<GetBillByIdQuery, BillResponse>
{
    public async Task<BillResponse> Handle(GetBillByIdQuery query, CancellationToken ct)
    {
        var bill = await billRepository.GetByIdAsync(query.BillId, ct);
        if (bill is null || bill.UserId != query.UserId)
            throw new KeyNotFoundException("Bill not found.");

        return new BillResponse
        {
            Id = bill.Id,
            UserId = bill.UserId,
            CardId = bill.CardId,
            TotalAmount = bill.TotalAmount,
            MinimumDue = bill.MinimumDue,
            AmountPaid = bill.AmountPaid,
            DueDate = bill.DueDate,
            BillingMonth = bill.BillingMonth,
            Status = bill.Status,
            CreatedAt = bill.CreatedAt
        };
    }
}