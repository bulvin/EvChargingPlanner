using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public union FindBestChargingWindowResult(
    BestChargingWindowResponse,
    ChargingWindowUnavailable,
    CarbonIntensityErrorResponse,
    CarbonIntensityUnavailable);

public record BestChargingWindowResponse(DateTimeOffset From, DateTimeOffset To, decimal AverageCleanEnergyShare);


public record ChargingWindowUnavailable(int ChargingHours)
{
    public const string Title = "Charging window unavailable";
    public string Description => $"The forecast does not contain a complete {ChargingHours}-hour charging window.";
}
