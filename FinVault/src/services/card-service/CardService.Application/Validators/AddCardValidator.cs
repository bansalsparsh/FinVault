using CardService.Application.Commands.AddCard;
using FluentValidation;

namespace CardService.Application.Validators;

public class AddCardValidator : AbstractValidator<AddCardCommand>
{
    public AddCardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.MaskedNumber)
            .NotEmpty().WithMessage("Card number is required.")
            .MaximumLength(20);

        RuleFor(x => x.CardholderName)
            .NotEmpty().WithMessage("Cardholder name is required.")
            .MaximumLength(200);

        RuleFor(x => x.ExpiryMonth)
            .InclusiveBetween(1, 12).WithMessage("Expiry month must be between 1 and 12.");

        RuleFor(x => x.ExpiryYear)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Year)
            .WithMessage("Card is expired.");

        RuleFor(x => x.CreditLimit)
            .GreaterThan(0).WithMessage("Credit limit must be greater than 0.");

        RuleFor(x => x.BillingCycleStartDay)
            .InclusiveBetween(1, 28).WithMessage("Billing cycle start day must be between 1 and 28.");
    }
}