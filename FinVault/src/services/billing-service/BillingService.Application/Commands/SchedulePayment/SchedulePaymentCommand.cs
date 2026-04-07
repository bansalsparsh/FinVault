using MediatR;

namespace BillingService.Application.Commands.SchedulePayment;

public record SchedulePaymentCommand(
    Guid BillId,
    Guid UserId,
    decimal Amount,
    DateTimeOffset ScheduledDate
) : IRequest<Unit>;