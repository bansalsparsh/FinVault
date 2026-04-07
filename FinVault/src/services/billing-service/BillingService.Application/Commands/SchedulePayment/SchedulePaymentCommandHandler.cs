using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using MediatR;

namespace BillingService.Application.Commands.SchedulePayment;

public class SchedulePaymentCommandHandler(
    IBillRepository billRepository,
    IPaymentScheduleRepository scheduleRepository
) : IRequestHandler<SchedulePaymentCommand, Unit>
{
    public async Task<Unit> Handle(SchedulePaymentCommand command, CancellationToken ct)
    {
        var bill = await billRepository.GetByIdAsync(command.BillId, ct);
        if (bill is null || bill.UserId != command.UserId)
            throw new KeyNotFoundException("Bill not found.");

        var schedule = PaymentSchedule.Create(
            command.BillId,
            command.UserId,
            command.Amount,
            command.ScheduledDate
        );

        await scheduleRepository.AddAsync(schedule, ct);
        await scheduleRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}