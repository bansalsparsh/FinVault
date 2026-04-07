using MediatR;
using FinVault.Shared.Contracts.Billing.Responses;

namespace BillingService.Application.Queries.GetBills;

public record GetBillsQuery(
    Guid UserId
) : IRequest<List<BillResponse>>;