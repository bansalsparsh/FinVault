using FluentValidation;
using PaymentService.Application.Commands.InitiatePayment;

namespace PaymentService.Application.Validators;

public class InitiatePaymentValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.BillId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than 0.");
        RuleFor(x => x.PaymentType)
            .NotEmpty()
            .Must(t => t == "Full" || t == "Partial" || t == "Scheduled")
            .WithMessage("PaymentType must be Full, Partial or Scheduled.");
    }
}