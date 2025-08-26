using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RewardExample.Endpoints.ReadPoints;
using RewardExample.Endpoints.RedeemPoints;
using RewardExample.Integrations.Database;
using RewardExample.Integrations.Database.Entities;

namespace RewardExample.IntegrationTests.EndpointTests;

public class RedeemPointsEndpointTests
{
    [Test]
    public async Task RedeemPointsEndpoint_UnknownRewardNumber_Returns404()
    {
        var sut = new WebApplicationFactory<Program>().CreateDefaultClient();

        var response = await sut.PostAsync("/redeemPoints", JsonContent.Create(new RedeemPointsRequest("abc", 123)));
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
    
    [Test]
    public async Task ReadPointsEndpoint_KnownRewardNumber_ReturnsRemainingBalance()
    {
        var server = new WebApplicationFactory<Program>();
        var sut = server.CreateDefaultClient();

        server.Services.GetRequiredService<RewardExampleContext>().Accounts.AddAsync(new AccountEntity
        {
            Balance = 123,
            RewardNumber = "abc"
        });
        
        var response = await sut.PostAsync("/redeemPoints", JsonContent.Create(new RedeemPointsRequest("abc", 23)));
        var responseData = await response.Content.ReadFromJsonAsync<RedeemPointsResponse>();
        
        Assert.That(responseData.RemainingBalance, Is.EqualTo(100));
    }
}