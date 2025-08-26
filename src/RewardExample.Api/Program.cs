using Microsoft.EntityFrameworkCore;
using RewardExample;
using RewardExample.Endpoints.ReadPoints;
using RewardExample.Endpoints.RedeemPoints;
using RewardExample.Endpoints.RegisterFlight;
using RewardExample.Integrations.Database;
using RewardExample.Integrations.Repositories;
using RewardExample.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<RewardExampleContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("RewardExampleContext")));
builder.Services
    .AddTransient<IFlightsRepository, FlightsRepository>()
    .AddTransient<IPointsRepository, PointsRepository>()
    .AddTransient<FlightsService>()
    .AddTransient<PointsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapReadPointsEndpoint()
    .MapRegisterFlightEndpoint()
    .MapRedeemPointsEndpoint();

app.Run();