using FluentValidation;
using PaymentService.Application.Commands.EvaluateRisk;

namespace PaymentService.Application.Validators;

public class EvaluateRiskValidator : AbstractValidator<EvaluateRiskCommand>
{
    public EvaluateRiskValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}