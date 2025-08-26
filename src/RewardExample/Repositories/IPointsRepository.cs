namespace RewardExample.Repositories;

public interface IPointsRepository
{
    Task AccruePoints(string rewardNumber, int amount);
    Task<int> ReadPointAmount(string rewardNumber);
    Task RedeemPoints(string rewardNumber, int amount);
}