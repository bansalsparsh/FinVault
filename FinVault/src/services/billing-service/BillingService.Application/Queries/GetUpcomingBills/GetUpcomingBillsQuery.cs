using MediatR;
using FinVault.Shared.Contracts.Billing.Responses;

namespace BillingService.Application.Queries.GetUpcomingBills;

public record GetUpcomingBillsQuery(
    Guid UserId
) : IRequest<List<BillResponse>>;