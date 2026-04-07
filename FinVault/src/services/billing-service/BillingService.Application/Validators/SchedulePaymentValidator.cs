using BillingService.Application.Commands.SchedulePayment;
using FluentValidation;

namespace BillingService.Application.Validators;

public class SchedulePaymentValidator : AbstractValidator<SchedulePaymentCommand>
{
    public SchedulePaymentValidator()
    {
        RuleFor(x => x.BillId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ScheduledDate)
            .GreaterThan(DateTimeOffset.UtcNow)
            .WithMessage("Scheduled date must be in the future.");
    }
}