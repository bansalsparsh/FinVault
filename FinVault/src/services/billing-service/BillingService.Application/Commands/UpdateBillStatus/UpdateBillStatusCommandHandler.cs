using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using MediatR;

namespace BillingService.Application.Commands.UpdateBillStatus;

public class UpdateBillStatusCommandHandler(
    IBillRepository billRepository,
    IRewardAccountRepository rewardAccountRepository,
    IRewardTransactionRepository rewardTransactionRepository,
    IRewardTierRepository rewardTierRepository,
    IRewardEarnedPublisher rewardEarnedPublisher
) : IRequestHandler<UpdateBillStatusCommand, Unit>
{
    public async Task<Unit> Handle(UpdateBillStatusCommand command, CancellationToken ct)
    {
        var bill = await billRepository.GetByIdAsync(command.BillId, ct);
        if (bill is null)
            throw new KeyNotFoundException("Bill not found.");

        bill.ApplyPayment(command.AmountPaid);
        await billRepository.SaveChangesAsync(ct);

        var points = (int)(command.AmountPaid / 100);
        if (points > 0)
        {
            var tiers = await rewardTierRepository.GetAllAsync(ct);
            var account = await rewardAccountRepository.GetByUserIdAsync(command.UserId, ct);

            if (account is null)
            {
                var silverTier = tiers.First(t => t.Name == "Silver");
                account = RewardAccount.Create(command.UserId, silverTier.Id);
                await rewardAccountRepository.AddAsync(account, ct);
            }

            var newTotal = account.TotalEarned + points;
            var newTier = tiers
                .Where(t => t.MinPoints <= newTotal)
                .OrderByDescending(t => t.MinPoints)
                .First();

            account.AddPoints(points, newTier.Id);

            var transaction = RewardTransaction.CreateEarned(
                account.Id, command.BillId, points, command.AmountPaid);

            await rewardTransactionRepository.AddAsync(transaction, ct);
            await rewardAccountRepository.SaveChangesAsync(ct);

            await rewardEarnedPublisher.PublishAsync(
                command.UserId, command.BillId, points, account.TotalEarned, ct);
        }

        return Unit.Value;
    }
}