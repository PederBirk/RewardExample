using NSubstitute;
using RewardExample.Models;
using RewardExample.Repositories;

namespace RewardExample.UnitTests;

public class FlightsServiceTests
{
    private FlightsService _sut;
    private IFlightsRepository _flightsRepository;
    private IPointsRepository _pointsRepository;
    [SetUp]
    public void Setup()
    {
        _flightsRepository = Substitute.For<IFlightsRepository>();
        _pointsRepository = Substitute.For<IPointsRepository>();
        _sut = new(_flightsRepository, _pointsRepository);
    }

    [Test]
    public async Task RegisterFlight_SavesFlight()
    {
        await _sut.RegisterFlight(new("", DateTime.MinValue, 100, ""), "");
        _flightsRepository.Received().SaveFlight(Arg.Any<Flight>());
    }
    
    [Test]
    public async Task RegisterFlight_IssuesPoints()
    {
        await _sut.RegisterFlight(new("", DateTime.MinValue, 100, ""), "");
        _pointsRepository.Received().AccruePoints(Arg.Any<string>(), Arg.Any<int>());
    }
}