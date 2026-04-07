using CardService.Application.Commands.UpdateCardLimit;
using FluentValidation;

namespace CardService.Application.Validators;

public class UpdateCardLimitValidator : AbstractValidator<UpdateCardLimitCommand>
{
    public UpdateCardLimitValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.NewLimit)
            .GreaterThan(0).WithMessage("New limit must be greater than 0.");
    }
}