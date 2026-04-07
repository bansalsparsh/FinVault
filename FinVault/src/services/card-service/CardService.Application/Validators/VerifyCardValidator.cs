using CardService.Application.Commands.VerifyCard;
using FluentValidation;

namespace CardService.Application.Validators;

public class VerifyCardValidator : AbstractValidator<VerifyCardCommand>
{
    public VerifyCardValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}