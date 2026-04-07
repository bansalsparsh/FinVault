using MediatR;
using FinVault.Shared.Contracts.Payment.Responses;

namespace PaymentService.Application.Commands.CompletePayment;

public record CompletePaymentCommand(
    Guid PaymentId,
    Guid UserId
) : IRequest<PaymentResponse>;