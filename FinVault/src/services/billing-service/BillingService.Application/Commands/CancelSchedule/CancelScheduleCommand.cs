using MediatR;

namespace BillingService.Application.Commands.CancelSchedule;

public record CancelScheduleCommand(
    Guid ScheduleId,
    Guid UserId
) : IRequest<Unit>;