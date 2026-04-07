using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Queries.GetTransactions;

public class GetTransactionsQueryHandler(
    ITransactionRepository transactionRepository
) : IRequestHandler<GetTransactionsQuery, List<TransactionResponse>>
{
    public async Task<List<TransactionResponse>> Handle(GetTransactionsQuery query, CancellationToken ct)
    {
        var transactions = await transactionRepository.GetByUserIdAsync(query.UserId, ct);

        return transactions.Select(t => new TransactionResponse
        {
            Id = t.Id,
            PaymentId = t.PaymentId,
            UserId = t.UserId,
            Amount = t.Amount,
            Type = t.Type,
            Description = t.Description,
            CreatedAt = t.CreatedAt
        }).ToList();
    }
}