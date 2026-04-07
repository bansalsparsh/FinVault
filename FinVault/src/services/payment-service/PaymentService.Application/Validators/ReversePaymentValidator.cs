using FluentValidation;
using PaymentService.Application.Commands.ReversePayment;

namespace PaymentService.Application.Validators;

public class ReversePaymentValidator : AbstractValidator<ReversePaymentCommand>
{
    public ReversePaymentValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().WithMessage("Reason is required.");
    }
}