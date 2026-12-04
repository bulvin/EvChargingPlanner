using EvChargingPlanner.Api.Services.CarbonIntensity;

namespace EvChargingPlanner.Api.Features.GetGenerationMix;

public union GetGenerationMixResult(GetGenerationMixResponse, CarbonIntensityErrorResponse, CarbonIntensityUnavailable);

public record GetGenerationMixResponse(List<DailyGenerationMix> Days);

public record DailyGenerationMix(DateOnly Date, Dictionary<string, decimal> Averages, decimal? CleanEnergyShare);
