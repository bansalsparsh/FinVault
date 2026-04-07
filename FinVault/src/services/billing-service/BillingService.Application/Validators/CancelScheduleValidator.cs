using BillingService.Application.Commands.CancelSchedule;
using FluentValidation;

namespace BillingService.Application.Validators;

public class CancelScheduleValidator : AbstractValidator<CancelScheduleCommand>
{
    public CancelScheduleValidator()
    {
        RuleFor(x => x.ScheduleId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}