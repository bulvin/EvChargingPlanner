using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public union FindBestChargingWindowResult(
    BestChargingWindowResponse,
    InvalidChargingDuration,
    ChargingWindowUnavailable,
    CarbonIntensityErrorResponse,
    CarbonIntensityUnavailable);

public record BestChargingWindowResponse(DateTimeOffset From, DateTimeOffset To, decimal AverageCleanEnergyShare);

public readonly record struct InvalidChargingDuration(int ChargingHours)
{
    public const string Title = "Invalid charging duration";
    public string Description => $"Charging duration must be between 1 and 6 whole hours. Received: {ChargingHours}.";
}

public readonly record struct ChargingWindowUnavailable(int ChargingHours)
{
    public const string Title = "Charging window unavailable";
    public string Description => $"The forecast does not contain a complete {ChargingHours}-hour charging window.";
}
