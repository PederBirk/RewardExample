using Microsoft.EntityFrameworkCore;
using RewardExample.Exceptions;
using RewardExample.Integrations.Database;
using RewardExample.Integrations.Database.Entities;
using RewardExample.Repositories;

namespace RewardExample.Integrations.Repositories;

public class PointsRepository : IPointsRepository
{
    private readonly RewardExampleContext _db;

    public PointsRepository(RewardExampleContext db)
    {
        _db = db;
    }

    public async Task AccruePoints(string rewardNumber, int amount)
    {
        var account = await _db.Accounts.FirstAsync(x => x.RewardNumber == rewardNumber);
        account.Balance += amount;
        await _db.SaveChangesAsync();
        _db.Transactions.AddAsync(new TransactionEntity { Amount = amount, RewardNumber = rewardNumber });
        _db.SaveChangesAsync();
    }
    public async Task RedeemPoints(string rewardNumber, int amount)
    {
        var account = await _db.Accounts.FirstAsync(x => x.RewardNumber == rewardNumber);
        account.Balance -= amount;
        await _db.SaveChangesAsync();
        _db.Transactions.AddAsync(new TransactionEntity { Amount = amount, RewardNumber = rewardNumber });
        _db.SaveChangesAsync();
    }
    public async Task<int> ReadPointAmount(string rewardNumber)
    {
        var account = await _db.Accounts.FirstOrDefaultAsync(x => x.RewardNumber == rewardNumber);
        if (account is null)
        {
            throw new RewardNumberNotFoundException();
        }

        return account.Balance;
    }
}