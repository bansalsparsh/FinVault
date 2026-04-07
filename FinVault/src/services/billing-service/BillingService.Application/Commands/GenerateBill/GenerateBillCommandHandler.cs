using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Responses;
using MediatR;

namespace BillingService.Application.Commands.GenerateBill;

public class GenerateBillCommandHandler(
    IBillRepository billRepository,
    IBillGeneratedPublisher billGeneratedPublisher
) : IRequestHandler<GenerateBillCommand, BillResponse>
{
    public async Task<BillResponse> Handle(GenerateBillCommand command, CancellationToken ct)
    {
        // Check duplicate
        var existing = await billRepository.GetByCardAndMonthAsync(
            command.CardId, command.BillingMonth, ct);
        if (existing is not null)
            throw new InvalidOperationException("Bill already generated for this month.");

        // Verify card belongs to user by checking previous bills
        var allUserBills = await billRepository.GetByUserIdAsync(command.UserId, ct);
        var cardHasOtherBills = allUserBills.Any(b => b.CardId == command.CardId);
        var cardBelongsToAnotherUser = await billRepository.CardBelongsToAnotherUserAsync(
            command.CardId, command.UserId, ct);

        if (cardBelongsToAnotherUser)
            throw new UnauthorizedAccessException("Card does not belong to this user.");

        var bill = Bill.Create(
            command.UserId,
            command.CardId,
            command.TotalAmount,
            command.DueDate,
            command.BillingMonth
        );

        await billRepository.AddAsync(bill, ct);
        await billRepository.SaveChangesAsync(ct);

        await billGeneratedPublisher.PublishAsync(
            bill.Id, bill.UserId, bill.CardId,
            bill.TotalAmount, bill.DueDate, bill.BillingMonth, ct);

        return new BillResponse
        {
            Id = bill.Id,
            UserId = bill.UserId,
            CardId = bill.CardId,
            TotalAmount = bill.TotalAmount,
            MinimumDue = bill.MinimumDue,
            AmountPaid = bill.AmountPaid,
            DueDate = bill.DueDate,
            BillingMonth = bill.BillingMonth,
            Status = bill.Status,
            CreatedAt = bill.CreatedAt
        };
    }
}