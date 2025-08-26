using RewardExample.Integrations.Database;
using RewardExample.Integrations.Database.Entities;
using RewardExample.Models;
using RewardExample.Repositories;

namespace RewardExample.Integrations.Repositories;

public class FlightsRepository : IFlightsRepository
{
    private readonly RewardExampleContext _db;

    public FlightsRepository(RewardExampleContext db)
    {
        _db = db;
    }

    public async Task SaveFlight(Flight flight)
    {
        var entity = new FlightEntity
        {
            Price = flight.Price,
            Pnr = flight.Pnr,
            DepartureTime = flight.DepartureTime,
            RewardNumber = flight.RewardNumber
        };
        _db.Flights.AddAsync(entity);
    }
}