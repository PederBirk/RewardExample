using RewardExample.Models;

namespace RewardExample.Repositories;

public interface IFlightsRepository
{
    Task SaveFlight(Flight flight);
}