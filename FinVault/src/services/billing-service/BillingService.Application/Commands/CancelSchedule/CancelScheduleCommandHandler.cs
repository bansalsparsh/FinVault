using BillingService.Domain.Interfaces;
using MediatR;

namespace BillingService.Application.Commands.CancelSchedule;

public class CancelScheduleCommandHandler(
    IPaymentScheduleRepository scheduleRepository
) : IRequestHandler<CancelScheduleCommand, Unit>
{
    public async Task<Unit> Handle(CancelScheduleCommand command, CancellationToken ct)
    {
        var schedule = await scheduleRepository.GetByIdAsync(command.ScheduleId, ct);
        if (schedule is null || schedule.UserId != command.UserId)
            throw new KeyNotFoundException("Schedule not found.");

        schedule.Cancel();
        await scheduleRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}