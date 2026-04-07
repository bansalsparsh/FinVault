using MediatR;
using FinVault.Shared.Contracts.Billing.Responses;

namespace BillingService.Application.Queries.GetBillById;

public record GetBillByIdQuery(
    Guid BillId,
    Guid UserId
) : IRequest<BillResponse>;