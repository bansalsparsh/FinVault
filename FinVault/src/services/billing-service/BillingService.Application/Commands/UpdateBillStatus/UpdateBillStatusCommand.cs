using MediatR;

namespace BillingService.Application.Commands.UpdateBillStatus;

public record UpdateBillStatusCommand(
    Guid BillId,
    Guid UserId,
    decimal AmountPaid
) : IRequest<Unit>;