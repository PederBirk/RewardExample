using RewardExample.Repositories;

namespace RewardExample;

public class PointsService
{
    private readonly IPointsRepository _repository;

    public PointsService(IPointsRepository repository)
    {
        _repository = repository;
    }

    public Task<int> ReadPoints(string rewardNumber)
    {
        return _repository.ReadPointAmount(rewardNumber);
    }

    public Task RedeemPoints(string rewardNumber, int amount)
    {
        return _repository.RedeemPoints(rewardNumber, amount);
    }

    public Task AccruePoints(string rewardNumber, int amount)
    {
        return _repository.AccruePoints(rewardNumber, amount);
    }
}