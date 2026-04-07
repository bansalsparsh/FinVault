using BillingService.Application.Commands.UpdateBillStatus;
using FluentValidation;

namespace BillingService.Application.Validators;

public class UpdateBillStatusValidator : AbstractValidator<UpdateBillStatusCommand>
{
    public UpdateBillStatusValidator()
    {
        RuleFor(x => x.BillId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.AmountPaid).GreaterThan(0);
    }
}