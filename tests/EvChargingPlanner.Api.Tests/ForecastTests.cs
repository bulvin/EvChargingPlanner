using System.Net;
using EvChargingPlanner.Api.Features.FindBestChargingWindow;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Microsoft.Extensions.Logging.Abstractions;
using Refit;

namespace EvChargingPlanner.Api.Tests;

public sealed class ForecastTests
{
    private static readonly DateTimeOffset Start = FixedClock.Now.UtcDateTime.Date.AddDays(1);
    private static Generation Interval(int index, decimal wind, decimal nuclear = 0) => new(
        Start.AddMinutes(index * 30), Start.AddMinutes((index + 1) * 30),
        [new GenerationMix("wind", wind), new GenerationMix("nuclear", nuclear), new GenerationMix("gas", 100 - wind - nuclear)]);

    private static (FindBestChargingWindow Query, List<string> Requests) Query(params Generation[] data)
    {
        var requests = new List<string>();
        var handler = new ForecastHandler
        {
            Respond = request =>
            {
                requests.Add(request.RequestUri!.AbsoluteUri);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new GenerationResponse(data)) };
            }
        };
        var api = RestService.For<ICarbonIntensityApi>(new HttpClient(handler) { BaseAddress = new Uri("https://forecast.test") });
        return (new FindBestChargingWindow(new CarbonIntensityService(api, NullLogger<CarbonIntensityService>.Instance), new FixedClock()), requests);
    }

    private static BestChargingWindowResponse Window(FindBestChargingWindowResult result) => result switch
    {
        BestChargingWindowResponse window => window,
        _ => throw new Xunit.Sdk.XunitException("Expected a complete charging window.")
    };

    [Fact]
    public async Task Chooses_highest_average_counts_clean_fuels_and_requests_two_days_from_tomorrow()
    {
        var (query, requests) = Query(Interval(0, 10), Interval(1, 20), Interval(2, 60, 10), Interval(3, 80, 10));
        var window = Window(await query.Handle(1));
        Assert.Equal(Start.AddHours(1), window.From);
        Assert.Equal(Start.AddHours(2), window.To);
        Assert.Equal(80m, window.AverageCleanEnergyShare);
        var uri = Uri.UnescapeDataString(Assert.Single(requests));
        Assert.Contains("2030-01-11T00:00Z/2030-01-13T00:00Z", uri);
    }
    
    [Fact]
    public async Task Gaps_are_not_combined_into_a_window()
    {
        var (query, _) = Query(Interval(0, 100), Interval(2, 100), Interval(3, 20));
        var window = Window(await query.Handle(1));
        Assert.Equal(Start.AddHours(1), window.From);
        Assert.Equal(60m, window.AverageCleanEnergyShare);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Missing_incomplete_or_discontinuous_forecast_has_no_window(int scenario)
    {
        Generation[] data = scenario switch
        {
            0 => [],
            1 => [Interval(0, 50)],
            _ => [Interval(0, 50), Interval(2, 50)]
        };
        var (query, _) = Query(data);
        var unavailable = await query.Handle(1) switch { ChargingWindowUnavailable => true, _ => false };
        Assert.True(unavailable);
    }
    
}
