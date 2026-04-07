using MediatR;
using FinVault.Shared.Contracts.Billing.Responses;

namespace BillingService.Application.Commands.GenerateBill;

public record GenerateBillCommand(
    Guid UserId,
    Guid CardId,
    decimal TotalAmount,
    DateTimeOffset DueDate,
    string BillingMonth
) : IRequest<BillResponse>;