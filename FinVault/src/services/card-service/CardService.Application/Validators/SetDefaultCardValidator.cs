using CardService.Application.Commands.SetDefaultCard;
using FluentValidation;

namespace CardService.Application.Validators;

public class SetDefaultCardValidator : AbstractValidator<SetDefaultCardCommand>
{
    public SetDefaultCardValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}