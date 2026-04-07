using CardService.Application.Commands.RemoveCard;
using FluentValidation;

namespace CardService.Application.Validators;

public class RemoveCardValidator : AbstractValidator<RemoveCardCommand>
{
    public RemoveCardValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}