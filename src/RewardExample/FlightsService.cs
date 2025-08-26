using RewardExample.Models;
using RewardExample.Repositories;

namespace RewardExample;

public class FlightsService
{
    public IFlightsRepository _flightsRepository;
    public IPointsRepository _pointsRepository;

    public FlightsService(IFlightsRepository flightsRepository, IPointsRepository pointsRepository)
    {
        _flightsRepository = flightsRepository;
        _pointsRepository = pointsRepository;
    }

    public async Task RegisterFlight(Flight flight, string rewardNumber)
    {
        var pointsEarned = flight.Price * 0.1f;
        await _pointsRepository.AccruePoints(rewardNumber, (int)pointsEarned);
        await _flightsRepository.SaveFlight(flight);
    }
}