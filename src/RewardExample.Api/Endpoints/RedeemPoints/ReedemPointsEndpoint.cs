using Microsoft.AspNetCore.Http.HttpResults;
using RewardExample.Exceptions;

namespace RewardExample.Endpoints.RedeemPoints;

public record RedeemPointsRequest(string RewardNumber, int RedemptionAmount);

public record RedeemPointsResponse(int RemainingBalance);

public static class RedeemPointsEndpoint
{
    public static Results<Ok<RedeemPointsResponse>, NotFound> RedeemPoints(RedeemPointsRequest request, PointsService pointsService)
    {
        try
        {
            pointsService.RedeemPoints(request.RewardNumber, request.RedemptionAmount);
            var result = new RedeemPointsResponse(pointsService.ReadPoints(request.RewardNumber).Result);
            return TypedResults.Ok(result);
        }
        catch (RewardNumberNotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
    public static IEndpointRouteBuilder MapRedeemPointsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/redeemPoints", RedeemPoints);
        return app;
    }
}
