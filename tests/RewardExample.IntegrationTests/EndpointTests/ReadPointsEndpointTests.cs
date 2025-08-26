using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RewardExample.Endpoints.ReadPoints;
using RewardExample.Integrations.Database;
using RewardExample.Integrations.Database.Entities;

namespace RewardExample.IntegrationTests.EndpointTests;

public class ReadPointsEndpointTests
{
    [Test]
    public async Task ReadPointsEndpoint_UnknownRewardNumber_Returns404()
    {
        var sut = new WebApplicationFactory<Program>().CreateDefaultClient();

        var response = await sut.GetAsync("/abc/points");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
    
    [Test]
    public async Task ReadPointsEndpoint_KnownRewardNumber_ReturnsBalance()
    {
        var server = new WebApplicationFactory<Program>();
        var sut = server.CreateDefaultClient();

        server.Services.GetRequiredService<RewardExampleContext>().Accounts.AddAsync(new AccountEntity
        {
            Balance = 123,
            RewardNumber = "abc"
        });
        
        var response = await sut.GetAsync("/abc/points");
        var responseData = await response.Content.ReadFromJsonAsync<ReadPointsResponse>();
        Assert.That(responseData.Balance, Is.EqualTo(123));
    }
}