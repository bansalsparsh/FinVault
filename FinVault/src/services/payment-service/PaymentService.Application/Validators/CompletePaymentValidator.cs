using FluentValidation;
using PaymentService.Application.Commands.CompletePayment;

namespace PaymentService.Application.Validators;

public class CompletePaymentValidator : AbstractValidator<CompletePaymentCommand>
{
    public CompletePaymentValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}