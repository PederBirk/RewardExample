using Microsoft.AspNetCore.Http.HttpResults;
using RewardExample.Exceptions;

namespace RewardExample.Endpoints.ReadPoints;

public record ReadPointsResponse(int Balance);

public static class ReadPointsEndpoint
{
    public static async Task<Results<Ok<ReadPointsResponse>, NotFound>> ReadPoints(string rewardNumber, PointsService pointsService)
    {
        try
        {
            var response = new ReadPointsResponse(await pointsService.ReadPoints(rewardNumber));
            return TypedResults.Ok(response);
        }
        catch (RewardNumberNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
    public static IEndpointRouteBuilder MapReadPointsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{rewardNumber}/points", ReadPoints);
        return app;
    }
}