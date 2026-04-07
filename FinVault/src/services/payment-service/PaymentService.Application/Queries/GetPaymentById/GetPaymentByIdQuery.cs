using MediatR;
using FinVault.Shared.Contracts.Payment.Responses;

namespace PaymentService.Application.Queries.GetPaymentById;

public record GetPaymentByIdQuery(
    Guid PaymentId,
    Guid UserId
) : IRequest<PaymentResponse>;