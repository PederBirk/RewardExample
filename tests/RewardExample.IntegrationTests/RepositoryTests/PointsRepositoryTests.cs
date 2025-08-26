using RewardExample.Integrations.Database;
using RewardExample.Integrations.Database.Entities;
using RewardExample.Integrations.Repositories;

namespace RewardExample.IntegrationTests.RepositoryTests;

public class PointsRepositoryTests
{
    private RewardExampleContext _db;
    [Test]
    public async Task AccruePoints_IncreasesPointAmount()
    {
        var rewardNumber = "123";
        var pointAmount = 10;
        await _db.Accounts.AddAsync(new AccountEntity
        {
            RewardNumber = rewardNumber
        });
        await _db.SaveChangesAsync();
        var sut = new PointsRepository(_db);

        await sut.AccruePoints(rewardNumber, pointAmount);

        Assert.That(_db.Accounts.First(x => x.RewardNumber == rewardNumber).Balance, Is.GreaterThan(0));
    }
    
    [Test]
    public async Task AccruePoints_CreatesTransaction()
    {
        var rewardNumber = "123";
        var pointAmount = 10;
        await _db.Accounts.AddAsync(new AccountEntity
        {
            RewardNumber = rewardNumber
        });
        await _db.SaveChangesAsync();
        var sut = new PointsRepository(_db);

        await sut.AccruePoints(rewardNumber, pointAmount);

        Assert.That(_db.Transactions.First(x => x.RewardNumber == rewardNumber).Amount, Is.GreaterThan(0));
    }
}