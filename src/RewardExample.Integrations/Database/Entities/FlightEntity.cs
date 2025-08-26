namespace RewardExample.Integrations.Database.Entities;

internal class FlightEntity
{
    public string Pnr { get; set; }
    public DateTime DepartureTime { get; set; }
    public double Price { get; set; } 
    public string RewardNumber { get; set; }
}