using MediatR;
using FinVault.Shared.Contracts.Payment.Responses;

namespace PaymentService.Application.Queries.GetTransactions;

public record GetTransactionsQuery(
    Guid UserId
) : IRequest<List<TransactionResponse>>;