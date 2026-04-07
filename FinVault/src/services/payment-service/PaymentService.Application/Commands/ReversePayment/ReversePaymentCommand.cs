using MediatR;

namespace PaymentService.Application.Commands.ReversePayment;

public record ReversePaymentCommand(
    Guid PaymentId,
    Guid UserId,
    string Reason
) : IRequest<Unit>;