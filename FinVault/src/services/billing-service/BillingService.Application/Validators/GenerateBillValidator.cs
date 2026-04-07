using BillingService.Application.Commands.GenerateBill;
using FluentValidation;

namespace BillingService.Application.Validators;

public class GenerateBillValidator : AbstractValidator<GenerateBillCommand>
{
    public GenerateBillValidator()
    {
        RuleFor(x => x.UserId).NotEqual(Guid.Empty).WithMessage("UserId is required.");
        RuleFor(x => x.CardId).NotEqual(Guid.Empty).WithMessage("CardId is required.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("TotalAmount must be greater than 0.");
        RuleFor(x => x.BillingMonth).NotEmpty().Matches(@"^\d{4}-\d{2}$")
            .WithMessage("BillingMonth must be in YYYY-MM format.");
        RuleFor(x => x.DueDate).GreaterThan(DateTimeOffset.UtcNow)
            .WithMessage("DueDate must be a future date.");
    }
}