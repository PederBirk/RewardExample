using Microsoft.AspNetCore.Http.HttpResults;
using RewardExample.Models;

namespace RewardExample.Endpoints.RegisterFlight;

public record RegisterFlightRequest(string Pnr, string RewardNumber, double Price, DateTime DepartureTime);

public record RegisterFlightResponse(int PointsAwarded);

public static class RegisterFlightEndpoint
{
    public static async Task<Ok<RegisterFlightResponse>> RegisterFlight(RegisterFlightRequest request, FlightsService flightService)
    {
        var flight = new Flight(request.Pnr, request.DepartureTime, request.Price, request.RewardNumber);
        await flightService.RegisterFlight(flight, request.RewardNumber);
        return TypedResults.Ok(new RegisterFlightResponse(PointsAwarded:(int)(request.Price * 0.1)));
    }
    public static IEndpointRouteBuilder MapRegisterFlightEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/registerFlight", RegisterFlight);
        return app;
    }
}